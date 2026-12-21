using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Globalization;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Windows.Forms;

namespace DATN
{
    public partial class Form1 : Form
    {
        
        // Moi block ADC co 256 thoi diem lay mau; moi thoi diem co 8 kenh 16-bit.
        // STM32 phat khung nhin tu USB CDC (byte stream):
        // [0..1]     : A5 5A              (2 byte dong bo)
        // [2]        : 02                 (loai khung RAW)
        // [3..6]     : sequence uint32 LE (so thu tu block)
        // [7..8]     : 256 uint16 LE      (so mau tren kenh)
        // [9]        : 8                  (so kenh)
        // [10..4105] : 256 * 8 int16 LE  (ADC signed, mau 0 CH1..CH8, mau 1...)
        // [4106..07] : CRC16-CCITT-FALSE (little-endian) cua byte 0..4105.
        // Poly 0x1021, gia tri khoi tao 0xFFFF, khong reflect, xor-out = 0.
        private const byte HEADER_1 = 0xA5;
        private const byte HEADER_2 = 0x5A;
        private const byte RAW_FRAME_TYPE = 0x02;
        private const byte DIAG_FRAME_TYPE = 0x03;
        private const byte DIAG_VERSION_V2 = 0x02;
        private const byte DIAG_VERSION_V3 = 0x03;
        private const byte DIAG_VERSION_V4 = 0x04;
        private const byte DIAG_VERSION_V5 = 0x05;
        private const int DIAG_FRAME_SIZE_V2 = 54;
        private const int DIAG_FRAME_SIZE_V3 = 70;
        private const int DIAG_FRAME_SIZE_V4 = 94;
        private const int DIAG_FRAME_SIZE_V5 = 134;
        private const int CHANNEL_COUNT = 8;
        private const int SAMPLES_PER_CHANNEL = 256;
        private const int FRAME_HEADER_SIZE = 10;
        private const int FRAME_PAYLOAD_SIZE = SAMPLES_PER_CHANNEL * CHANNEL_COUNT * 2; // 4096
        private const int FRAME_SIZE = FRAME_HEADER_SIZE + FRAME_PAYLOAD_SIZE + 2;       // 4108
        private const double ADC_RANGE = 10.0; // Thay thanh 5.0 neu AD7606 o dai +/-5V

        // =====================================================================
        // 2. SERIALPORT, BO DEM NHAN VA THONG KE
        // =====================================================================
        // SerialPort la logic, khong can khai bao tren Designer.
        private SerialPort _serialPort;

        // USB CDC la luong byte, KHONG DAM BAO 1 DataReceived = 1 khung 4108B.
        // Vi vay luu cac byte vao List, doi du khung va dong bo qua header + CRC.
        private readonly object _rxLock = new object();
        private readonly List<byte> _rxBuffer = new List<byte>(FRAME_SIZE * 3);

        // Khung moi nhat: mang Raw[] CHI DOC sau khi tao; khong bi luong nen sua.
        private RawFrame _latestFrame;
        private RawFrame _displayedFrame;

        private long _validFrames;
        private long _crcErrors;
        private long _missingFrames;
        private long _discardedBytes;
        private long _invalidHeaders;
        private bool _hasPreviousSeq;
        private uint _previousSeq;
        private string _receiveError;
        // Goi thong ke 0x03 cua firmware, mot lan moi giay.
        private DiagnosticFrame _latestDiagnostic;
        private long _validDiagnostics;
        private DiagnosticFrame _lastUiDiagnostic;
        private long _lastUiDiagnosticCount;

        // Khong ve/cap nhat UI trong DataReceived; timer UI 100ms doc frame moi.
        // Gioi han refresh giao dien trong khi van GIAI MA DAY DU moi frame.
        private readonly System.Windows.Forms.Timer _uiTimer = new System.Windows.Forms.Timer();

        // =====================================================================
        // UOC LUONG TAN SO TIN HIEU DAU VAO CH1..CH8 (CHI TREN WINFORMS)
        // Vung dem ~1 giay RAW lien tuc, doc tu luong nhan USB; khong giam Fs.
        // Hien thi -- neu DC, bien do nho, thieu du chu ky hoac SEQ gian doan.
        // =====================================================================
        private const int FREQ_RING_SAMPLES = 32768; // 2^15, ~1.09 s @30 kHz
        private const int FREQ_UPDATE_MS = 650;
        private readonly short[] _freqRing = new short[FREQ_RING_SAMPLES * CHANNEL_COUNT];
        private readonly Label[] _frequencyLabels = new Label[CHANNEL_COUNT];
        private int _freqRingWrite;
        private int _freqRingCount;
        private bool _freqSequenceValid;
        private uint _freqLastSequence;
        private long _freqGeneration;
        private long _freqLastDisplayedGeneration = -1;
        private int _freqLastUiTick;
        private bool _freqHasUiTick;

        // Called only while holding _rxLock by ParseAvailableFrames().
        private void AppendFrequencyFrame(RawFrame frame)
        {
            if (_freqSequenceValid && unchecked(frame.Sequence - _freqLastSequence) != 1U)
            {
                // Don't bridge missing RAW blocks with an invented time axis.
                _freqRingCount = 0;
                _freqRingWrite = 0;
            }
            _freqLastSequence = frame.Sequence;
            _freqSequenceValid = true;
            // RAW always contains exactly 256 complete 8-channel sets.
            // Each 256-sample write is aligned inside the power-of-two ring,
            // so one block copy suffices and never wraps in the middle.
            Array.Copy(frame.Raw, 0, _freqRing,
                       _freqRingWrite * CHANNEL_COUNT, frame.Raw.Length);
            _freqRingWrite = (_freqRingWrite + SAMPLES_PER_CHANNEL) & (FREQ_RING_SAMPLES - 1);
            _freqRingCount = Math.Min(FREQ_RING_SAMPLES, _freqRingCount + SAMPLES_PER_CHANNEL);
            ++_freqGeneration;
        }

        // Called inside _rxLock when starting a new acquisition or COM session.
        private void ClearFrequencyHistory()
        {
            _freqRingWrite = 0;
            _freqRingCount = 0;
            _freqSequenceValid = false;
            _freqLastSequence = 0U;
            ++_freqGeneration;
        }

        // Only UI thread. Uses a snapshot so it never holds _rxLock during DSP.
        private void RefreshInputFrequencies()
        {
            int tick = Environment.TickCount;
            if (_freqHasUiTick && unchecked((uint)(tick - _freqLastUiTick)) < FREQ_UPDATE_MS) return;
            _freqLastUiTick = tick;
            _freqHasUiTick = true;

            double fs = _sampleRateHz;
            if (fs < 1000.0 || fs > FREQ_RING_SAMPLES) return;
            int desired = (int)Math.Round(fs); // nominal 1 s of data
            short[] samples;
            int count;
            long generation;
            lock (_rxLock)
            {
                generation = _freqGeneration;
                if (generation == _freqLastDisplayedGeneration) return;
                count = Math.Min(desired, _freqRingCount);
                // Require a long enough time window, especially for low Fs.
                if (count < desired * 3 / 4)
                {
                    _freqLastDisplayedGeneration = generation;
                    ShowFrequencyValues(null);
                    return;
                }
                samples = new short[count * CHANNEL_COUNT];
                int begin = (_freqRingWrite - count + FREQ_RING_SAMPLES) & (FREQ_RING_SAMPLES - 1);
                int first = Math.Min(count, FREQ_RING_SAMPLES - begin);
                Array.Copy(_freqRing, begin * CHANNEL_COUNT, samples, 0, first * CHANNEL_COUNT);
                if (first < count)
                    Array.Copy(_freqRing, 0, samples, first * CHANNEL_COUNT,
                               (count - first) * CHANNEL_COUNT);
            }
            double?[] values = new double?[CHANNEL_COUNT];
            for (int ch = 0; ch < CHANNEL_COUNT; ++ch)
                values[ch] = EstimateInputFrequency(samples, count, ch, fs);
            _freqLastDisplayedGeneration = generation;
            ShowFrequencyValues(values);
        }

        private void ShowFrequencyValues(double?[] values)
        {
            for (int ch = 0; ch < CHANNEL_COUNT; ++ch)
            {
                Label label = _frequencyLabels[ch];
                if (label == null) continue;
                double? hz = values == null ? null : values[ch];
                label.Text = "CH" + (ch + 1) + ": " +
                    (hz.HasValue ? hz.Value.ToString("0.0", CultureInfo.InvariantCulture) + " Hz" : "—");
                label.ForeColor = hz.HasValue ? Color.DarkBlue : Color.DimGray;
            }
        }

        // Estimate fundamental frequency from repeated rising threshold crossings.
        // Center = middle of extrema (handles asymmetric PWM duty cycle).
        // Hysteresis rejects small changes and DC noise; this is NOT a calibrated
        // frequency counter. Best for a stable sine/triangle/square/pulse signal.
        private static double? EstimateInputFrequency(short[] data, int n, int ch, double fs)
        {
            int min = short.MaxValue, max = short.MinValue;
            for (int i = ch; i < n * CHANNEL_COUNT; i += CHANNEL_COUNT)
            {
                int x = data[i];
                if (x < min) min = x;
                if (x > max) max = x;
            }
            // 0.10 Vpp threshold on configured +/-10 V ADC range.
            // Prevents DC and small floating-channel noise from showing spurious Hz.
            double minCounts = 0.10 * 32768.0 / ADC_RANGE;
            int pp = max - min;
            if (pp < minCounts) return null;
            double center = (min + max) * 0.5;
            double margin = pp * 0.12;
            double low = center - margin;
            double high = center + margin;
            bool armed = false;
            int edges = 0;
            int firstEdge = 0, lastEdge = 0;
            for (int i = 0; i < n; ++i)
            {
                int x = data[i * CHANNEL_COUNT + ch];
                if (x <= low) armed = true;
                else if (armed && x >= high)
                {
                    if (edges == 0) firstEdge = i;
                    lastEdge = i;
                    ++edges;
                    armed = false;
                }
            }
            if (edges < 3 || lastEdge <= firstEdge) return null;
            double hz = (edges - 1) * fs / (lastEdge - firstEdge);
            if (hz < 2.0 || hz > fs * 0.45) return null;

            // Reject strongly irregular pulses, glitches or rapidly changing knob.
            // Re-run crossing detector without allocating a list of all edge times.
            armed = false;
            int last = -1, bad = 0;
            double expected = fs / hz;
            for (int i = 0; i < n; ++i)
            {
                int x = data[i * CHANNEL_COUNT + ch];
                if (x <= low) armed = true;
                else if (armed && x >= high)
                {
                    if (last >= 0 && Math.Abs((i - last) - expected) > expected * 0.45)
                        ++bad;
                    last = i;
                    armed = false;
                }
            }
            if (bad > Math.Max(2, (edges - 1) / 10)) return null;
            return hz;
        }

        // =====================================================================
        // 2B. DO THI THOI GIAN THUC - CHI VE KHUNG RAW MOI NHAT
        // =====================================================================
        // Tieng viet: Dau vao cua do thi la RawFrame duoc giai ma, KHONG doc COM.
        // Vi vay mau so do thi va bang RAW luon khop nhau.

        // Gia tri mac dinh khi chua co goi DIAG; khi nhan duoc se lay TU STM32.
        private double _sampleRateHz = 30000.0;

        // Hien thi kenh dang SU DUNG (khong phai phat hien dau cam BNC).
        // Tat ca 8 kenh van duoc ADC thu va ghi BIN nhu truoc.
        // Mac dinh khong chon kenh de tranh trinh bay dien ap floating nhu tin hieu hop le.
        private readonly bool[] _liveChannelEnabled = new bool[CHANNEL_COUNT];
        private readonly CheckBox[] _liveChannelChecks = new CheckBox[CHANNEL_COUNT];

        // Control TX USB CDC: START\n, STOP\n. Chi thay doi bo dem sau khi STM32
        // xac nhan trang thai qua DIAG v2/v3/v4, khong suy dien tu click cua nguoi dung.

        private bool _waitingStart;
        private bool _waitingStop;
        private DateTime _commandSentUtc;

        // Hen gio theo dong ho don dieu cua PC, khong doi TIM1/RAW/firmware.
        // Neu muon do thoi gian CHINH XAC tren STM32 can hen gio o firmware.
        private readonly Stopwatch _captureDurationWatch = new Stopwatch();
        private int _captureDurationSeconds;
        private bool _captureDurationActive;
        private bool _captureDurationStartConfirmed;
        private bool _captureDurationStopIssued;
        private bool _captureDurationCloseRecordWhenIdle;
        private string _captureDurationMessage = "Thu thủ công (không hẹn giờ)";


        
        // Ghi nguyen frame RAW 4108 byte DA QUA CRC16 vao file .bin.
        // BlockingCollection bounded: 256 frames ~1.0MB RAM tren PC.
        // Thu thap va ve van tiep tuc neu o dia ban; loi hang doi se bao ro.
        private const int RECORD_QUEUE_CAPACITY = 256;
        private readonly object _recordLock = new object();
        private BlockingCollection<byte[]> _recordQueue;
        private int _recordPartCount = 1; // moi file BIN luon la doan RAW SEQ lien tuc
        private Task _recordWriterTask;
        private volatile bool _recording;
        private volatile string _recordWriteError;
        private string _recordPath = "";
        private long _recordFramesWritten;
        private long _recordBytesWritten;
        private long _recordFramesDropped;

        
        // File .bin ghi NGUYEN khung RAW (4108B), khong co DIAG/tan so lay mau.
        // FileStream chi doc tren UI thread, moi lan doc duy nhat 1 khung (~4KB).
        // Khong nap toan bo file vao RAM: xem duoc file dai hang GB.
        private FileStream _replayStream;
        private string _replayPath = "";
        private long _replayFrameCount;
        private long _replayFrameIndex = -1;
        private bool _replayPlaying;
        private long _replayPlayStartFrame;
        private DateTime _replayPlayStartUtc;

        private bool _replayUpdatingSlider;

        // Hai trang rieng: khong dung chung Label, do thi hay bang mau.
        // Các TabPage và điều khiển của Form1 được khai báo trong Form1.Designer.cs.

        private RawFrame _replayDisplayedFrame;
        private double _replaySampleRateHz = 30000.0;
        // XUAT CSV TU FILE BIN (tach voi USB va ghi BIN).
        // Xuat theo tung frame va tach toi da 1.000.000 dong/file de mo duoc tren Excel.
        private const long CSV_ROWS_PER_FILE = 1000000L;
        private bool _csvExporting;
        private CancellationTokenSource _csvExportCts;

        
        private bool _dcAnalyzing;
        private CancellationTokenSource _dcAnalyzeCts;
        private DcEvaluation _dcLastResult;
        private CheckBox[] _dcChannelChecks;
        // bang so sanh dong thoi theo TUNG MAU.
        // Bố cục so sánh DC nằm trong Designer; Form1.cs chỉ xử lý dữ liệu.

        private sealed class DcOptions
        {
            public string Path;
            public double SamplingHz;
            public double StartSec;
            public double DurationSec;   // 0 = het file
            public bool[] Selected;
            public bool UseReference;
            public double ReferenceVoltage;
            public double RelativeTolerancePercent;
            public double AbsoluteToleranceMv;
            public double InterchannelToleranceMv;
            public double PairRmsToleranceMv;
            public DcBinLayout BinLayout;
        }

        // Thong tin khuon dang cua file RAW (bao gom cac ban firmware cu).
        // Du lieu ADC chi duoc dung neu khung 4108 byte co header va CRC16 hop le.
        private sealed class DcBinLayout
        {
            public long FileLength;
            public long DataOffset;
            public long FrameCount;
            public long TrailingBytes;

            public string Warning
            {
                get
                {
                    if (DataOffset == 0L && TrailingBytes == 0L) return "";
                    return string.Format(CultureInfo.InvariantCulture,
                        "CANH BAO DU LIEU BIN: Co {0:N0} byte dau va {1:N0} byte cuoi KHONG DUOC XAC THUC. " +
                        "Phan bi bo qua CO THE chua khung hong; KHONG ket luan toan bo file nguyen ven. " +
                        "Chi danh gia phan khung RAW hop le da doc va kiem tra CRC16.",
                        DataOffset, TrailingBytes);
                }
            }
        }

        private sealed class DcChannelStats
        {
            public long Count;
            public long Sum;
            public double SumSquares;
            public short Min = short.MaxValue;
            public short Max = short.MinValue;
            public double AverageV;
            public double NoiseRmsMv;
            public double MinimumV;
            public double MaximumV;
            public double PeakToPeakMv;
        }

        private sealed class DcPairStats
        {
            public int ChannelA;
            public int ChannelB;
            public long Count;
            public long SumDiffRaw;
            public double SumDiffSquaresRaw;
            public int MinDiffRaw = int.MaxValue;
            public int MaxDiffRaw = int.MinValue;
            public int MaxAbsDiffRaw;
            public double MeanDiffMv;       // signed: mean(CH A - CH B)
            public double RmsDiffMv;        // sqrt(mean((CH A - CH B)^2))
            public double StdDiffMv;        // RMS of difference after removing its DC offset
            public double MaxAbsDiffMv;     // max(|CH A[n] - CH B[n]|)
            public double VppDiffMv;
            public bool MeanPass;
            public bool RmsPass;
        }

        private sealed class DcEvaluation
        {
            public DcOptions Options;
            public DcChannelStats[] Channels;
            public DcPairStats[] Pairs;
            public bool AllPairsRmsPass;
            public long SamplesPerChannel;
            public long FramesChecked;
            public long FirstFrame;
            public long LastFrame;
            public long MissingSeqBlocks;
            public double GroupAverageV;
            public double GroupSpreadMv;
            public int SelectedCount;
            public bool InterchannelPass;
        }

        private static readonly ushort[] DcCrcTable = BuildDcCrcTable();

        private sealed class CsvProgress
        {
            public long FramesDone;
            public long FramesTotal;
            public long RowsDone;
            public int Parts;
        }

        private sealed class CsvResult
        {
            public long Frames;
            public long Rows;
            public int Parts;
            public long MissingSeqBlocks;
            public string FirstOutputPath;
        }


        private Label[] _replayVoltageLabels;

        private static readonly Color[] WaveColors = new Color[]
        {
            Color.FromArgb(32, 117, 199),  // CH1: xanh duong
            Color.FromArgb(221, 85, 48),   // CH2: cam
            Color.FromArgb(38, 150, 94),   // CH3: xanh la
            Color.FromArgb(153, 81, 173),  // CH4: tim
            Color.FromArgb(199, 146, 25),  // CH5: vang
            Color.FromArgb(38, 157, 161),  // CH6: xanh ngoc
            Color.FromArgb(198, 76, 117),  // CH7: hong
            Color.FromArgb(90, 105, 125)   // CH8: xam
        };

        private sealed class RawFrame
        {
            public uint Sequence;

            // 2048 gia tri lien tiep theo thu tu:
            // Raw[0..7] = mau 0, CH1..CH8; Raw[8..15] = mau 1, CH1..CH8 ...
            public short[] Raw;
            public double[] AverageVoltage;
        }

        private sealed class DiagnosticFrame
        {
            public byte Version;
            public uint BufferHoldLastUs;
            public uint BufferHoldMaxUs;
            public uint BufferHoldOverLimit;
            public uint UsbWaitPolls;
            public uint RawPrepLastUs;
            public uint RawTxPendingLastUs;
            public uint HoldPeakPrepUs;
            public uint HoldPeakTxPendingUs;
            public uint RawPrepMaxUs;
            public uint RawTxPendingMaxUs;
            public uint[] ChunkWaitLastUs;
            public uint[] ChunkWaitPeakHoldUs;
            public uint UptimeMs;
            public uint SampleRateHz;
            public uint BusyIrqs;
            public uint SamplesSaved;
            public uint DroppedSamples;
            public uint BufferOverruns;
            public uint ProcessedA;
            public uint ProcessedB;
            public uint UsbBusy;
            public uint UsbFail;
            public uint RawFramesSent;
            public uint SamplingState; // 0 IDLE, 1 RUNNING, 2 STOP_PENDING, 3 DRAINING
        }


        // Phân tích AC: điều khiển và bố cục thuộc Form1.Designer.cs.
        // Form1.cs chỉ chứa xử lý sự kiện, phân tích tín hiệu và cập nhật kết quả.
        private const int AC_MAX_SAMPLES = 300000; // gioi han RAM / khoang do
        private bool _acAnalyzing;
        private CancellationTokenSource _acCts;
        private AcEvaluation _acLastResult;
        private CheckBox[] _acChecks;
        private bool _acChangingReferenceUi;

        // TN5: he so bu thu nghiem, suy ra tu TN1.2 tai ~1kHz.
        // Don vi ns, duoc chieu theo CH2 = 0. CH1..CH8.
        // KHONG phai thong so tre lay mau cua rieng chip AD7606.
        private readonly double[] _acCalibrationDelayNs =
            { -29.0, 0.0, 31.0, -20.0, 90.0, 92.0, 106.0, 100.0 };

        private sealed class AcOptions
        {
            public string Path;
            public DcBinLayout Layout;
            public double Fs, StartSec, DurationSec, TargetHz, MinVppMv;
            public double FrequencyTolerancePct, AmplitudeTolerancePct, PhaseToleranceDeg;
            public int ReferenceChannel;
            public bool[] Selected;
            public bool ApplyDelayCorrection;
            public double[] CalibrationDelayNs; // CH2 la moc 0 ns; snapshot tai luc phan tich
            public bool AutoFrequency, AutoReference;
        }

        private sealed class AcChannelStats
        {
            public bool Selected, HasPeriodicSignal, FrequencyPass, SameReferenceFrequency;
            public double MeanV, AcRmsV, VppV, FreqHz, FundamentalPeakV;
            public double FundamentalRatio, PhaseRad, RelativePhaseDeg;
            public string Reason;
        }

        private sealed class AcPairStats
        {
            public int Reference, Channel;
            public bool Valid, Pass;
            public double AmplitudeDifferencePct, PhaseDifferenceDeg, DelayUs;
            public double ReferencePeakV, ChannelPeakV;
            public string Reason;
        }

        private sealed class AcEvaluation
        {
            public AcOptions Options;
            public AcChannelStats[] Channels;
            public AcPairStats[] Pairs;
            public long SamplesPerChannel, FramesChecked;
            public double CommonFrequencyHz;
            // Keep at most 300k x 8 RAW samples in RAM for changing reference without rereading BIN.
            public short[][] Samples;
        }

        // =====================================================================
        // 3. KHOI TAO GIAO DIEN
        // =====================================================================
        // ================================================================
        // Cả bốn tab (kể cả AC) đều được tạo trong Form1.Designer.cs.
        // Form1.cs gắn sự kiện và xử lý nghiệp vụ.
        // ================================================================
        public Form1()
        {
            InitializeComponent();
            BindLiveChannelSelection();
            _frequencyLabels[0] = lblInputFreqCH1;
            _frequencyLabels[1] = lblInputFreqCH2;
            _frequencyLabels[2] = lblInputFreqCH3;
            _frequencyLabels[3] = lblInputFreqCH4;
            _frequencyLabels[4] = lblInputFreqCH5;
            _frequencyLabels[5] = lblInputFreqCH6;
            _frequencyLabels[6] = lblInputFreqCH7;
            _frequencyLabels[7] = lblInputFreqCH8;
            
            BindUiEvents();
            UpdateCaptureTimerUi(null);
            dgvSamples.RowCount = SAMPLES_PER_CHANNEL;
            dgvReplaySamples.RowCount = SAMPLES_PER_CHANNEL;
            _replayVoltageLabels = new Label[]
            {
                lblReplayCH1, lblReplayCH2, lblReplayCH3, lblReplayCH4,
                lblReplayCH5, lblReplayCH6, lblReplayCH7, lblReplayCH8
            };
            _sampleRateHz = 30000.0;
            _replaySampleRateHz = (double)nudReplayHz.Value;
            _uiTimer.Interval = 100;
            _uiTimer.Tick += UiTimer_Tick;
            _uiTimer.Start();
            RefreshComPorts();
            ResetUi();
            UpdateRecordUi();
            UpdateReplayControls();
            _dcChannelChecks = new CheckBox[] {
                chkDcCH1, chkDcCH2, chkDcCH3, chkDcCH4,
                chkDcCH5, chkDcCH6, chkDcCH7, chkDcCH8
            };
            nudDcSampleHz.Value = 30000M;
            BindDcPairView();
            UpdateDcControls();
            BindAcEvents();
        }

        // Các CheckBox hiển thị CH1-CH8 được dựng sẵn trong Form1.Designer.cs.
        // Tại đây chỉ cập nhật trạng thái và gắn sự kiện nghiệp vụ.
        private void BindLiveChannelSelection()
        {
            CheckBox[] checks = { chkLiveCH1, chkLiveCH2, chkLiveCH3, chkLiveCH4,
                                  chkLiveCH5, chkLiveCH6, chkLiveCH7, chkLiveCH8 };
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
            {
                int index = ch;
                CheckBox check = checks[ch];
                _liveChannelChecks[ch] = check;
                _liveChannelEnabled[ch] = check.Checked;
                check.CheckedChanged += (sender, args) =>
                {
                    _liveChannelEnabled[index] = check.Checked;
                    UpdateLiveVoltageLabels();
                    if (dgvSamples != null) dgvSamples.Invalidate();
                    if (pnlWaveLive != null) pnlWaveLive.Invalidate();
                };
            }
            UpdateLiveVoltageLabels();
        }

        private void UpdateLiveVoltageLabels()
        {
            Label[] labels = { lblCH1, lblCH2, lblCH3, lblCH4,
                               lblCH5, lblCH6, lblCH7, lblCH8 };
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
            {
                if (!_liveChannelEnabled[ch])
                {
                    labels[ch].Text = "CH" + (ch + 1) + ": —";
                    labels[ch].ForeColor = Color.DimGray;
                }
                else if (_displayedFrame == null)
                {
                    labels[ch].Text = "CH" + (ch + 1) + ": ---.---- V";
                    labels[ch].ForeColor = Color.Black;
                }
                else
                {
                    labels[ch].Text = string.Format(CultureInfo.CurrentCulture,
                        "CH{0}: {1:F4} V", ch + 1, _displayedFrame.AverageVoltage[ch]);
                    labels[ch].ForeColor = Color.Black;
                }
            }
        }

        // Phần bố cục và điều khiển so sánh DC thuộc Form1.Designer.cs.
        private void BindDcPairView()
        {
            _nudDcPairRmsTolerance.ValueChanged += (sender, args) =>
            {
                if (_dcLastResult == null || _dcAnalyzing) return;
                _dcLastResult = null;
                dgvDcResults.Rows.Clear();
                _dgvDcPairs.Rows.Clear();
                lblDcSummary.Text = "Ngưỡng RMS đã thay đổi. Nhấn PHÂN TÍCH DC để cập nhật kết quả.";
                lblDcDetail.Text = "Đã xóa kết quả theo ngưỡng cũ; dữ liệu BIN không bị thay đổi.";
                UpdateDcControls();
            };
        }

        private void BindUiEvents()
        {
            btnRefresh.Click += BtnRefresh_Click;
            btnConnect.Click += BtnConnect_Click;
            btnSampleStart.Click += BtnSampleStart_Click;
            btnSampleStop.Click += BtnSampleStop_Click;
            chkCaptureAutoStop.CheckedChanged += (s, e) => UpdateCaptureTimerUi(null);
            nudCaptureDurationSec.ValueChanged += (s, e) => UpdateCaptureTimerUi(null);
            btnRecordStart.Click += BtnRecordStart_Click;
            btnRecordStop.Click += BtnRecordStop_Click;
            dgvSamples.CellValueNeeded += DgvSamples_CellValueNeeded;
            dgvReplaySamples.CellValueNeeded += DgvReplaySamples_CellValueNeeded;
            FormClosing += Form1_FormClosing;

            pnlWaveLive.Paint += WaveformPanel_Paint;
            pnlWaveReplay.Paint += WaveformPanel_Paint;
            EnableDoubleBuffer(pnlWaveLive);
            EnableDoubleBuffer(pnlWaveReplay);
            lblRawInfo.BringToFront();
            lblReplayRawInfo.BringToFront();
            lblReplayInfo.BringToFront();
            cmbWaveChannel.SelectedIndexChanged += (s, e) => pnlWaveLive.Invalidate();
            cmbWaveScale.SelectedIndexChanged += (s, e) => pnlWaveLive.Invalidate();
            cmbReplayChannel.SelectedIndexChanged += (s, e) => pnlWaveReplay.Invalidate();
            cmbReplayScale.SelectedIndexChanged += (s, e) => pnlWaveReplay.Invalidate();

            btnReplayOpen.Click += BtnReplayOpen_Click;
            btnReplayExportCsv.Click += BtnReplayExportCsv_Click;
            btnReplayCancelCsv.Click += BtnReplayCancelCsv_Click;
            btnReplayClose.Click += BtnReplayClose_Click;
            btnDcChoose.Click += BtnDcChoose_Click;
            btnDcAnalyze.Click += BtnDcAnalyze_Click;
            btnDcCancel.Click += BtnDcCancel_Click;
            btnDcExport.Click += BtnDcExport_Click;
            btnReplayPrev.Click += BtnReplayPrev_Click;
            btnReplayNext.Click += BtnReplayNext_Click;
            btnReplayPlay.Click += BtnReplayPlay_Click;
            btnReplayJump.Click += BtnReplayJump_Click;
            trkReplay.Scroll += TrkReplay_Scroll;
            nudReplayHz.ValueChanged += (s, e) =>
            {
                _replaySampleRateHz = (double)nudReplayHz.Value;
                if (_replayStream != null)
                {
                    _replayPlayStartFrame = _replayFrameIndex;
                    _replayPlayStartUtc = DateTime.UtcNow;
                    if (_replayFrameIndex >= 0) DisplayReplayFrame(_replayFrameIndex);
                    else UpdateReplayInfo();
                }
            };
            tabMain.SelectedIndexChanged += (s, e) =>
            {
                if (tabMain.SelectedTab != tabReplay && _replayPlaying)
                {
                    _replayPlaying = false;
                    UpdateReplayControls();
                    UpdateReplayInfo();
                }
            };

            ToolTip fileTip = new ToolTip();
            lblRecordInfo.MouseHover += (s, e) => fileTip.SetToolTip(
                lblRecordInfo, string.IsNullOrEmpty(_recordPath) ? "Chưa chọn file" : _recordPath);
        }

        private static void EnableDoubleBuffer(Panel panel)
        {
            // WinForms Panel khong public thuoc tinh DoubleBuffered;
            // chi bat o runtime. Designer van hien du 2 panel de keo tha.
            System.Reflection.PropertyInfo p = typeof(Control).GetProperty(
                "DoubleBuffered", System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic);
            if (p != null) p.SetValue(panel, true, null);
        }

        private void BtnRecordStart_Click(object sender, EventArgs e)
        {
            // Khong cho tao file khi USB chua ket noi; khuyen nghi bat ghi TRUOC START.
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                MessageBox.Show("Kết nối COM trước khi bắt đầu ghi file.");
                return;
            }
            if (_recording || (_recordWriterTask != null && !_recordWriterTask.IsCompleted))
                return;

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Dữ liệu ADC RAW (*.bin)|*.bin";
                dialog.DefaultExt = "bin";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;
                dialog.FileName = "DATN_RAW_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bin";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    // The gap log is immutable evidence; do not silently overwrite it.
                    if (File.Exists(dialog.FileName + ".gaps.tsv"))
                        throw new IOException("Tệp nhật ký .gaps.tsv đã tồn tại. Hãy chọn tên BIN mới.");
                    // Mo o giao dien, nhung moi thao tac ghi sau do CHI tren worker.
                    // Always create a new session. Overwriting a BIN while old
                    // .partNNNN.bin files exist could mix separate acquisitions.
                    FileStream stream = new FileStream(dialog.FileName, FileMode.CreateNew,
                        FileAccess.Write, FileShare.Read, 65536);
                    BlockingCollection<byte[]> queue = new BlockingCollection<byte[]>(
                        new ConcurrentQueue<byte[]>(), RECORD_QUEUE_CAPACITY);
                    string recordFilePath = dialog.FileName;
                    lock (_recordLock)
                    {
                        _recordPath = dialog.FileName;
                        _recordPartCount = 1;
                        Interlocked.Exchange(ref _recordFramesWritten, 0);
                        Interlocked.Exchange(ref _recordBytesWritten, 0);
                        Interlocked.Exchange(ref _recordFramesDropped, 0);
                        _recordWriteError = null;
                        _recordQueue = queue;
                        _recording = true;
                        _recordWriterTask = Task.Factory.StartNew(
                            () => RecordWriterLoop(queue, stream, recordFilePath),
                            CancellationToken.None,
                            TaskCreationOptions.LongRunning,
                            TaskScheduler.Default);
                    }
                }
                catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException ||
                                            ex is ArgumentException || ex is NotSupportedException)
                {
                    MessageBox.Show("Không tạo được file: " + ex.Message,
                        "Ghi RAW", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            UpdateRecordUi();
        }

        private void BtnRecordStop_Click(object sender, EventArgs e)
        {
            // De thu het RAW, nen nhan DUNG THU ADC va doi IDLE truoc khi dung GHI.
            DiagnosticFrame diag;
            lock (_rxLock) diag = _latestDiagnostic;
            if (diag != null && diag.SamplingState != 0U)
            {
                MessageBox.Show("Hãy nhấn Dừng thu, chờ STM32 báo Đã dừng, " +
                    "rồi mới nhấn Dừng ghi PC để không bỏ sót khối RAW cuối.",
                    "Đang thu ADC", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            StopRecordingQueue();
            UpdateRecordUi();
        }

        private void StopRecordingQueue()
        {
            lock (_recordLock)
            {
                _recording = false;
                if (_recordQueue != null && !_recordQueue.IsAddingCompleted)
                    _recordQueue.CompleteAdding();
            }
        }

        // CHI GOI tu parser sau khi CRC16 dung, trong lock _rxLock.
        // Khong doi o dia, khong treo luong SerialPort.
        private void QueueFrameForRecording(int length)
        {
            lock (_recordLock)
            {
                if (!_recording || _recordQueue == null)
                    return;
                byte[] data = new byte[length];
                _rxBuffer.CopyTo(0, data, 0, length);
                if (!_recordQueue.TryAdd(data))
                {
                    Interlocked.Increment(ref _recordFramesDropped);
                    /* Mat block tai PC: bao loi va tiep tuc nhan block sau.
                     * Worker tach BIN khi SEQ nhay. Khong dung thu tren STM32. */
                    _recordWriteError = "CANH BAO: PC day hang doi, mat " +
                        Interlocked.Read(ref _recordFramesDropped) + " khoi; dang tiep tuc ghi.";
                }
            }
        }

        // Luon giu BIN cu dung 4108 B/frame, khong chen marker vao BIN.
        // Khi SEQ gap (STM32 fault / truyen mat / PC queue full): tach BIN
        // de CSV/FFT/pha cua tung file khong suy luan nham thoi gian lien tuc.
        private void RecordWriterLoop(BlockingCollection<byte[]> queue, FileStream stream,
                                      string firstPath)
        {
            FileStream current = stream;
            StreamWriter gaps = null;
            uint lastSeq = 0U;
            bool haveLast = false;
            int part = 1;
            try
            {
                foreach (byte[] frame in queue.GetConsumingEnumerable())
                {
                    if (frame.Length != FRAME_SIZE || frame[0] != HEADER_1 ||
                        frame[1] != HEADER_2 || frame[2] != RAW_FRAME_TYPE)
                        throw new InvalidDataException("Worker nhan khung RAW sai kich thuoc/header.");

                    uint seq = ReadU32LE(frame, 3);
                    if (haveLast && unchecked(seq - lastSeq) != 1U)
                    {
                        // SEQ gap la dau hieu mat tinh lien tuc; KHONG suy ra
                        // so mau bo qua tu 1 gia tri SEQ do STM32 co the danh dau.
                        current.Flush(true);
                        current.Dispose();
                        current = null;
                        ++part;
                        string nextPath = Path.Combine(Path.GetDirectoryName(firstPath),
                            Path.GetFileNameWithoutExtension(firstPath) + ".part" +
                            part.ToString("D4", CultureInfo.InvariantCulture) + ".bin");
                        if (gaps == null)
                        {
                            gaps = new StreamWriter(new FileStream(firstPath + ".gaps.tsv",
                                FileMode.CreateNew, FileAccess.Write, FileShare.Read, 65536),
                                new UTF8Encoding(true));
                            gaps.WriteLine("UTC\tPart\tPrevious_SEQ\tNext_SEQ\tNote");
                        }
                        gaps.WriteLine(DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture) +
                            "\t" + part.ToString(CultureInfo.InvariantCulture) +
                            "\t" + lastSeq.ToString(CultureInfo.InvariantCulture) +
                            "\t" + seq.ToString(CultureInfo.InvariantCulture) +
                            "\tDiscontinuity; SEQ gap is NOT an exact lost-sample count");
                        gaps.Flush();
                        current = new FileStream(nextPath, FileMode.CreateNew,
                            FileAccess.Write, FileShare.Read, 65536);
                        Interlocked.Exchange(ref _recordPartCount, part);
                    }
                    current.Write(frame, 0, frame.Length);
                    haveLast = true;
                    lastSeq = seq;
                    Interlocked.Increment(ref _recordFramesWritten);
                    Interlocked.Add(ref _recordBytesWritten, frame.Length);
                }
                if (current != null) current.Flush(true);
            }
            catch (Exception ex)
            {
                _recordWriteError = "Loi ghi BIN: " + ex.Message;
                // Chi hard I/O error moi ket thuc viec ghi PC.
                lock (_recordLock)
                {
                    _recording = false;
                    if (!queue.IsAddingCompleted) queue.CompleteAdding();
                }
            }
            finally
            {
                if (current != null) current.Dispose();
                if (gaps != null) gaps.Dispose();
            }
        }

        private void UpdateRecordUi()
        {
            if (btnRecordStart == null) return;
            bool connected = _serialPort != null && _serialPort.IsOpen;
            bool closing = _recordWriterTask != null && !_recordWriterTask.IsCompleted;
            btnRecordStart.Enabled = connected && !_recording && !closing;
            btnRecordStop.Enabled = _recording;
            long frames = Interlocked.Read(ref _recordFramesWritten);
            long bytes = Interlocked.Read(ref _recordBytesWritten);
            long lost = Interlocked.Read(ref _recordFramesDropped);

            string state = _recording ? "ĐANG GHI" : (closing ? "ĐANG ĐÓNG FILE" : "ĐÃ DỪNG GHI");
            if (!string.IsNullOrEmpty(_recordWriteError)) state = "LỖI GHI";
            lblRecordInfo.Text = string.Format(CultureInfo.CurrentCulture,
                "{0} | {1:N0} khối | {2:F2} MB | Mất PC: {3:N0} | {4} file BIN",
                state, frames, bytes / 1000000.0, lost,
                Interlocked.CompareExchange(ref _recordPartCount, 0, 0));
            lblRecordInfo.ForeColor = !string.IsNullOrEmpty(_recordWriteError)
                ? Color.Firebrick : (_recording ? Color.DarkGreen : Color.DimGray);
            lblRecordInfo.Tag = _recordPath;
            lblRecordInfo.Cursor = Cursors.Hand;
            if (!string.IsNullOrEmpty(_recordWriteError))
                lblRecordInfo.Text = _recordWriteError;
        }

        private void DgvReplaySamples_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == 0)
            {
                e.Value = e.RowIndex;
                return;
            }
            RawFrame frame = _replayDisplayedFrame;
            if (frame == null)
            {
                e.Value = "-";
                return;
            }
            int ch = e.ColumnIndex - 1;
            if (ch < 0 || ch >= CHANNEL_COUNT || e.RowIndex >= SAMPLES_PER_CHANNEL)
                return;
            int index = e.RowIndex * CHANNEL_COUNT + ch;
            double voltage = frame.Raw[index] * ADC_RANGE / 32768.0;
            e.Value = voltage.ToString("F4", CultureInfo.CurrentCulture);
        }

        private void UpdateReplayControls()
        {
            if (btnReplayOpen == null) return;
            bool open = _replayStream != null;
            // Hai tab co RawFrame va bieu do rieng. Co the mo file ngay ca khi
            // COM dang ket noi; chi chan khi file recorder dang ghi/dong.
            bool writing = _recording || (_recordWriterTask != null && !_recordWriterTask.IsCompleted);
            btnReplayOpen.Enabled = !open && !writing;
            btnReplayClose.Enabled = open && !_csvExporting;
            btnReplayExportCsv.Enabled = open && !_csvExporting && !writing;
            btnReplayCancelCsv.Enabled = _csvExporting;
            nudReplayHz.Enabled = !_csvExporting;
            btnReplayPrev.Enabled = open && _replayFrameIndex > 0;
            btnReplayNext.Enabled = open && _replayFrameIndex + 1 < _replayFrameCount;
            btnReplayPlay.Enabled = open && _replayFrameCount > 1;
            btnReplayPlay.Text = _replayPlaying ? "Tạm dừng" : "Phát";
            btnReplayJump.Enabled = open;
            trkReplay.Enabled = open;
            nudReplaySeconds.Enabled = open;
            if (!open) lblReplayInfo.Text = "Chưa mở file .bin | Không cần kết nối STM32";
        }

        // -----------------------------------------------------------------
        // XUAT CSV TOAN BO FILE RAW - KHONG DUNG DATA GRID VIEW 256 MAU.
        // File BIN chi co frame RAW va KHONG tu luu tan so lay mau. Vi vay Hz
        // lay tu nudReplayHz tai luc bam Xuat CSV.
        // -----------------------------------------------------------------
        private async void BtnReplayExportCsv_Click(object sender, EventArgs e)
        {
            if (_csvExporting || _replayStream == null || _recording)
                return;

            string inputPath = _replayPath;
            double hz = (double)nudReplayHz.Value;
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Lưu dữ liệu ADC (toàn bộ file BIN) thành CSV";
                dialog.Filter = "CSV (*.csv)|*.csv";
                dialog.DefaultExt = "csv";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;
                dialog.FileName = Path.GetFileNameWithoutExtension(inputPath) + ".csv";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                string outputPath = dialog.FileName;
                if (string.Equals(Path.GetFullPath(inputPath), Path.GetFullPath(outputPath),
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("File CSV phải khác file BIN nguồn.");
                    return;
                }

                long totalFrames = _replayFrameCount;
                long totalRows = checked(totalFrames * (long)SAMPLES_PER_CHANNEL);
                long parts = (totalRows + CSV_ROWS_PER_FILE - 1) / CSV_ROWS_PER_FILE;

                // Khong ghi de len file CSV cu, ke ca file dau tien.
                if (File.Exists(outputPath))
                {
                    MessageBox.Show("Tên file CSV này đã tồn tại. Hãy chọn tên mới để tránh mất dữ liệu cũ.",
                        "Tên file trùng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                for (int i = 2; i <= parts; i++)
                {
                    string partPath = CsvPartPath(outputPath, i);
                    if (File.Exists(partPath))
                    {
                        MessageBox.Show("Đã tồn tại file: " + partPath +
                            "\nHãy chọn tên CSV mới để tránh ghi đè dữ liệu cũ.",
                            "Tên file trùng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                _replayPlaying = false;
                _csvExporting = true;
                _csvExportCts = new CancellationTokenSource();
                prgCsvExport.Value = 0;
                lblCsvExportStatus.ForeColor = Color.DarkBlue;
                lblCsvExportStatus.Text = "Đang xuất CSV: 0%...";
                UpdateReplayControls();

                // Progress<T> duoc tao tren UI thread, tu dong marshaling ve UI.
                IProgress<CsvProgress> progress = new Progress<CsvProgress>(p =>
                {
                    if (!_csvExporting || IsDisposed) return;
                    int value = (int)Math.Min(1000L,
                        p.FramesTotal == 0 ? 0 : p.FramesDone * 1000L / p.FramesTotal);
                    prgCsvExport.Value = value;
                    lblCsvExportStatus.Text = string.Format(CultureInfo.InvariantCulture,
                        "Xuất CSV: {0:0.0}% | {1:N0}/{2:N0} khối | {3:N0} dòng | {4} phần",
                        100.0 * p.FramesDone / Math.Max(1L, p.FramesTotal),
                        p.FramesDone, p.FramesTotal, p.RowsDone, p.Parts);
                });

                try
                {
                    CancellationToken token = _csvExportCts.Token;
                    CsvResult result = await Task.Run(() =>
                        ExportBinToCsv(inputPath, outputPath, hz, totalFrames, progress, token));
                    prgCsvExport.Value = 1000;
                    lblCsvExportStatus.ForeColor = Color.DarkGreen;
                    lblCsvExportStatus.Text = string.Format(CultureInfo.InvariantCulture,
                        "Đã xuất {0:N0} dòng / {1} file CSV | SEQ thiếu: {2:N0}",
                        result.Rows, result.Parts, result.MissingSeqBlocks);
                    MessageBox.Show(string.Format(CultureInfo.InvariantCulture,
                        "Xuất CSV hoàn tất!\n\nKhối hợp lệ: {0:N0}\nDòng mẫu: {1:N0}" +
                        "\nSố file CSV: {2}\nKhối SEQ thiếu trong BIN: {3:N0}\n\nFile đầu tiên:\n{4}" +
                        "\n\nLưu ý: thời gian là danh nghĩa, không bù các mẫu STM32 đã bỏ.",
                        result.Frames, result.Rows, result.Parts,
                        result.MissingSeqBlocks, result.FirstOutputPath),
                        "Xuất CSV thành công", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (OperationCanceledException)
                {
                    lblCsvExportStatus.ForeColor = Color.DarkOrange;
                    lblCsvExportStatus.Text = "Đã hủy xuất CSV (file chưa hoàn tất đã được xóa).";
                }
                catch (Exception ex)
                {
                    lblCsvExportStatus.ForeColor = Color.Firebrick;
                    lblCsvExportStatus.Text = "Xuất CSV thất bại: " + ex.Message;
                    MessageBox.Show("Không xuất được CSV: " + ex.Message,
                        "Lỗi xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    _csvExporting = false;
                    _csvExportCts.Dispose();
                    _csvExportCts = null;
                    UpdateReplayControls();
                }
            }
        }

        private void BtnReplayCancelCsv_Click(object sender, EventArgs e)
        {
            if (_csvExporting && _csvExportCts != null)
            {
                lblCsvExportStatus.Text = "Đang hủy và dọn file CSV...";
                btnReplayCancelCsv.Enabled = false;
                _csvExportCts.Cancel();
            }
        }

        private static string CsvPartPath(string firstPath, int part)
        {
            if (part <= 1) return firstPath;
            string folder = Path.GetDirectoryName(firstPath);
            string name = Path.GetFileNameWithoutExtension(firstPath);
            return Path.Combine(folder, name + "_part" + part.ToString("D3",
                CultureInfo.InvariantCulture) + ".csv");
        }

        // Doc tung frame, kiem CRC truoc khi ghi, xuat tung dong sample (8 kenh).
        // KHONG doc toan bo BIN vao RAM; khong dung _replayStream cua UI.
        private static CsvResult ExportBinToCsv(string inputPath, string outputPath,
            double sampleRate, long expectedFrames, IProgress<CsvProgress> progress,
            CancellationToken token)
        {
            List<string> created = new List<string>();
            StreamWriter writer = null;
            long rows = 0L;
            long rowsInPart = 0L;
            int parts = 0;
            long missingSeq = 0;
            uint previousSeq = 0;
            bool hasPrevious = false;
            byte[] frame = new byte[FRAME_SIZE];
            StringBuilder line = new StringBuilder(200);

            try
            {
                using (FileStream source = new FileStream(inputPath, FileMode.Open,
                    FileAccess.Read, FileShare.Read, 65536, FileOptions.SequentialScan))
                {
                    if (source.Length == 0 || source.Length % FRAME_SIZE != 0 ||
                        source.Length / FRAME_SIZE != expectedFrames)
                        throw new InvalidDataException("File BIN không còn đúng kích thước 4108 byte/khối.");

                    for (long frameIndex = 0; frameIndex < expectedFrames; frameIndex++)
                    {
                        token.ThrowIfCancellationRequested();
                        int received = 0;
                        while (received < FRAME_SIZE)
                        {
                            int n = source.Read(frame, received, FRAME_SIZE - received);
                            if (n <= 0) throw new EndOfStreamException("BIN bị cắt giữa khối.");
                            received += n;
                        }

                        if (frame[0] != HEADER_1 || frame[1] != HEADER_2 ||
                            frame[2] != RAW_FRAME_TYPE || frame[7] != 0 ||
                            frame[8] != 1 || frame[9] != CHANNEL_COUNT)
                            throw new InvalidDataException("Header RAW không hợp lệ ở khối " + frameIndex);

                        ushort crc = Crc16Ccitt(frame, FRAME_SIZE - 2);
                        ushort expectedCrc = (ushort)(frame[FRAME_SIZE - 2] |
                            (frame[FRAME_SIZE - 1] << 8));
                        if (crc != expectedCrc)
                            throw new InvalidDataException("CRC16 sai ở khối " + frameIndex);

                        uint seq = ReadU32LE(frame, 3);
                        if (hasPrevious)
                        {
                            uint seqDiff = unchecked(seq - previousSeq);
                            if (seqDiff > 1U && seqDiff < 0x80000000U)
                                missingSeq += seqDiff - 1U;
                        }
                        previousSeq = seq;
                        hasPrevious = true;

                        for (int sample = 0; sample < SAMPLES_PER_CHANNEL; sample++)
                        {
                            if ((sample & 63) == 0) token.ThrowIfCancellationRequested();
                            if (writer == null || rowsInPart >= CSV_ROWS_PER_FILE)
                            {
                                if (writer != null)
                                {
                                    writer.Dispose();
                                    writer = null;
                                }
                                parts++;
                                string partPath = CsvPartPath(outputPath, parts);
                                // Khong tu dong ghi de bat ky file CSV nao.
                                writer = new StreamWriter(new FileStream(partPath, FileMode.CreateNew,
                                    FileAccess.Write, FileShare.Read, 65536), new UTF8Encoding(true), 65536);
                                created.Add(partPath);
                                writer.WriteLine("Time_s,SEQ,Sample,CH1_V,CH2_V,CH3_V,CH4_V,CH5_V,CH6_V,CH7_V,CH8_V");
                                rowsInPart = 0;
                            }

                            line.Clear();
                            double seconds = (frameIndex * (double)SAMPLES_PER_CHANNEL + sample)
                                / sampleRate;
                            line.Append(seconds.ToString("F9", CultureInfo.InvariantCulture));
                            line.Append(',');
                            line.Append(seq.ToString(CultureInfo.InvariantCulture));
                            line.Append(',');
                            line.Append(sample.ToString(CultureInfo.InvariantCulture));
                            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                            {
                                int at = FRAME_HEADER_SIZE +
                                    (sample * CHANNEL_COUNT + ch) * 2;
                                short adc = unchecked((short)(frame[at] | (frame[at + 1] << 8)));
                                double volts = adc * ADC_RANGE / 32768.0;
                                line.Append(',');
                                line.Append(volts.ToString("F6", CultureInfo.InvariantCulture));
                            }
                            writer.WriteLine(line.ToString());
                            rows++;
                            rowsInPart++;
                        }

                        if ((frameIndex & 63L) == 0 || frameIndex + 1 == expectedFrames)
                            progress.Report(new CsvProgress
                            {
                                FramesDone = frameIndex + 1,
                                FramesTotal = expectedFrames,
                                RowsDone = rows,
                                Parts = parts
                            });
                    }
                }

                if (writer != null)
                {
                    writer.Dispose();
                    writer = null;
                }

                return new CsvResult
                {
                    Frames = expectedFrames,
                    Rows = rows,
                    Parts = parts,
                    MissingSeqBlocks = missingSeq,
                    FirstOutputPath = outputPath
                };
            }
            catch
            {
                if (writer != null) writer.Dispose();
                // Khong de lai file CSV thieu du lieu sau huy / loi CRC.
                foreach (string path in created)
                {
                    try { File.Delete(path); } catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
                throw;
            }
        }

        private void BtnReplayOpen_Click(object sender, EventArgs e)
        {
            if (_recording ||
                (_recordWriterTask != null && !_recordWriterTask.IsCompleted))
            {
                MessageBox.Show("Hãy dừng ghi file và chờ đóng file trước khi mở BIN.",
                    "Xem lại file", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Dữ liệu ADC RAW (*.bin)|*.bin|Tất cả tệp (*.*)|*.*";
                dialog.Title = "Mở file RAW đã lưu từ WinForms";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                FileStream stream = null;
                try
                {
                    stream = new FileStream(dialog.FileName, FileMode.Open,
                        FileAccess.Read, FileShare.Read, 65536, FileOptions.RandomAccess);
                    if (stream.Length < FRAME_SIZE || stream.Length % FRAME_SIZE != 0)
                        throw new InvalidDataException(
                            "File không gồm các khung RAW 4108 byte nguyên vẹn.");

                    _replayStream = stream;
                    _replayFrameCount = stream.Length / FRAME_SIZE;
                    // Kiem tra khoi dau va cuoi truoc khi mo che do xem lai.
                    // Cac khoi o giua duoc kiem tra CRC khi nguoi dung truy cap.
                    ReadReplayFrame(0);
                    if (_replayFrameCount > 1)
                        ReadReplayFrame(_replayFrameCount - 1);
                    _replayPath = dialog.FileName;
                    _replayFrameIndex = -1;
                    _replayPlaying = false;
                    _replaySampleRateHz = (double)nudReplayHz.Value;
                    trkReplay.Minimum = 0;
                    trkReplay.Maximum = (int)Math.Min(_replayFrameCount - 1, (long)int.MaxValue);
                    trkReplay.Value = 0;
                    // Neu file qua dai, trackbar hien thi den int.MaxValue khung.
                    // Nut den giay van co the di chuyen theo long index.

                    // Tab BIN co view rieng: KHONG thay doi label/live chart/USB.
                    _replayDisplayedFrame = null;
                    _replaySampleRateHz = (double)nudReplayHz.Value;
                    DisplayReplayFrame(0);
                    UpdateReplayControls();
                    stream = null; // stream da duoc _replayStream so huu.
                }
                catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException ||
                                            ex is ArgumentException || ex is NotSupportedException ||
                                            ex is OverflowException)
                {
                    if (stream != null) stream.Dispose();
                    if (_replayStream != null)
                    {
                        _replayStream.Dispose();
                        _replayStream = null;
                    }
                    _replayPlaying = false;
                    _replayPath = "";
                    _replayFrameIndex = -1;
                    _replayFrameCount = 0;
                    _replayDisplayedFrame = null;
                    UpdateReplayControls();
                    MessageBox.Show("Không mở được file RAW: " + ex.Message,
                        "Lỗi đọc BIN", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnReplayClose_Click(object sender, EventArgs e)
        {
            CloseReplayFile();
        }

        private void CloseReplayFile()
        {
            _replayPlaying = false;
            if (_replayStream != null)
            {
                _replayStream.Dispose();
                _replayStream = null;
            }
            _replayPath = "";
            _replayFrameCount = 0;
            _replayFrameIndex = -1;
            _replayDisplayedFrame = null;
            trkReplay.Maximum = 0;
            trkReplay.Value = 0;
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                _replayVoltageLabels[ch].Text = "CH" + (ch + 1) + ": ---.---- V";
            lblReplayWaveStatus.Text = "Chưa có dữ liệu file BIN";
            lblReplayRawInfo.Text = "Đọc file BIN theo từng khối 4.108 byte";
            dgvReplaySamples.Invalidate();
            pnlWaveReplay.Invalidate();
            UpdateReplayControls();
        }

        // Chung mot ham giai ma cho DataReceived va doc file: byte[]/List<byte>.
        private static RawFrame DecodeRawFrame(IList<byte> bytes)
        {
            uint seq = ReadU32LE(bytes, 3);
            short[] raw = new short[CHANNEL_COUNT * SAMPLES_PER_CHANNEL];
            long[] sum = new long[CHANNEL_COUNT];
            for (int sample = 0; sample < SAMPLES_PER_CHANNEL; sample++)
            {
                for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                {
                    int wordIndex = sample * CHANNEL_COUNT + ch;
                    int pos = FRAME_HEADER_SIZE + wordIndex * 2;
                    ushort value = (ushort)(bytes[pos] | (bytes[pos + 1] << 8));
                    short signed = unchecked((short)value);
                    raw[wordIndex] = signed;
                    sum[ch] += signed;
                }
            }
            double[] mean = new double[CHANNEL_COUNT];
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                mean[ch] = ((double)sum[ch] / SAMPLES_PER_CHANNEL) * ADC_RANGE / 32768.0;
            return new RawFrame { Sequence = seq, Raw = raw, AverageVoltage = mean };
        }

        // Doc mot khung theo offset = frameIndex * 4108, khong doc ca file.
        private RawFrame ReadReplayFrame(long frameIndex)
        {
            if (_replayStream == null || frameIndex < 0 || frameIndex >= _replayFrameCount)
                throw new InvalidDataException("Chỉ số khối nằm ngoài file.");
            long offset = checked(frameIndex * (long)FRAME_SIZE);
            _replayStream.Seek(offset, SeekOrigin.Begin);
            byte[] bytes = new byte[FRAME_SIZE];
            int read = 0;
            while (read < FRAME_SIZE)
            {
                int n = _replayStream.Read(bytes, read, FRAME_SIZE - read);
                if (n <= 0) throw new EndOfStreamException("File kết thúc giữa khung RAW.");
                read += n;
            }
            if (bytes[0] != HEADER_1 || bytes[1] != HEADER_2 ||
                bytes[2] != RAW_FRAME_TYPE ||
                bytes[7] != 0 || bytes[8] != 1 || bytes[9] != CHANNEL_COUNT)
                throw new InvalidDataException("Header/loại khung RAW không hợp lệ tại khối " + frameIndex);
            ushort computed = Crc16Ccitt(bytes, FRAME_SIZE - 2);
            ushort received = (ushort)(bytes[FRAME_SIZE - 2] | (bytes[FRAME_SIZE - 1] << 8));
            if (computed != received)
                throw new InvalidDataException("CRC16 sai tại khối " + frameIndex +
                    ": nhận 0x" + received.ToString("X4") +
                    ", tính 0x" + computed.ToString("X4"));
            return DecodeRawFrame(bytes);
        }

        private void DisplayReplayFrame(long frameIndex)
        {
            try
            {
                RawFrame frame = ReadReplayFrame(frameIndex);
                _replayFrameIndex = frameIndex;
                _replayDisplayedFrame = frame;
                _replaySampleRateHz = (double)nudReplayHz.Value;

                // File BIN co nhan dien ap, do thi va bang du lieu RIENG.
                for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                    _replayVoltageLabels[ch].Text = string.Format(
                        "CH{0}: {1:F4} V", ch + 1, frame.AverageVoltage[ch]);

                double blockMs = 1000.0 * SAMPLES_PER_CHANNEL / _replaySampleRateHz;
                lblReplayWaveStatus.Text = string.Format(CultureInfo.InvariantCulture,
                    "FILE | SEQ {0} | 256 mẫu = {1:0.###} ms @ {2:0.###} kHz",
                    frame.Sequence, blockMs, _replaySampleRateHz / 1000.0);
                lblReplayRawInfo.Text = string.Format(CultureInfo.InvariantCulture,
                    "Khối {0:N0}/{1:N0} | SEQ {2} | 256 × 8 mẫu | CRC16 OK",
                    frameIndex + 1, _replayFrameCount, frame.Sequence);
                dgvReplaySamples.Invalidate();
                if (!cmbReplayChannel.DroppedDown && !cmbReplayScale.DroppedDown)
                    pnlWaveReplay.Invalidate();

                _replayUpdatingSlider = true;
                try
                {
                    trkReplay.Value = (int)Math.Min(frameIndex, (long)trkReplay.Maximum);
                }
                finally { _replayUpdatingSlider = false; }
                UpdateReplayInfo();
                UpdateReplayControls();
            }
            catch (Exception ex) when (ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException ||
                                        ex is ArgumentException || ex is NotSupportedException ||
                                        ex is OverflowException)
            {
                _replayPlaying = false;
                UpdateReplayControls();
                MessageBox.Show("Lỗi đọc khối " + frameIndex + ": " + ex.Message,
                    "File RAW không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateReplayInfo()
        {
            if (_replayStream == null) return;
            double fs = (double)nudReplayHz.Value;
            double currentSeconds = _replayFrameIndex < 0 ? 0 :
                _replayFrameIndex * (double)SAMPLES_PER_CHANNEL / fs;
            double totalSeconds = _replayFrameCount * (double)SAMPLES_PER_CHANNEL / fs;
            lblReplayInfo.Text = string.Format(CultureInfo.InvariantCulture,
                "{0} | khối {1:N0}/{2:N0} | t={3:0.000}/{4:0.000} s | fs={5:0} Hz | {6}",
                Path.GetFileName(_replayPath), _replayFrameIndex + 1,
                _replayFrameCount, currentSeconds, totalSeconds,
                fs, _replayPlaying ? "Đang phát 10 FPS" : "Tạm dừng");
        }

        private void BtnReplayPrev_Click(object sender, EventArgs e)
        {
            _replayPlaying = false;
            if (_replayStream != null && _replayFrameIndex > 0)
                DisplayReplayFrame(_replayFrameIndex - 1);
        }

        private void BtnReplayNext_Click(object sender, EventArgs e)
        {
            _replayPlaying = false;
            if (_replayStream != null && _replayFrameIndex + 1 < _replayFrameCount)
                DisplayReplayFrame(_replayFrameIndex + 1);
        }

        private void BtnReplayPlay_Click(object sender, EventArgs e)
        {
            if (_replayStream == null) return;
            if (_replayPlaying)
                _replayPlaying = false;
            else
            {
                if (_replayFrameIndex + 1 >= _replayFrameCount)
                    DisplayReplayFrame(0);
                _replayPlayStartFrame = _replayFrameIndex;
                _replayPlayStartUtc = DateTime.UtcNow;
                _replayPlaying = true;
            }
            UpdateReplayControls();
            UpdateReplayInfo();
        }

        private void BtnReplayJump_Click(object sender, EventArgs e)
        {
            if (_replayStream == null) return;
            _replayPlaying = false;
            double seconds = (double)nudReplaySeconds.Value;
            long target = (long)Math.Floor(seconds * (double)nudReplayHz.Value / SAMPLES_PER_CHANNEL);
            target = Math.Max(0L, Math.Min(_replayFrameCount - 1, target));
            DisplayReplayFrame(target);
        }

        private void TrkReplay_Scroll(object sender, EventArgs e)
        {
            if (_replayUpdatingSlider || _replayStream == null) return;
            _replayPlaying = false;
            DisplayReplayFrame(trkReplay.Value);
        }

        private void ReplayTimerTick()
        {
            if (_replayStream == null || !_replayPlaying) return;
            double elapsedSeconds = (DateTime.UtcNow - _replayPlayStartUtc).TotalSeconds;
            long advance = (long)(elapsedSeconds * (double)nudReplayHz.Value / SAMPLES_PER_CHANNEL);
            long target = Math.Min(_replayFrameCount - 1, _replayPlayStartFrame + advance);
            if (target != _replayFrameIndex)
                DisplayReplayFrame(target);
            if (target + 1 >= _replayFrameCount)
            {
                _replayPlaying = false;
                UpdateReplayControls();
                UpdateReplayInfo();
            }
        }

        // Trả về true CHỈ khi SerialPort.Write đã chấp nhận lệnh.
        // Không đổi giao thức START\n / STOP\n của firmware.
        private bool SendSamplingCommand(string command)
        {
            SerialPort p = _serialPort;
            if (p == null || !p.IsOpen) return false;
            try
            {
                p.Write(command + "\n");
                _commandSentUtc = DateTime.UtcNow;
                if (command == "START")
                {
                    _waitingStart = true;
                    // Reset thống kê của phiên thu mới như bản gốc.
                    lock (_rxLock)
                    {
                        _hasPreviousSeq = false;
                        _validFrames = 0;
                        _missingFrames = 0;
                        _crcErrors = 0;
                        _discardedBytes = 0;
                        _invalidHeaders = 0;
                        _latestFrame = null;
                        ClearFrequencyHistory();
                    }
                    _displayedFrame = null;
                    ShowFrequencyValues(null);
                    _lastUiDiagnostic = null;
                    ResetMeasurementsViewOnly();
                }
                else if (command == "STOP")
                    _waitingStop = true;
                btnSampleStart.Enabled = false;
                btnSampleStop.Enabled = false;
                lblSampleState.Text = command == "START"
                    ? "Đang yêu cầu START..." : "Đang yêu cầu STOP...";
                return true;
            }
            catch (Exception ex) when (ex is IOException ||
                                         ex is InvalidOperationException ||
                                         ex is TimeoutException)
            {
                MessageBox.Show("Không gửi được lệnh " + command + ": " + ex.Message,
                    "Lỗi USB CDC", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Hẹn giờ đặt ở Form1.Designer.cs; Form1.cs chỉ điều khiển nghiệp vụ.
        // Stopwatch không bị ảnh hưởng bởi việc Windows chỉnh đồng hồ hệ thống.
        private void CancelCaptureTimer(string reason)
        {
            _captureDurationActive = false;
            _captureDurationStartConfirmed = false;
            _captureDurationCloseRecordWhenIdle = false;
            _captureDurationStopIssued = false;
            _captureDurationWatch.Reset();
            _captureDurationMessage = reason;
            UpdateCaptureTimerUi(null);
        }

        private void UpdateCaptureTimerUi(DiagnosticFrame diag)
        {
            if (chkCaptureAutoStop == null || nudCaptureDurationSec == null ||
                lblCaptureTimerState == null) return;

            // Không cho sửa số giây khi đã gửi START, đang thu hoặc đang DRAINING.
            bool busy = _waitingStart || _waitingStop ||
                (diag != null && diag.SamplingState != 0U) ||
                _captureDurationActive || _captureDurationCloseRecordWhenIdle;
            chkCaptureAutoStop.Enabled = !busy;
            nudCaptureDurationSec.Enabled = !busy && chkCaptureAutoStop.Checked;

            if (_captureDurationActive)
            {
                double remain = Math.Max(0.0,
                    _captureDurationSeconds - _captureDurationWatch.Elapsed.TotalSeconds);
                lblCaptureTimerState.Text = "Hẹn giờ: còn " +
                    Math.Ceiling(remain).ToString("N0", CultureInfo.CurrentCulture) + " giây";
                lblCaptureTimerState.ForeColor = Color.DarkBlue;
            }
            else if (_captureDurationStopIssued)
            {
                if (diag == null || _waitingStop || diag.SamplingState == 2U ||
                    diag.SamplingState == 3U)
                {
                    lblCaptureTimerState.Text = "Hết giờ - chờ STM32 xác nhận STOP / gửi hết RAW...";
                    lblCaptureTimerState.ForeColor = Color.DarkBlue;
                }
                else if (diag.SamplingState != 0U)
                {
                    lblCaptureTimerState.Text = "CẢNH BÁO: STOP chưa được xác nhận, kiểm tra COM!";
                    lblCaptureTimerState.ForeColor = Color.Firebrick;
                }
                else if (_captureDurationCloseRecordWhenIdle ||
                         (_recordWriterTask != null && !_recordWriterTask.IsCompleted && !_recording))
                {
                    lblCaptureTimerState.Text = "STM32 đã dừng - đang hoàn tất ghi BIN...";
                    lblCaptureTimerState.ForeColor = Color.DarkBlue;
                }
                else
                {
                    lblCaptureTimerState.Text = "Đã hoàn tất hẹn giờ " +
                        _captureDurationSeconds.ToString("N0") + " giây";
                    lblCaptureTimerState.ForeColor = Color.DarkGreen;
                }
            }
            else if (chkCaptureAutoStop.Checked && !busy)
            {
                lblCaptureTimerState.Text = "Tự dừng sau " +
                    nudCaptureDurationSec.Value.ToString("N0") + " giây";
                lblCaptureTimerState.ForeColor = Color.DimGray;
            }
            else
            {
                lblCaptureTimerState.Text = _captureDurationMessage;
                lblCaptureTimerState.ForeColor = Color.DimGray;
            }
        }

        // Được gọi từ UI Timer mỗi ~100 ms, không xử lý trong USB RX IRQ.
        // Đồng hồ bắt đầu ngay SAU khi gửi START thành công; độ chính xác STOP
        // phụ thuộc độ trễ Windows, USB và ranh giới 256 mẫu của STM32.
        private void ProcessCaptureTimer(DiagnosticFrame diag)
        {
            if (_captureDurationActive)
            {
                if (diag != null && diag.SamplingState == 1U)
                    _captureDurationStartConfirmed = true;

                if (_captureDurationStartConfirmed && diag != null &&
                    diag.SamplingState != 1U)
                {
                    CancelCaptureTimer("STM32 đã ngừng thu trước khi hết giờ");
                }
                else if (!_captureDurationStartConfirmed && !_waitingStart &&
                         diag != null && diag.SamplingState == 0U)
                {
                    CancelCaptureTimer("START chưa được xác nhận - hủy hẹn giờ");
                }
                else if (!_waitingStop &&
                         _captureDurationWatch.Elapsed.TotalSeconds >= _captureDurationSeconds)
                {
                    // Hết giờ PC: gửi STOP kể cả khi chưa nhận DIAG xác nhận
                    // START, tránh để hệ thống thu vô thời hạn khi DIAG mất.
                    // STOP chỉ gửi một lần, không tác động GPIO/TIM1 trực tiếp.
                    _captureDurationWatch.Stop();
                    _captureDurationActive = false;
                    _captureDurationStopIssued = true;
                    _captureDurationCloseRecordWhenIdle = _recording;
                    _waitingStart = false;
                    if (!SendSamplingCommand("STOP"))
                    {
                        CancelCaptureTimer("Không gửi được STOP - cần kiểm tra COM");
                    }
                }
            }

            if (_captureDurationCloseRecordWhenIdle && diag != null &&
                diag.SamplingState == 0U && !_waitingStop)
            {
                StopRecordingQueue();
                _captureDurationCloseRecordWhenIdle = false;
            }
            // Chưa cho START phiên mới khi file BIN phiên hẹn giờ trước
            // vẫn đang được worker đẩy nốt xuống đĩa.
            if (_captureDurationStopIssued && _recordWriterTask != null &&
                !_recordWriterTask.IsCompleted)
                btnSampleStart.Enabled = false;
            UpdateCaptureTimerUi(diag);
        }

        private void ResetMeasurementsViewOnly()
        {
            Label[] labels = {lblCH1, lblCH2, lblCH3, lblCH4,
                              lblCH5, lblCH6, lblCH7, lblCH8};
            for (int i = 0; i < labels.Length; i++)
                labels[i].Text = "CH" + (i + 1) + ": ---.--- V";
            dgvSamples.Invalidate();
            pnlWaveLive.Invalidate();
        }

        private void BtnSampleStart_Click(object sender, EventArgs e)
        {
            if (!SendSamplingCommand("START")) return;

            _captureDurationSeconds = (int)nudCaptureDurationSec.Value;
            _captureDurationActive = chkCaptureAutoStop.Checked;
            _captureDurationStartConfirmed = false;
            _captureDurationStopIssued = false;
            _captureDurationCloseRecordWhenIdle = false;
            _captureDurationWatch.Reset();
            if (_captureDurationActive) _captureDurationWatch.Start();
            _captureDurationMessage = "Thu thủ công (không hẹn giờ)";
            UpdateCaptureTimerUi(null);
        }

        private void BtnSampleStop_Click(object sender, EventArgs e)
        {
            CancelCaptureTimer("Đã hủy hẹn giờ: dừng thủ công");
            SendSamplingCommand("STOP");
        }

        private static string FormatChunkTimes(string title, uint[] us)
        {
            if (us == null || us.Length != 5) return title + ": chua co du lieu";
            return string.Format("{0}: #1={1:N0} | #2={2:N0} | #3={3:N0} | #4={4:N0} | #5={5:N0} us",
                title, us[0], us[1], us[2], us[3], us[4]);
        }

        private void UpdateSamplingStateUi(DiagnosticFrame diag)
        {
            if (btnSampleStart == null) return;
            bool connected = _serialPort != null && _serialPort.IsOpen;
            if (!connected || diag == null)
            {
                btnSampleStart.Enabled = false;
                btnSampleStop.Enabled = false;
                lblSampleState.Text = connected ? "Chờ DIAG v2/v3/v4..." : "Chưa kết nối";
                return;
            }
            uint s = diag.SamplingState;
            if (_waitingStart && s == 1U) _waitingStart = false;
            if (_waitingStop && s == 0U) _waitingStop = false;

            if ((_waitingStart || _waitingStop) &&
                (DateTime.UtcNow - _commandSentUtc).TotalSeconds > 5.0)
            {
                _waitingStart = _waitingStop = false;
                lblSampleState.Text = "Lệnh chưa xác nhận";
            }
            else if (_waitingStart)
                lblSampleState.Text = "Chờ START từ STM32...";
            else if (_waitingStop)
                lblSampleState.Text = "Dừng/đẩy hết RAW...";
            else
            {
                if (s == 0U) lblSampleState.Text = "Đã dừng";
                else if (s == 1U) lblSampleState.Text = "Đang thu";
                else if (s == 2U) lblSampleState.Text = "Đợi hết 256 mẫu";
                else if (s == 3U) lblSampleState.Text = "Đang gửi nốt RAW";
                else lblSampleState.Text = "Trạng thái: " + s;
            }

            lblSampleState.ForeColor = s == 1U ? Color.DarkGreen : Color.DimGray;
            btnSampleStart.Enabled = s == 0U && !_waitingStart && !_waitingStop;
            btnSampleStop.Enabled = s == 1U && !_waitingStart && !_waitingStop;
        }

        // Ve he truc X = thoi gian (ms), Y = dien ap (V).
        // Moi lan Paint CHI lay khung RawFrame da duoc giai ma/luu tren UI thread.
        private void WaveformPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            bool offline = ReferenceEquals(sender, pnlWaveReplay);
            Panel panel = offline ? pnlWaveReplay : pnlWaveLive;
            RawFrame frame = offline ? _replayDisplayedFrame : _displayedFrame;
            ComboBox channelControl = offline ? cmbReplayChannel : cmbWaveChannel;
            ComboBox scaleControl = offline ? cmbReplayScale : cmbWaveScale;
            double sampleRate = offline ? _replaySampleRateHz : _sampleRateHz;
            Rectangle bounds = panel.ClientRectangle;
            Rectangle plot = new Rectangle(60, 13,
                Math.Max(10, bounds.Width - 80), Math.Max(10, bounds.Height - 50));
            if (plot.Width < 30 || plot.Height < 30)
                return;

            int selection = channelControl.SelectedIndex; // 0 = all; 1..8 = CH1..CH8
            double yMin, yMax;
            GetWaveformScale(frame, selection, scaleControl.SelectedIndex, out yMin, out yMax);

            using (Pen grid = new Pen(Color.FromArgb(225, 229, 235), 1F))
            using (Pen border = new Pen(Color.FromArgb(150, 160, 170), 1F))
            using (Pen zeroLine = new Pen(Color.FromArgb(165, 174, 184), 1F))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(75, 83, 95)))
            using (Font axisFont = new Font("Segoe UI", 8F))
            {
                // 5 vach ngang + nhan gia tri dien ap o truc Y.
                for (int i = 0; i <= 4; i++)
                {
                    float y = plot.Top + plot.Height * i / 4F;
                    g.DrawLine(grid, plot.Left, y, plot.Right, y);
                    double voltage = yMax - (yMax - yMin) * i / 4.0;
                    string voltageText = voltage.ToString("F2", CultureInfo.InvariantCulture);
                    SizeF measure = g.MeasureString(voltageText, axisFont);
                    g.DrawString(voltageText, axisFont, textBrush,
                        plot.Left - measure.Width - 7, y - measure.Height / 2);
                }

                // 5 vach dung, truc X chia khoang thoi gian 0 - 32 ms.
                double blockTimeMs = SAMPLES_PER_CHANNEL * 1000.0 / sampleRate;
                for (int i = 0; i <= 4; i++)
                {
                    float x = plot.Left + plot.Width * i / 4F;
                    g.DrawLine(grid, x, plot.Top, x, plot.Bottom);
                    string timeText = (blockTimeMs * i / 4.0).ToString("0.##", CultureInfo.InvariantCulture);
                    SizeF measure = g.MeasureString(timeText, axisFont);
                    g.DrawString(timeText, axisFont, textBrush,
                        x - measure.Width / 2, plot.Bottom + 4);
                }

                // Duong 0V chi ve neu nam trong dai Y.
                if (yMin < 0 && yMax > 0)
                {
                    float yZero = plot.Top + (float)((yMax - 0) / (yMax - yMin) * plot.Height);
                    zeroLine.DashStyle = DashStyle.Dash;
                    g.DrawLine(zeroLine, plot.Left, yZero, plot.Right, yZero);
                }

                g.DrawRectangle(border, plot);
                g.DrawString("ms", axisFont, textBrush, plot.Right - 15, plot.Bottom + 19);
                g.DrawString("V", axisFont, textBrush, 10, plot.Top - 9);
            }

            if (frame == null)
            {
                using (Brush emptyBrush = new SolidBrush(Color.Gray))
                using (Font emptyFont = new Font("Segoe UI", 10F))
                {
                    g.DrawString(offline ? "Chưa mở file BIN." : "Chưa có dữ liệu RAW. Hãy kết nối STM32.",
                                 emptyFont, emptyBrush, plot.Left + 12, plot.Top + 12);
                }
                return;
            }

            // Neu chua danh dau kenh su dung: khong ve tin hieu floating.
            bool anyVisible = false;
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                if (_liveChannelEnabled[ch] && (selection == 0 || selection == ch + 1))
                    anyVisible = true;
            if (!offline && !anyVisible)
            {
                using (Brush brush = new SolidBrush(Color.DimGray))
                using (Font font = new Font("Segoe UI", 10F))
                    g.DrawString("Chưa chọn kênh sử dụng. Đánh dấu ô cạnh CH1...CH8.",
                        font, brush, plot.Left + 12, plot.Top + 12);
                return;
            }

            // Ve den 8 kenh neu chon "Tat ca"; neu chon 1 kenh thi ve 1 duong.
            // Tren tab truc tiep, bo qua nhung kenh chua duoc chon su dung.
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
            {
                if (selection > 0 && ch != selection - 1)
                    continue;
                if (!offline && !_liveChannelEnabled[ch])
                    continue;

                PointF[] line = new PointF[SAMPLES_PER_CHANNEL];
                for (int sample = 0; sample < SAMPLES_PER_CHANNEL; sample++)
                {
                    int idx = sample * CHANNEL_COUNT + ch;
                    double voltage = frame.Raw[idx] * ADC_RANGE / 32768.0;
                    float x = plot.Left + plot.Width * sample / (float)SAMPLES_PER_CHANNEL;
                    float y = plot.Top + (float)((yMax - voltage) * plot.Height / (yMax - yMin));
                    // Chi gioi han toa do khi VE; khong sua gia tri ADC goc.
                    y = Math.Max(plot.Top, Math.Min(plot.Bottom, y));
                    line[sample] = new PointF(x, y);
                }
                using (Pen pen = new Pen(WaveColors[ch], selection == 0 ? 1.35F : 2F))
                {
                    g.SetClip(plot);
                    g.DrawLines(pen, line);
                    g.ResetClip();
                }
            }
        }

        private void GetWaveformScale(RawFrame frame, int selection, int mode,
                                      out double yMin, out double yMax)
        {
            if (mode == 0) { yMin = -10.0; yMax = 10.0; return; }
            if (mode == 1) { yMin = -5.0;  yMax = 5.0;  return; }
            if (mode == 2) { yMin = -1.0;  yMax = 1.0;  return; }

            // Auto: co the PHONG DAI nhieu noi (nhat la kenh de trong), nen
            // khong danh gia do on dinh chi tu bieu do zoom tu dong.
            if (frame == null)
            {
                yMin = -10.0;
                yMax = 10.0;
                return;
            }

            double minimum = double.PositiveInfinity;
            double maximum = double.NegativeInfinity;
            for (int sample = 0; sample < SAMPLES_PER_CHANNEL; sample++)
            {
                for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                {
                    if (selection > 0 && ch != selection - 1)
                        continue;
                    // Replay tu file BIN giu nguyen 8 kenh; tab Live bo kenh chua chon.
                    if (ReferenceEquals(frame, _displayedFrame) && !_liveChannelEnabled[ch])
                        continue;
                    double v = frame.Raw[sample * CHANNEL_COUNT + ch]
                               * ADC_RANGE / 32768.0;
                    minimum = Math.Min(minimum, v);
                    maximum = Math.Max(maximum, v);
                }
            }
            if (double.IsInfinity(minimum) || double.IsInfinity(maximum))
            {
                yMin = -10.0;
                yMax = 10.0;
                return;
            }
            double center = (minimum + maximum) / 2.0;
            double halfSpan = Math.Max((maximum - minimum) * 0.65, 0.10);
            yMin = center - halfSpan;
            yMax = center + halfSpan;
        }

        private void RefreshComPorts()
        {
            string previous = cmbCOM.Text;
            string[] ports = SerialPort.GetPortNames();
            Array.Sort(ports, StringComparer.OrdinalIgnoreCase);
            cmbCOM.Items.Clear();
            cmbCOM.Items.AddRange(ports);
            if (ports.Length > 0)
            {
                int index = cmbCOM.Items.IndexOf(previous);
                cmbCOM.SelectedIndex = index >= 0 ? index : 0;
            }
            else
            {
                cmbCOM.Text = "";
                lblStatus.Text = "Không tìm thấy cổng COM";
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            if (_serialPort == null)
                RefreshComPorts();
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            // USB va file BIN co hai tab, hai bo hien thi rieng.
            if (_serialPort == null)
                ConnectToStm32();
            else
            {
                DiagnosticFrame current;
                lock (_rxLock) current = _latestDiagnostic;
                if (_waitingStart || _waitingStop ||
                    (current != null && current.SamplingState != 0U))
                {
                    MessageBox.Show("Hãy nhấn Dừng thu và chờ trạng thái Đã dừng trước khi ngắt COM.",
                        "Đang thu ADC", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                DisconnectFromStm32();
            }
        }

        // =====================================================================
        //  MO / DONG USB CDC (COM AO)
        // =====================================================================
        private void ConnectToStm32()
        {
            if (cmbCOM.SelectedItem == null)
            {
                MessageBox.Show("Chọn đúng COM của Blue Pill trước.", "Chưa chọn COM");
                return;
            }

            // USB CDC dung COM ao; 115200 chi la tham so Windows, khong phai
            // toc do bit thuc su tren USB (bus USB Full Speed 12 Mbit/s).
            SerialPort port = new SerialPort(cmbCOM.SelectedItem.ToString(), 115200,
                                             Parity.None, 8, StopBits.One);
            port.Handshake = Handshake.None;
            port.DtrEnable = true;
            port.RtsEnable = false;
            port.ReadTimeout = 500;
            port.WriteTimeout = 500; // Hen gio STOP khong cho USB vo han.
            port.ReadBufferSize = 65536; // giam nguy co dung cho khi PC ban
            port.DataReceived += SerialPort_DataReceived;

            try
            {
                ResetReceiveState();
                port.Open();
                _serialPort = port;

                btnConnect.Text = "Ngắt kết nối";
                cmbCOM.Enabled = false;
                btnRefresh.Enabled = false;
                lblStatus.Text = "Đã kết nối: " + port.PortName + " (RAW 4108B)";
                lblStatus.ForeColor = System.Drawing.Color.ForestGreen;
            }
            catch (Exception ex)
            {
                port.DataReceived -= SerialPort_DataReceived;
                port.Dispose();
                MessageBox.Show("Không thể mở COM: " + ex.Message +
                                "\nĐóng PuTTY và đảm bảo USB CDC đang nhận cổng COM.",
                                "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisconnectFromStm32()
        {
            // Khong dong COM trong luc ghi file, tranh mat mot phan du lieu.
            if (_recording || (_recordWriterTask != null && !_recordWriterTask.IsCompleted))
            {
                MessageBox.Show("Hãy nhấn Dừng ghi PC và chờ đóng file trước khi ngắt COM.");
                return;
            }
            SerialPort port = _serialPort;
            _serialPort = null;
            if (port != null)
            {
                port.DataReceived -= SerialPort_DataReceived;
                try
                {
                    if (port.IsOpen)
                        port.Close();
                }
                catch (IOException) { /* USB bi rut */ }
                catch (InvalidOperationException) { /* COM da dong */ }
                finally
                {
                    port.Dispose();
                }
            }

            btnConnect.Text = "Kết nối";
            cmbCOM.Enabled = true;
            btnRefresh.Enabled = true;
            lblStatus.Text = "Chưa kết nối";
            lblStatus.ForeColor = System.Drawing.Color.Firebrick;
            _waitingStart = _waitingStop = false;
            CancelCaptureTimer("Đã hủy hẹn giờ: ngắt kết nối");
            if (btnSampleStart != null)
            {
                btnSampleStart.Enabled = false;
                btnSampleStop.Enabled = false;
                lblSampleState.Text = "Chưa kết nối";
            }
        }

        private void ResetReceiveState()
        {
            CancelCaptureTimer("Thu thủ công (không hẹn giờ)");
            lock (_rxLock)
            {
                _rxBuffer.Clear();
                _latestFrame = null;
                ClearFrequencyHistory();
                _validFrames = 0;
                _crcErrors = 0;
                _missingFrames = 0;
                _discardedBytes = 0;
                _invalidHeaders = 0;
                _hasPreviousSeq = false;
                _previousSeq = 0;
                _receiveError = null;
                _latestDiagnostic = null;
                _validDiagnostics = 0;
            }
            _displayedFrame = null;
            _sampleRateHz = 30000.0;
            _lastUiDiagnostic = null;
            _lastUiDiagnosticCount = 0;
            ResetUi();
        }

        private void ResetUi()
        {
            ShowFrequencyValues(null);
            UpdateLiveVoltageLabels();
            lblPacket.Text = "Khối RAW: 0";
            lblLost.Text = "SEQ gián đoạn: 0";
            lblChecksum.Text = "CRC16: 0";
            lblLost.ForeColor = Color.DarkGreen;
            lblChecksum.ForeColor = Color.DarkGreen;
            lblSequence.Text = "SEQ: -";
            lblDiscarded.Text = "Byte bỏ qua: 0";
            lblRawInfo.Text = "256 mẫu/kênh | 8 kênh | đang đợi dữ liệu...";
            if (lblDiagLine1 != null)
            {
                lblDiagLine1.Text = "Chờ dữ liệu chẩn đoán STM32...";
                lblDiagLine1.ForeColor = Color.DimGray;
                lblDiagLine2.Text = "Nap firmware moi de doc toc do / so mau bo trong 1 giay.";
                lblDiagLine3.Text = "A/B va USB BUSY/FAIL se hien o day.";
                lblDiagLatency.Text = "Do tre buffer: cho goi DIAG v3/v4...";
                lblDiagCpuUsbLast.Text = "CPU/USB: cho DIAG v4 (94 byte)...";
                lblDiagCpuUsbPeak.Text = "Tai Hold MAX: cho DIAG v4/v5...";
                lblDiagChunkLast.Text = "Cho DIAG v5: cho USB theo tung chunk (khung cuoi)...";
                lblDiagChunkPeak.Text = "Cho DIAG v5: cho USB tung chunk tai Hold Max...";
            }
            if (btnSampleStart != null)
            {
                _waitingStart = false;
                _waitingStop = false;
                btnSampleStart.Enabled = false;
                btnSampleStop.Enabled = false;
                lblSampleState.Text = "Chưa nhận DIAG v2/v3/v4";
            }
            UpdateCaptureTimerUi(null);
            dgvSamples.Invalidate();
            if (pnlWaveLive != null)
            {
                lblWaveStatus.Text = "256 mau / 8.533 ms @ 30 kHz (mac dinh), 10 FPS";
                pnlWaveLive.Invalidate();
            }
        }

        // =====================================================================
        // NHAN BYTE STREAM - LUONG NEN, KHONG DUNG UI O DAY
        // =====================================================================
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort port = sender as SerialPort;
            if (port == null)
                return;

            try
            {
                // Read co the tra ve < requested, can parse qua nhieu callback.
                byte[] chunk = new byte[8192];
                while (true)
                {
                    int available = port.BytesToRead;
                    if (available <= 0)
                        break;

                    int requested = Math.Min(chunk.Length, available);
                    int received = port.Read(chunk, 0, requested);
                    if (received <= 0)
                        break;

                    lock (_rxLock)
                    {
                        for (int i = 0; i < received; i++)
                            _rxBuffer.Add(chunk[i]);
                        ParseAvailableFrames();
                    }
                }
            }
            catch (ObjectDisposedException)
            {
                // Dong COM trong luc DataReceived dang chay.
            }
            catch (InvalidOperationException)
            {
                // Windows ngat ket noi hoac COM khong con mo.
            }
            catch (IOException ex)
            {
                lock (_rxLock)
                    _receiveError = "Lỗi đọc USB: " + ex.Message;
            }
            catch (UnauthorizedAccessException ex)
            {
                lock (_rxLock)
                    _receiveError = "Mất quyền truy cập COM: " + ex.Message;
            }
        }

        // =====================================================================
        // GIAI MA HAI LOAI GOI: RAW 4108B (0x02) va DIAG v2 54B (0x03)
        // =====================================================================
        private static uint ReadU32LE(IList<byte> a, int pos)
        {
            return (uint)a[pos] |
                   ((uint)a[pos + 1] << 8) |
                   ((uint)a[pos + 2] << 16) |
                   ((uint)a[pos + 3] << 24);
        }

        private void ParseAvailableFrames()
        {
            // Goi nho nhat la DIAG=50B. Cho phep dong bo tu 3 byte header.
            while (_rxBuffer.Count >= 3)
            {
                int start = -1;
                for (int i = 0; i + 1 < _rxBuffer.Count; i++)
                {
                    if (_rxBuffer[i] == HEADER_1 && _rxBuffer[i + 1] == HEADER_2)
                    {
                        start = i;
                        break;
                    }
                }
                if (start < 0)
                {
                    int drop = _rxBuffer.Count -
                        (_rxBuffer[_rxBuffer.Count - 1] == HEADER_1 ? 1 : 0);
                    _rxBuffer.RemoveRange(0, drop);
                    _discardedBytes += drop;
                    break;
                }
                if (start > 0)
                {
                    _rxBuffer.RemoveRange(0, start);
                    _discardedBytes += start;
                }
                if (_rxBuffer.Count < 3)
                    break;

                byte type = _rxBuffer[2];
                int length;
                if (type == RAW_FRAME_TYPE)
                {
                    if (_rxBuffer.Count < FRAME_HEADER_SIZE)
                        break;
                    ushort count = (ushort)(_rxBuffer[7] | (_rxBuffer[8] << 8));
                    if (count != SAMPLES_PER_CHANNEL || _rxBuffer[9] != CHANNEL_COUNT)
                    {
                        _invalidHeaders++;
                        _rxBuffer.RemoveAt(0);
                        _discardedBytes++;
                        continue;
                    }
                    length = FRAME_SIZE;
                }
                else if (type == DIAG_FRAME_TYPE)
                {
                    if (_rxBuffer.Count < 4)
                        break;
                    if (_rxBuffer[3] == DIAG_VERSION_V5)
                        length = DIAG_FRAME_SIZE_V5;
                    else if (_rxBuffer[3] == DIAG_VERSION_V4)
                        length = DIAG_FRAME_SIZE_V4;
                    else if (_rxBuffer[3] == DIAG_VERSION_V3)
                        length = DIAG_FRAME_SIZE_V3;
                    else if (_rxBuffer[3] == DIAG_VERSION_V2)
                        length = DIAG_FRAME_SIZE_V2;
                    else
                    {
                        _invalidHeaders++;
                        _rxBuffer.RemoveAt(0);
                        _discardedBytes++;
                        continue;
                    }
                }
                else
                {
                    _invalidHeaders++;
                    _rxBuffer.RemoveAt(0);
                    _discardedBytes++;
                    continue;
                }

                if (_rxBuffer.Count < length)
                    break;

                ushort computed = Crc16Ccitt(_rxBuffer, length - 2);
                ushort received = (ushort)(_rxBuffer[length - 2] |
                                             (_rxBuffer[length - 1] << 8));
                if (computed != received)
                {
                    _crcErrors++;
                    _rxBuffer.RemoveAt(0);
                    _discardedBytes++;
                    continue;
                }

                if (type == DIAG_FRAME_TYPE)
                {
                    _latestDiagnostic = new DiagnosticFrame
                    {
                        Version = _rxBuffer[3],
                        BufferHoldLastUs = length >= DIAG_FRAME_SIZE_V3 ? ReadU32LE(_rxBuffer, 52) : 0U,
                        BufferHoldMaxUs = length >= DIAG_FRAME_SIZE_V3 ? ReadU32LE(_rxBuffer, 56) : 0U,
                        BufferHoldOverLimit = length >= DIAG_FRAME_SIZE_V3 ? ReadU32LE(_rxBuffer, 60) : 0U,
                        UsbWaitPolls = length >= DIAG_FRAME_SIZE_V3 ? ReadU32LE(_rxBuffer, 64) : 0U,
                        RawPrepLastUs = length >= DIAG_FRAME_SIZE_V4 ? ReadU32LE(_rxBuffer, 68) : 0U,
                        RawTxPendingLastUs = length >= DIAG_FRAME_SIZE_V4 ? ReadU32LE(_rxBuffer, 72) : 0U,
                        HoldPeakPrepUs = length >= DIAG_FRAME_SIZE_V4 ? ReadU32LE(_rxBuffer, 76) : 0U,
                        HoldPeakTxPendingUs = length >= DIAG_FRAME_SIZE_V4 ? ReadU32LE(_rxBuffer, 80) : 0U,
                        RawPrepMaxUs = length >= DIAG_FRAME_SIZE_V4 ? ReadU32LE(_rxBuffer, 84) : 0U,
                        RawTxPendingMaxUs = length >= DIAG_FRAME_SIZE_V4 ? ReadU32LE(_rxBuffer, 88) : 0U,
                        ChunkWaitLastUs = length == DIAG_FRAME_SIZE_V5
                            ? new uint[] { ReadU32LE(_rxBuffer, 92), ReadU32LE(_rxBuffer, 96),
                                ReadU32LE(_rxBuffer, 100), ReadU32LE(_rxBuffer, 104), ReadU32LE(_rxBuffer, 108) }
                            : null,
                        ChunkWaitPeakHoldUs = length == DIAG_FRAME_SIZE_V5
                            ? new uint[] { ReadU32LE(_rxBuffer, 112), ReadU32LE(_rxBuffer, 116),
                                ReadU32LE(_rxBuffer, 120), ReadU32LE(_rxBuffer, 124), ReadU32LE(_rxBuffer, 128) }
                            : null,
                        UptimeMs       = ReadU32LE(_rxBuffer, 4),
                        SampleRateHz   = ReadU32LE(_rxBuffer, 8),
                        BusyIrqs       = ReadU32LE(_rxBuffer, 12),
                        SamplesSaved   = ReadU32LE(_rxBuffer, 16),
                        DroppedSamples = ReadU32LE(_rxBuffer, 20),
                        BufferOverruns = ReadU32LE(_rxBuffer, 24),
                        ProcessedA     = ReadU32LE(_rxBuffer, 28),
                        ProcessedB     = ReadU32LE(_rxBuffer, 32),
                        UsbBusy        = ReadU32LE(_rxBuffer, 36),
                        UsbFail        = ReadU32LE(_rxBuffer, 40),
                        RawFramesSent  = ReadU32LE(_rxBuffer, 44),
                        SamplingState = ReadU32LE(_rxBuffer, 48)
                    };
                    _validDiagnostics++;
                }
                else
                {
                    // Cung ham giai ma voi che do doc lai tu file BIN.
                    RawFrame decoded = DecodeRawFrame(_rxBuffer);
                    uint seq = decoded.Sequence;
                    if (_hasPreviousSeq)
                    {
                        uint delta = unchecked(seq - _previousSeq);
                        if (delta > 1U && delta < 0x80000000U)
                            _missingFrames += (long)delta - 1;
                    }
                    _previousSeq = seq;
                    _hasPreviousSeq = true;
                    _validFrames++;
                    AppendFrequencyFrame(decoded);
                    _latestFrame = decoded;
                    // GHI VAO PC: chi enqueue khung RAW hop le CRC16.
                    // Khong ghi DIAG; khong lay tu khung moi nhat cua do thi.
                    QueueFrameForRecording(length);
                }

                _rxBuffer.RemoveRange(0, length);
            }
        }

        // CRC16-CCITT-FALSE: x^16 + x^12 + x^5 + 1, poly 0x1021.
        // Khoi tao 0xFFFF, MSB-first. CRC trong khung nho hon 2 byte cuoi.
        // 256-entry CRC table eliminates 8 bitwise steps per byte in
        // the SerialPort receive path. Exactly the legacy CCITT-FALSE CRC.
        private static readonly ushort[] _crc16Table = BuildCrc16Table();
        private static ushort[] BuildCrc16Table()
        {
            ushort[] table = new ushort[256];
            for (int index = 0; index < table.Length; ++index)
            {
                int crc = index << 8;
                for (int bit = 0; bit < 8; ++bit)
                    crc = ((crc & 0x8000) != 0 ? (crc << 1) ^ 0x1021 : crc << 1) & 0xFFFF;
                table[index] = (ushort)crc;
            }
            return table;
        }

        private static ushort Crc16Ccitt(IList<byte> bytes, int length)
        {
            ushort crc = 0xFFFF;
            for (int i = 0; i < length; ++i)
                crc = (ushort)((crc << 8) ^ _crc16Table[((crc >> 8) ^ bytes[i]) & 0xFF]);
            return crc;
        }

        // =====================================================================
        // CAP NHAT GUI - CHI CHAY TREN THREAD WINFORMS MOI 100MS
        // =====================================================================
        private void UiTimer_Tick(object sender, EventArgs e)
        {
            UpdateRecordUi();
            UpdateReplayControls();
            if (_replayStream != null)
                ReplayTimerTick(); // view file tren tab rieng, khong dung live controls.
            if (_serialPort == null)
                return;

            RawFrame latest;
            long ok, crc, missing, discarded, invalid, diagCount;
            DiagnosticFrame diag;
            string error;
            lock (_rxLock)
            {
                latest = _latestFrame;
                ok = _validFrames;
                crc = _crcErrors;
                missing = _missingFrames;
                discarded = _discardedBytes;
                invalid = _invalidHeaders;
                diag = _latestDiagnostic;
                diagCount = _validDiagnostics;
                error = _receiveError;
            }

            lblPacket.Text = "Khối RAW: " + ok.ToString("N0");
            lblLost.Text = "SEQ gián đoạn: " + missing.ToString("N0");
            lblChecksum.Text = "CRC16: " + crc.ToString("N0");
            lblLost.ForeColor = missing > 0 ? Color.Firebrick : Color.DarkGreen;
            lblChecksum.ForeColor = crc > 0 ? Color.Firebrick : Color.DarkGreen;
            lblDiscarded.Text = "Byte bỏ qua: " + discarded.ToString("N0");
            lblRawInfo.Text = string.Format("256 mẫu/kênh | 8 kênh | RAW 4108B | Header sai: {0:N0} | DIAG: {1:N0}", invalid, diagCount);

            if (diag != null)
            {
                if (diag.SampleRateHz >= 1000 && diag.SampleRateHz <= 200000)
                    _sampleRateHz = diag.SampleRateHz;
                lblDiagLine1.Text = string.Format(CultureInfo.CurrentCulture,
                    "Fs: {0:N0} Hz | Bỏ: {1:N0} | Tràn: {2:N0} | USB lỗi: {3:N0}",
                    diag.SampleRateHz, diag.DroppedSamples,
                    diag.BufferOverruns, diag.UsbFail);
                if (diagCount != _lastUiDiagnosticCount)
                {
                    if (_lastUiDiagnostic != null)
                    {
                        uint dt = unchecked(diag.UptimeMs - _lastUiDiagnostic.UptimeMs);
                        if (dt > 0 && dt < 15000)
                        {
                            double s = 1000.0 / dt;
                            // START reset bo dem STM32: khong tinh uint wrap gia.
                            if (diag.BusyIrqs < _lastUiDiagnostic.BusyIrqs ||
                                diag.SamplesSaved < _lastUiDiagnostic.SamplesSaved ||
                                diag.RawFramesSent < _lastUiDiagnostic.RawFramesSent)
                            {
                                _lastUiDiagnostic = null;
                            }
                            else
                            {
                            uint deltaIrq = unchecked(diag.BusyIrqs - _lastUiDiagnostic.BusyIrqs);
                            uint deltaSaved = unchecked(diag.SamplesSaved - _lastUiDiagnostic.SamplesSaved);
                            uint deltaDropped = unchecked(diag.DroppedSamples - _lastUiDiagnostic.DroppedSamples);
                            uint deltaRaw = unchecked(diag.RawFramesSent - _lastUiDiagnostic.RawFramesSent);
                            lblDiagLine2.Text = string.Format(
                                "Trong {0:F2}s: IRQ/s={1:N0} | Luu/s={2:N0} | Bo/s={3:N0} | RAW/s={4:N1}",
                                dt / 1000.0, deltaIrq * s, deltaSaved * s,
                                deltaDropped * s, deltaRaw * s);
                            lblDiagLine2.ForeColor = deltaDropped > 0
                                ? Color.Firebrick : Color.DarkGreen;
                            }
                        }
                    }
                    _lastUiDiagnostic = diag;
                    _lastUiDiagnosticCount = diagCount;
                }
                UpdateSamplingStateUi(diag);
                lblDiagLine3.Text = string.Format(
                    "A={0:N0} B={1:N0} | RAW xong={2:N0} | USB BUSY={3:N0} FAIL={4:N0} | Uptime={5:N1}s",
                    diag.ProcessedA, diag.ProcessedB, diag.RawFramesSent,
                    diag.UsbBusy, diag.UsbFail, diag.UptimeMs / 1000.0);
                if (diag.Version == DIAG_VERSION_V5 || diag.Version == DIAG_VERSION_V4 || diag.Version == DIAG_VERSION_V3)
                {
                    lblDiagLatency.Text = string.Format(
                        "GIU BUFFER: cuoi={0:N0} us | MAX={1:N0} us | vuot 8,53ms={2:N0} | USB TxState cho={3:N0} lan poll",
                        diag.BufferHoldLastUs, diag.BufferHoldMaxUs,
                        diag.BufferHoldOverLimit, diag.UsbWaitPolls);
                    lblDiagLatency.ForeColor = diag.BufferHoldOverLimit > 0
                        ? Color.Firebrick : Color.DarkGreen;
                    if (diag.Version == DIAG_VERSION_V5 || diag.Version == DIAG_VERSION_V4)
                    {
                        uint otherLast = diag.BufferHoldLastUs > diag.RawPrepLastUs + diag.RawTxPendingLastUs
                            ? diag.BufferHoldLastUs - diag.RawPrepLastUs - diag.RawTxPendingLastUs : 0U;
                        uint otherPeak = diag.BufferHoldMaxUs > diag.HoldPeakPrepUs + diag.HoldPeakTxPendingUs
                            ? diag.BufferHoldMaxUs - diag.HoldPeakPrepUs - diag.HoldPeakTxPendingUs : 0U;
                        lblDiagCpuUsbLast.Text = string.Format(
                            "KHUNG CUOI: tao RAW+CRC={0:N0} us | cho TxState={1:N0} us | khac={2:N0} us",
                            diag.RawPrepLastUs, diag.RawTxPendingLastUs, otherLast);
                        lblDiagCpuUsbPeak.Text = string.Format(
                            "TAI HOLD MAX: tao RAW={0:N0} us | cho TxState={1:N0} us | khac={2:N0} us | max rieng CPU/USB={3:N0}/{4:N0} us",
                            diag.HoldPeakPrepUs, diag.HoldPeakTxPendingUs,
                            otherPeak, diag.RawPrepMaxUs, diag.RawTxPendingMaxUs);
                        lblDiagCpuUsbLast.ForeColor = Color.DarkSlateBlue;
                        lblDiagCpuUsbPeak.ForeColor = Color.DarkSlateBlue;
                        if (diag.Version == DIAG_VERSION_V5 &&
                            diag.ChunkWaitLastUs != null && diag.ChunkWaitPeakHoldUs != null)
                        {
                            lblDiagChunkLast.Text = FormatChunkTimes(
                                "CHUNK USB - CUOI", diag.ChunkWaitLastUs);
                            lblDiagChunkPeak.Text = FormatChunkTimes(
                                "CHUNK USB - HOLD MAX", diag.ChunkWaitPeakHoldUs);
                            lblDiagChunkLast.ForeColor = Color.DarkSlateBlue;
                            lblDiagChunkPeak.ForeColor = Color.DarkSlateBlue;
                        }
                        else
                        {
                            lblDiagChunkLast.Text = "DIAG v4: chua co thoi gian tung chunk.";
                            lblDiagChunkPeak.Text = "";
                        }
                    }
                    else
                    {
                        lblDiagCpuUsbLast.Text = "DIAG v3: chua co so do CPU/USB, hay nap firmware Ngay 6 Buoc 8.";
                        lblDiagCpuUsbPeak.Text = "";
                        lblDiagChunkLast.Text = "";
                        lblDiagChunkPeak.Text = "";
                    }
                }
                else
                {
                    lblDiagLatency.Text = "DIAG v2: can firmware v3/v4 de xem do tre buffer.";
                    lblDiagLatency.ForeColor = Color.DimGray;
                    lblDiagCpuUsbLast.Text = "";
                    lblDiagCpuUsbPeak.Text = "";
                    lblDiagChunkLast.Text = "";
                    lblDiagChunkPeak.Text = "";
                }
                lblDiagLine1.ForeColor = (diag.DroppedSamples > 0 ||
                    diag.BufferOverruns > 0 || diag.UsbFail > 0)
                    ? Color.Firebrick : Color.DarkGreen;
            }
            ProcessCaptureTimer(diag);
            RefreshInputFrequencies();
            if (!string.IsNullOrEmpty(error))
            {
                lblStatus.Text = error;
                lblStatus.ForeColor = System.Drawing.Color.Firebrick;
            }

            if (latest == null || ReferenceEquals(latest, _displayedFrame))
                return;

            _displayedFrame = latest;
            lblSequence.Text = "SEQ: " + latest.Sequence;
            UpdateLiveVoltageLabels();

            // DataGridView VirtualMode -> chi tinh cell ma nguoi dung dang nhin,
            // khong cap nhat 2048 cell bang thao tac Controls moi 32ms.
            dgvSamples.Invalidate();

            // Ve khung 256 mau MOI NHAT, khong ve lai trong DataReceived.
            // 100 ms/lan ve, du lieu RAW van duoc giai ma day du o background.
            if (pnlWaveLive != null)
            {
                double blockMs = 1000.0 * SAMPLES_PER_CHANNEL / _sampleRateHz;
                lblWaveStatus.Text = string.Format(
                    CultureInfo.InvariantCulture,
                    "SEQ {0} | 256 mau = {1:0.###} ms @ {2:0.###} kHz | 10 FPS",
                    latest.Sequence, blockMs, _sampleRateHz / 1000.0);

                // Khi ComboBox dang mo, hoan viec ve lai de khong gian doan chon kenh.
                // Giai ma USB va cap nhat _latestFrame van tiep tuc binh thuong.
                if (!cmbWaveChannel.DroppedDown && !cmbWaveScale.DroppedDown)
                    pnlWaveLive.Invalidate();
            }
        }

        // Hien thi du 256 thoi diem x 8 kenh ma KHONG luu them mang UI.
        // Vi tri [rowIndex, columnIndex] -> gia tri ADC trong mang Raw[].
        private void DgvSamples_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex == 0)
            {
                e.Value = e.RowIndex;
                return;
            }

            RawFrame frame = _displayedFrame;
            if (frame == null)
            {
                e.Value = "-";
                return;
            }

            int ch = e.ColumnIndex - 1;
            if (ch < 0 || ch >= CHANNEL_COUNT || e.RowIndex >= SAMPLES_PER_CHANNEL)
                return;

            if (!_liveChannelEnabled[ch])
            {
                e.Value = "—";
                return;
            }

            int index = e.RowIndex * CHANNEL_COUNT + ch;
            double voltage = frame.Raw[index] * ADC_RANGE / 32768.0;
            e.Value = voltage.ToString("F4", CultureInfo.CurrentCulture);
        }

        // =====================================================================
        // DON DEP KHI DONG FORM
        // =====================================================================

        // =====================================================================
        // KIEM TRA BIN, THONG KE DC + DO NHIEU VA SAI LECH KENH
        // =====================================================================
        private void UpdateDcControls()
        {
            btnDcChoose.Enabled = !_dcAnalyzing;
            btnDcAnalyze.Enabled = !_dcAnalyzing;
            btnDcCancel.Enabled = _dcAnalyzing;
            btnDcExport.Enabled = !_dcAnalyzing && _dcLastResult != null;
            nudDcStartSec.Enabled = !_dcAnalyzing;
            nudDcDurationSec.Enabled = !_dcAnalyzing;
            nudDcSampleHz.Enabled = !_dcAnalyzing;
            chkDcReference.Enabled = !_dcAnalyzing;
            nudDcReference.Enabled = !_dcAnalyzing;
            nudDcRelativeTolerance.Enabled = !_dcAnalyzing;
            nudDcAbsoluteTolerance.Enabled = !_dcAnalyzing;
            nudDcInterTolerance.Enabled = !_dcAnalyzing;
            if (_nudDcPairRmsTolerance != null)
                _nudDcPairRmsTolerance.Enabled = !_dcAnalyzing;
            if (_dcChannelChecks != null)
                foreach (CheckBox c in _dcChannelChecks) c.Enabled = !_dcAnalyzing;
        }

        private void BtnDcChoose_Click(object sender, EventArgs e)
        {
            if (_dcAnalyzing) return;
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "DATN RAW BIN (*.bin)|*.bin|Tất cả tập tin (*.*)|*.*";
                dialog.Title = "Chọn file BIN đã dừng ghi để đánh giá DC";
                if (!string.IsNullOrWhiteSpace(txtDcPath.Text) && File.Exists(txtDcPath.Text))
                    dialog.FileName = txtDcPath.Text;
                else if (!string.IsNullOrEmpty(_replayPath) && File.Exists(_replayPath))
                    dialog.FileName = _replayPath;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    txtDcPath.Text = dialog.FileName;
                    _dcLastResult = null;
                    dgvDcResults.Rows.Clear();
                    if (_dgvDcPairs != null) _dgvDcPairs.Rows.Clear();
                    lblDcSummary.Text = "Đã chọn file. Chọn chính xác những kênh nhận cùng tín hiệu trước khi phân tích.";
                    lblDcDetail.Text = "Chưa có kết quả.";
                    prgDcProgress.Value = 0;
                    UpdateDcControls();
                }
            }
        }

        private DcOptions ReadDcOptions()
        {
            string path = txtDcPath.Text.Trim();
            if (!File.Exists(path)) throw new FileNotFoundException("Không tìm thấy file BIN.", path);
            if (_recording || (_recordWriterTask != null && !_recordWriterTask.IsCompleted))
                throw new InvalidOperationException("Hãy dừng ghi PC và chờ đóng file trước khi đánh giá.");
            if (_csvExporting)
                throw new InvalidOperationException("Hãy hoàn tất xuất CSV trước khi đánh giá DC.");
            DiagnosticFrame diag;
            lock (_rxLock) diag = _latestDiagnostic;
            if (_serialPort != null && diag != null && diag.SamplingState != 0U)
                throw new InvalidOperationException("Hãy STOP thu dữ liệu trước khi phân tích file lớn.");

            bool[] selected = new bool[CHANNEL_COUNT];
            int selectedCount = 0;
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
            {
                selected[ch] = _dcChannelChecks[ch].Checked;
                if (selected[ch]) selectedCount++;
            }
            if (selectedCount < 1)
                throw new InvalidOperationException("Hãy chọn ít nhất 1 kênh có dây tín hiệu nối đúng. Không chọn kênh đang để hở.");

            return new DcOptions
            {
                Path = path,
                SamplingHz = (double)nudDcSampleHz.Value,
                StartSec = (double)nudDcStartSec.Value,
                DurationSec = (double)nudDcDurationSec.Value,
                Selected = selected,
                UseReference = chkDcReference.Checked,
                ReferenceVoltage = (double)nudDcReference.Value,
                RelativeTolerancePercent = (double)nudDcRelativeTolerance.Value,
                AbsoluteToleranceMv = (double)nudDcAbsoluteTolerance.Value,
                InterchannelToleranceMv = (double)nudDcInterTolerance.Value,
                PairRmsToleranceMv = (double)_nudDcPairRmsTolerance.Value
            };
        }

        // Tuong thich cac file BIN cu da ghi theo RAW 4108 byte/khung.
        // Khong can SEQ dau tien = 0; no co the bat dau tu so bat ky.
        // Ho tro file co byte rac o dau / khung cuoi ghi do dang, NHUNG khong
        // tu y chap nhan header hay CRC sai, khong suy dien lai du lieu ADC.
        private static DcBinLayout DetectDcBinLayout(string path)
        {
            using (FileStream fs = new FileStream(path, FileMode.Open,
                FileAccess.Read, FileShare.Read, 128 * 1024, FileOptions.SequentialScan))
            {
                long length = fs.Length;
                if (length < FRAME_SIZE)
                    throw new InvalidDataException("File BIN chua du 1 khung RAW 4108 byte. File: " + path);

                // Quet toi da 64 KiB de tim KHUNG DA DUOC XAC THUC; khong bo qua
                // byte tru khi header + CRC16 dung, de tranh nham o trong payload.
                int scan = (int)Math.Min(length, (long)65536 + FRAME_SIZE);
                byte[] prefix = new byte[scan];
                int have = 0;
                while (have < scan)
                {
                    int got = fs.Read(prefix, have, scan - have);
                    if (got <= 0) break;
                    have += got;
                }
                byte[] frame = new byte[FRAME_SIZE];
                int maxStart = Math.Min(65536, have - FRAME_SIZE);

                // NGAY 11: Mot file RAW bat dau dung header tai byte 0 phai duoc
                // doc tu byte 0, KE CA CRC16 cua khung dau sai. Tranh bug cu:
                // bo 4108 byte hong va coi khung thu hai la bat dau file.
                // Khung dau CRC sai => bao loi cu the, KHONG am tham bo khung.
                if (have >= FRAME_SIZE &&
                    prefix[0] == HEADER_1 && prefix[1] == HEADER_2 &&
                    prefix[2] == RAW_FRAME_TYPE && prefix[7] == 0 &&
                    prefix[8] == 1 && prefix[9] == CHANNEL_COUNT)
                {
                    Buffer.BlockCopy(prefix, 0, frame, 0, FRAME_SIZE);
                    ushort savedCrc = (ushort)(frame[FRAME_SIZE - 2] |
                                                (frame[FRAME_SIZE - 1] << 8));
                    ushort actualCrc = DcFastCrc(frame);
                    if (savedCrc != actualCrc)
                    {
                        throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture,
                            "PHAT HIEN CRC16 SAI O KHUNG RAW DAU TIEN (khung 0, offset byte 0).\n" +
                            "CRC trong file: 0x{0:X4} | CRC tinh lai: 0x{1:X4}.\n" +
                            "File: {2}\n" +
                            "KHONG bo qua khung hong de coi phan con lai la file nguyen ven. " +
                            "Hay giu lai file loi va kiem tra file goc.",
                            savedCrc, actualCrc, Path.GetFileName(path)));
                    }
                    long rawCount = length / FRAME_SIZE;
                    return new DcBinLayout
                    {
                        FileLength = length,
                        DataOffset = 0,
                        FrameCount = rawCount,
                        TrailingBytes = length - rawCount * FRAME_SIZE
                    };
                }

                // Chi tim offset khac 0 neu file KHONG bat dau bang header RAW.
                // Ho tro file cu co byte tien to, nhung bat buoc canh bao ro rang.
                for (int offset = 0; offset <= maxStart; offset++)
                {
                    if (prefix[offset] != HEADER_1 || prefix[offset + 1] != HEADER_2 ||
                        prefix[offset + 2] != RAW_FRAME_TYPE || prefix[offset + 7] != 0 ||
                        prefix[offset + 8] != 1 || prefix[offset + 9] != CHANNEL_COUNT)
                        continue;

                    Buffer.BlockCopy(prefix, offset, frame, 0, FRAME_SIZE);
                    ushort expected = (ushort)(frame[FRAME_SIZE - 2] | (frame[FRAME_SIZE - 1] << 8));
                    if (DcFastCrc(frame) != expected) continue;

                    // Neu con khung thu hai, no cung phai dung header va CRC:
                    // han che nhan nham mot chuoi byte nam trong payload ADC.
                    long remaining = length - offset;
                    if (remaining >= 2L * FRAME_SIZE)
                    {
                        fs.Seek(offset + FRAME_SIZE, SeekOrigin.Begin);
                        int read = 0;
                        while (read < FRAME_SIZE)
                        {
                            int got = fs.Read(frame, read, FRAME_SIZE - read);
                            if (got <= 0) break;
                            read += got;
                        }
                        if (read != FRAME_SIZE ||
                            frame[0] != HEADER_1 || frame[1] != HEADER_2 ||
                            frame[2] != RAW_FRAME_TYPE || frame[7] != 0 ||
                            frame[8] != 1 || frame[9] != CHANNEL_COUNT)
                            continue;
                        expected = (ushort)(frame[FRAME_SIZE - 2] | (frame[FRAME_SIZE - 1] << 8));
                        if (DcFastCrc(frame) != expected) continue;
                    }

                    long frameCount = remaining / FRAME_SIZE;
                    return new DcBinLayout
                    {
                        FileLength = length,
                        DataOffset = offset,
                        FrameCount = frameCount,
                        TrailingBytes = remaining - frameCount * FRAME_SIZE
                    };
                }
                string firstBytes = BitConverter.ToString(prefix, 0, Math.Min(20, have));
                throw new InvalidDataException(
                    "Khong tim thay khung RAW 4108B hop le trong 64 KiB dau.\n" +
                    "File: " + path + "\n" +
                    "Kich thuoc: " + length.ToString("N0", CultureInfo.InvariantCulture) + " byte\n" +
                    "20 byte dau: " + firstBytes + "\n" +
                    "Can header A5-5A-02 / 256 mau / 8 kenh, CRC16 CCITT-FALSE.\n" +
                    "Co the file su dung dinh dang khac, hu du lieu hoac chon nham file. " +
                    "Khong tu dong bo qua CRC vi nhu the sai so do se khong dang tin.");
            }
        }

        private async void BtnDcAnalyze_Click(object sender, EventArgs e)
        {
            if (_dcAnalyzing) return;
            DcOptions options;
            try { options = ReadDcOptions(); }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Chưa thể đánh giá", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Neu header RAW bat dau tai byte 0, KIEM CRC khung dau va khong duoc
            // bo qua 4108 byte de ne loi CRC. File cu co byte tien to se canh bao.
            try
            {
                options.BinLayout = DetectDcBinLayout(options.Path);
            }
            catch (Exception ex)
            {
                lblDcSummary.Text = "KHÔNG ĐẠT: file BIN lỗi CRC16 hoặc cấu trúc RAW.";
                lblDcSummary.ForeColor = Color.DarkRed;
                lblDcDetail.Text = ex.Message;
                MessageBox.Show(this, ex.Message, "CẢNH BÁO: lỗi CRC16 / BIN",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (options.BinLayout.Warning.Length > 0)
            {
                DialogResult agree = MessageBox.Show(this,
                    options.BinLayout.Warning +
                    "\n\nChi phan tich cac khung duoc xac thuc. Ban co muon tiep tuc?",
                    "CANH BAO: file BIN khong nguyen ven", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (agree != DialogResult.Yes) return;
            }

            _dcLastResult = null;
            _dcAnalyzing = true;
            lblDcSummary.ForeColor = SystemColors.ControlText;
            _dcAnalyzeCts = new CancellationTokenSource();
            dgvDcResults.Rows.Clear();
            _dgvDcPairs.Rows.Clear();
            prgDcProgress.Value = 0;
            lblDcSummary.Text = "Đang đọc và kiểm tra CRC16/SEQ từng khung...";
            lblDcDetail.Text = "File BIN được đọc theo luồng, không tải toàn bộ vào RAM.";
            UpdateDcControls();
            CancellationToken token = _dcAnalyzeCts.Token;
            var progress = new Progress<int>(percent =>
            {
                if (IsDisposed || !_dcAnalyzing) return;
                prgDcProgress.Value = Math.Max(0, Math.Min(100, percent));
            });
            try
            {
                DcEvaluation result = await Task.Run(() => AnalyzeDcBin(options, progress, token));
                if (IsDisposed) return;
                _dcLastResult = result;
                ShowDcEvaluation(result);
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed)
                {
                    lblDcSummary.Text = "Đã hủy phân tích. Không có kết quả chưa hoàn chỉnh.";
                    lblDcDetail.Text = "Có thể chọn khoảng thời gian ngắn hơn để chạy lại.";
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    lblDcSummary.Text = "KHONG DAT: file BIN co loi, khong dua ra ket luan DC.";
                    lblDcSummary.ForeColor = Color.DarkRed;
                    lblDcDetail.Text = ex.Message;
                    MessageBox.Show("Không thể phân tích BIN:\n" + ex.Message,
                        "Lỗi phân tích", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _dcAnalyzing = false;
                _dcAnalyzeCts.Dispose();
                _dcAnalyzeCts = null;
                if (!IsDisposed) UpdateDcControls();
            }
        }

        private void BtnDcCancel_Click(object sender, EventArgs e)
        {
            if (_dcAnalyzeCts != null)
            {
                _dcAnalyzeCts.Cancel();
                btnDcCancel.Enabled = false;
                lblDcSummary.Text = "Đang hủy phân tích...";
            }
        }

        // CRC16 CCITT-FALSE: table lookup co cung ket qua voi ham bitwise cu.
        private static ushort[] BuildDcCrcTable()
        {
            ushort[] table = new ushort[256];
            for (int i = 0; i < 256; i++)
            {
                int c = i << 8;
                for (int k = 0; k < 8; k++)
                    c = ((c & 0x8000) != 0) ? ((c << 1) ^ 0x1021) & 0xFFFF : (c << 1) & 0xFFFF;
                table[i] = (ushort)c;
            }
            return table;
        }

        private static ushort DcFastCrc(byte[] frame)
        {
            ushort c = 0xFFFF;
            for (int i = 0; i < FRAME_SIZE - 2; i++)
                c = (ushort)((c << 8) ^ DcCrcTable[((c >> 8) ^ frame[i]) & 0xFF]);
            return c;
        }

        private static DcEvaluation AnalyzeDcBin(DcOptions op, IProgress<int> progress,
                                                  CancellationToken token)
        {
            using (FileStream fs = new FileStream(op.Path, FileMode.Open, FileAccess.Read,
                                                   FileShare.Read, 128 * 1024, FileOptions.SequentialScan))
            {
                DcBinLayout layout = op.BinLayout;
                if (layout == null || fs.Length != layout.FileLength)
                    throw new InvalidDataException("Kich thuoc file BIN da thay doi tu khi chon. Hay dung ghi PC va phan tich lai.");
                long frameCount = layout.FrameCount;
                double totalSamples = (double)frameCount * SAMPLES_PER_CHANNEL;
                double startSampleD = op.StartSec * op.SamplingHz;
                if (startSampleD >= totalSamples)
                    throw new InvalidOperationException("Thời điểm bắt đầu vượt quá dữ liệu trong file.");
                long firstSample = checked((long)Math.Round(startSampleD, MidpointRounding.AwayFromZero));
                if (firstSample >= (long)totalSamples)
                    throw new InvalidOperationException("Thời điểm bắt đầu đã vượt qua mẫu cuối.");
                long endSample = (long)totalSamples;
                if (op.DurationSec > 0)
                {
                    double limit = startSampleD + op.DurationSec * op.SamplingHz;
                    if (limit < totalSamples)
                        endSample = checked((long)Math.Round(limit, MidpointRounding.AwayFromZero));
                }
                if (endSample <= firstSample)
                    throw new InvalidOperationException("Khoảng thời gian quá ngắn, không chứa mẫu ADC nào.");

                long firstFrame = firstSample / SAMPLES_PER_CHANNEL;
                long lastFrame = (endSample - 1) / SAMPLES_PER_CHANNEL;
                long framesToRead = lastFrame - firstFrame + 1;
                fs.Seek(checked(layout.DataOffset + firstFrame * FRAME_SIZE), SeekOrigin.Begin);
                byte[] frame = new byte[FRAME_SIZE];
                DcChannelStats[] channels = new DcChannelStats[CHANNEL_COUNT];
                for (int ch = 0; ch < CHANNEL_COUNT; ch++) channels[ch] = new DcChannelStats();
                // Chi tinh cap co CA HAI kenh duoc danh dau va cung thoi diem mau.
                var pairs = new List<DcPairStats>();
                for (int a = 0; a < CHANNEL_COUNT; a++)
                    if (op.Selected[a])
                        for (int b = a + 1; b < CHANNEL_COUNT; b++)
                            if (op.Selected[b])
                                pairs.Add(new DcPairStats { ChannelA = a, ChannelB = b });
                short[] currentRaw = new short[CHANNEL_COUNT];

                bool hasPrev = false;
                uint previousSeq = 0;
                long missing = 0;
                int lastProgress = -1;
                for (long frameNo = firstFrame; frameNo <= lastFrame; frameNo++)
                {
                    token.ThrowIfCancellationRequested();
                    int read = 0;
                    while (read < FRAME_SIZE)
                    {
                        int got = fs.Read(frame, read, FRAME_SIZE - read);
                        if (got <= 0) throw new EndOfStreamException("File BIN kết thúc giữa khối " + frameNo);
                        read += got;
                    }
                    if (frame[0] != HEADER_1 || frame[1] != HEADER_2 || frame[2] != RAW_FRAME_TYPE ||
                        frame[7] != 0 || frame[8] != 1 || frame[9] != CHANNEL_COUNT)
                        throw new InvalidDataException(
                            "Header RAW sai ở khối " + frameNo +
                            " (offset byte " + (layout.DataOffset + frameNo * (long)FRAME_SIZE) + ").\n" +
                            "Thuc te: " + BitConverter.ToString(frame, 0, FRAME_HEADER_SIZE) + "\n" +
                            "Mong doi: A5-5A-02-xx-xx-xx-xx-00-01-08\n" +
                            "File: " + Path.GetFileName(op.Path) +
                            "\nDung phan tich de tranh tinh ket qua sai.");
                    ushort receivedCrc = (ushort)(frame[FRAME_SIZE - 2] | (frame[FRAME_SIZE - 1] << 8));
                    ushort computedCrc = DcFastCrc(frame);
                    if (computedCrc != receivedCrc)
                        throw new InvalidDataException(
                            "CRC16 khong khop tai khung " + frameNo +
                            " (byte offset " + (layout.DataOffset + frameNo * (long)FRAME_SIZE) + ").\n" +
                            "CRC trong file: 0x" + receivedCrc.ToString("X4") +
                            " | CRC tinh lai: 0x" + computedCrc.ToString("X4") + "\n" +
                            "File: " + op.Path + "\n" +
                            "Du lieu trong khung do khong duoc dua vao ket qua danh gia. " +
                            "Vui long giu nguyen file goc de kiem tra.");

                    uint seq = ReadU32LE(frame, 3);
                    if (hasPrev)
                    {
                        uint delta = unchecked(seq - previousSeq);
                        if (delta != 1U)
                        {
                            if (delta == 0U || delta >= 0x80000000U)
                                throw new InvalidDataException("SEQ đảo chiều/trùng tại khối " + frameNo);
                            missing += delta - 1;
                        }
                    }
                    previousSeq = seq;
                    hasPrev = true;

                    long frameSample0 = frameNo * SAMPLES_PER_CHANNEL;
                    int from = (int)Math.Max(0L, firstSample - frameSample0);
                    int to = (int)Math.Min((long)SAMPLES_PER_CHANNEL, endSample - frameSample0);
                    for (int sample = from; sample < to; sample++)
                    {
                        int byteBase = FRAME_HEADER_SIZE + sample * CHANNEL_COUNT * 2;
                        for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                        {
                            if (!op.Selected[ch]) continue;
                            int pos = byteBase + ch * 2;
                            short raw = unchecked((short)(frame[pos] | (frame[pos + 1] << 8)));
                            currentRaw[ch] = raw;
                            DcChannelStats s = channels[ch];
                            s.Sum += raw;
                            s.SumSquares += (double)raw * raw;
                            s.Count++;
                            if (raw < s.Min) s.Min = raw;
                            if (raw > s.Max) s.Max = raw;
                        }
                        // So sanh raw tai cung mot thoi diem: ADC 8 kenh dong thoi.
                        for (int i = 0; i < pairs.Count; i++)
                        {
                            DcPairStats pair = pairs[i];
                            int delta = (int)currentRaw[pair.ChannelA] - currentRaw[pair.ChannelB];
                            pair.Count++;
                            pair.SumDiffRaw += delta;
                            pair.SumDiffSquaresRaw += (double)delta * delta;
                            if (delta < pair.MinDiffRaw) pair.MinDiffRaw = delta;
                            if (delta > pair.MaxDiffRaw) pair.MaxDiffRaw = delta;
                            int absDelta = Math.Abs(delta);
                            if (absDelta > pair.MaxAbsDiffRaw) pair.MaxAbsDiffRaw = absDelta;
                        }
                    }
                    int percent = (int)((frameNo - firstFrame + 1) * 100 / framesToRead);
                    if (percent != lastProgress)
                    {
                        progress.Report(percent);
                        lastProgress = percent;
                    }
                }

                const double rawToVolt = ADC_RANGE / 32768.0;
                double groupSum = 0;
                int selectedCount = 0;
                long count = endSample - firstSample;
                for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                {
                    if (!op.Selected[ch]) continue;
                    DcChannelStats s = channels[ch];
                    if (s.Count != count) throw new InvalidDataException("Lỗi đếm mẫu tại CH" + (ch + 1));
                    double meanRaw = (double)s.Sum / s.Count;
                    // Pop. standard deviation of the selected records; not sample uncertainty.
                    double varianceRaw = Math.Max(0.0, s.SumSquares / s.Count - meanRaw * meanRaw);
                    s.AverageV = meanRaw * rawToVolt;
                    s.NoiseRmsMv = Math.Sqrt(varianceRaw) * rawToVolt * 1000.0;
                    s.MinimumV = s.Min * rawToVolt;
                    s.MaximumV = s.Max * rawToVolt;
                    s.PeakToPeakMv = (s.Max - s.Min) * rawToVolt * 1000.0;
                    groupSum += s.AverageV;
                    selectedCount++;
                }
                double groupAverage = groupSum / selectedCount;
                double lo = double.PositiveInfinity, hi = double.NegativeInfinity;
                for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                    if (op.Selected[ch])
                    {
                        lo = Math.Min(lo, channels[ch].AverageV);
                        hi = Math.Max(hi, channels[ch].AverageV);
                    }
                double spreadMv = (hi - lo) * 1000.0;
                bool allPairsRmsPass = pairs.Count > 0;
                for (int i = 0; i < pairs.Count; i++)
                {
                    DcPairStats pair = pairs[i];
                    if (pair.Count != count)
                        throw new InvalidDataException("Lỗi đếm số mẫu đồng thời tại cặp CH" +
                            (pair.ChannelA + 1) + "/CH" + (pair.ChannelB + 1));
                    double meanRaw = (double)pair.SumDiffRaw / pair.Count;
                    double meanSquareRaw = pair.SumDiffSquaresRaw / pair.Count;
                    pair.MeanDiffMv = meanRaw * rawToVolt * 1000.0;
                    pair.RmsDiffMv = Math.Sqrt(meanSquareRaw) * rawToVolt * 1000.0;
                    pair.StdDiffMv = Math.Sqrt(Math.Max(0.0, meanSquareRaw - meanRaw * meanRaw)) * rawToVolt * 1000.0;
                    pair.MaxAbsDiffMv = pair.MaxAbsDiffRaw * rawToVolt * 1000.0;
                    pair.VppDiffMv = (pair.MaxDiffRaw - pair.MinDiffRaw) * rawToVolt * 1000.0;
                    pair.MeanPass = Math.Abs(pair.MeanDiffMv) <= op.InterchannelToleranceMv;
                    pair.RmsPass = pair.RmsDiffMv <= op.PairRmsToleranceMv;
                    if (!pair.RmsPass) allPairsRmsPass = false;
                }
                return new DcEvaluation
                {
                    Options = op,
                    Channels = channels,
                    Pairs = pairs.ToArray(),
                    AllPairsRmsPass = allPairsRmsPass,
                    SamplesPerChannel = count,
                    FramesChecked = framesToRead,
                    FirstFrame = firstFrame,
                    LastFrame = lastFrame,
                    MissingSeqBlocks = missing,
                    GroupAverageV = groupAverage,
                    GroupSpreadMv = spreadMv,
                    SelectedCount = selectedCount,
                    InterchannelPass = selectedCount >= 2 && spreadMv <= op.InterchannelToleranceMv
                };
            }
        }

        private void ShowDcEvaluation(DcEvaluation result)
        {
            dgvDcResults.Rows.Clear();
            _dgvDcPairs.Rows.Clear();
            DcOptions op = result.Options;
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
            {
                if (!op.Selected[ch])
                {
                    dgvDcResults.Rows.Add("CH" + (ch + 1), "—", "—", "—", "—", "—", "—", "—", "—", "Không chọn");
                    continue;
                }
                DcChannelStats s = result.Channels[ch];
                double diffMv = (s.AverageV - op.ReferenceVoltage) * 1000.0;
                double relPercent = Math.Abs(op.ReferenceVoltage) > 1e-12
                    ? Math.Abs(diffMv / (op.ReferenceVoltage * 1000.0)) * 100.0
                    : double.NaN;
                string referenceError = op.UseReference ? diffMv.ToString("+0.000;-0.000;0.000", CultureInfo.CurrentCulture) : "—";
                string relativeError = op.UseReference && !double.IsNaN(relPercent)
                    ? relPercent.ToString("F4", CultureInfo.CurrentCulture) : "—";
                string deltaGroup = result.SelectedCount > 1
                    ? ((s.AverageV - result.GroupAverageV) * 1000.0).ToString("+0.000;-0.000;0.000", CultureInfo.CurrentCulture)
                    : "—";
                string verdict = "Chưa đặt chuẩn";
                if (op.UseReference)
                {
                    bool pass = Math.Abs(op.ReferenceVoltage) < 1e-12
                        ? Math.Abs(diffMv) <= op.AbsoluteToleranceMv
                        : relPercent <= op.RelativeTolerancePercent;
                    verdict = pass ? "Đạt (ngưỡng đặt)" : "Vượt ngưỡng";
                }
                int row = dgvDcResults.Rows.Add(
                    "CH" + (ch + 1),
                    s.AverageV.ToString("F6", CultureInfo.CurrentCulture),
                    s.NoiseRmsMv.ToString("F4", CultureInfo.CurrentCulture),
                    s.MinimumV.ToString("F5", CultureInfo.CurrentCulture),
                    s.MaximumV.ToString("F5", CultureInfo.CurrentCulture),
                    s.PeakToPeakMv.ToString("F4", CultureInfo.CurrentCulture),
                    referenceError, relativeError, deltaGroup, verdict);
                if (verdict == "Vượt ngưỡng")
                    dgvDcResults.Rows[row].DefaultCellStyle.ForeColor = Color.DarkRed;
            }

            foreach (DcPairStats p in result.Pairs)
            {
                string verdict = p.MeanPass && p.RmsPass ? "ĐẠT" :
                    (!p.MeanPass && !p.RmsPass ? "Vượt cả 2" :
                    (!p.MeanPass ? "Lệch TB vượt" : "RMS vượt"));
                int pairRow = _dgvDcPairs.Rows.Add(
                    "CH" + (p.ChannelA + 1) + " – CH" + (p.ChannelB + 1),
                    p.MeanDiffMv.ToString("+0.0000;-0.0000;0.0000", CultureInfo.CurrentCulture),
                    p.RmsDiffMv.ToString("F4", CultureInfo.CurrentCulture),
                    p.StdDiffMv.ToString("F4", CultureInfo.CurrentCulture),
                    p.MaxAbsDiffMv.ToString("F4", CultureInfo.CurrentCulture),
                    p.VppDiffMv.ToString("F4", CultureInfo.CurrentCulture), verdict);
                if (!p.MeanPass || !p.RmsPass)
                    _dgvDcPairs.Rows[pairRow].DefaultCellStyle.ForeColor = Color.DarkRed;
            }

            bool binWarning = op.BinLayout != null && op.BinLayout.Warning.Length > 0;
            lblDcSummary.ForeColor = binWarning || result.MissingSeqBlocks > 0
                ? Color.DarkRed : SystemColors.ControlText;
            lblDcSummary.Text = string.Format(CultureInfo.CurrentCulture,
                "{4} | Đã kiểm tra CRC16 {0:N0} khung | {1:N0} mẫu/kênh | {2} kênh chọn | SEQ thiếu {3:N0}",
                result.FramesChecked, result.SamplesPerChannel, result.SelectedCount,
                result.MissingSeqBlocks, binWarning ? "CANH BAO BIN" : "CRC16 OK (vung da doc)");
            if (result.SelectedCount >= 2)
                lblDcDetail.Text = string.Format(CultureInfo.CurrentCulture,
                    "Đồng đều DC: max(mean) - min(mean) = {0:F4} mV (ngưỡng tự đặt {1:F2} mV): {2}. " +
                    "Sai lệch từng CH so với trung bình nhóm ở cột Δ nhóm. " +
                    "RMS hiệu TỪNG MẪU (ngưỡng {3:F2} mV): {4}.",
                    result.GroupSpreadMv, op.InterchannelToleranceMv,
                    result.InterchannelPass ? "ĐẠT" : "VƯỢT NGƯỠNG",
                    op.PairRmsToleranceMv, result.AllPairsRmsPass ? "ĐẠT" : "VƯỢT NGƯỠNG");
            else
                lblDcDetail.Text = "1 kênh được chọn: chỉ có thống kê DC/nhiễu; cần >= 2 kênh cùng nguồn để so sánh sai lệch giữa kênh.";
            if (result.MissingSeqBlocks > 0)
                lblDcDetail.Text += " | CẢNH BÁO: BIN có SEQ thiếu, thời gian thực có thể gián đoạn.";
            if (result.Options.BinLayout != null && result.Options.BinLayout.Warning.Length > 0)
                lblDcDetail.Text += " | " + result.Options.BinLayout.Warning;
            prgDcProgress.Value = 100;
        }

        private static string DcCsvCell(string s)
        {
            if (s == null) return "";
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }

        private void BtnDcExport_Click(object sender, EventArgs e)
        {
            DcEvaluation r = _dcLastResult;
            if (r == null || _dcAnalyzing) return;
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "CSV (*.csv)|*.csv";
                dlg.Title = "Xuất kết quả ĐÁNH GIÁ DC (không phải toàn bộ mẫu RAW)";
                dlg.FileName = "DATN_DanhGiaDC_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                dlg.OverwritePrompt = true;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var writer = new StreamWriter(dlg.FileName, false, new UTF8Encoding(true)))
                    {
                        writer.WriteLine("THONG_SO;GIA_TRI");
                        writer.WriteLine("Nguon_BIN;" + DcCsvCell(r.Options.Path));
                        if (r.Options.BinLayout != null)
                        {
                            writer.WriteLine("BIN_byte_dau_bo_qua;" + r.Options.BinLayout.DataOffset.ToString(CultureInfo.InvariantCulture));
                            writer.WriteLine("BIN_byte_cuoi_bo_qua;" + r.Options.BinLayout.TrailingBytes.ToString(CultureInfo.InvariantCulture));
                            writer.WriteLine("BIN_canh_bao;" + DcCsvCell(r.Options.BinLayout.Warning));
                        }
                        writer.WriteLine("Tan_so_mau_Hz;" + r.Options.SamplingHz.ToString("R", CultureInfo.InvariantCulture));
                        writer.WriteLine("Bat_dau_giay;" + r.Options.StartSec.ToString("R", CultureInfo.InvariantCulture));
                        writer.WriteLine("Do_dai_giay_0_la_het_file;" + r.Options.DurationSec.ToString("R", CultureInfo.InvariantCulture));
                        writer.WriteLine("Khung_da_kiem_CRC;" + r.FramesChecked.ToString(CultureInfo.InvariantCulture));
                        writer.WriteLine("Mau_moi_kenh;" + r.SamplesPerChannel.ToString(CultureInfo.InvariantCulture));
                        writer.WriteLine("SEQ_thieu;" + r.MissingSeqBlocks.ToString(CultureInfo.InvariantCulture));
                        writer.WriteLine("Dung_tham_chieu;" + (r.Options.UseReference ? "Co" : "Khong"));
                        writer.WriteLine("Dien_ap_tham_chieu_V;" + r.Options.ReferenceVoltage.ToString("R", CultureInfo.InvariantCulture));
                        writer.WriteLine("Nguong_sai_so_tuong_doi_pct;" + r.Options.RelativeTolerancePercent.ToString("R", CultureInfo.InvariantCulture));
                        writer.WriteLine("Nguong_sai_so_zero_mV;" + r.Options.AbsoluteToleranceMv.ToString("R", CultureInfo.InvariantCulture));
                        writer.WriteLine("Nguong_sai_lech_giua_kenh_mV;" + r.Options.InterchannelToleranceMv.ToString("R", CultureInfo.InvariantCulture));
                        writer.WriteLine("Nguong_RMS_hieu_tung_mau_mV;" + r.Options.PairRmsToleranceMv.ToString("R", CultureInfo.InvariantCulture));
                        writer.WriteLine("Chenh_lech_max_min_nhom_mV;" + r.GroupSpreadMv.ToString("R", CultureInfo.InvariantCulture));
                        writer.WriteLine();
                        writer.WriteLine("Kenh;Duoc_chon;Trung_binh_V;Nhieu_RMS_mV;Vmin_V;Vmax_V;Vpp_mV;Sai_so_co_dau_mV;Sai_so_tuong_doi_pct;Lech_so_voi_TB_nhom_mV;Danh_gia");
                        for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                        {
                            if (!r.Options.Selected[ch])
                            {
                                writer.WriteLine("CH" + (ch + 1) + ";Khong;;;;;;;;;Khong_duoc_danh_gia");
                                continue;
                            }
                            DcChannelStats s = r.Channels[ch];
                            double diff = (s.AverageV - r.Options.ReferenceVoltage) * 1000.0;
                            string diffText = r.Options.UseReference ? diff.ToString("R", CultureInfo.InvariantCulture) : "";
                            double rel = Math.Abs(r.Options.ReferenceVoltage) > 1e-12
                                ? Math.Abs(diff / (r.Options.ReferenceVoltage * 1000)) * 100 : double.NaN;
                            string relText = r.Options.UseReference && !double.IsNaN(rel)
                                ? rel.ToString("R", CultureInfo.InvariantCulture) : "";
                            string inter = r.SelectedCount >= 2
                                ? ((s.AverageV - r.GroupAverageV) * 1000.0).ToString("R", CultureInfo.InvariantCulture) : "";
                            string status = "Chua_dat_chuan";
                            if (r.Options.UseReference)
                            {
                                bool pass = Math.Abs(r.Options.ReferenceVoltage) < 1e-12
                                    ? Math.Abs(diff) <= r.Options.AbsoluteToleranceMv
                                    : rel <= r.Options.RelativeTolerancePercent;
                                status = pass ? "Dat_nguong_nguoi_dung" : "Vuot_nguong";
                            }
                            writer.WriteLine(string.Join(";", new string[] {
                                "CH" + (ch + 1), "Co", s.AverageV.ToString("R", CultureInfo.InvariantCulture),
                                s.NoiseRmsMv.ToString("R", CultureInfo.InvariantCulture),
                                s.MinimumV.ToString("R", CultureInfo.InvariantCulture),
                                s.MaximumV.ToString("R", CultureInfo.InvariantCulture),
                                s.PeakToPeakMv.ToString("R", CultureInfo.InvariantCulture),
                                diffText, relText, inter, status }));
                        }
                        writer.WriteLine();
                        writer.WriteLine("SO_SANH_TUNG_MAU_CHUNG_NGUON");
                        writer.WriteLine("Kenh_A;Kenh_B;So_mau;Hieu_trung_binh_mV;RMS_hieu_mV;Std_hieu_mV;Max_abs_hieu_mV;Vpp_hieu_mV;Dat_nguong_trung_binh;Dat_nguong_RMS");
                        foreach (DcPairStats p in r.Pairs)
                        {
                            writer.WriteLine(string.Join(";", new string[] {
                                "CH" + (p.ChannelA + 1), "CH" + (p.ChannelB + 1),
                                p.Count.ToString(CultureInfo.InvariantCulture),
                                p.MeanDiffMv.ToString("R", CultureInfo.InvariantCulture),
                                p.RmsDiffMv.ToString("R", CultureInfo.InvariantCulture),
                                p.StdDiffMv.ToString("R", CultureInfo.InvariantCulture),
                                p.MaxAbsDiffMv.ToString("R", CultureInfo.InvariantCulture),
                                p.VppDiffMv.ToString("R", CultureInfo.InvariantCulture),
                                p.MeanPass ? "Dat_nguong_tu_dat" : "Vuot_nguong_tu_dat",
                                p.RmsPass ? "Dat_nguong_tu_dat" : "Vuot_nguong_tu_dat" }));
                        }
                    }
                    MessageBox.Show("Đã xuất kết quả đánh giá DC:\n" + dlg.FileName,
                        "Xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xuất CSV:\n" + ex.Message,
                        "Lỗi ghi báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        // Chỉ liên kết sự kiện, không tạo hay bố trí bất kỳ điều khiển AC nào.
        private void BindAcEvents()
        {
            _acChecks = new CheckBox[] {
                chkAcCH1, chkAcCH2, chkAcCH3, chkAcCH4,
                chkAcCH5, chkAcCH6, chkAcCH7, chkAcCH8
            };
            _acChoose.Click += AcChoose_Click;
            _acAnalyze.Click += AcAnalyze_Click;
            _acCancel.Click += AcCancel_Click;
            _acExport.Click += AcExport_Click;
            _acApplyDelayCorrection.CheckedChanged += (s, e) => InvalidateAcPreviousResult();
            _acEditDelayCorrection.Click += AcEditDelayCorrection_Click;
            foreach (NumericUpDown edit in new NumericUpDown[] {
                _acSampleHz, _acStartSec, _acDurationSec, _acTargetHz,
                _acMinVppMv, _acFreqTol, _acAmpTol, _acPhaseTol
            }) edit.ValueChanged += (s, e) => InvalidateAcPreviousResult();
            _acAutoFrequency.CheckedChanged += (s, e) =>
            {
                InvalidateAcPreviousResult();
                UpdateAcControls();
            };
            _acAutoReference.CheckedChanged += AcAutoReference_CheckedChanged;
            _acReference.SelectedIndexChanged += AcReference_SelectedIndexChanged;
            foreach (CheckBox edit in _acChecks)
                edit.CheckedChanged += (s, e) => InvalidateAcPreviousResult();
            UpdateAcControls();
        }

        private void InvalidateAcPreviousResult()
        {
            if (_acAnalyzing || _acLastResult == null) return;
            _acLastResult = null;
            _acChannelGrid.Rows.Clear();
            _acPairGrid.Rows.Clear();
            _acProgress.Value = 0;
            _acStatus.Text = "Đã đổi điều kiện thử. Nhấn PHÂN TÍCH AC để tính lại.";
            _acDetail.Text = "Không được xuất kết quả cũ với điều kiện phân tích mới.";
            UpdateAcControls();
        }

        private void UpdateAcControls()
        {
            if (_acChoose == null) return;
            bool editable = !_acAnalyzing;
            _acChoose.Enabled = editable;
            _acAnalyze.Enabled = editable;
            _acCancel.Enabled = !editable;
            _acExport.Enabled = editable && _acLastResult != null;
            foreach (var control in new Control[] { _acSampleHz, _acStartSec, _acDurationSec,
                _acMinVppMv, _acFreqTol, _acAmpTol, _acPhaseTol })
                control.Enabled = editable;
            _acAutoFrequency.Enabled = editable;
            _acAutoReference.Enabled = editable;
            _acTargetHz.Enabled = editable && !_acAutoFrequency.Checked;
            _acReference.Enabled = editable && !_acAutoReference.Checked;
            foreach (CheckBox c in _acChecks) c.Enabled = editable;
            if (_acApplyDelayCorrection != null) _acApplyDelayCorrection.Enabled = editable;
            if (_acEditDelayCorrection != null) _acEditDelayCorrection.Enabled = editable;
        }

        // Select another valid reference from cached RAW samples (no BIN reread).
        private void AcReference_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_acChangingReferenceUi || _acAnalyzing || _acAutoReference.Checked) return;
            if (_acLastResult == null) return;
            int selected = _acReference.SelectedIndex;
            int previous = _acLastResult.Options.ReferenceChannel;
            try
            {
                SetAcReference(_acLastResult, selected, CancellationToken.None);
                ShowAcEvaluation(_acLastResult);
            }
            catch (Exception ex)
            {
                _acChangingReferenceUi = true;
                try { if (previous >= 0) _acReference.SelectedIndex = previous; }
                finally { _acChangingReferenceUi = false; }
                _acDetail.Text = "Không thể đổi CH chuẩn: " + ex.Message;
            }
        }

        private void AcAutoReference_CheckedChanged(object sender, EventArgs e)
        {
            if (_acAnalyzing) return;
            if (_acLastResult != null)
            {
                if (_acAutoReference.Checked)
                {
                    _acLastResult.Options.AutoReference = true;
                    int reference = ChooseAcReference(_acLastResult);
                    if (reference >= 0)
                    {
                        SetAcReference(_acLastResult, reference, CancellationToken.None);
                        _acChangingReferenceUi = true;
                        try { _acReference.SelectedIndex = reference; }
                        finally { _acChangingReferenceUi = false; }
                    }
                    ShowAcEvaluation(_acLastResult);
                }
                else
                {
                    _acLastResult.Options.AutoReference = false;
                }
            }
            UpdateAcControls();
        }

        // nhap he so bu theo CH2. Khong tac dong data RAW, ADC, BIN.
        private void AcEditDelayCorrection_Click(object sender, EventArgs e)
        {
            if (_acAnalyzing) return;
            using (var dialog = new Form())
            {
                dialog.Text = "TN5 – Hệ số trễ biểu kiến so với CH2";
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;
                dialog.ClientSize = new Size(480, 420);
                var panel = new TableLayoutPanel {
                    Dock = DockStyle.Fill, ColumnCount = 2, RowCount = CHANNEL_COUNT + 2,
                    Padding = new Padding(14), AutoSize = false
                };
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
                panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
                var note = new Label {
                    Text = "Hệ số tham khảo TN1.2 (~1 kHz), đơn vị ns. " +
                        "CH2 cố định bằng 0. Chỉ dùng để bù thử kết quả phân tích AC.",
                    AutoSize = false, Dock = DockStyle.Fill
                };
                panel.Controls.Add(note, 0, 0);
                panel.SetColumnSpan(note, 2);
                var edits = new NumericUpDown[CHANNEL_COUNT];
                for (int i = 0; i < CHANNEL_COUNT; i++)
                {
                    panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 33));
                    var label = new Label { Text = "CH" + (i + 1) + (i == 1 ? " (chuẩn)" : ""),
                        Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
                    edits[i] = AcNumber((decimal)_acCalibrationDelayNs[i],
                        -100000m, 100000m, 3, 0.1m, 142);
                    edits[i].Enabled = i != 1;
                    panel.Controls.Add(label, 0, i + 1);
                    panel.Controls.Add(edits[i], 1, i + 1);
                }
                panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
                var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft,
                    Dock = DockStyle.Fill };
                var ok = new Button { Text = "Áp dụng", DialogResult = DialogResult.OK, Width = 94 };
                var cancel = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, Width = 78 };
                buttons.Controls.Add(ok);
                buttons.Controls.Add(cancel);
                panel.Controls.Add(buttons, 0, CHANNEL_COUNT + 1);
                panel.SetColumnSpan(buttons, 2);
                dialog.Controls.Add(panel);
                dialog.AcceptButton = ok;
                dialog.CancelButton = cancel;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                for (int i = 0; i < CHANNEL_COUNT; i++)
                    _acCalibrationDelayNs[i] = i == 1 ? 0.0 : (double)edits[i].Value;
                InvalidateAcPreviousResult();
            }
        }

        // Tre bieu kien cua kenh - tre bieu kien cua CH chuan, doi ns -> us.
        private static double AcCorrectionUs(AcOptions o, int channel)
        {
            return (o.CalibrationDelayNs[channel] -
                o.CalibrationDelayNs[o.ReferenceChannel]) / 1000.0;
        }

        private void AcChoose_Click(object sender, EventArgs e)
        {
            if (_acAnalyzing) return;
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "DATN RAW BIN (*.bin)|*.bin|Tất cả (*.*)|*.*";
                dialog.Title = "Chọn file BIN đã dừng ghi để đánh giá AC";
                string oldPath = _acPath.Text;
                if (File.Exists(oldPath)) dialog.FileName = oldPath;
                else if (File.Exists(txtDcPath.Text)) dialog.FileName = txtDcPath.Text;
                else if (!string.IsNullOrEmpty(_replayPath) && File.Exists(_replayPath))
                    dialog.FileName = _replayPath;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                _acPath.Text = dialog.FileName;
                _acLastResult = null;
                _acChannelGrid.Rows.Clear();
                _acPairGrid.Rows.Clear();
                _acProgress.Value = 0;
                _acStatus.Text = "Đã chọn BIN: " + Path.GetFileName(dialog.FileName);
                _acDetail.Text = "Chế độ tự động: phần mềm nhận diện f trên từng kênh, chọn nhóm và kênh chuẩn hợp lệ.";
                UpdateAcControls();
            }
        }

        private AcOptions ReadAcOptions()
        {
            string path = _acPath.Text.Trim();
            if (!File.Exists(path)) throw new FileNotFoundException("Chưa chọn file BIN hợp lệ.", path);
            if (_recording || (_recordWriterTask != null && !_recordWriterTask.IsCompleted))
                throw new InvalidOperationException("Dừng ghi PC, chờ file đóng rồi mới phân tích AC.");
            if (_dcAnalyzing || _csvExporting)
                throw new InvalidOperationException("Chờ hoàn tất phân tích DC/xuất CSV đang chạy.");
            DiagnosticFrame diag;
            lock (_rxLock) diag = _latestDiagnostic;
            if (_serialPort != null && diag != null && diag.SamplingState != 0U)
                throw new InvalidOperationException("Hãy STOP thu ADC trước khi phân tích AC.");
            int refCh = _acReference.SelectedIndex;
            if (refCh < 0 || refCh >= CHANNEL_COUNT) throw new InvalidOperationException("Chưa chọn CH chuẩn.");
            bool[] selected = new bool[CHANNEL_COUNT];
            int total = 0;
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
            {
                selected[ch] = _acChecks[ch].Checked;
                if (selected[ch]) total++;
            }
            if (total < 1 || (!_acAutoReference.Checked && !selected[refCh]))
                throw new InvalidOperationException("Chọn ít nhất một kênh; ở chế độ CH chuẩn thủ công phải tích chọn kênh chuẩn.");
            double fs = (double)_acSampleHz.Value;
            double target = (double)_acTargetHz.Value;
            if (!_acAutoFrequency.Checked && target >= fs / 2.0)
                throw new InvalidOperationException("f đặt phải thấp hơn Fs/2 (giới hạn Nyquist). Khuyên dùng không quá Fs/6.");
            if ((double)_acDurationSec.Value * fs > AC_MAX_SAMPLES)
                throw new InvalidOperationException("Giới hạn 300.000 mẫu/kênh mỗi lượt. Hãy giảm thời lượng để không tốn quá nhiều RAM.");
            return new AcOptions
            {
                Path = path, Fs = fs,
                StartSec = (double)_acStartSec.Value,
                DurationSec = (double)_acDurationSec.Value,
                TargetHz = target,
                AutoFrequency = _acAutoFrequency.Checked,
                AutoReference = _acAutoReference.Checked,
                ReferenceChannel = refCh,
                MinVppMv = (double)_acMinVppMv.Value,
                FrequencyTolerancePct = (double)_acFreqTol.Value,
                AmplitudeTolerancePct = (double)_acAmpTol.Value,
                PhaseToleranceDeg = (double)_acPhaseTol.Value,
                Selected = selected,
                ApplyDelayCorrection = _acApplyDelayCorrection.Checked,
                CalibrationDelayNs = (double[])_acCalibrationDelayNs.Clone()
            };
        }

        private async void AcAnalyze_Click(object sender, EventArgs e)
        {
            if (_acAnalyzing) return;
            AcOptions op;
            try
            {
                op = ReadAcOptions();
                op.Layout = DetectDcBinLayout(op.Path);
            }
            catch (Exception ex)
            {
                _acStatus.Text = "Không thể bắt đầu phân tích AC.";
                _acStatus.ForeColor = Color.DarkRed;
                _acDetail.Text = ex.Message;
                MessageBox.Show(this, ex.Message, "CẢNH BÁO: lỗi CRC16 / BIN",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (op.Layout.Warning.Length > 0)
            {
                DialogResult agree = MessageBox.Show(this,
                    op.Layout.Warning +
                    "\n\nChi phan tich cac khung duoc xac thuc. Ban co muon tiep tuc?",
                    "CANH BAO: file BIN khong nguyen ven", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (agree != DialogResult.Yes) return;
            }

            _acAnalyzing = true;
            _acLastResult = null;
            _acStatus.ForeColor = SystemColors.ControlText;
            _acCts = new CancellationTokenSource();
            _acChannelGrid.Rows.Clear();
            _acPairGrid.Rows.Clear();
            _acProgress.Value = 0;
            _acStatus.Text = "Đang kiểm tra CRC16, SEQ và đọc mẫu...";
            _acDetail.Text = "Dữ liệu nguồn chỉ được mở READ-ONLY, không thay đổi file BIN.";
            UpdateAcControls();
            CancellationToken token = _acCts.Token;
            var progress = new Progress<int>(value =>
            {
                if (!IsDisposed && _acAnalyzing)
                    _acProgress.Value = Math.Max(0, Math.Min(100, value));
            });
            try
            {
                AcEvaluation result = await Task.Run(() => EvaluateAcBin(op, progress, token));
                if (IsDisposed) return;
                _acLastResult = result;
                if (result.Options.ReferenceChannel >= 0)
                {
                    _acChangingReferenceUi = true;
                    try { _acReference.SelectedIndex = result.Options.ReferenceChannel; }
                    finally { _acChangingReferenceUi = false; }
                }
                ShowAcEvaluation(result);
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed) _acStatus.Text = "Đã hủy, không sử dụng kết quả phân tích dở dang.";
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    _acStatus.Text = "KHONG DAT: file BIN co loi, khong dua ra ket luan AC.";
                    _acStatus.ForeColor = Color.DarkRed;
                    _acDetail.Text = ex.Message;
                    MessageBox.Show(ex.Message, "Lỗi đánh giá AC", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _acAnalyzing = false;
                if (_acCts != null) _acCts.Dispose();
                _acCts = null;
                if (!IsDisposed) UpdateAcControls();
            }
        }

        private void AcCancel_Click(object sender, EventArgs e)
        {
            if (_acCts != null)
            {
                _acCts.Cancel();
                _acCancel.Enabled = false;
                _acStatus.Text = "Đang hủy phân tích AC...";
            }
        }

        private static void ReadAcFrame(FileStream fs, byte[] frame, long frameNo, AcOptions op)
        {
            int got = 0;
            while (got < FRAME_SIZE)
            {
                int n = fs.Read(frame, got, FRAME_SIZE - got);
                if (n <= 0) throw new EndOfStreamException("BIN kết thúc giữa khung " + frameNo);
                got += n;
            }
            if (frame[0] != HEADER_1 || frame[1] != HEADER_2 || frame[2] != RAW_FRAME_TYPE ||
                frame[7] != 0 || frame[8] != 1 || frame[9] != CHANNEL_COUNT)
                throw new InvalidDataException("Header sai tại khung " + frameNo + ". File không được dùng để đánh giá AC.");
            ushort crc = (ushort)(frame[FRAME_SIZE - 2] | (frame[FRAME_SIZE - 1] << 8));
            if (DcFastCrc(frame) != crc)
                throw new InvalidDataException("CRC16 sai tại khung " + frameNo + ". Không được bỏ qua CRC.");
        }

        private static double Median(List<double> values)
        {
            if (values.Count == 0) return double.NaN;
            values.Sort();
            int n = values.Count;
            return n % 2 != 0 ? values[n / 2] : (values[n / 2 - 1] + values[n / 2]) * 0.5;
        }

        // Tan so theo chu ky cat qua muc trung binh voi tre Schmitt 5% Vpp:
        // dung cac chu ky lap lai, khong nhan mot dinh nhieu le la tin hieu AC.
        private static double EstimateAcFrequency(short[] x, double mean, double min, double max,
                                                  double samplingHz, double targetHz)
        {
            double span = max - min;
            if (span <= 0) return double.NaN;
            double low = mean - span * 0.05;
            bool armed = false;
            var crossings = new List<double>();
            double minPeriodSamples = targetHz > 0.0
                ? samplingHz / (targetHz * 1.5) : 4.0;
            for (int i = 1; i < x.Length; i++)
            {
                if (x[i - 1] <= low) armed = true;
                if (!armed || x[i - 1] >= mean || x[i] < mean || x[i] == x[i - 1]) continue;
                double t = (i - 1) + (mean - x[i - 1]) / (x[i] - x[i - 1]);
                if (crossings.Count == 0 || t - crossings[crossings.Count - 1] >= minPeriodSamples)
                {
                    crossings.Add(t);
                    armed = false;
                }
            }
            if (crossings.Count < 6) return double.NaN;
            var intervals = new List<double>(crossings.Count - 1);
            for (int i = 1; i < crossings.Count; i++) intervals.Add(crossings[i] - crossings[i - 1]);
            double median = Median(new List<double>(intervals));
            if (!(median > 2.0)) return double.NaN;
            double sum = 0, sum2 = 0;
            int good = 0;
            for (int i = 0; i < intervals.Count; i++)
            {
                if (Math.Abs(intervals[i] - median) > median * 0.15) continue;
                double v = intervals[i];
                sum += v; sum2 += v * v; good++;
            }
            if (good < 5 || good < intervals.Count * 0.8) return double.NaN;
            double period = sum / good;
            double cv = Math.Sqrt(Math.Max(0, sum2 / good - period * period)) / period;
            if (cv > 0.12) return double.NaN;
            return samplingHz / period;
        }

        private static double EstimateAcFrequencyAuto(short[] x, double mean, double min,
            double max, double samplingHz)
        {
            // Prefer stable full-window Schmitt crossings: much more accurate than one FFT bin.
            double crossingHz = EstimateAcFrequency(x, mean, min, max, samplingHz, 0.0);
            if (!double.IsNaN(crossingHz) && crossingHz > 0.0 &&
                crossingHz <= samplingHz / 4.0)
                return crossingHz;

            // Fallback: 16k-point Hann FFT, dominant periodic component. The quality
            // gate (A1/RMS) below rejects noise and spectra with no clear fundamental.
            int n = 1;
            while (n * 2 <= x.Length && n < 16384) n *= 2;
            if (n < 2048) return double.NaN;
            double[] re = new double[n];
            double[] im = new double[n];
            for (int i = 0; i < n; i++)
                re[i] = (x[i] - mean) * (0.5 - 0.5 * Math.Cos(2.0 * Math.PI * i / (n - 1)));
            for (int i = 1, j = 0; i < n; i++)
            {
                int bit = n >> 1;
                for (; (j & bit) != 0; bit >>= 1) j ^= bit;
                j ^= bit;
                if (i >= j) continue;
                double r = re[i]; re[i] = re[j]; re[j] = r;
                double v = im[i]; im[i] = im[j]; im[j] = v;
            }
            for (int len = 2; len <= n; len <<= 1)
            {
                double angle = -2.0 * Math.PI / len;
                double wlenRe = Math.Cos(angle), wlenIm = Math.Sin(angle);
                for (int i = 0; i < n; i += len)
                {
                    double wRe = 1.0, wIm = 0.0;
                    for (int j = 0; j < len / 2; j++)
                    {
                        int a = i + j, b = a + len / 2;
                        double uRe = re[a], uIm = im[a];
                        double vRe = re[b] * wRe - im[b] * wIm;
                        double vIm = re[b] * wIm + im[b] * wRe;
                        re[a] = uRe + vRe; im[a] = uIm + vIm;
                        re[b] = uRe - vRe; im[b] = uIm - vIm;
                        double nextRe = wRe * wlenRe - wIm * wlenIm;
                        wIm = wRe * wlenIm + wIm * wlenRe;
                        wRe = nextRe;
                    }
                }
            }
            int minBin = Math.Max(3, (int)Math.Ceiling(5.0 * n / samplingHz));
            int maxBin = Math.Min(n / 4, n / 2 - 2); // avoid alias-prone >= Fs/4
            int bestBin = -1;
            double bestPower = 0.0;
            for (int k = minBin; k <= maxBin; k++)
            {
                double power = re[k] * re[k] + im[k] * im[k];
                if (power > bestPower) { bestPower = power; bestBin = k; }
            }
            if (bestBin < 1 || bestPower <= 0) return double.NaN;
            double p0 = Math.Log(1.0 + re[bestBin - 1] * re[bestBin - 1] + im[bestBin - 1] * im[bestBin - 1]);
            double p1 = Math.Log(1.0 + bestPower);
            double p2 = Math.Log(1.0 + re[bestBin + 1] * re[bestBin + 1] + im[bestBin + 1] * im[bestBin + 1]);
            double denom = p0 - 2.0 * p1 + p2;
            double offset = Math.Abs(denom) > 1e-9 ? 0.5 * (p0 - p2) / denom : 0.0;
            offset = Math.Max(-0.5, Math.Min(0.5, offset));
            return (bestBin + offset) * samplingHz / n;
        }

        // Least-squares projection onto a single known frequency; no per-sample trig.
        private static void ProjectAcFundamental(short[] x, int first, int length,
            double meanV, double samplingHz, double freqHz, out double peakV, out double phaseRad)
        {
            const double rawToV = ADC_RANGE / 32768.0;
            double step = 2.0 * Math.PI * freqHz / samplingHz;
            double cosStep = Math.Cos(step), sinStep = Math.Sin(step);
            double cosValue = 1.0, sinValue = 0.0;
            double re = 0.0, im = 0.0;
            for (int i = 0; i < length; i++)
            {
                if ((i & 4095) == 0)
                {
                    double theta = step * i;
                    cosValue = Math.Cos(theta);
                    sinValue = Math.Sin(theta);
                }
                double centered = x[first + i] * rawToV - meanV;
                re += centered * cosValue;
                im += centered * sinValue;
                double nextCos = cosValue * cosStep - sinValue * sinStep;
                double nextSin = sinValue * cosStep + cosValue * sinStep;
                cosValue = nextCos;
                sinValue = nextSin;
            }
            peakV = 2.0 * Math.Sqrt(re * re + im * im) / length;
            phaseRad = Math.Atan2(-im, re);
        }

        private static bool SameAcGroup(AcEvaluation result, int channel, int reference)
        {
            AcChannelStats a = result.Channels[channel];
            AcChannelStats b = result.Channels[reference];
            if (!a.Selected || !b.Selected || !a.HasPeriodicSignal || !b.HasPeriodicSignal ||
                !a.FrequencyPass || !b.FrequencyPass) return false;
            // Strict group membership even if user sets a very large target tolerance.
            double tolerance = Math.Min(2.0, result.Options.FrequencyTolerancePct);
            return Math.Abs(a.FreqHz - b.FreqHz) / b.FreqHz * 100.0 <= tolerance;
        }

        private static int ChooseAcReference(AcEvaluation result)
        {
            int best = -1, bestGroupSize = -1;
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
            {
                AcChannelStats s = result.Channels[ch];
                if (!s.Selected || !s.HasPeriodicSignal || !s.FrequencyPass) continue;
                int groupSize = 0;
                for (int k = 0; k < CHANNEL_COUNT; k++)
                    if (SameAcGroup(result, k, ch)) groupSize++;
                // Largest matching frequency group; tie => lowest numbered channel.
                if (groupSize > bestGroupSize) { best = ch; bestGroupSize = groupSize; }
            }
            return best;
        }

        private static void SetAcReference(AcEvaluation result, int reference, CancellationToken token)
        {
            if (reference < 0 || reference >= CHANNEL_COUNT ||
                !result.Channels[reference].Selected ||
                !result.Channels[reference].HasPeriodicSignal ||
                !result.Channels[reference].FrequencyPass)
                throw new InvalidOperationException("Kênh được chọn không có tín hiệu tuần hoàn hợp lệ. Hãy chọn kênh có f đo được.");
            AcOptions op = result.Options;
            double commonHz = result.Channels[reference].FreqHz;
            double[] phases = new double[CHANNEL_COUNT];
            double[] peaks = new double[CHANNEL_COUNT];
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
            {
                token.ThrowIfCancellationRequested();
                AcChannelStats st = result.Channels[ch];
                st.SameReferenceFrequency = SameAcGroup(result, ch, reference);
                st.RelativePhaseDeg = double.NaN;
                if (!st.SameReferenceFrequency) continue;
                ProjectAcFundamental(result.Samples[ch], 0, result.Samples[ch].Length,
                    st.MeanV, op.Fs, commonHz, out peaks[ch], out phases[ch]);
            }
            double refPhase = phases[reference];
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
            {
                AcChannelStats st = result.Channels[ch];
                if (st.SameReferenceFrequency)
                    st.RelativePhaseDeg = ch == reference ? 0.0 :
                        WrapAcDegrees((phases[ch] - refPhase) * 180.0 / Math.PI);
            }
            var pairs = new List<AcPairStats>();
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
            {
                if (!op.Selected[ch] || ch == reference) continue;
                AcChannelStats st = result.Channels[ch];
                var pair = new AcPairStats { Reference = reference, Channel = ch };
                pair.Valid = st.SameReferenceFrequency;
                if (pair.Valid)
                {
                    pair.ReferencePeakV = peaks[reference];
                    pair.ChannelPeakV = peaks[ch];
                    if (pair.ReferencePeakV <= 1e-12) { pair.Valid = false; pair.Reason = "A1 chuẩn quá nhỏ"; }
                    else
                    {
                        pair.AmplitudeDifferencePct = (pair.ChannelPeakV - pair.ReferencePeakV) /
                            pair.ReferencePeakV * 100.0;
                        pair.PhaseDifferenceDeg = st.RelativePhaseDeg;
                        pair.DelayUs = -pair.PhaseDifferenceDeg / (360.0 * commonHz) * 1000000.0;
                        pair.Pass = Math.Abs(pair.AmplitudeDifferencePct) <= op.AmplitudeTolerancePct &&
                            Math.Abs(pair.PhaseDifferenceDeg) <= op.PhaseToleranceDeg;
                        pair.Reason = pair.Pass ? "ĐẠT (ngưỡng đặt)" : "Vượt ngưỡng";
                    }
                }
                else if (st.HasPeriodicSignal && st.FrequencyPass)
                    pair.Reason = "Khác nhóm tần số – không so pha";
                else pair.Reason = "Kênh không có tín hiệu AC hợp lệ";
                pairs.Add(pair);
            }
            op.ReferenceChannel = reference;
            result.CommonFrequencyHz = commonHz;
            result.Pairs = pairs.ToArray();
        }

        private static double WrapAcDegrees(double value)
        {
            while (value > 180) value -= 360;
            while (value <= -180) value += 360;
            return value;
        }

        private static AcEvaluation EvaluateAcBin(AcOptions op, IProgress<int> progress, CancellationToken token)
        {
            // File BIN remains READ-ONLY; read at most 300k samples per selected channel.
            DcBinLayout layout = op.Layout;
            long total = layout.FrameCount * SAMPLES_PER_CHANNEL;
            long firstSample = checked((long)Math.Round(op.StartSec * op.Fs, MidpointRounding.AwayFromZero));
            long nRequested = checked((long)Math.Round(op.DurationSec * op.Fs, MidpointRounding.AwayFromZero));
            if (firstSample < 0 || firstSample >= total)
                throw new InvalidOperationException("Bắt đầu nằm ngoài file BIN.");
            long countLong = Math.Min(nRequested, total - firstSample);
            if (countLong < 100 || countLong > AC_MAX_SAMPLES)
                throw new InvalidOperationException("Cần 100 đến 300.000 mẫu/kênh trong khoảng AC được chọn.");
            int nSamples = (int)countLong;
            short[][] data = new short[CHANNEL_COUNT][];
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                if (op.Selected[ch]) data[ch] = new short[nSamples];
            long firstFrame = firstSample / SAMPLES_PER_CHANNEL;
            long lastFrame = (firstSample + countLong - 1) / SAMPLES_PER_CHANNEL;
            long framesTotal = lastFrame - firstFrame + 1;
            using (FileStream fs = new FileStream(op.Path, FileMode.Open, FileAccess.Read,
                FileShare.Read, 128 * 1024, FileOptions.SequentialScan))
            {
                if (fs.Length != layout.FileLength)
                    throw new InvalidDataException("Kích thước BIN thay đổi sau lúc chọn file. Hãy dừng ghi và thử lại.");
                fs.Seek(checked(layout.DataOffset + firstFrame * FRAME_SIZE), SeekOrigin.Begin);
                var frame = new byte[FRAME_SIZE];
                bool hasSeq = false;
                uint prevSeq = 0;
                int progressValue = -1;
                for (long frameNo = firstFrame; frameNo <= lastFrame; frameNo++)
                {
                    token.ThrowIfCancellationRequested();
                    ReadAcFrame(fs, frame, frameNo, op);
                    uint seq = ReadU32LE(frame, 3);
                    if (hasSeq && unchecked(seq - prevSeq) != 1U)
                        throw new InvalidDataException("SEQ đứt quãng tại khung " + frameNo +
                            ". Không thể tính pha khi trục thời gian không liên tục.");
                    hasSeq = true;
                    prevSeq = seq;
                    long frameSample0 = frameNo * SAMPLES_PER_CHANNEL;
                    int from = (int)Math.Max(0L, firstSample - frameSample0);
                    int to = (int)Math.Min((long)SAMPLES_PER_CHANNEL, firstSample + countLong - frameSample0);
                    for (int si = from; si < to; si++)
                    {
                        int dest = checked((int)(frameSample0 + si - firstSample));
                        int rawBase = FRAME_HEADER_SIZE + si * CHANNEL_COUNT * 2;
                        for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                        {
                            if (!op.Selected[ch]) continue;
                            int pos = rawBase + ch * 2;
                            data[ch][dest] = unchecked((short)(frame[pos] | (frame[pos + 1] << 8)));
                        }
                    }
                    int pct = (int)((frameNo - firstFrame + 1) * 65 / framesTotal);
                    if (pct != progressValue) { progressValue = pct; progress.Report(pct); }
                }
            }
            const double rawToV = ADC_RANGE / 32768.0;
            var stats = new AcChannelStats[CHANNEL_COUNT];
            for (int ch = 0; ch < CHANNEL_COUNT; ch++) stats[ch] = new AcChannelStats();
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
            {
                token.ThrowIfCancellationRequested();
                if (!op.Selected[ch]) continue;
                short[] x = data[ch];
                double sum = 0.0, sumSq = 0.0;
                short mn = short.MaxValue, mx = short.MinValue;
                for (int i = 0; i < x.Length; i++)
                {
                    int v = x[i]; sum += v; sumSq += (double)v * v;
                    if (v < mn) mn = (short)v;
                    if (v > mx) mx = (short)v;
                }
                double meanRaw = sum / x.Length;
                double rmsRaw = Math.Sqrt(Math.Max(0.0, sumSq / x.Length - meanRaw * meanRaw));
                AcChannelStats st = stats[ch];
                st.Selected = true;
                st.MeanV = meanRaw * rawToV;
                st.AcRmsV = rmsRaw * rawToV;
                st.VppV = (mx - mn) * rawToV;
                st.RelativePhaseDeg = double.NaN;
                if (st.VppV * 1000.0 < op.MinVppMv)
                {
                    st.Reason = "Gần DC / tín hiệu quá nhỏ";
                    progress.Report(65 + (ch + 1) * 3);
                    continue;
                }
                double freq = op.AutoFrequency
                    ? EstimateAcFrequencyAuto(x, meanRaw, mn, mx, op.Fs)
                    : EstimateAcFrequency(x, meanRaw, mn, mx, op.Fs, op.TargetHz);
                if (double.IsNaN(freq) || freq <= 0.0 || freq >= op.Fs / 2.0)
                {
                    st.Reason = "Không nhận dạng được chu kỳ";
                    progress.Report(65 + (ch + 1) * 3);
                    continue;
                }
                st.FreqHz = freq;
                st.FrequencyPass = op.AutoFrequency ||
                    Math.Abs(freq - op.TargetHz) / op.TargetHz * 100.0 <= op.FrequencyTolerancePct;
                double peak, phase;
                ProjectAcFundamental(x, 0, nSamples, st.MeanV, op.Fs, freq, out peak, out phase);
                st.FundamentalPeakV = peak;
                st.PhaseRad = phase;
                st.FundamentalRatio = st.AcRmsV > 1e-10
                    ? (peak / Math.Sqrt(2.0)) / st.AcRmsV : 0.0;
                st.HasPeriodicSignal = st.FundamentalRatio >= 0.65;
                if (!st.HasPeriodicSignal) st.Reason = "Thành phần tuần hoàn không đủ rõ";
                else if (!st.FrequencyPass) st.Reason = "Tần số vượt ngưỡng f đặt";
                else st.Reason = op.AutoFrequency ? "Đã nhận dạng tự động" : "Có sóng AC";
                progress.Report(65 + (ch + 1) * 3);
            }
            var result = new AcEvaluation { Options = op, Channels = stats,
                Pairs = new AcPairStats[0], Samples = data, FramesChecked = framesTotal,
                SamplesPerChannel = nSamples, CommonFrequencyHz = double.NaN };
            int reference = op.AutoReference ? ChooseAcReference(result) : op.ReferenceChannel;
            if (reference >= 0 && stats[reference].HasPeriodicSignal && stats[reference].FrequencyPass)
                SetAcReference(result, reference, token);
            else if (!op.AutoReference)
                throw new InvalidOperationException("Kênh tham chiếu thủ công không có tín hiệu AC hợp lệ. " +
                    stats[reference].Reason + ". Hãy bật 'Tự chọn CH chuẩn' hoặc chọn kênh khác.");
            else op.ReferenceChannel = -1; // no valid channels; display each channel reason.
            progress.Report(100);
            return result;
        }

        private static string AcValue(double value, string format)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return "—";
            return value.ToString(format, CultureInfo.CurrentCulture);
        }

        private void ShowAcEvaluation(AcEvaluation result)
        {
            _acChannelGrid.Rows.Clear();
            _acPairGrid.Rows.Clear();
            // Dong thoi hien phan bua va phan goc de doi chieu, khong ghi de gia tri goc.
            _acPairGrid.Columns[7].Visible = result.Options.ApplyDelayCorrection;
            _acPairGrid.Columns[8].Visible = result.Options.ApplyDelayCorrection;
            for (int ch = 0; ch < CHANNEL_COUNT; ch++)
            {
                AcChannelStats s = result.Channels[ch];
                if (!s.Selected)
                {
                    _acChannelGrid.Rows.Add("CH" + (ch + 1), "—", "—", "—", "—", "—", "—", "—", "Không chọn");
                    continue;
                }
                int row = _acChannelGrid.Rows.Add("CH" + (ch + 1),
                    AcValue(s.MeanV, "F6"), AcValue(s.AcRmsV, "F6"), AcValue(s.VppV, "F6"),
                    s.FreqHz > 0 ? AcValue(s.FreqHz, "F3") : "—",
                    AcValue(s.FundamentalPeakV, "F6"),
                    AcValue(s.FundamentalRatio * 100, "F2"),
                    s.SameReferenceFrequency ? AcValue(s.RelativePhaseDeg, "+0.000;-0.000;0.000") : "—",
                    s.Reason);
                if (!s.HasPeriodicSignal || !s.FrequencyPass)
                    _acChannelGrid.Rows[row].DefaultCellStyle.ForeColor = Color.DarkRed;
                else if (!s.SameReferenceFrequency)
                    _acChannelGrid.Rows[row].DefaultCellStyle.ForeColor = Color.DarkOrange;
            }
            foreach (AcPairStats p in result.Pairs)
            {
                AcChannelStats a = result.Channels[p.Reference];
                AcChannelStats b = result.Channels[p.Channel];
                string phaseAfter = "—", delayAfter = "—";
                if (p.Valid && result.Options.ApplyDelayCorrection)
                {
                    double correctionUs = AcCorrectionUs(result.Options, p.Channel);
                    double correctedPhase = WrapAcDegrees(p.PhaseDifferenceDeg +
                        360.0 * result.CommonFrequencyHz * correctionUs / 1000000.0);
                    double correctedDelay = p.DelayUs - correctionUs;
                    phaseAfter = AcValue(correctedPhase, "+0.000;-0.000;0.000");
                    delayAfter = AcValue(correctedDelay, "+0.000;-0.000;0.000");
                }
                int row = _acPairGrid.Rows.Add("CH" + (p.Reference + 1) + "–CH" + (p.Channel + 1),
                    p.Valid ? AcValue(p.ReferencePeakV, "F6") : "—",
                    p.Valid ? AcValue(p.ChannelPeakV, "F6") : "—",
                    p.Valid ? AcValue(p.AmplitudeDifferencePct, "+0.000;-0.000;0.000") : "—",
                    p.Valid ? AcValue(p.PhaseDifferenceDeg, "+0.000;-0.000;0.000") : "—",
                    p.Valid ? AcValue(p.DelayUs, "+0.000;-0.000;0.000") : "—", p.Reason,
                    phaseAfter, delayAfter);
                if (!p.Valid || !p.Pass)
                    _acPairGrid.Rows[row].DefaultCellStyle.ForeColor = Color.DarkRed;
                else _acPairGrid.Rows[row].DefaultCellStyle.ForeColor = Color.DarkGreen;
            }
            _acProgress.Value = 100;
            bool binWarning = result.Options.Layout.Warning.Length > 0;
            _acStatus.ForeColor = binWarning ? Color.DarkRed :
                (result.Options.ReferenceChannel < 0 ? Color.DarkOrange : SystemColors.ControlText);
            string referenceText = result.Options.ReferenceChannel >= 0
                ? "CH" + (result.Options.ReferenceChannel + 1) + " / " +
                  result.CommonFrequencyHz.ToString("F3", CultureInfo.CurrentCulture) + " Hz"
                : "không tìm thấy tín hiệu AC tin cậy";
            _acStatus.Text = string.Format(CultureInfo.CurrentCulture,
                "{0} | CRC16 {1:N0} khung | {2:N0} mẫu/kênh | CH chuẩn: {3} | SEQ liên tục",
                binWarning ? "CẢNH BÁO BIN" : "CRC16 OK (vùng đã đọc)",
                result.FramesChecked, result.SamplesPerChannel, referenceText);
            int validPairs = 0;
            foreach (AcPairStats pair in result.Pairs) if (pair.Valid) validPairs++;
            _acDetail.Text = (result.Options.AutoFrequency ? "f tự tìm trên từng kênh. " : "f đặt thủ công. ") +
                "Có " + validPairs + " cặp cùng nhóm f để so pha; các kênh khác f vẫn hiển thị độc lập. " +
                "Đổi CH chuẩn thủ công không cần mở lại BIN. " +
                "Δpha = pha CH - pha chuẩn; trễ dương nghĩa là CH trễ. " +
                (result.Options.ApplyDelayCorrection
                    ? "TN5: bù THỬ NGHIỆM, hệ số từ TN1.2 (~1 kHz), không thay dữ liệu gốc. "
                    : "TN5 chưa bật. ") +
                (result.Options.Layout.Warning ?? "");
            UpdateAcControls();
        }

        private void AcExport_Click(object sender, EventArgs e)
        {
            AcEvaluation r = _acLastResult;
            if (r == null || _acAnalyzing) return;
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV (*.csv)|*.csv";
                dialog.Title = "Xuất kết quả ĐÁNH GIÁ AC (không phải toàn bộ mẫu RAW)";
                dialog.FileName = "DATN_DanhGiaAC_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var sw = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true)))
                    {
                        AcOptions o = r.Options;
                        sw.WriteLine("THONG_SO;GIA_TRI");
                        sw.WriteLine("Nguon_BIN;" + DcCsvCell(o.Path));
                        sw.WriteLine("Fs_Hz;" + o.Fs.ToString("R", CultureInfo.InvariantCulture));
                        sw.WriteLine("Bat_dau_s;" + o.StartSec.ToString("R", CultureInfo.InvariantCulture));
                        sw.WriteLine("Khoang_s;" + o.DurationSec.ToString("R", CultureInfo.InvariantCulture));
                        sw.WriteLine("Che_do_tan_so;" + (o.AutoFrequency ? "TU_DONG" : "THU_CONG"));
                        sw.WriteLine("Che_do_CH_chuan;" + (o.AutoReference ? "TU_DONG" : "THU_CONG"));
                        sw.WriteLine("f_dat_Hz;" + (o.AutoFrequency ? "KHONG_AP_DUNG" :
                            o.TargetHz.ToString("R", CultureInfo.InvariantCulture)));
                        sw.WriteLine("f_do_kenh_chuan_Hz;" + (r.CommonFrequencyHz > 0
                            ? r.CommonFrequencyHz.ToString("R", CultureInfo.InvariantCulture) : ""));
                        sw.WriteLine("Kenh_chuan;" + (o.ReferenceChannel >= 0 ?
                            "CH" + (o.ReferenceChannel + 1) : "KHONG_XAC_DINH"));
                        sw.WriteLine("Tong_mau_moi_kenh;" + r.SamplesPerChannel);
                        sw.WriteLine("Khung_CRC16_hop_le;" + r.FramesChecked);
                        sw.WriteLine("BIN_canh_bao;" + DcCsvCell(o.Layout.Warning));
                        sw.WriteLine("Nguong_f_pct;" + o.FrequencyTolerancePct.ToString("R", CultureInfo.InvariantCulture));
                        sw.WriteLine("Nguong_A1_pct;" + o.AmplitudeTolerancePct.ToString("R", CultureInfo.InvariantCulture));
                        sw.WriteLine("Nguong_pha_deg;" + o.PhaseToleranceDeg.ToString("R", CultureInfo.InvariantCulture));
                        sw.WriteLine("TN5_Bu_thu_nghiem;" + (o.ApplyDelayCorrection ? "BAT" : "TAT"));
                        sw.WriteLine("TN5_Goc_he_so;TN1.2_tai_1kHz_duong_do_tong_hop_KHONG_phai_ADC_skew");
                        if (o.ApplyDelayCorrection)
                            for (int i = 0; i < CHANNEL_COUNT; i++)
                                sw.WriteLine("TN5_Tre_CH" + (i + 1) + "_so_CH2_ns;" +
                                    o.CalibrationDelayNs[i].ToString("R", CultureInfo.InvariantCulture));
                        sw.WriteLine();
                        sw.WriteLine("KET_QUA_TUNG_KENH");
                        sw.WriteLine("CH;DC_V;RMS_AC_V;Vpp_V;f_do_Hz;A1_dinh_V;A1_RMS_chia_RMS_AC;Delta_pha_deg;Ket_luan");
                        for (int ch = 0; ch < CHANNEL_COUNT; ch++)
                        {
                            AcChannelStats s = r.Channels[ch];
                            if (!s.Selected) continue;
                            sw.WriteLine(string.Join(";", new string[] {
                                "CH" + (ch + 1), s.MeanV.ToString("R", CultureInfo.InvariantCulture),
                                s.AcRmsV.ToString("R", CultureInfo.InvariantCulture),
                                s.VppV.ToString("R", CultureInfo.InvariantCulture),
                                s.FreqHz > 0 ? s.FreqHz.ToString("R", CultureInfo.InvariantCulture) : "",
                                s.FundamentalPeakV.ToString("R", CultureInfo.InvariantCulture),
                                s.FundamentalRatio.ToString("R", CultureInfo.InvariantCulture),
                                s.SameReferenceFrequency ? s.RelativePhaseDeg.ToString("R", CultureInfo.InvariantCulture) : "",
                                DcCsvCell(s.Reason) }));
                        }
                        sw.WriteLine();
                        sw.WriteLine("SO_SANH_PHA_BIEN_DO");
                        sw.WriteLine("CH_chuan;CH_so_sanh;Lech_A1_pct;Delta_pha_deg;Tre_us;Ket_luan" +
                            (o.ApplyDelayCorrection ? ";He_so_bu_us;Pha_sau_bu_deg;Tre_sau_bu_us" : ""));
                        foreach (AcPairStats p in r.Pairs)
                        {
                            var values = new List<string> {
                                "CH" + (p.Reference + 1), "CH" + (p.Channel + 1),
                                p.Valid ? p.AmplitudeDifferencePct.ToString("R", CultureInfo.InvariantCulture) : "",
                                p.Valid ? p.PhaseDifferenceDeg.ToString("R", CultureInfo.InvariantCulture) : "",
                                p.Valid ? p.DelayUs.ToString("R", CultureInfo.InvariantCulture) : "",
                                DcCsvCell(p.Reason) };
                            if (o.ApplyDelayCorrection)
                            {
                                double correctionUs = AcCorrectionUs(o, p.Channel);
                                values.Add(correctionUs.ToString("R", CultureInfo.InvariantCulture));
                                values.Add(p.Valid ? WrapAcDegrees(p.PhaseDifferenceDeg +
                                    360.0 * r.CommonFrequencyHz * correctionUs / 1000000.0)
                                    .ToString("R", CultureInfo.InvariantCulture) : "");
                                values.Add(p.Valid ? (p.DelayUs - correctionUs)
                                    .ToString("R", CultureInfo.InvariantCulture) : "");
                            }
                            sw.WriteLine(string.Join(";", values.ToArray()));
                        }
                    }
                    MessageBox.Show("Đã xuất báo cáo AC:\n" + dialog.FileName,
                        "Xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Không thể xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_acAnalyzing)
            {
                e.Cancel = true;
                MessageBox.Show("Đang phân tích AC. Hãy nhấn Hủy trước khi đóng cửa sổ.",
                    "Đánh giá AC", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_dcAnalyzing)
            {
                e.Cancel = true;
                MessageBox.Show("Đang phân tích BIN. Hãy nhấn Hủy phân tích trước khi đóng.",
                    "Đánh giá DC", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_csvExporting)
            {
                e.Cancel = true;
                MessageBox.Show("Đang xuất CSV. Hãy nhấn Hủy xuất hoặc chờ hoàn tất trước khi đóng.",
                    "Đang xuất dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_recording || (_recordWriterTask != null && !_recordWriterTask.IsCompleted))
            {
                e.Cancel = true;
                MessageBox.Show("Hãy nhấn Dừng ghi PC và chờ ghi xong toàn bộ hàng đợi trước khi thoát.",
                    "Đang ghi file", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // Kiem tra truoc khi Dispose UI Timer: form co the bi huy dong.
            if (_serialPort != null)
            {
                DiagnosticFrame current;
                lock (_rxLock) current = _latestDiagnostic;
                if (_waitingStart || _waitingStop ||
                    (current != null && current.SamplingState != 0U))
                {
                    e.Cancel = true;
                    MessageBox.Show("Hãy nhấn Dừng thu và chờ Đã dừng rồi đóng cửa sổ.",
                        "Đang thu ADC", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            _uiTimer.Stop();
            if (_replayStream != null)
            {
                _replayStream.Dispose();
                _replayStream = null;
            }
            _uiTimer.Tick -= UiTimer_Tick;
            _uiTimer.Dispose();
            if (_serialPort != null)
                DisconnectFromStm32();
        }
    }
}
