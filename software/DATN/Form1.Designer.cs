namespace DATN
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabLive;
        private System.Windows.Forms.TabPage tabReplay;
        private System.Windows.Forms.TabPage tabDc;
        private System.Windows.Forms.TableLayoutPanel dcRoot;
        private System.Windows.Forms.GroupBox grpDcSetup;
        private System.Windows.Forms.TableLayoutPanel dcSetupRows;
        private System.Windows.Forms.FlowLayoutPanel dcFileRow;
        private System.Windows.Forms.TextBox txtDcPath;
        private System.Windows.Forms.Button btnDcChoose;
        private System.Windows.Forms.Button btnDcAnalyze;
        private System.Windows.Forms.Button btnDcCancel;
        private System.Windows.Forms.Button btnDcExport;
        private System.Windows.Forms.FlowLayoutPanel dcRangeRow;
        private System.Windows.Forms.NumericUpDown nudDcSampleHz;
        private System.Windows.Forms.NumericUpDown nudDcStartSec;
        private System.Windows.Forms.NumericUpDown nudDcDurationSec;
        private System.Windows.Forms.FlowLayoutPanel dcReferenceRow;
        private System.Windows.Forms.CheckBox chkDcReference;
        private System.Windows.Forms.NumericUpDown nudDcReference;
        private System.Windows.Forms.NumericUpDown nudDcRelativeTolerance;
        private System.Windows.Forms.NumericUpDown nudDcAbsoluteTolerance;
        private System.Windows.Forms.NumericUpDown nudDcInterTolerance;
        private System.Windows.Forms.GroupBox grpDcChannels;
        private System.Windows.Forms.FlowLayoutPanel dcChannelRow;
        private System.Windows.Forms.CheckBox chkDcCH1;
        private System.Windows.Forms.CheckBox chkDcCH2;
        private System.Windows.Forms.CheckBox chkDcCH3;
        private System.Windows.Forms.CheckBox chkDcCH4;
        private System.Windows.Forms.CheckBox chkDcCH5;
        private System.Windows.Forms.CheckBox chkDcCH6;
        private System.Windows.Forms.CheckBox chkDcCH7;
        private System.Windows.Forms.CheckBox chkDcCH8;
        private System.Windows.Forms.GroupBox grpDcResults;
        private System.Windows.Forms.DataGridView dgvDcResults;
        private System.Windows.Forms.TableLayoutPanel dcFoot;
        private System.Windows.Forms.ProgressBar prgDcProgress;
        private System.Windows.Forms.Label lblDcSummary;
        private System.Windows.Forms.Label lblDcDetail;
        private System.Windows.Forms.Label lblDcSampleHzCaption;
        private System.Windows.Forms.Label lblDcStartCaption;
        private System.Windows.Forms.Label lblDcDurationCaption;
        private System.Windows.Forms.Label lblDcReferenceCaption;
        private System.Windows.Forms.Label lblDcRelativeCaption;
        private System.Windows.Forms.Label lblDcAbsoluteCaption;
        private System.Windows.Forms.Label lblDcInterCaption;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcChannel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcAverage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcNoise;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcMin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcMax;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcVpp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcError;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcRelative;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcGroup;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcVerdict;
        private System.Windows.Forms.TableLayoutPanel root;
        private System.Windows.Forms.GroupBox grpConnect;
        private System.Windows.Forms.FlowLayoutPanel connectionFlow;
        private System.Windows.Forms.TableLayoutPanel captureControlsLayout;
        private System.Windows.Forms.FlowLayoutPanel captureTimerFlow;
        private System.Windows.Forms.CheckBox chkCaptureAutoStop;
        private System.Windows.Forms.Label lblCaptureDurationCaption;
        private System.Windows.Forms.NumericUpDown nudCaptureDurationSec;
        private System.Windows.Forms.Label lblCaptureDurationUnit;
        private System.Windows.Forms.Label lblCaptureTimerState;
        private System.Windows.Forms.Label lblCOMCaption;
        private System.Windows.Forms.ComboBox cmbCOM;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnSampleStart;
        private System.Windows.Forms.Button btnSampleStop;
        private System.Windows.Forms.Label lblSampleState;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.GroupBox grpValues;
        private System.Windows.Forms.TableLayoutPanel channelGrid;
        private System.Windows.Forms.GroupBox grpFrequency;
        private System.Windows.Forms.TableLayoutPanel frequencyGrid;
        private System.Windows.Forms.Label lblInputFreqCH1;
        private System.Windows.Forms.Label lblInputFreqCH2;
        private System.Windows.Forms.Label lblInputFreqCH3;
        private System.Windows.Forms.Label lblInputFreqCH4;
        private System.Windows.Forms.Label lblInputFreqCH5;
        private System.Windows.Forms.Label lblInputFreqCH6;
        private System.Windows.Forms.Label lblInputFreqCH7;
        private System.Windows.Forms.Label lblInputFreqCH8;
        private System.Windows.Forms.GroupBox grpRaw;
        private System.Windows.Forms.TableLayoutPanel liveSplit;
        private System.Windows.Forms.TableLayoutPanel liveChartLayout;
        private System.Windows.Forms.FlowLayoutPanel liveWaveTools;
        private System.Windows.Forms.Label lblWaveChannelCaption;
        private System.Windows.Forms.ComboBox cmbWaveChannel;
        private System.Windows.Forms.Label lblWaveScaleCaption;
        private System.Windows.Forms.ComboBox cmbWaveScale;
        private System.Windows.Forms.Label lblWaveStatus;
        private System.Windows.Forms.Panel pnlWaveLive;
        private System.Windows.Forms.Panel liveTableHost;
        private System.Windows.Forms.DataGridView dgvSamples;
        private System.Windows.Forms.Label lblRawInfo;
        private System.Windows.Forms.GroupBox grpStats;
        private System.Windows.Forms.FlowLayoutPanel statsFlow;
        private System.Windows.Forms.Label lblPacket;
        private System.Windows.Forms.Label lblLost;
        private System.Windows.Forms.Label lblChecksum;
        private System.Windows.Forms.Label lblSequence;
        private System.Windows.Forms.Label lblDiscarded;
        private System.Windows.Forms.Label lblDiagLine1;
        private System.Windows.Forms.Label lblDiagLine2;
        private System.Windows.Forms.Label lblDiagLine3;
        private System.Windows.Forms.Label lblDiagLatency;
        private System.Windows.Forms.Label lblDiagCpuUsbLast;
        private System.Windows.Forms.Label lblDiagCpuUsbPeak;
        private System.Windows.Forms.Label lblDiagChunkLast;
        private System.Windows.Forms.Label lblDiagChunkPeak;
        private System.Windows.Forms.Label lblRecordTitle;
        private System.Windows.Forms.Button btnRecordStart;
        private System.Windows.Forms.Button btnRecordStop;
        private System.Windows.Forms.Label lblRecordInfo;
        private System.Windows.Forms.TableLayoutPanel replayRoot;
        private System.Windows.Forms.GroupBox grpReplay;
        private System.Windows.Forms.TableLayoutPanel replayLayout;
        private System.Windows.Forms.FlowLayoutPanel replayControls;
        private System.Windows.Forms.Button btnReplayOpen;
        private System.Windows.Forms.Button btnReplayClose;
        private System.Windows.Forms.Button btnReplayPrev;
        private System.Windows.Forms.Button btnReplayPlay;
        private System.Windows.Forms.Button btnReplayNext;
        private System.Windows.Forms.Label lblReplayHzCaption;
        private System.Windows.Forms.NumericUpDown nudReplayHz;
        private System.Windows.Forms.Label lblReplaySecondsCaption;
        private System.Windows.Forms.NumericUpDown nudReplaySeconds;
        private System.Windows.Forms.Button btnReplayJump;
        private System.Windows.Forms.FlowLayoutPanel replayCsvTools;
        private System.Windows.Forms.Button btnReplayExportCsv;
        private System.Windows.Forms.Button btnReplayCancelCsv;
        private System.Windows.Forms.ProgressBar prgCsvExport;
        private System.Windows.Forms.Label lblCsvExportStatus;
        private System.Windows.Forms.Panel replayPositionPanel;
        private System.Windows.Forms.TrackBar trkReplay;
        private System.Windows.Forms.Label lblReplayInfo;
        private System.Windows.Forms.GroupBox grpReplayValues;
        private System.Windows.Forms.TableLayoutPanel replayValuesGrid;
        private System.Windows.Forms.GroupBox grpReplayRaw;
        private System.Windows.Forms.TableLayoutPanel replaySplit;
        private System.Windows.Forms.TableLayoutPanel replayChartLayout;
        private System.Windows.Forms.FlowLayoutPanel replayTools;
        private System.Windows.Forms.Label lblReplayChannelCaption;
        private System.Windows.Forms.ComboBox cmbReplayChannel;
        private System.Windows.Forms.Label lblReplayScaleCaption;
        private System.Windows.Forms.ComboBox cmbReplayScale;
        private System.Windows.Forms.Label lblReplayWaveStatus;
        private System.Windows.Forms.Panel pnlWaveReplay;
        private System.Windows.Forms.Panel replayTableHost;
        private System.Windows.Forms.DataGridView dgvReplaySamples;
        private System.Windows.Forms.Label lblReplayRawInfo;
        private System.Windows.Forms.Label lblCH1;
        private System.Windows.Forms.Label lblReplayCH1;
        private System.Windows.Forms.Label lblCH2;
        private System.Windows.Forms.Label lblReplayCH2;
        private System.Windows.Forms.Label lblCH3;
        private System.Windows.Forms.Label lblReplayCH3;
        private System.Windows.Forms.Label lblCH4;
        private System.Windows.Forms.Label lblReplayCH4;
        private System.Windows.Forms.Label lblCH5;
        private System.Windows.Forms.Label lblReplayCH5;
        private System.Windows.Forms.Label lblCH6;
        private System.Windows.Forms.Label lblReplayCH6;
        private System.Windows.Forms.Label lblCH7;
        private System.Windows.Forms.Label lblReplayCH7;
        private System.Windows.Forms.Label lblCH8;
        private System.Windows.Forms.Label lblReplayCH8;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLiveIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLiveCH1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLiveCH2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLiveCH3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLiveCH4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLiveCH5;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLiveCH6;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLiveCH7;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLiveCH8;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReplayIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReplayCH1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReplayCH2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReplayCH3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReplayCH4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReplayCH5;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReplayCH6;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReplayCH7;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReplayCH8;


        private System.Windows.Forms.TableLayoutPanel dcPairSplit;
        private System.Windows.Forms.GroupBox dcPairGroup;
        private System.Windows.Forms.TableLayoutPanel dcPairContent;
        private System.Windows.Forms.FlowLayoutPanel dcPairToolbar;
        private System.Windows.Forms.Label lblDcPairRms;
        private System.Windows.Forms.NumericUpDown _nudDcPairRmsTolerance;
        private System.Windows.Forms.Label lblDcPairInfo;
        private System.Windows.Forms.DataGridView _dgvDcPairs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcPair0;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcPair1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcPair2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcPair3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcPair4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcPair5;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDcPair6;
        private System.Windows.Forms.ToolTip liveChannelToolTip;
        private System.Windows.Forms.CheckBox chkLiveCH1;
        private System.Windows.Forms.CheckBox chkLiveCH2;
        private System.Windows.Forms.CheckBox chkLiveCH3;
        private System.Windows.Forms.CheckBox chkLiveCH4;
        private System.Windows.Forms.CheckBox chkLiveCH5;
        private System.Windows.Forms.CheckBox chkLiveCH6;
        private System.Windows.Forms.CheckBox chkLiveCH7;
        private System.Windows.Forms.CheckBox chkLiveCH8;

        // Trang AC / Pha da kenh: may thiet ke Visual Studio co the xem va sua.
        private System.Windows.Forms.TabPage _tabAc;
        private System.Windows.Forms.TableLayoutPanel acRoot;
        private System.Windows.Forms.TableLayoutPanel acFileRow;
        private System.Windows.Forms.TextBox _acPath;
        private System.Windows.Forms.Button _acChoose;
        private System.Windows.Forms.Button _acAnalyze;
        private System.Windows.Forms.Button _acCancel;
        private System.Windows.Forms.Button _acExport;
        private System.Windows.Forms.FlowLayoutPanel acOptions;
        private System.Windows.Forms.FlowLayoutPanel acChannelRow;
        private System.Windows.Forms.GroupBox acChannelGroup;
        private System.Windows.Forms.GroupBox acPairGroup;
        private System.Windows.Forms.TableLayoutPanel acFoot;
        private System.Windows.Forms.NumericUpDown _acSampleHz;
        private System.Windows.Forms.NumericUpDown _acStartSec;
        private System.Windows.Forms.NumericUpDown _acDurationSec;
        private System.Windows.Forms.CheckBox _acAutoFrequency;
        private System.Windows.Forms.CheckBox _acAutoReference;
        private System.Windows.Forms.NumericUpDown _acTargetHz;
        private System.Windows.Forms.NumericUpDown _acMinVppMv;
        private System.Windows.Forms.NumericUpDown _acFreqTol;
        private System.Windows.Forms.NumericUpDown _acAmpTol;
        private System.Windows.Forms.NumericUpDown _acPhaseTol;
        private System.Windows.Forms.ComboBox _acReference;
        private System.Windows.Forms.CheckBox _acApplyDelayCorrection;
        private System.Windows.Forms.Button _acEditDelayCorrection;
        private System.Windows.Forms.DataGridView _acChannelGrid;
        private System.Windows.Forms.DataGridView _acPairGrid;
        private System.Windows.Forms.Label _acStatus;
        private System.Windows.Forms.Label _acDetail;
        private System.Windows.Forms.ProgressBar _acProgress;
        private System.Windows.Forms.Label lblAcSelectionHint;
        private System.Windows.Forms.Label lblAcFs;
        private System.Windows.Forms.Label lblAcStart;
        private System.Windows.Forms.Label lblAcDuration;
        private System.Windows.Forms.Label lblAcTarget;
        private System.Windows.Forms.Label lblAcReference;
        private System.Windows.Forms.Label lblAcMinVpp;
        private System.Windows.Forms.Label lblAcFreqTol;
        private System.Windows.Forms.Label lblAcAmpTol;
        private System.Windows.Forms.Label lblAcPhaseTol;
        private System.Windows.Forms.CheckBox chkAcCH1;
        private System.Windows.Forms.CheckBox chkAcCH2;
        private System.Windows.Forms.CheckBox chkAcCH3;
        private System.Windows.Forms.CheckBox chkAcCH4;
        private System.Windows.Forms.CheckBox chkAcCH5;
        private System.Windows.Forms.CheckBox chkAcCH6;
        private System.Windows.Forms.CheckBox chkAcCH7;
        private System.Windows.Forms.CheckBox chkAcCH8;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcChannel0;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcPair0;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcChannel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcPair1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcChannel2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcPair2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcChannel3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcPair3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcChannel4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcPair4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcChannel5;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcPair5;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcChannel6;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcPair6;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcChannel7;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcPair7;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcChannel8;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAcPair8;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        // Giao diện: tạo ô NumericUpDown trong hộp thoại hiệu chỉnh trễ AC.
        // Đặt trong Designer để phần khởi tạo giao diện không nằm trong Form1.cs.
        private static System.Windows.Forms.NumericUpDown AcNumber(
            decimal value, decimal minimum, decimal maximum,
            int decimals, decimal step, int width)
        {
            return new System.Windows.Forms.NumericUpDown
            {
                Minimum = minimum,
                Maximum = maximum,
                Value = value,
                DecimalPlaces = decimals,
                Increment = step,
                Width = width,
                Margin = new System.Windows.Forms.Padding(1, 4, 7, 0)
            };
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.liveChannelToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabLive = new System.Windows.Forms.TabPage();
            this.root = new System.Windows.Forms.TableLayoutPanel();
            this.grpConnect = new System.Windows.Forms.GroupBox();
            this.connectionFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.captureControlsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.captureTimerFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.chkCaptureAutoStop = new System.Windows.Forms.CheckBox();
            this.lblCaptureDurationCaption = new System.Windows.Forms.Label();
            this.nudCaptureDurationSec = new System.Windows.Forms.NumericUpDown();
            this.lblCaptureDurationUnit = new System.Windows.Forms.Label();
            this.lblCaptureTimerState = new System.Windows.Forms.Label();
            this.lblCOMCaption = new System.Windows.Forms.Label();
            this.cmbCOM = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnSampleStart = new System.Windows.Forms.Button();
            this.btnSampleStop = new System.Windows.Forms.Button();
            this.lblSampleState = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grpValues = new System.Windows.Forms.GroupBox();
            this.channelGrid = new System.Windows.Forms.TableLayoutPanel();
            this.lblCH1 = new System.Windows.Forms.Label();
            this.lblCH2 = new System.Windows.Forms.Label();
            this.lblCH3 = new System.Windows.Forms.Label();
            this.lblCH4 = new System.Windows.Forms.Label();
            this.lblCH5 = new System.Windows.Forms.Label();
            this.lblCH6 = new System.Windows.Forms.Label();
            this.lblCH7 = new System.Windows.Forms.Label();
            this.lblCH8 = new System.Windows.Forms.Label();
            this.grpFrequency = new System.Windows.Forms.GroupBox();
            this.frequencyGrid = new System.Windows.Forms.TableLayoutPanel();
            this.lblInputFreqCH1 = new System.Windows.Forms.Label();
            this.lblInputFreqCH2 = new System.Windows.Forms.Label();
            this.lblInputFreqCH3 = new System.Windows.Forms.Label();
            this.lblInputFreqCH4 = new System.Windows.Forms.Label();
            this.lblInputFreqCH5 = new System.Windows.Forms.Label();
            this.lblInputFreqCH6 = new System.Windows.Forms.Label();
            this.lblInputFreqCH7 = new System.Windows.Forms.Label();
            this.lblInputFreqCH8 = new System.Windows.Forms.Label();
            this.grpRaw = new System.Windows.Forms.GroupBox();
            this.liveSplit = new System.Windows.Forms.TableLayoutPanel();
            this.liveChartLayout = new System.Windows.Forms.TableLayoutPanel();
            this.liveWaveTools = new System.Windows.Forms.FlowLayoutPanel();
            this.lblWaveChannelCaption = new System.Windows.Forms.Label();
            this.cmbWaveChannel = new System.Windows.Forms.ComboBox();
            this.lblWaveScaleCaption = new System.Windows.Forms.Label();
            this.cmbWaveScale = new System.Windows.Forms.ComboBox();
            this.lblWaveStatus = new System.Windows.Forms.Label();
            this.pnlWaveLive = new System.Windows.Forms.Panel();
            this.liveTableHost = new System.Windows.Forms.Panel();
            this.lblRawInfo = new System.Windows.Forms.Label();
            this.dgvSamples = new System.Windows.Forms.DataGridView();
            this.colLiveIndex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLiveCH1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLiveCH2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLiveCH3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLiveCH4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLiveCH5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLiveCH6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLiveCH7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLiveCH8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpStats = new System.Windows.Forms.GroupBox();
            this.statsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPacket = new System.Windows.Forms.Label();
            this.lblLost = new System.Windows.Forms.Label();
            this.lblChecksum = new System.Windows.Forms.Label();
            this.lblSequence = new System.Windows.Forms.Label();
            this.lblDiscarded = new System.Windows.Forms.Label();
            this.lblDiagLine1 = new System.Windows.Forms.Label();
            this.lblDiagLine2 = new System.Windows.Forms.Label();
            this.lblDiagLine3 = new System.Windows.Forms.Label();
            this.lblDiagLatency = new System.Windows.Forms.Label();
            this.lblDiagCpuUsbLast = new System.Windows.Forms.Label();
            this.lblDiagCpuUsbPeak = new System.Windows.Forms.Label();
            this.lblDiagChunkLast = new System.Windows.Forms.Label();
            this.lblDiagChunkPeak = new System.Windows.Forms.Label();
            this.lblRecordTitle = new System.Windows.Forms.Label();
            this.btnRecordStart = new System.Windows.Forms.Button();
            this.btnRecordStop = new System.Windows.Forms.Button();
            this.lblRecordInfo = new System.Windows.Forms.Label();
            this.tabReplay = new System.Windows.Forms.TabPage();
            this.replayRoot = new System.Windows.Forms.TableLayoutPanel();
            this.grpReplay = new System.Windows.Forms.GroupBox();
            this.replayLayout = new System.Windows.Forms.TableLayoutPanel();
            this.replayControls = new System.Windows.Forms.FlowLayoutPanel();
            this.btnReplayOpen = new System.Windows.Forms.Button();
            this.btnReplayClose = new System.Windows.Forms.Button();
            this.btnReplayPrev = new System.Windows.Forms.Button();
            this.btnReplayPlay = new System.Windows.Forms.Button();
            this.btnReplayNext = new System.Windows.Forms.Button();
            this.lblReplayHzCaption = new System.Windows.Forms.Label();
            this.nudReplayHz = new System.Windows.Forms.NumericUpDown();
            this.lblReplaySecondsCaption = new System.Windows.Forms.Label();
            this.nudReplaySeconds = new System.Windows.Forms.NumericUpDown();
            this.btnReplayJump = new System.Windows.Forms.Button();
            this.replayCsvTools = new System.Windows.Forms.FlowLayoutPanel();
            this.btnReplayExportCsv = new System.Windows.Forms.Button();
            this.btnReplayCancelCsv = new System.Windows.Forms.Button();
            this.prgCsvExport = new System.Windows.Forms.ProgressBar();
            this.lblCsvExportStatus = new System.Windows.Forms.Label();
            this.replayPositionPanel = new System.Windows.Forms.Panel();
            this.trkReplay = new System.Windows.Forms.TrackBar();
            this.lblReplayInfo = new System.Windows.Forms.Label();
            this.grpReplayValues = new System.Windows.Forms.GroupBox();
            this.replayValuesGrid = new System.Windows.Forms.TableLayoutPanel();
            this.lblReplayCH1 = new System.Windows.Forms.Label();
            this.lblReplayCH2 = new System.Windows.Forms.Label();
            this.lblReplayCH3 = new System.Windows.Forms.Label();
            this.lblReplayCH4 = new System.Windows.Forms.Label();
            this.lblReplayCH5 = new System.Windows.Forms.Label();
            this.lblReplayCH6 = new System.Windows.Forms.Label();
            this.lblReplayCH7 = new System.Windows.Forms.Label();
            this.lblReplayCH8 = new System.Windows.Forms.Label();
            this.grpReplayRaw = new System.Windows.Forms.GroupBox();
            this.replaySplit = new System.Windows.Forms.TableLayoutPanel();
            this.replayChartLayout = new System.Windows.Forms.TableLayoutPanel();
            this.replayTools = new System.Windows.Forms.FlowLayoutPanel();
            this.lblReplayChannelCaption = new System.Windows.Forms.Label();
            this.cmbReplayChannel = new System.Windows.Forms.ComboBox();
            this.lblReplayScaleCaption = new System.Windows.Forms.Label();
            this.cmbReplayScale = new System.Windows.Forms.ComboBox();
            this.lblReplayWaveStatus = new System.Windows.Forms.Label();
            this.pnlWaveReplay = new System.Windows.Forms.Panel();
            this.replayTableHost = new System.Windows.Forms.Panel();
            this.lblReplayRawInfo = new System.Windows.Forms.Label();
            this.dgvReplaySamples = new System.Windows.Forms.DataGridView();
            this.colReplayIndex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReplayCH1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReplayCH2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReplayCH3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReplayCH4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReplayCH5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReplayCH6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReplayCH7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReplayCH8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabDc = new System.Windows.Forms.TabPage();
            this.dcRoot = new System.Windows.Forms.TableLayoutPanel();
            this.grpDcSetup = new System.Windows.Forms.GroupBox();
            this.dcSetupRows = new System.Windows.Forms.TableLayoutPanel();
            this.dcFileRow = new System.Windows.Forms.FlowLayoutPanel();
            this.txtDcPath = new System.Windows.Forms.TextBox();
            this.btnDcChoose = new System.Windows.Forms.Button();
            this.btnDcAnalyze = new System.Windows.Forms.Button();
            this.btnDcCancel = new System.Windows.Forms.Button();
            this.btnDcExport = new System.Windows.Forms.Button();
            this.dcRangeRow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDcSampleHzCaption = new System.Windows.Forms.Label();
            this.nudDcSampleHz = new System.Windows.Forms.NumericUpDown();
            this.lblDcStartCaption = new System.Windows.Forms.Label();
            this.nudDcStartSec = new System.Windows.Forms.NumericUpDown();
            this.lblDcDurationCaption = new System.Windows.Forms.Label();
            this.nudDcDurationSec = new System.Windows.Forms.NumericUpDown();
            this.dcReferenceRow = new System.Windows.Forms.FlowLayoutPanel();
            this.chkDcReference = new System.Windows.Forms.CheckBox();
            this.lblDcReferenceCaption = new System.Windows.Forms.Label();
            this.nudDcReference = new System.Windows.Forms.NumericUpDown();
            this.lblDcRelativeCaption = new System.Windows.Forms.Label();
            this.nudDcRelativeTolerance = new System.Windows.Forms.NumericUpDown();
            this.lblDcAbsoluteCaption = new System.Windows.Forms.Label();
            this.nudDcAbsoluteTolerance = new System.Windows.Forms.NumericUpDown();
            this.lblDcInterCaption = new System.Windows.Forms.Label();
            this.nudDcInterTolerance = new System.Windows.Forms.NumericUpDown();
            this.grpDcChannels = new System.Windows.Forms.GroupBox();
            this.dcChannelRow = new System.Windows.Forms.FlowLayoutPanel();
            this.chkDcCH1 = new System.Windows.Forms.CheckBox();
            this.chkDcCH2 = new System.Windows.Forms.CheckBox();
            this.chkDcCH3 = new System.Windows.Forms.CheckBox();
            this.chkDcCH4 = new System.Windows.Forms.CheckBox();
            this.chkDcCH5 = new System.Windows.Forms.CheckBox();
            this.chkDcCH6 = new System.Windows.Forms.CheckBox();
            this.chkDcCH7 = new System.Windows.Forms.CheckBox();
            this.chkDcCH8 = new System.Windows.Forms.CheckBox();
            this.grpDcResults = new System.Windows.Forms.GroupBox();
            this.dgvDcResults = new System.Windows.Forms.DataGridView();
            this.colDcChannel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcAverage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcNoise = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcMin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcVpp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcError = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcRelative = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcVerdict = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dcFoot = new System.Windows.Forms.TableLayoutPanel();
            this.prgDcProgress = new System.Windows.Forms.ProgressBar();
            this.lblDcSummary = new System.Windows.Forms.Label();
            this.lblDcDetail = new System.Windows.Forms.Label();
            this._tabAc = new System.Windows.Forms.TabPage();
            this.acRoot = new System.Windows.Forms.TableLayoutPanel();
            this.acFileRow = new System.Windows.Forms.TableLayoutPanel();
            this._acPath = new System.Windows.Forms.TextBox();
            this._acChoose = new System.Windows.Forms.Button();
            this._acAnalyze = new System.Windows.Forms.Button();
            this._acCancel = new System.Windows.Forms.Button();
            this._acExport = new System.Windows.Forms.Button();
            this.acOptions = new System.Windows.Forms.FlowLayoutPanel();
            this.acChannelRow = new System.Windows.Forms.FlowLayoutPanel();
            this.acChannelGroup = new System.Windows.Forms.GroupBox();
            this.acPairGroup = new System.Windows.Forms.GroupBox();
            this.acFoot = new System.Windows.Forms.TableLayoutPanel();
            this._acSampleHz = new System.Windows.Forms.NumericUpDown();
            this._acStartSec = new System.Windows.Forms.NumericUpDown();
            this._acDurationSec = new System.Windows.Forms.NumericUpDown();
            this._acAutoFrequency = new System.Windows.Forms.CheckBox();
            this._acAutoReference = new System.Windows.Forms.CheckBox();
            this._acTargetHz = new System.Windows.Forms.NumericUpDown();
            this._acMinVppMv = new System.Windows.Forms.NumericUpDown();
            this._acFreqTol = new System.Windows.Forms.NumericUpDown();
            this._acAmpTol = new System.Windows.Forms.NumericUpDown();
            this._acPhaseTol = new System.Windows.Forms.NumericUpDown();
            this._acReference = new System.Windows.Forms.ComboBox();
            this._acApplyDelayCorrection = new System.Windows.Forms.CheckBox();
            this._acEditDelayCorrection = new System.Windows.Forms.Button();
            this._acChannelGrid = new System.Windows.Forms.DataGridView();
            this._acPairGrid = new System.Windows.Forms.DataGridView();
            this._acStatus = new System.Windows.Forms.Label();
            this._acDetail = new System.Windows.Forms.Label();
            this._acProgress = new System.Windows.Forms.ProgressBar();
            this.lblAcSelectionHint = new System.Windows.Forms.Label();
            this.lblAcFs = new System.Windows.Forms.Label();
            this.lblAcStart = new System.Windows.Forms.Label();
            this.lblAcDuration = new System.Windows.Forms.Label();
            this.lblAcTarget = new System.Windows.Forms.Label();
            this.lblAcReference = new System.Windows.Forms.Label();
            this.lblAcMinVpp = new System.Windows.Forms.Label();
            this.lblAcFreqTol = new System.Windows.Forms.Label();
            this.lblAcAmpTol = new System.Windows.Forms.Label();
            this.lblAcPhaseTol = new System.Windows.Forms.Label();
            this.chkAcCH1 = new System.Windows.Forms.CheckBox();
            this.chkAcCH2 = new System.Windows.Forms.CheckBox();
            this.chkAcCH3 = new System.Windows.Forms.CheckBox();
            this.chkAcCH4 = new System.Windows.Forms.CheckBox();
            this.chkAcCH5 = new System.Windows.Forms.CheckBox();
            this.chkAcCH6 = new System.Windows.Forms.CheckBox();
            this.chkAcCH7 = new System.Windows.Forms.CheckBox();
            this.chkAcCH8 = new System.Windows.Forms.CheckBox();
            this.colAcChannel0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcPair0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcChannel1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcPair1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcChannel2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcPair2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcChannel3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcPair3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcChannel4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcPair4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcChannel5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcPair5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcChannel6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcPair6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcChannel7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcPair7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcChannel8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAcPair8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dcPairSplit = new System.Windows.Forms.TableLayoutPanel();
            this.dcPairGroup = new System.Windows.Forms.GroupBox();
            this.dcPairContent = new System.Windows.Forms.TableLayoutPanel();
            this.dcPairToolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblDcPairRms = new System.Windows.Forms.Label();
            this._nudDcPairRmsTolerance = new System.Windows.Forms.NumericUpDown();
            this.lblDcPairInfo = new System.Windows.Forms.Label();
            this._dgvDcPairs = new System.Windows.Forms.DataGridView();
            this.colDcPair0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcPair1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcPair2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcPair3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcPair4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcPair5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDcPair6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chkLiveCH1 = new System.Windows.Forms.CheckBox();
            this.chkLiveCH2 = new System.Windows.Forms.CheckBox();
            this.chkLiveCH3 = new System.Windows.Forms.CheckBox();
            this.chkLiveCH4 = new System.Windows.Forms.CheckBox();
            this.chkLiveCH5 = new System.Windows.Forms.CheckBox();
            this.chkLiveCH6 = new System.Windows.Forms.CheckBox();
            this.chkLiveCH7 = new System.Windows.Forms.CheckBox();
            this.chkLiveCH8 = new System.Windows.Forms.CheckBox();
            this.tabMain.SuspendLayout();
            this.tabLive.SuspendLayout();
            this.root.SuspendLayout();
            this.grpConnect.SuspendLayout();
            this.captureControlsLayout.SuspendLayout();
            this.connectionFlow.SuspendLayout();
            this.captureTimerFlow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCaptureDurationSec)).BeginInit();
            this.grpValues.SuspendLayout();
            this.channelGrid.SuspendLayout();
            this.grpFrequency.SuspendLayout();
            this.frequencyGrid.SuspendLayout();
            this.grpRaw.SuspendLayout();
            this.liveSplit.SuspendLayout();
            this.liveChartLayout.SuspendLayout();
            this.liveWaveTools.SuspendLayout();
            this.liveTableHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSamples)).BeginInit();
            this.grpStats.SuspendLayout();
            this.statsFlow.SuspendLayout();
            this.tabReplay.SuspendLayout();
            this.replayRoot.SuspendLayout();
            this.grpReplay.SuspendLayout();
            this.replayLayout.SuspendLayout();
            this.replayControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudReplayHz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReplaySeconds)).BeginInit();
            this.replayCsvTools.SuspendLayout();
            this.replayPositionPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkReplay)).BeginInit();
            this.grpReplayValues.SuspendLayout();
            this.replayValuesGrid.SuspendLayout();
            this.grpReplayRaw.SuspendLayout();
            this.replaySplit.SuspendLayout();
            this.replayChartLayout.SuspendLayout();
            this.replayTools.SuspendLayout();
            this.replayTableHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReplaySamples)).BeginInit();
            this.dcPairSplit.SuspendLayout();
            this.dcPairGroup.SuspendLayout();
            this.dcPairContent.SuspendLayout();
            this.dcPairToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._nudDcPairRmsTolerance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._dgvDcPairs)).BeginInit();
            this.tabDc.SuspendLayout();
            this._tabAc.SuspendLayout();
            this.acRoot.SuspendLayout();
            this.acFileRow.SuspendLayout();
            this.acOptions.SuspendLayout();
            this.acChannelRow.SuspendLayout();
            this.acChannelGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._acChannelGrid)).BeginInit();
            this.acPairGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._acPairGrid)).BeginInit();
            this.acFoot.SuspendLayout();
            this.dcRoot.SuspendLayout();
            this.grpDcSetup.SuspendLayout();
            this.dcSetupRows.SuspendLayout();
            this.dcFileRow.SuspendLayout();
            this.dcRangeRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcSampleHz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcStartSec)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcDurationSec)).BeginInit();
            this.dcReferenceRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcReference)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcRelativeTolerance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcAbsoluteTolerance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcInterTolerance)).BeginInit();
            this.grpDcChannels.SuspendLayout();
            this.dcChannelRow.SuspendLayout();
            this.grpDcResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDcResults)).BeginInit();
            this.dcFoot.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabLive);
            this.tabMain.Controls.Add(this.tabReplay);
            this.tabMain.Controls.Add(this.tabDc);
            this.tabMain.Controls.Add(this._tabAc);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Name = "tabMain";
            this.tabMain.Padding = new System.Drawing.Point(14, 7);
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1240, 900);
            this.tabMain.TabIndex = 0;
            // 
            // tabLive
            // 
            this.tabLive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(251)))));
            this.tabLive.Controls.Add(this.root);
            this.tabLive.Location = new System.Drawing.Point(4, 45);
            this.tabLive.Name = "tabLive";
            this.tabLive.Padding = new System.Windows.Forms.Padding(9);
            this.tabLive.Size = new System.Drawing.Size(1232, 851);
            this.tabLive.TabIndex = 0;
            this.tabLive.Text = "Thu thập trực tiếp";
            // 
            // root
            // 
            this.root.ColumnCount = 1;
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.Controls.Add(this.grpConnect, 0, 0);
            this.root.Controls.Add(this.grpValues, 0, 1);
            this.root.Controls.Add(this.grpFrequency, 0, 2);
            this.root.Controls.Add(this.grpRaw, 0, 3);
            this.root.Controls.Add(this.grpStats, 0, 4);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Location = new System.Drawing.Point(9, 9);
            this.root.Name = "root";
            this.root.Padding = new System.Windows.Forms.Padding(8);
            this.root.RowCount = 5;
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 146F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 122F));
            this.root.Size = new System.Drawing.Size(1214, 833);
            this.root.TabIndex = 0;
            // 
            // grpConnect
            // 
            this.grpConnect.BackColor = System.Drawing.Color.White;
            this.grpConnect.Controls.Add(this.captureControlsLayout);
            this.grpConnect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpConnect.Location = new System.Drawing.Point(11, 11);
            this.grpConnect.Name = "grpConnect";
            this.grpConnect.Padding = new System.Windows.Forms.Padding(10, 19, 10, 7);
            this.grpConnect.Size = new System.Drawing.Size(1192, 140);
            this.grpConnect.TabIndex = 0;
            this.grpConnect.TabStop = false;
            this.grpConnect.Text = "Kết nối USB CDC và điều khiển thu mẫu";
            // 
            // captureControlsLayout (2 rows: USB control + scheduled capture)
            // 
            this.captureControlsLayout.ColumnCount = 1;
            this.captureControlsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.captureControlsLayout.Controls.Add(this.connectionFlow, 0, 0);
            this.captureControlsLayout.Controls.Add(this.captureTimerFlow, 0, 1);
            this.captureControlsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.captureControlsLayout.Location = new System.Drawing.Point(10, 46);
            this.captureControlsLayout.Name = "captureControlsLayout";
            this.captureControlsLayout.RowCount = 2;
            this.captureControlsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.captureControlsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.captureControlsLayout.Size = new System.Drawing.Size(1172, 87);
            this.captureControlsLayout.TabIndex = 0;
            // 
            // captureTimerFlow
            // 
            this.captureTimerFlow.AutoScroll = true;
            this.captureTimerFlow.Controls.Add(this.chkCaptureAutoStop);
            this.captureTimerFlow.Controls.Add(this.lblCaptureDurationCaption);
            this.captureTimerFlow.Controls.Add(this.nudCaptureDurationSec);
            this.captureTimerFlow.Controls.Add(this.lblCaptureDurationUnit);
            this.captureTimerFlow.Controls.Add(this.lblCaptureTimerState);
            this.captureTimerFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.captureTimerFlow.Location = new System.Drawing.Point(0, 46);
            this.captureTimerFlow.Margin = new System.Windows.Forms.Padding(0);
            this.captureTimerFlow.Name = "captureTimerFlow";
            this.captureTimerFlow.Padding = new System.Windows.Forms.Padding(4, 1, 0, 0);
            this.captureTimerFlow.Size = new System.Drawing.Size(1172, 41);
            this.captureTimerFlow.TabIndex = 1;
            this.captureTimerFlow.WrapContents = false;
            // 
            // chkCaptureAutoStop
            // 
            this.chkCaptureAutoStop.AutoSize = true;
            this.chkCaptureAutoStop.Location = new System.Drawing.Point(9, 2);
            this.chkCaptureAutoStop.Margin = new System.Windows.Forms.Padding(5, 1, 12, 0);
            this.chkCaptureAutoStop.Name = "chkCaptureAutoStop";
            this.chkCaptureAutoStop.Size = new System.Drawing.Size(140, 30);
            this.chkCaptureAutoStop.TabIndex = 8;
            this.chkCaptureAutoStop.Text = "Hẹn giờ thu";
            this.chkCaptureAutoStop.UseVisualStyleBackColor = true;
            // 
            // lblCaptureDurationCaption
            // 
            this.lblCaptureDurationCaption.AutoSize = true;
            this.lblCaptureDurationCaption.Location = new System.Drawing.Point(160, 4);
            this.lblCaptureDurationCaption.Margin = new System.Windows.Forms.Padding(1, 3, 6, 0);
            this.lblCaptureDurationCaption.Name = "lblCaptureDurationCaption";
            this.lblCaptureDurationCaption.Size = new System.Drawing.Size(130, 28);
            this.lblCaptureDurationCaption.TabIndex = 9;
            this.lblCaptureDurationCaption.Text = "Thời gian thu:";
            // 
            // nudCaptureDurationSec
            // 
            this.nudCaptureDurationSec.Location = new System.Drawing.Point(298, 1);
            this.nudCaptureDurationSec.Margin = new System.Windows.Forms.Padding(2, 0, 4, 0);
            this.nudCaptureDurationSec.Maximum = new decimal(new int[] { 86400, 0, 0, 0 });
            this.nudCaptureDurationSec.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCaptureDurationSec.Name = "nudCaptureDurationSec";
            this.nudCaptureDurationSec.Size = new System.Drawing.Size(108, 35);
            this.nudCaptureDurationSec.TabIndex = 10;
            this.nudCaptureDurationSec.ThousandsSeparator = true;
            this.nudCaptureDurationSec.Value = new decimal(new int[] { 120, 0, 0, 0 });
            // 
            // lblCaptureDurationUnit
            // 
            this.lblCaptureDurationUnit.AutoSize = true;
            this.lblCaptureDurationUnit.Location = new System.Drawing.Point(416, 4);
            this.lblCaptureDurationUnit.Margin = new System.Windows.Forms.Padding(3, 3, 16, 0);
            this.lblCaptureDurationUnit.Name = "lblCaptureDurationUnit";
            this.lblCaptureDurationUnit.Size = new System.Drawing.Size(50, 28);
            this.lblCaptureDurationUnit.TabIndex = 11;
            this.lblCaptureDurationUnit.Text = "giây";
            // 
            // lblCaptureTimerState
            // 
            this.lblCaptureTimerState.ForeColor = System.Drawing.Color.DimGray;
            this.lblCaptureTimerState.Location = new System.Drawing.Point(487, 1);
            this.lblCaptureTimerState.Margin = new System.Windows.Forms.Padding(5, 1, 0, 0);
            this.lblCaptureTimerState.Name = "lblCaptureTimerState";
            this.lblCaptureTimerState.Size = new System.Drawing.Size(565, 33);
            this.lblCaptureTimerState.TabIndex = 12;
            this.lblCaptureTimerState.Text = "Thu thủ công (không hẹn giờ)";
            this.lblCaptureTimerState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // connectionFlow
            // 
            this.connectionFlow.AutoScroll = true;
            this.connectionFlow.Controls.Add(this.lblCOMCaption);
            this.connectionFlow.Controls.Add(this.cmbCOM);
            this.connectionFlow.Controls.Add(this.btnRefresh);
            this.connectionFlow.Controls.Add(this.btnConnect);
            this.connectionFlow.Controls.Add(this.btnSampleStart);
            this.connectionFlow.Controls.Add(this.btnSampleStop);
            this.connectionFlow.Controls.Add(this.lblSampleState);
            this.connectionFlow.Controls.Add(this.lblStatus);
            this.connectionFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.connectionFlow.Location = new System.Drawing.Point(0, 0);
            this.connectionFlow.Name = "connectionFlow";
            this.connectionFlow.Padding = new System.Windows.Forms.Padding(3, 5, 0, 0);
            this.connectionFlow.Size = new System.Drawing.Size(1172, 46);
            this.connectionFlow.TabIndex = 0;
            this.connectionFlow.WrapContents = false;
            // 
            // lblCOMCaption
            // 
            this.lblCOMCaption.AutoSize = true;
            this.lblCOMCaption.Location = new System.Drawing.Point(7, 15);
            this.lblCOMCaption.Margin = new System.Windows.Forms.Padding(4, 10, 6, 0);
            this.lblCOMCaption.Name = "lblCOMCaption";
            this.lblCOMCaption.Size = new System.Drawing.Size(112, 28);
            this.lblCOMCaption.TabIndex = 0;
            this.lblCOMCaption.Text = "Cổng COM:";
            // 
            // cmbCOM
            // 
            this.cmbCOM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCOM.FormattingEnabled = true;
            this.cmbCOM.Location = new System.Drawing.Point(127, 9);
            this.cmbCOM.Margin = new System.Windows.Forms.Padding(2, 4, 10, 2);
            this.cmbCOM.Name = "cmbCOM";
            this.cmbCOM.Size = new System.Drawing.Size(100, 36);
            this.cmbCOM.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(239, 8);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(2, 3, 6, 2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(95, 31);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(342, 8);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(2, 3, 6, 2);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(105, 31);
            this.btnConnect.TabIndex = 3;
            this.btnConnect.Text = "Kết nối";
            this.btnConnect.UseVisualStyleBackColor = true;
            // 
            // btnSampleStart
            // 
            this.btnSampleStart.Location = new System.Drawing.Point(455, 8);
            this.btnSampleStart.Margin = new System.Windows.Forms.Padding(2, 3, 6, 2);
            this.btnSampleStart.Name = "btnSampleStart";
            this.btnSampleStart.Size = new System.Drawing.Size(95, 31);
            this.btnSampleStart.TabIndex = 4;
            this.btnSampleStart.Text = "Bắt đầu";
            this.btnSampleStart.UseVisualStyleBackColor = true;
            // 
            // btnSampleStop
            // 
            this.btnSampleStop.Location = new System.Drawing.Point(558, 8);
            this.btnSampleStop.Margin = new System.Windows.Forms.Padding(2, 3, 6, 2);
            this.btnSampleStop.Name = "btnSampleStop";
            this.btnSampleStop.Size = new System.Drawing.Size(95, 31);
            this.btnSampleStop.TabIndex = 5;
            this.btnSampleStop.Text = "Dừng thu";
            this.btnSampleStop.UseVisualStyleBackColor = true;
            // 
            // lblSampleState
            // 
            this.lblSampleState.ForeColor = System.Drawing.Color.DimGray;
            this.lblSampleState.Location = new System.Drawing.Point(664, 10);
            this.lblSampleState.Margin = new System.Windows.Forms.Padding(5, 5, 5, 0);
            this.lblSampleState.Name = "lblSampleState";
            this.lblSampleState.Size = new System.Drawing.Size(175, 31);
            this.lblSampleState.TabIndex = 6;
            this.lblSampleState.Text = "Chưa kết nối";
            this.lblSampleState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.ForeColor = System.Drawing.Color.Firebrick;
            this.lblStatus.Location = new System.Drawing.Point(849, 10);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(185, 31);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "Chưa kết nối";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpValues
            // 
            this.grpValues.BackColor = System.Drawing.Color.White;
            this.grpValues.Controls.Add(this.channelGrid);
            this.grpValues.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpValues.Location = new System.Drawing.Point(11, 95);
            this.grpValues.Name = "grpValues";
            this.grpValues.Padding = new System.Windows.Forms.Padding(10, 19, 10, 7);
            this.grpValues.Size = new System.Drawing.Size(1192, 134);
            this.grpValues.TabIndex = 1;
            this.grpValues.TabStop = false;
            this.grpValues.Text = "Điện áp trung bình 256 mẫu của khối RAW mới nhất (V)";
            // 
            // channelGrid
            // 
            this.channelGrid.ColumnCount = 4;
            this.channelGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.channelGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.channelGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.channelGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.channelGrid.Controls.Add(this.lblCH1, 0, 0);
            this.channelGrid.Controls.Add(this.lblCH2, 1, 0);
            this.channelGrid.Controls.Add(this.lblCH3, 2, 0);
            this.channelGrid.Controls.Add(this.lblCH4, 3, 0);
            this.channelGrid.Controls.Add(this.lblCH5, 0, 1);
            this.channelGrid.Controls.Add(this.lblCH6, 1, 1);
            this.channelGrid.Controls.Add(this.lblCH7, 2, 1);
            this.channelGrid.Controls.Add(this.lblCH8, 3, 1);
            this.channelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.channelGrid.Location = new System.Drawing.Point(10, 46);
            this.channelGrid.Name = "channelGrid";
            this.channelGrid.RowCount = 2;
            this.channelGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.channelGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.channelGrid.Size = new System.Drawing.Size(1172, 81);
            this.channelGrid.TabIndex = 0;
            // 
            // lblCH1
            // 
            this.lblCH1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblCH1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCH1.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblCH1.Location = new System.Drawing.Point(3, 3);
            this.lblCH1.Margin = new System.Windows.Forms.Padding(3);
            this.lblCH1.Name = "lblCH1";
            this.lblCH1.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblCH1.Size = new System.Drawing.Size(287, 34);
            this.lblCH1.TabIndex = 0;
            this.lblCH1.Controls.Add(this.chkLiveCH1);
            this.lblCH1.Text = "CH1: ---.---- V";
            this.lblCH1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCH2
            // 
            this.lblCH2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblCH2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCH2.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblCH2.Location = new System.Drawing.Point(296, 3);
            this.lblCH2.Margin = new System.Windows.Forms.Padding(3);
            this.lblCH2.Name = "lblCH2";
            this.lblCH2.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblCH2.Size = new System.Drawing.Size(287, 34);
            this.lblCH2.TabIndex = 1;
            this.lblCH2.Controls.Add(this.chkLiveCH2);
            this.lblCH2.Text = "CH2: ---.---- V";
            this.lblCH2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCH3
            // 
            this.lblCH3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblCH3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCH3.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblCH3.Location = new System.Drawing.Point(589, 3);
            this.lblCH3.Margin = new System.Windows.Forms.Padding(3);
            this.lblCH3.Name = "lblCH3";
            this.lblCH3.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblCH3.Size = new System.Drawing.Size(287, 34);
            this.lblCH3.TabIndex = 2;
            this.lblCH3.Controls.Add(this.chkLiveCH3);
            this.lblCH3.Text = "CH3: ---.---- V";
            this.lblCH3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCH4
            // 
            this.lblCH4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblCH4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCH4.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblCH4.Location = new System.Drawing.Point(882, 3);
            this.lblCH4.Margin = new System.Windows.Forms.Padding(3);
            this.lblCH4.Name = "lblCH4";
            this.lblCH4.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblCH4.Size = new System.Drawing.Size(287, 34);
            this.lblCH4.TabIndex = 3;
            this.lblCH4.Controls.Add(this.chkLiveCH4);
            this.lblCH4.Text = "CH4: ---.---- V";
            this.lblCH4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCH5
            // 
            this.lblCH5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblCH5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCH5.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblCH5.Location = new System.Drawing.Point(3, 43);
            this.lblCH5.Margin = new System.Windows.Forms.Padding(3);
            this.lblCH5.Name = "lblCH5";
            this.lblCH5.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblCH5.Size = new System.Drawing.Size(287, 35);
            this.lblCH5.TabIndex = 4;
            this.lblCH5.Controls.Add(this.chkLiveCH5);
            this.lblCH5.Text = "CH5: ---.---- V";
            this.lblCH5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCH6
            // 
            this.lblCH6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblCH6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCH6.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblCH6.Location = new System.Drawing.Point(296, 43);
            this.lblCH6.Margin = new System.Windows.Forms.Padding(3);
            this.lblCH6.Name = "lblCH6";
            this.lblCH6.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblCH6.Size = new System.Drawing.Size(287, 35);
            this.lblCH6.TabIndex = 5;
            this.lblCH6.Controls.Add(this.chkLiveCH6);
            this.lblCH6.Text = "CH6: ---.---- V";
            this.lblCH6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCH7
            // 
            this.lblCH7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblCH7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCH7.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblCH7.Location = new System.Drawing.Point(589, 43);
            this.lblCH7.Margin = new System.Windows.Forms.Padding(3);
            this.lblCH7.Name = "lblCH7";
            this.lblCH7.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblCH7.Size = new System.Drawing.Size(287, 35);
            this.lblCH7.TabIndex = 6;
            this.lblCH7.Controls.Add(this.chkLiveCH7);
            this.lblCH7.Text = "CH7: ---.---- V";
            this.lblCH7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCH8
            // 
            this.lblCH8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblCH8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCH8.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblCH8.Location = new System.Drawing.Point(882, 43);
            this.lblCH8.Margin = new System.Windows.Forms.Padding(3);
            this.lblCH8.Name = "lblCH8";
            this.lblCH8.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblCH8.Size = new System.Drawing.Size(287, 35);
            this.lblCH8.TabIndex = 7;
            this.lblCH8.Controls.Add(this.chkLiveCH8);
            this.lblCH8.Text = "CH8: ---.---- V";
            this.lblCH8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            //
            // grpFrequency - signal frequency, NOT ADC sampling frequency.
            //
            this.grpFrequency.BackColor = System.Drawing.Color.White;
            this.grpFrequency.Controls.Add(this.frequencyGrid);
            this.grpFrequency.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpFrequency.Name = "grpFrequency";
            this.grpFrequency.Padding = new System.Windows.Forms.Padding(8, 17, 8, 5);
            this.grpFrequency.TabIndex = 2;
            this.grpFrequency.TabStop = false;
            this.grpFrequency.Text = "Tần số tín hiệu đầu vào (Hz) - ước lượng từ khoảng 1 giây RAW liên tiếp";
            //
            // frequencyGrid
            //
            this.frequencyGrid.ColumnCount = 8;
            this.frequencyGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.frequencyGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.frequencyGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.frequencyGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.frequencyGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.frequencyGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.frequencyGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.frequencyGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.frequencyGrid.Controls.Add(this.lblInputFreqCH1, 0, 0);
            this.frequencyGrid.Controls.Add(this.lblInputFreqCH2, 1, 0);
            this.frequencyGrid.Controls.Add(this.lblInputFreqCH3, 2, 0);
            this.frequencyGrid.Controls.Add(this.lblInputFreqCH4, 3, 0);
            this.frequencyGrid.Controls.Add(this.lblInputFreqCH5, 4, 0);
            this.frequencyGrid.Controls.Add(this.lblInputFreqCH6, 5, 0);
            this.frequencyGrid.Controls.Add(this.lblInputFreqCH7, 6, 0);
            this.frequencyGrid.Controls.Add(this.lblInputFreqCH8, 7, 0);
            this.frequencyGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.frequencyGrid.Name = "frequencyGrid";
            this.frequencyGrid.RowCount = 1;
            this.frequencyGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.frequencyGrid.TabIndex = 0;
            // lblInputFreqCH1
            this.lblInputFreqCH1.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.lblInputFreqCH1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInputFreqCH1.Font = new System.Drawing.Font("Segoe UI", 9.3F, System.Drawing.FontStyle.Bold);
            this.lblInputFreqCH1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.lblInputFreqCH1.Name = "lblInputFreqCH1";
            this.lblInputFreqCH1.Size = new System.Drawing.Size(134, 29);
            this.lblInputFreqCH1.TabIndex = 0;
            this.lblInputFreqCH1.Text = "CH1: —";
            this.lblInputFreqCH1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblInputFreqCH2
            this.lblInputFreqCH2.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.lblInputFreqCH2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInputFreqCH2.Font = new System.Drawing.Font("Segoe UI", 9.3F, System.Drawing.FontStyle.Bold);
            this.lblInputFreqCH2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.lblInputFreqCH2.Name = "lblInputFreqCH2";
            this.lblInputFreqCH2.Size = new System.Drawing.Size(134, 29);
            this.lblInputFreqCH2.TabIndex = 1;
            this.lblInputFreqCH2.Text = "CH2: —";
            this.lblInputFreqCH2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblInputFreqCH3
            this.lblInputFreqCH3.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.lblInputFreqCH3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInputFreqCH3.Font = new System.Drawing.Font("Segoe UI", 9.3F, System.Drawing.FontStyle.Bold);
            this.lblInputFreqCH3.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.lblInputFreqCH3.Name = "lblInputFreqCH3";
            this.lblInputFreqCH3.Size = new System.Drawing.Size(134, 29);
            this.lblInputFreqCH3.TabIndex = 2;
            this.lblInputFreqCH3.Text = "CH3: —";
            this.lblInputFreqCH3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblInputFreqCH4
            this.lblInputFreqCH4.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.lblInputFreqCH4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInputFreqCH4.Font = new System.Drawing.Font("Segoe UI", 9.3F, System.Drawing.FontStyle.Bold);
            this.lblInputFreqCH4.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.lblInputFreqCH4.Name = "lblInputFreqCH4";
            this.lblInputFreqCH4.Size = new System.Drawing.Size(134, 29);
            this.lblInputFreqCH4.TabIndex = 3;
            this.lblInputFreqCH4.Text = "CH4: —";
            this.lblInputFreqCH4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblInputFreqCH5
            this.lblInputFreqCH5.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.lblInputFreqCH5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInputFreqCH5.Font = new System.Drawing.Font("Segoe UI", 9.3F, System.Drawing.FontStyle.Bold);
            this.lblInputFreqCH5.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.lblInputFreqCH5.Name = "lblInputFreqCH5";
            this.lblInputFreqCH5.Size = new System.Drawing.Size(134, 29);
            this.lblInputFreqCH5.TabIndex = 4;
            this.lblInputFreqCH5.Text = "CH5: —";
            this.lblInputFreqCH5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblInputFreqCH6
            this.lblInputFreqCH6.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.lblInputFreqCH6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInputFreqCH6.Font = new System.Drawing.Font("Segoe UI", 9.3F, System.Drawing.FontStyle.Bold);
            this.lblInputFreqCH6.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.lblInputFreqCH6.Name = "lblInputFreqCH6";
            this.lblInputFreqCH6.Size = new System.Drawing.Size(134, 29);
            this.lblInputFreqCH6.TabIndex = 5;
            this.lblInputFreqCH6.Text = "CH6: —";
            this.lblInputFreqCH6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblInputFreqCH7
            this.lblInputFreqCH7.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.lblInputFreqCH7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInputFreqCH7.Font = new System.Drawing.Font("Segoe UI", 9.3F, System.Drawing.FontStyle.Bold);
            this.lblInputFreqCH7.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.lblInputFreqCH7.Name = "lblInputFreqCH7";
            this.lblInputFreqCH7.Size = new System.Drawing.Size(134, 29);
            this.lblInputFreqCH7.TabIndex = 6;
            this.lblInputFreqCH7.Text = "CH7: —";
            this.lblInputFreqCH7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblInputFreqCH8
            this.lblInputFreqCH8.BackColor = System.Drawing.Color.FromArgb(239, 246, 252);
            this.lblInputFreqCH8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInputFreqCH8.Font = new System.Drawing.Font("Segoe UI", 9.3F, System.Drawing.FontStyle.Bold);
            this.lblInputFreqCH8.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.lblInputFreqCH8.Name = "lblInputFreqCH8";
            this.lblInputFreqCH8.Size = new System.Drawing.Size(134, 29);
            this.lblInputFreqCH8.TabIndex = 7;
            this.lblInputFreqCH8.Text = "CH8: —";
            this.lblInputFreqCH8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // grpRaw
            // 
            this.grpRaw.BackColor = System.Drawing.Color.White;
            this.grpRaw.Controls.Add(this.liveSplit);
            this.grpRaw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRaw.Location = new System.Drawing.Point(11, 235);
            this.grpRaw.Name = "grpRaw";
            this.grpRaw.Padding = new System.Windows.Forms.Padding(10, 19, 10, 7);
            this.grpRaw.Size = new System.Drawing.Size(1192, 322);
            this.grpRaw.TabIndex = 2;
            this.grpRaw.TabStop = false;
            this.grpRaw.Text = "Đồ thị trực tiếp và dữ liệu RAW – 256 mẫu × 8 kênh";
            // 
            // liveSplit
            // 
            this.liveSplit.ColumnCount = 1;
            this.liveSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.liveSplit.Controls.Add(this.liveChartLayout, 0, 0);
            this.liveSplit.Controls.Add(this.liveTableHost, 0, 1);
            this.liveSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.liveSplit.Location = new System.Drawing.Point(10, 46);
            this.liveSplit.Name = "liveSplit";
            this.liveSplit.RowCount = 2;
            this.liveSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 57F));
            this.liveSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 43F));
            this.liveSplit.Size = new System.Drawing.Size(1172, 269);
            this.liveSplit.TabIndex = 0;
            // 
            // liveChartLayout
            // 
            this.liveChartLayout.ColumnCount = 1;
            this.liveChartLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.liveChartLayout.Controls.Add(this.liveWaveTools, 0, 0);
            this.liveChartLayout.Controls.Add(this.pnlWaveLive, 0, 1);
            this.liveChartLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.liveChartLayout.Location = new System.Drawing.Point(3, 3);
            this.liveChartLayout.Name = "liveChartLayout";
            this.liveChartLayout.RowCount = 2;
            this.liveChartLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.liveChartLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.liveChartLayout.Size = new System.Drawing.Size(1166, 147);
            this.liveChartLayout.TabIndex = 0;
            // 
            // liveWaveTools
            // 
            this.liveWaveTools.AutoScroll = true;
            this.liveWaveTools.Controls.Add(this.lblWaveChannelCaption);
            this.liveWaveTools.Controls.Add(this.cmbWaveChannel);
            this.liveWaveTools.Controls.Add(this.lblWaveScaleCaption);
            this.liveWaveTools.Controls.Add(this.cmbWaveScale);
            this.liveWaveTools.Controls.Add(this.lblWaveStatus);
            this.liveWaveTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.liveWaveTools.Location = new System.Drawing.Point(3, 3);
            this.liveWaveTools.Name = "liveWaveTools";
            this.liveWaveTools.Padding = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.liveWaveTools.Size = new System.Drawing.Size(1160, 34);
            this.liveWaveTools.TabIndex = 0;
            this.liveWaveTools.WrapContents = false;
            // 
            // lblWaveChannelCaption
            // 
            this.lblWaveChannelCaption.AutoSize = true;
            this.lblWaveChannelCaption.Location = new System.Drawing.Point(6, 11);
            this.lblWaveChannelCaption.Margin = new System.Windows.Forms.Padding(3, 8, 4, 0);
            this.lblWaveChannelCaption.Name = "lblWaveChannelCaption";
            this.lblWaveChannelCaption.Size = new System.Drawing.Size(85, 28);
            this.lblWaveChannelCaption.TabIndex = 0;
            this.lblWaveChannelCaption.Text = "Kênh vẽ:";
            // 
            // cmbWaveChannel
            // 
            this.cmbWaveChannel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWaveChannel.FormattingEnabled = true;
            this.cmbWaveChannel.Items.AddRange(new object[] {
            "Các kênh đã chọn",
            "CH1",
            "CH2",
            "CH3",
            "CH4",
            "CH5",
            "CH6",
            "CH7",
            "CH8"});
            this.cmbWaveChannel.Location = new System.Drawing.Point(97, 7);
            this.cmbWaveChannel.Margin = new System.Windows.Forms.Padding(2, 4, 10, 2);
            this.cmbWaveChannel.Name = "cmbWaveChannel";
            this.cmbWaveChannel.Size = new System.Drawing.Size(148, 36);
            this.cmbWaveChannel.TabIndex = 1;
            // 
            // lblWaveScaleCaption
            // 
            this.lblWaveScaleCaption.AutoSize = true;
            this.lblWaveScaleCaption.Location = new System.Drawing.Point(263, 11);
            this.lblWaveScaleCaption.Margin = new System.Windows.Forms.Padding(8, 8, 4, 0);
            this.lblWaveScaleCaption.Name = "lblWaveScaleCaption";
            this.lblWaveScaleCaption.Size = new System.Drawing.Size(86, 28);
            this.lblWaveScaleCaption.TabIndex = 2;
            this.lblWaveScaleCaption.Text = "Thang Y:";
            // 
            // cmbWaveScale
            // 
            this.cmbWaveScale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWaveScale.FormattingEnabled = true;
            this.cmbWaveScale.Items.AddRange(new object[] {
            "+/-10 V",
            "+/-5 V",
            "+/-1 V",
            "Auto (zoom)"});
            this.cmbWaveScale.Location = new System.Drawing.Point(355, 7);
            this.cmbWaveScale.Margin = new System.Windows.Forms.Padding(2, 4, 10, 2);
            this.cmbWaveScale.Name = "cmbWaveScale";
            this.cmbWaveScale.Size = new System.Drawing.Size(125, 36);
            this.cmbWaveScale.TabIndex = 3;
            // 
            // lblWaveStatus
            // 
            this.lblWaveStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblWaveStatus.Location = new System.Drawing.Point(502, 9);
            this.lblWaveStatus.Margin = new System.Windows.Forms.Padding(12, 6, 2, 0);
            this.lblWaveStatus.Name = "lblWaveStatus";
            this.lblWaveStatus.Size = new System.Drawing.Size(395, 27);
            this.lblWaveStatus.TabIndex = 4;
            this.lblWaveStatus.Text = "256 mẫu / 8.533 ms @ 30 kHz | 10 FPS";
            this.lblWaveStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlWaveLive
            // 
            this.pnlWaveLive.BackColor = System.Drawing.Color.White;
            this.pnlWaveLive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlWaveLive.Location = new System.Drawing.Point(3, 41);
            this.pnlWaveLive.Margin = new System.Windows.Forms.Padding(3, 1, 3, 4);
            this.pnlWaveLive.Name = "pnlWaveLive";
            this.pnlWaveLive.Size = new System.Drawing.Size(1160, 102);
            this.pnlWaveLive.TabIndex = 1;
            // 
            // liveTableHost
            // 
            this.liveTableHost.Controls.Add(this.lblRawInfo);
            this.liveTableHost.Controls.Add(this.dgvSamples);
            this.liveTableHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.liveTableHost.Location = new System.Drawing.Point(3, 156);
            this.liveTableHost.Name = "liveTableHost";
            this.liveTableHost.Size = new System.Drawing.Size(1166, 110);
            this.liveTableHost.TabIndex = 1;
            // 
            // lblRawInfo
            // 
            this.lblRawInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblRawInfo.Location = new System.Drawing.Point(0, 88);
            this.lblRawInfo.Name = "lblRawInfo";
            this.lblRawInfo.Size = new System.Drawing.Size(1166, 22);
            this.lblRawInfo.TabIndex = 0;
            this.lblRawInfo.Text = "256 mẫu/kênh | 8 kênh | RAW 4108B";
            this.lblRawInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvSamples
            // 
            this.dgvSamples.AllowUserToAddRows = false;
            this.dgvSamples.AllowUserToDeleteRows = false;
            this.dgvSamples.AllowUserToResizeRows = false;
            this.dgvSamples.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSamples.BackgroundColor = System.Drawing.Color.White;
            this.dgvSamples.ColumnHeadersHeight = 28;
            this.dgvSamples.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSamples.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLiveIndex,
            this.colLiveCH1,
            this.colLiveCH2,
            this.colLiveCH3,
            this.colLiveCH4,
            this.colLiveCH5,
            this.colLiveCH6,
            this.colLiveCH7,
            this.colLiveCH8});
            this.dgvSamples.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSamples.Location = new System.Drawing.Point(0, 0);
            this.dgvSamples.MultiSelect = false;
            this.dgvSamples.Name = "dgvSamples";
            this.dgvSamples.ReadOnly = true;
            this.dgvSamples.RowHeadersVisible = false;
            this.dgvSamples.RowHeadersWidth = 62;
            this.dgvSamples.RowTemplate.Height = 23;
            this.dgvSamples.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSamples.Size = new System.Drawing.Size(1166, 110);
            this.dgvSamples.TabIndex = 1;
            this.dgvSamples.VirtualMode = true;
            // 
            // colLiveIndex
            // 
            this.colLiveIndex.FillWeight = 55F;
            this.colLiveIndex.HeaderText = "Mẫu #";
            this.colLiveIndex.MinimumWidth = 8;
            this.colLiveIndex.Name = "colLiveIndex";
            this.colLiveIndex.ReadOnly = true;
            // 
            // colLiveCH1
            // 
            this.colLiveCH1.HeaderText = "CH1 (V)";
            this.colLiveCH1.MinimumWidth = 8;
            this.colLiveCH1.Name = "colLiveCH1";
            this.colLiveCH1.ReadOnly = true;
            // 
            // colLiveCH2
            // 
            this.colLiveCH2.HeaderText = "CH2 (V)";
            this.colLiveCH2.MinimumWidth = 8;
            this.colLiveCH2.Name = "colLiveCH2";
            this.colLiveCH2.ReadOnly = true;
            // 
            // colLiveCH3
            // 
            this.colLiveCH3.HeaderText = "CH3 (V)";
            this.colLiveCH3.MinimumWidth = 8;
            this.colLiveCH3.Name = "colLiveCH3";
            this.colLiveCH3.ReadOnly = true;
            // 
            // colLiveCH4
            // 
            this.colLiveCH4.HeaderText = "CH4 (V)";
            this.colLiveCH4.MinimumWidth = 8;
            this.colLiveCH4.Name = "colLiveCH4";
            this.colLiveCH4.ReadOnly = true;
            // 
            // colLiveCH5
            // 
            this.colLiveCH5.HeaderText = "CH5 (V)";
            this.colLiveCH5.MinimumWidth = 8;
            this.colLiveCH5.Name = "colLiveCH5";
            this.colLiveCH5.ReadOnly = true;
            // 
            // colLiveCH6
            // 
            this.colLiveCH6.HeaderText = "CH6 (V)";
            this.colLiveCH6.MinimumWidth = 8;
            this.colLiveCH6.Name = "colLiveCH6";
            this.colLiveCH6.ReadOnly = true;
            // 
            // colLiveCH7
            // 
            this.colLiveCH7.HeaderText = "CH7 (V)";
            this.colLiveCH7.MinimumWidth = 8;
            this.colLiveCH7.Name = "colLiveCH7";
            this.colLiveCH7.ReadOnly = true;
            // 
            // colLiveCH8
            // 
            this.colLiveCH8.HeaderText = "CH8 (V)";
            this.colLiveCH8.MinimumWidth = 8;
            this.colLiveCH8.Name = "colLiveCH8";
            this.colLiveCH8.ReadOnly = true;
            // 
            // grpStats
            // 
            this.grpStats.BackColor = System.Drawing.Color.White;
            this.grpStats.Controls.Add(this.statsFlow);
            this.grpStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpStats.Location = new System.Drawing.Point(11, 563);
            this.grpStats.Name = "grpStats";
            this.grpStats.Padding = new System.Windows.Forms.Padding(10, 19, 10, 7);
            this.grpStats.Size = new System.Drawing.Size(1192, 259);
            this.grpStats.TabIndex = 3;
            this.grpStats.TabStop = false;
            this.grpStats.Text = "Thống kê RAW, chẩn đoán STM32 và ghi dữ liệu PC";
            // 
            // statsFlow
            // 
            this.statsFlow.AutoScroll = true;
            this.statsFlow.Controls.Add(this.lblDiagLine1);
            this.statsFlow.Controls.Add(this.lblPacket);
            this.statsFlow.Controls.Add(this.lblLost);
            this.statsFlow.Controls.Add(this.lblChecksum);
            this.statsFlow.Controls.Add(this.btnRecordStart);
            this.statsFlow.Controls.Add(this.btnRecordStop);
            this.statsFlow.Controls.Add(this.lblRecordInfo);
            this.statsFlow.Controls.Add(this.lblSequence);
            this.statsFlow.Controls.Add(this.lblDiscarded);
            this.statsFlow.Controls.Add(this.lblDiagLine2);
            this.statsFlow.Controls.Add(this.lblDiagLine3);
            this.statsFlow.Controls.Add(this.lblDiagLatency);
            this.statsFlow.Controls.Add(this.lblDiagCpuUsbLast);
            this.statsFlow.Controls.Add(this.lblDiagCpuUsbPeak);
            this.statsFlow.Controls.Add(this.lblDiagChunkLast);
            this.statsFlow.Controls.Add(this.lblDiagChunkPeak);
            this.statsFlow.Controls.Add(this.lblRecordTitle);
            this.statsFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statsFlow.Location = new System.Drawing.Point(10, 46);
            this.statsFlow.Name = "statsFlow";
            this.statsFlow.Padding = new System.Windows.Forms.Padding(2, 2, 2, 0);
            this.statsFlow.Size = new System.Drawing.Size(1172, 206);
            this.statsFlow.TabIndex = 0;
            // 
            // lblPacket
            // 
            this.lblPacket.Location = new System.Drawing.Point(7, 5);
            this.lblPacket.Margin = new System.Windows.Forms.Padding(5, 3, 5, 1);
            this.lblPacket.Name = "lblPacket";
            this.lblPacket.Size = new System.Drawing.Size(165, 26);
            this.lblPacket.TabIndex = 0;
            this.lblPacket.Text = "Khối hợp lệ: 0";
            this.lblPacket.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLost
            // 
            this.lblLost.Location = new System.Drawing.Point(182, 5);
            this.lblLost.Margin = new System.Windows.Forms.Padding(5, 3, 5, 1);
            this.lblLost.Name = "lblLost";
            this.lblLost.Size = new System.Drawing.Size(215, 26);
            this.lblLost.TabIndex = 1;
            this.lblLost.Text = "Khối thiếu (SEQ): 0";
            this.lblLost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblChecksum
            // 
            this.lblChecksum.Location = new System.Drawing.Point(407, 5);
            this.lblChecksum.Margin = new System.Windows.Forms.Padding(5, 3, 5, 1);
            this.lblChecksum.Name = "lblChecksum";
            this.lblChecksum.Size = new System.Drawing.Size(140, 26);
            this.lblChecksum.TabIndex = 2;
            this.lblChecksum.Text = "Lỗi CRC16: 0";
            this.lblChecksum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSequence
            // 
            this.lblSequence.Location = new System.Drawing.Point(557, 5);
            this.lblSequence.Margin = new System.Windows.Forms.Padding(5, 3, 5, 1);
            this.lblSequence.Name = "lblSequence";
            this.lblSequence.Size = new System.Drawing.Size(110, 26);
            this.lblSequence.TabIndex = 3;
            this.lblSequence.Text = "SEQ: -";
            this.lblSequence.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiscarded
            // 
            this.lblDiscarded.Location = new System.Drawing.Point(677, 5);
            this.lblDiscarded.Margin = new System.Windows.Forms.Padding(5, 3, 5, 1);
            this.lblDiscarded.Name = "lblDiscarded";
            this.lblDiscarded.Size = new System.Drawing.Size(165, 26);
            this.lblDiscarded.TabIndex = 4;
            this.lblDiscarded.Text = "Byte bỏ qua: 0";
            this.lblDiscarded.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiagLine1
            // 
            this.lblDiagLine1.Location = new System.Drawing.Point(7, 32);
            this.lblDiagLine1.Margin = new System.Windows.Forms.Padding(5, 0, 4, 0);
            this.lblDiagLine1.Name = "lblDiagLine1";
            this.lblDiagLine1.Size = new System.Drawing.Size(1050, 24);
            this.lblDiagLine1.TabIndex = 5;
            this.lblDiagLine1.Text = "STM32: chưa nhận gói DIAG 0x03";
            this.lblDiagLine1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiagLine2
            // 
            this.lblDiagLine2.Location = new System.Drawing.Point(7, 56);
            this.lblDiagLine2.Margin = new System.Windows.Forms.Padding(5, 0, 4, 0);
            this.lblDiagLine2.Name = "lblDiagLine2";
            this.lblDiagLine2.Size = new System.Drawing.Size(1050, 24);
            this.lblDiagLine2.TabIndex = 6;
            this.lblDiagLine2.Text = "Tốc độ IRQ/s – Lưu/s – Bỏ/s – RAW/s";
            this.lblDiagLine2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiagLine3
            // 
            this.lblDiagLine3.Location = new System.Drawing.Point(7, 80);
            this.lblDiagLine3.Margin = new System.Windows.Forms.Padding(5, 0, 4, 0);
            this.lblDiagLine3.Name = "lblDiagLine3";
            this.lblDiagLine3.Size = new System.Drawing.Size(1050, 24);
            this.lblDiagLine3.TabIndex = 7;
            this.lblDiagLine3.Text = "Buffer A/B – USB BUSY – FAIL – Uptime";
            this.lblDiagLine3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiagLatency
            // 
            this.lblDiagLatency.Location = new System.Drawing.Point(7, 104);
            this.lblDiagLatency.Margin = new System.Windows.Forms.Padding(5, 0, 4, 0);
            this.lblDiagLatency.Name = "lblDiagLatency";
            this.lblDiagLatency.Size = new System.Drawing.Size(1050, 24);
            this.lblDiagLatency.TabIndex = 8;
            this.lblDiagLatency.Text = "Độ trễ buffer: đang chờ DIAG v3...";
            this.lblDiagLatency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiagCpuUsbLast
            // 
            this.lblDiagCpuUsbLast.Location = new System.Drawing.Point(7, 128);
            this.lblDiagCpuUsbLast.Margin = new System.Windows.Forms.Padding(5, 0, 4, 0);
            this.lblDiagCpuUsbLast.Name = "lblDiagCpuUsbLast";
            this.lblDiagCpuUsbLast.Size = new System.Drawing.Size(1050, 24);
            this.lblDiagCpuUsbLast.TabIndex = 9;
            this.lblDiagCpuUsbLast.Text = "KHUNG CUOI: CPU tao RAW / USB cho TxState";
            this.lblDiagCpuUsbLast.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiagCpuUsbPeak
            // 
            this.lblDiagCpuUsbPeak.Location = new System.Drawing.Point(7, 152);
            this.lblDiagCpuUsbPeak.Margin = new System.Windows.Forms.Padding(5, 0, 4, 0);
            this.lblDiagCpuUsbPeak.Name = "lblDiagCpuUsbPeak";
            this.lblDiagCpuUsbPeak.Size = new System.Drawing.Size(1050, 24);
            this.lblDiagCpuUsbPeak.TabIndex = 10;
            this.lblDiagCpuUsbPeak.Text = "TAI HOLD MAX: CPU va USB cua cung mot khung";
            this.lblDiagCpuUsbPeak.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiagChunkLast
            // 
            this.lblDiagChunkLast.Location = new System.Drawing.Point(7, 176);
            this.lblDiagChunkLast.Margin = new System.Windows.Forms.Padding(5, 0, 4, 0);
            this.lblDiagChunkLast.Name = "lblDiagChunkLast";
            this.lblDiagChunkLast.Size = new System.Drawing.Size(1050, 24);
            this.lblDiagChunkLast.TabIndex = 11;
            this.lblDiagChunkLast.Text = "CHUNK USB - CUOI: cho DIAG v5...";
            this.lblDiagChunkLast.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDiagChunkPeak
            // 
            this.lblDiagChunkPeak.Location = new System.Drawing.Point(7, 200);
            this.lblDiagChunkPeak.Margin = new System.Windows.Forms.Padding(5, 0, 4, 0);
            this.lblDiagChunkPeak.Name = "lblDiagChunkPeak";
            this.lblDiagChunkPeak.Size = new System.Drawing.Size(1050, 24);
            this.lblDiagChunkPeak.TabIndex = 12;
            this.lblDiagChunkPeak.Text = "CHUNK USB - HOLD MAX: cho DIAG v5...";
            this.lblDiagChunkPeak.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRecordTitle
            // 
            this.lblRecordTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRecordTitle.Location = new System.Drawing.Point(7, 227);
            this.lblRecordTitle.Margin = new System.Windows.Forms.Padding(5, 3, 2, 0);
            this.lblRecordTitle.Name = "lblRecordTitle";
            this.lblRecordTitle.Size = new System.Drawing.Size(1070, 20);
            this.lblRecordTitle.TabIndex = 13;
            this.lblRecordTitle.Text = "GHI DỮ LIỆU RAW VÀO MÁY TÍNH (.bin)";
            this.lblRecordTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnRecordStart
            // 
            this.btnRecordStart.Location = new System.Drawing.Point(4, 250);
            this.btnRecordStart.Margin = new System.Windows.Forms.Padding(2, 3, 6, 2);
            this.btnRecordStart.Name = "btnRecordStart";
            this.btnRecordStart.Size = new System.Drawing.Size(140, 31);
            this.btnRecordStart.TabIndex = 14;
            this.btnRecordStart.Text = "Bắt đầu ghi PC";
            this.btnRecordStart.UseVisualStyleBackColor = true;
            // 
            // btnRecordStop
            // 
            this.btnRecordStop.Location = new System.Drawing.Point(152, 250);
            this.btnRecordStop.Margin = new System.Windows.Forms.Padding(2, 3, 6, 2);
            this.btnRecordStop.Name = "btnRecordStop";
            this.btnRecordStop.Size = new System.Drawing.Size(125, 31);
            this.btnRecordStop.TabIndex = 15;
            this.btnRecordStop.Text = "Dừng ghi PC";
            this.btnRecordStop.UseVisualStyleBackColor = true;
            // 
            // lblRecordInfo
            // 
            this.lblRecordInfo.Location = new System.Drawing.Point(287, 250);
            this.lblRecordInfo.Margin = new System.Windows.Forms.Padding(4, 3, 0, 0);
            this.lblRecordInfo.Name = "lblRecordInfo";
            this.lblRecordInfo.Size = new System.Drawing.Size(740, 31);
            this.lblRecordInfo.TabIndex = 16;
            this.lblRecordInfo.Text = "Chưa ghi dữ liệu";
            this.lblRecordInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabReplay
            // 
            this.tabReplay.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(251)))));
            this.tabReplay.Controls.Add(this.replayRoot);
            this.tabReplay.Location = new System.Drawing.Point(4, 45);
            this.tabReplay.Name = "tabReplay";
            this.tabReplay.Padding = new System.Windows.Forms.Padding(9);
            this.tabReplay.Size = new System.Drawing.Size(1232, 851);
            this.tabReplay.TabIndex = 1;
            this.tabReplay.Text = "Xem lại file BIN";
            // 
            // replayRoot
            // 
            this.replayRoot.ColumnCount = 1;
            this.replayRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.replayRoot.Controls.Add(this.grpReplay, 0, 0);
            this.replayRoot.Controls.Add(this.grpReplayValues, 0, 1);
            this.replayRoot.Controls.Add(this.grpReplayRaw, 0, 2);
            this.replayRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replayRoot.Location = new System.Drawing.Point(9, 9);
            this.replayRoot.Name = "replayRoot";
            this.replayRoot.Padding = new System.Windows.Forms.Padding(7);
            this.replayRoot.RowCount = 3;
            this.replayRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 164F));
            this.replayRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 135F));
            this.replayRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.replayRoot.Size = new System.Drawing.Size(1214, 833);
            this.replayRoot.TabIndex = 0;
            // 
            // grpReplay
            // 
            this.grpReplay.BackColor = System.Drawing.Color.White;
            this.grpReplay.Controls.Add(this.replayLayout);
            this.grpReplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpReplay.Location = new System.Drawing.Point(10, 10);
            this.grpReplay.Name = "grpReplay";
            this.grpReplay.Padding = new System.Windows.Forms.Padding(10, 19, 10, 7);
            this.grpReplay.Size = new System.Drawing.Size(1194, 158);
            this.grpReplay.TabIndex = 0;
            this.grpReplay.TabStop = false;
            this.grpReplay.Text = "Điều khiển xem lại file BIN";
            // 
            // replayLayout
            // 
            this.replayLayout.ColumnCount = 1;
            this.replayLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.replayLayout.Controls.Add(this.replayControls, 0, 0);
            this.replayLayout.Controls.Add(this.replayCsvTools, 0, 1);
            this.replayLayout.Controls.Add(this.replayPositionPanel, 0, 2);
            this.replayLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replayLayout.Location = new System.Drawing.Point(10, 46);
            this.replayLayout.Name = "replayLayout";
            this.replayLayout.RowCount = 3;
            this.replayLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.replayLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.replayLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.replayLayout.Size = new System.Drawing.Size(1174, 105);
            this.replayLayout.TabIndex = 0;
            // 
            // replayControls
            // 
            this.replayControls.AutoScroll = true;
            this.replayControls.Controls.Add(this.btnReplayOpen);
            this.replayControls.Controls.Add(this.btnReplayClose);
            this.replayControls.Controls.Add(this.btnReplayPrev);
            this.replayControls.Controls.Add(this.btnReplayPlay);
            this.replayControls.Controls.Add(this.btnReplayNext);
            this.replayControls.Controls.Add(this.lblReplayHzCaption);
            this.replayControls.Controls.Add(this.nudReplayHz);
            this.replayControls.Controls.Add(this.lblReplaySecondsCaption);
            this.replayControls.Controls.Add(this.nudReplaySeconds);
            this.replayControls.Controls.Add(this.btnReplayJump);
            this.replayControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replayControls.Location = new System.Drawing.Point(3, 3);
            this.replayControls.Name = "replayControls";
            this.replayControls.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.replayControls.Size = new System.Drawing.Size(1168, 38);
            this.replayControls.TabIndex = 0;
            this.replayControls.WrapContents = false;
            // 
            // btnReplayOpen
            // 
            this.btnReplayOpen.Location = new System.Drawing.Point(2, 5);
            this.btnReplayOpen.Margin = new System.Windows.Forms.Padding(2, 3, 6, 2);
            this.btnReplayOpen.Name = "btnReplayOpen";
            this.btnReplayOpen.Size = new System.Drawing.Size(115, 29);
            this.btnReplayOpen.TabIndex = 0;
            this.btnReplayOpen.Text = "Mở file BIN";
            this.btnReplayOpen.UseVisualStyleBackColor = true;
            // 
            // btnReplayClose
            // 
            this.btnReplayClose.Location = new System.Drawing.Point(125, 5);
            this.btnReplayClose.Margin = new System.Windows.Forms.Padding(2, 3, 6, 2);
            this.btnReplayClose.Name = "btnReplayClose";
            this.btnReplayClose.Size = new System.Drawing.Size(100, 29);
            this.btnReplayClose.TabIndex = 1;
            this.btnReplayClose.Text = "Đóng file";
            this.btnReplayClose.UseVisualStyleBackColor = true;
            // 
            // btnReplayPrev
            // 
            this.btnReplayPrev.Location = new System.Drawing.Point(233, 5);
            this.btnReplayPrev.Margin = new System.Windows.Forms.Padding(2, 3, 6, 2);
            this.btnReplayPrev.Name = "btnReplayPrev";
            this.btnReplayPrev.Size = new System.Drawing.Size(72, 29);
            this.btnReplayPrev.TabIndex = 2;
            this.btnReplayPrev.Text = "< Khối";
            this.btnReplayPrev.UseVisualStyleBackColor = true;
            // 
            // btnReplayPlay
            // 
            this.btnReplayPlay.Location = new System.Drawing.Point(313, 5);
            this.btnReplayPlay.Margin = new System.Windows.Forms.Padding(2, 3, 6, 2);
            this.btnReplayPlay.Name = "btnReplayPlay";
            this.btnReplayPlay.Size = new System.Drawing.Size(85, 29);
            this.btnReplayPlay.TabIndex = 3;
            this.btnReplayPlay.Text = "Phát";
            this.btnReplayPlay.UseVisualStyleBackColor = true;
            // 
            // btnReplayNext
            // 
            this.btnReplayNext.Location = new System.Drawing.Point(406, 5);
            this.btnReplayNext.Margin = new System.Windows.Forms.Padding(2, 3, 6, 2);
            this.btnReplayNext.Name = "btnReplayNext";
            this.btnReplayNext.Size = new System.Drawing.Size(72, 29);
            this.btnReplayNext.TabIndex = 4;
            this.btnReplayNext.Text = "Khối >";
            this.btnReplayNext.UseVisualStyleBackColor = true;
            // 
            // lblReplayHzCaption
            // 
            this.lblReplayHzCaption.AutoSize = true;
            this.lblReplayHzCaption.Location = new System.Drawing.Point(494, 11);
            this.lblReplayHzCaption.Margin = new System.Windows.Forms.Padding(10, 9, 1, 0);
            this.lblReplayHzCaption.Name = "lblReplayHzCaption";
            this.lblReplayHzCaption.Size = new System.Drawing.Size(39, 28);
            this.lblReplayHzCaption.TabIndex = 5;
            this.lblReplayHzCaption.Text = "Hz:";
            // 
            // nudReplayHz
            // 
            this.nudReplayHz.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudReplayHz.Location = new System.Drawing.Point(535, 6);
            this.nudReplayHz.Margin = new System.Windows.Forms.Padding(1, 4, 3, 0);
            this.nudReplayHz.Maximum = new decimal(new int[] {
            200000,
            0,
            0,
            0});
            this.nudReplayHz.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudReplayHz.Name = "nudReplayHz";
            this.nudReplayHz.Size = new System.Drawing.Size(91, 34);
            this.nudReplayHz.TabIndex = 6;
            this.nudReplayHz.Value = new decimal(new int[] {
            30000,
            0,
            0,
            0});
            // 
            // lblReplaySecondsCaption
            // 
            this.lblReplaySecondsCaption.AutoSize = true;
            this.lblReplaySecondsCaption.Location = new System.Drawing.Point(637, 11);
            this.lblReplaySecondsCaption.Margin = new System.Windows.Forms.Padding(8, 9, 1, 0);
            this.lblReplaySecondsCaption.Name = "lblReplaySecondsCaption";
            this.lblReplaySecondsCaption.Size = new System.Drawing.Size(93, 28);
            this.lblReplaySecondsCaption.TabIndex = 7;
            this.lblReplaySecondsCaption.Text = "Đến giây:";
            // 
            // nudReplaySeconds
            // 
            this.nudReplaySeconds.DecimalPlaces = 2;
            this.nudReplaySeconds.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudReplaySeconds.Location = new System.Drawing.Point(732, 6);
            this.nudReplaySeconds.Margin = new System.Windows.Forms.Padding(1, 4, 3, 0);
            this.nudReplaySeconds.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.nudReplaySeconds.Name = "nudReplaySeconds";
            this.nudReplaySeconds.Size = new System.Drawing.Size(90, 34);
            this.nudReplaySeconds.TabIndex = 8;
            // 
            // btnReplayJump
            // 
            this.btnReplayJump.Location = new System.Drawing.Point(827, 5);
            this.btnReplayJump.Margin = new System.Windows.Forms.Padding(2, 3, 6, 2);
            this.btnReplayJump.Name = "btnReplayJump";
            this.btnReplayJump.Size = new System.Drawing.Size(55, 29);
            this.btnReplayJump.TabIndex = 9;
            this.btnReplayJump.Text = "Đến";
            this.btnReplayJump.UseVisualStyleBackColor = true;
            // 
            // replayCsvTools
            // 
            this.replayCsvTools.AutoScroll = true;
            this.replayCsvTools.Controls.Add(this.btnReplayExportCsv);
            this.replayCsvTools.Controls.Add(this.btnReplayCancelCsv);
            this.replayCsvTools.Controls.Add(this.prgCsvExport);
            this.replayCsvTools.Controls.Add(this.lblCsvExportStatus);
            this.replayCsvTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replayCsvTools.Location = new System.Drawing.Point(3, 47);
            this.replayCsvTools.Name = "replayCsvTools";
            this.replayCsvTools.Size = new System.Drawing.Size(1168, 30);
            this.replayCsvTools.TabIndex = 1;
            this.replayCsvTools.WrapContents = false;
            // 
            // btnReplayExportCsv
            // 
            this.btnReplayExportCsv.Location = new System.Drawing.Point(2, 3);
            this.btnReplayExportCsv.Margin = new System.Windows.Forms.Padding(2, 3, 6, 2);
            this.btnReplayExportCsv.Name = "btnReplayExportCsv";
            this.btnReplayExportCsv.Size = new System.Drawing.Size(153, 29);
            this.btnReplayExportCsv.TabIndex = 0;
            this.btnReplayExportCsv.Text = "Xuất toàn bộ CSV";
            // 
            // btnReplayCancelCsv
            // 
            this.btnReplayCancelCsv.Location = new System.Drawing.Point(163, 3);
            this.btnReplayCancelCsv.Margin = new System.Windows.Forms.Padding(2, 3, 10, 2);
            this.btnReplayCancelCsv.Name = "btnReplayCancelCsv";
            this.btnReplayCancelCsv.Size = new System.Drawing.Size(98, 29);
            this.btnReplayCancelCsv.TabIndex = 1;
            this.btnReplayCancelCsv.Text = "Hủy xuất";
            // 
            // prgCsvExport
            // 
            this.prgCsvExport.Location = new System.Drawing.Point(273, 7);
            this.prgCsvExport.Margin = new System.Windows.Forms.Padding(2, 7, 9, 2);
            this.prgCsvExport.Maximum = 1000;
            this.prgCsvExport.Name = "prgCsvExport";
            this.prgCsvExport.Size = new System.Drawing.Size(165, 21);
            this.prgCsvExport.TabIndex = 2;
            // 
            // lblCsvExportStatus
            // 
            this.lblCsvExportStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblCsvExportStatus.Location = new System.Drawing.Point(449, 4);
            this.lblCsvExportStatus.Margin = new System.Windows.Forms.Padding(2, 4, 2, 0);
            this.lblCsvExportStatus.Name = "lblCsvExportStatus";
            this.lblCsvExportStatus.Size = new System.Drawing.Size(565, 26);
            this.lblCsvExportStatus.TabIndex = 3;
            this.lblCsvExportStatus.Text = "Chưa xuất CSV | Dữ liệu điện áp ±10 V";
            this.lblCsvExportStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // replayPositionPanel
            // 
            this.replayPositionPanel.Controls.Add(this.trkReplay);
            this.replayPositionPanel.Controls.Add(this.lblReplayInfo);
            this.replayPositionPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replayPositionPanel.Location = new System.Drawing.Point(3, 83);
            this.replayPositionPanel.Name = "replayPositionPanel";
            this.replayPositionPanel.Size = new System.Drawing.Size(1168, 19);
            this.replayPositionPanel.TabIndex = 2;
            // 
            // trkReplay
            // 
            this.trkReplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trkReplay.LargeChange = 20;
            this.trkReplay.Location = new System.Drawing.Point(0, 0);
            this.trkReplay.Maximum = 0;
            this.trkReplay.Name = "trkReplay";
            this.trkReplay.Size = new System.Drawing.Size(1168, 0);
            this.trkReplay.TabIndex = 0;
            this.trkReplay.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // lblReplayInfo
            // 
            this.lblReplayInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblReplayInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblReplayInfo.Location = new System.Drawing.Point(0, -4);
            this.lblReplayInfo.Name = "lblReplayInfo";
            this.lblReplayInfo.Size = new System.Drawing.Size(1168, 23);
            this.lblReplayInfo.TabIndex = 1;
            this.lblReplayInfo.Text = "Chưa mở file .bin | Không cần kết nối STM32";
            this.lblReplayInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpReplayValues
            // 
            this.grpReplayValues.BackColor = System.Drawing.Color.White;
            this.grpReplayValues.Controls.Add(this.replayValuesGrid);
            this.grpReplayValues.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpReplayValues.Location = new System.Drawing.Point(10, 174);
            this.grpReplayValues.Name = "grpReplayValues";
            this.grpReplayValues.Padding = new System.Windows.Forms.Padding(10, 19, 10, 7);
            this.grpReplayValues.Size = new System.Drawing.Size(1194, 129);
            this.grpReplayValues.TabIndex = 1;
            this.grpReplayValues.TabStop = false;
            this.grpReplayValues.Text = "Điện áp trung bình – khối RAW đang xem";
            // 
            // replayValuesGrid
            // 
            this.replayValuesGrid.ColumnCount = 4;
            this.replayValuesGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.replayValuesGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.replayValuesGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.replayValuesGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.replayValuesGrid.Controls.Add(this.lblReplayCH1, 0, 0);
            this.replayValuesGrid.Controls.Add(this.lblReplayCH2, 1, 0);
            this.replayValuesGrid.Controls.Add(this.lblReplayCH3, 2, 0);
            this.replayValuesGrid.Controls.Add(this.lblReplayCH4, 3, 0);
            this.replayValuesGrid.Controls.Add(this.lblReplayCH5, 0, 1);
            this.replayValuesGrid.Controls.Add(this.lblReplayCH6, 1, 1);
            this.replayValuesGrid.Controls.Add(this.lblReplayCH7, 2, 1);
            this.replayValuesGrid.Controls.Add(this.lblReplayCH8, 3, 1);
            this.replayValuesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replayValuesGrid.Location = new System.Drawing.Point(10, 46);
            this.replayValuesGrid.Name = "replayValuesGrid";
            this.replayValuesGrid.RowCount = 2;
            this.replayValuesGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.replayValuesGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.replayValuesGrid.Size = new System.Drawing.Size(1174, 76);
            this.replayValuesGrid.TabIndex = 0;
            // 
            // lblReplayCH1
            // 
            this.lblReplayCH1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblReplayCH1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReplayCH1.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblReplayCH1.Location = new System.Drawing.Point(3, 3);
            this.lblReplayCH1.Margin = new System.Windows.Forms.Padding(3);
            this.lblReplayCH1.Name = "lblReplayCH1";
            this.lblReplayCH1.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblReplayCH1.Size = new System.Drawing.Size(287, 32);
            this.lblReplayCH1.TabIndex = 0;
            this.lblReplayCH1.Text = "CH1: ---.---- V";
            this.lblReplayCH1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblReplayCH2
            // 
            this.lblReplayCH2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblReplayCH2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReplayCH2.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblReplayCH2.Location = new System.Drawing.Point(296, 3);
            this.lblReplayCH2.Margin = new System.Windows.Forms.Padding(3);
            this.lblReplayCH2.Name = "lblReplayCH2";
            this.lblReplayCH2.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblReplayCH2.Size = new System.Drawing.Size(287, 32);
            this.lblReplayCH2.TabIndex = 1;
            this.lblReplayCH2.Text = "CH2: ---.---- V";
            this.lblReplayCH2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblReplayCH3
            // 
            this.lblReplayCH3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblReplayCH3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReplayCH3.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblReplayCH3.Location = new System.Drawing.Point(589, 3);
            this.lblReplayCH3.Margin = new System.Windows.Forms.Padding(3);
            this.lblReplayCH3.Name = "lblReplayCH3";
            this.lblReplayCH3.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblReplayCH3.Size = new System.Drawing.Size(287, 32);
            this.lblReplayCH3.TabIndex = 2;
            this.lblReplayCH3.Text = "CH3: ---.---- V";
            this.lblReplayCH3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblReplayCH4
            // 
            this.lblReplayCH4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblReplayCH4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReplayCH4.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblReplayCH4.Location = new System.Drawing.Point(882, 3);
            this.lblReplayCH4.Margin = new System.Windows.Forms.Padding(3);
            this.lblReplayCH4.Name = "lblReplayCH4";
            this.lblReplayCH4.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblReplayCH4.Size = new System.Drawing.Size(289, 32);
            this.lblReplayCH4.TabIndex = 3;
            this.lblReplayCH4.Text = "CH4: ---.---- V";
            this.lblReplayCH4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblReplayCH5
            // 
            this.lblReplayCH5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblReplayCH5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReplayCH5.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblReplayCH5.Location = new System.Drawing.Point(3, 41);
            this.lblReplayCH5.Margin = new System.Windows.Forms.Padding(3);
            this.lblReplayCH5.Name = "lblReplayCH5";
            this.lblReplayCH5.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblReplayCH5.Size = new System.Drawing.Size(287, 32);
            this.lblReplayCH5.TabIndex = 4;
            this.lblReplayCH5.Text = "CH5: ---.---- V";
            this.lblReplayCH5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblReplayCH6
            // 
            this.lblReplayCH6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblReplayCH6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReplayCH6.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblReplayCH6.Location = new System.Drawing.Point(296, 41);
            this.lblReplayCH6.Margin = new System.Windows.Forms.Padding(3);
            this.lblReplayCH6.Name = "lblReplayCH6";
            this.lblReplayCH6.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblReplayCH6.Size = new System.Drawing.Size(287, 32);
            this.lblReplayCH6.TabIndex = 5;
            this.lblReplayCH6.Text = "CH6: ---.---- V";
            this.lblReplayCH6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblReplayCH7
            // 
            this.lblReplayCH7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblReplayCH7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReplayCH7.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblReplayCH7.Location = new System.Drawing.Point(589, 41);
            this.lblReplayCH7.Margin = new System.Windows.Forms.Padding(3);
            this.lblReplayCH7.Name = "lblReplayCH7";
            this.lblReplayCH7.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblReplayCH7.Size = new System.Drawing.Size(287, 32);
            this.lblReplayCH7.TabIndex = 6;
            this.lblReplayCH7.Text = "CH7: ---.---- V";
            this.lblReplayCH7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblReplayCH8
            // 
            this.lblReplayCH8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(250)))));
            this.lblReplayCH8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReplayCH8.Font = new System.Drawing.Font("Segoe UI", 11.2F, System.Drawing.FontStyle.Bold);
            this.lblReplayCH8.Location = new System.Drawing.Point(882, 41);
            this.lblReplayCH8.Margin = new System.Windows.Forms.Padding(3);
            this.lblReplayCH8.Name = "lblReplayCH8";
            this.lblReplayCH8.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblReplayCH8.Size = new System.Drawing.Size(289, 32);
            this.lblReplayCH8.TabIndex = 7;
            this.lblReplayCH8.Text = "CH8: ---.---- V";
            this.lblReplayCH8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpReplayRaw
            // 
            this.grpReplayRaw.BackColor = System.Drawing.Color.White;
            this.grpReplayRaw.Controls.Add(this.replaySplit);
            this.grpReplayRaw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpReplayRaw.Location = new System.Drawing.Point(10, 309);
            this.grpReplayRaw.Name = "grpReplayRaw";
            this.grpReplayRaw.Padding = new System.Windows.Forms.Padding(10, 19, 10, 7);
            this.grpReplayRaw.Size = new System.Drawing.Size(1194, 514);
            this.grpReplayRaw.TabIndex = 2;
            this.grpReplayRaw.TabStop = false;
            this.grpReplayRaw.Text = "Đồ thị và bảng dữ liệu file BIN – 256 mẫu × 8 kênh";
            // 
            // replaySplit
            // 
            this.replaySplit.ColumnCount = 1;
            this.replaySplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.replaySplit.Controls.Add(this.replayChartLayout, 0, 0);
            this.replaySplit.Controls.Add(this.replayTableHost, 0, 1);
            this.replaySplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replaySplit.Location = new System.Drawing.Point(10, 46);
            this.replaySplit.Name = "replaySplit";
            this.replaySplit.RowCount = 2;
            this.replaySplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 57F));
            this.replaySplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 43F));
            this.replaySplit.Size = new System.Drawing.Size(1174, 461);
            this.replaySplit.TabIndex = 0;
            // 
            // replayChartLayout
            // 
            this.replayChartLayout.ColumnCount = 1;
            this.replayChartLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.replayChartLayout.Controls.Add(this.replayTools, 0, 0);
            this.replayChartLayout.Controls.Add(this.pnlWaveReplay, 0, 1);
            this.replayChartLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replayChartLayout.Location = new System.Drawing.Point(3, 3);
            this.replayChartLayout.Name = "replayChartLayout";
            this.replayChartLayout.RowCount = 2;
            this.replayChartLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.replayChartLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.replayChartLayout.Size = new System.Drawing.Size(1168, 256);
            this.replayChartLayout.TabIndex = 0;
            // 
            // replayTools
            // 
            this.replayTools.AutoScroll = true;
            this.replayTools.Controls.Add(this.lblReplayChannelCaption);
            this.replayTools.Controls.Add(this.cmbReplayChannel);
            this.replayTools.Controls.Add(this.lblReplayScaleCaption);
            this.replayTools.Controls.Add(this.cmbReplayScale);
            this.replayTools.Controls.Add(this.lblReplayWaveStatus);
            this.replayTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replayTools.Location = new System.Drawing.Point(3, 3);
            this.replayTools.Name = "replayTools";
            this.replayTools.Padding = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.replayTools.Size = new System.Drawing.Size(1162, 34);
            this.replayTools.TabIndex = 0;
            this.replayTools.WrapContents = false;
            // 
            // lblReplayChannelCaption
            // 
            this.lblReplayChannelCaption.AutoSize = true;
            this.lblReplayChannelCaption.Location = new System.Drawing.Point(6, 11);
            this.lblReplayChannelCaption.Margin = new System.Windows.Forms.Padding(3, 8, 4, 0);
            this.lblReplayChannelCaption.Name = "lblReplayChannelCaption";
            this.lblReplayChannelCaption.Size = new System.Drawing.Size(85, 28);
            this.lblReplayChannelCaption.TabIndex = 0;
            this.lblReplayChannelCaption.Text = "Kênh vẽ:";
            // 
            // cmbReplayChannel
            // 
            this.cmbReplayChannel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReplayChannel.FormattingEnabled = true;
            this.cmbReplayChannel.Items.AddRange(new object[] {
            "Tất cả 8 kênh",
            "CH1",
            "CH2",
            "CH3",
            "CH4",
            "CH5",
            "CH6",
            "CH7",
            "CH8"});
            this.cmbReplayChannel.Location = new System.Drawing.Point(97, 7);
            this.cmbReplayChannel.Margin = new System.Windows.Forms.Padding(2, 4, 10, 2);
            this.cmbReplayChannel.Name = "cmbReplayChannel";
            this.cmbReplayChannel.Size = new System.Drawing.Size(148, 36);
            this.cmbReplayChannel.TabIndex = 1;
            // 
            // lblReplayScaleCaption
            // 
            this.lblReplayScaleCaption.AutoSize = true;
            this.lblReplayScaleCaption.Location = new System.Drawing.Point(263, 11);
            this.lblReplayScaleCaption.Margin = new System.Windows.Forms.Padding(8, 8, 4, 0);
            this.lblReplayScaleCaption.Name = "lblReplayScaleCaption";
            this.lblReplayScaleCaption.Size = new System.Drawing.Size(86, 28);
            this.lblReplayScaleCaption.TabIndex = 2;
            this.lblReplayScaleCaption.Text = "Thang Y:";
            // 
            // cmbReplayScale
            // 
            this.cmbReplayScale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReplayScale.FormattingEnabled = true;
            this.cmbReplayScale.Items.AddRange(new object[] {
            "+/-10 V",
            "+/-5 V",
            "+/-1 V",
            "Auto (zoom)"});
            this.cmbReplayScale.Location = new System.Drawing.Point(355, 7);
            this.cmbReplayScale.Margin = new System.Windows.Forms.Padding(2, 4, 10, 2);
            this.cmbReplayScale.Name = "cmbReplayScale";
            this.cmbReplayScale.Size = new System.Drawing.Size(125, 36);
            this.cmbReplayScale.TabIndex = 3;
            // 
            // lblReplayWaveStatus
            // 
            this.lblReplayWaveStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblReplayWaveStatus.Location = new System.Drawing.Point(502, 9);
            this.lblReplayWaveStatus.Margin = new System.Windows.Forms.Padding(12, 6, 2, 0);
            this.lblReplayWaveStatus.Name = "lblReplayWaveStatus";
            this.lblReplayWaveStatus.Size = new System.Drawing.Size(405, 27);
            this.lblReplayWaveStatus.TabIndex = 4;
            this.lblReplayWaveStatus.Text = "Chưa có dữ liệu file BIN";
            this.lblReplayWaveStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlWaveReplay
            // 
            this.pnlWaveReplay.BackColor = System.Drawing.Color.White;
            this.pnlWaveReplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlWaveReplay.Location = new System.Drawing.Point(3, 41);
            this.pnlWaveReplay.Margin = new System.Windows.Forms.Padding(3, 1, 3, 4);
            this.pnlWaveReplay.Name = "pnlWaveReplay";
            this.pnlWaveReplay.Size = new System.Drawing.Size(1162, 211);
            this.pnlWaveReplay.TabIndex = 1;
            // 
            // replayTableHost
            // 
            this.replayTableHost.Controls.Add(this.lblReplayRawInfo);
            this.replayTableHost.Controls.Add(this.dgvReplaySamples);
            this.replayTableHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replayTableHost.Location = new System.Drawing.Point(3, 265);
            this.replayTableHost.Name = "replayTableHost";
            this.replayTableHost.Size = new System.Drawing.Size(1168, 193);
            this.replayTableHost.TabIndex = 1;
            // 
            // lblReplayRawInfo
            // 
            this.lblReplayRawInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblReplayRawInfo.Location = new System.Drawing.Point(0, 171);
            this.lblReplayRawInfo.Name = "lblReplayRawInfo";
            this.lblReplayRawInfo.Size = new System.Drawing.Size(1168, 22);
            this.lblReplayRawInfo.TabIndex = 0;
            this.lblReplayRawInfo.Text = "Đọc file BIN theo từng khối 4.108 byte";
            this.lblReplayRawInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvReplaySamples
            // 
            this.dgvReplaySamples.AllowUserToAddRows = false;
            this.dgvReplaySamples.AllowUserToDeleteRows = false;
            this.dgvReplaySamples.AllowUserToResizeRows = false;
            this.dgvReplaySamples.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReplaySamples.BackgroundColor = System.Drawing.Color.White;
            this.dgvReplaySamples.ColumnHeadersHeight = 28;
            this.dgvReplaySamples.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReplaySamples.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colReplayIndex,
            this.colReplayCH1,
            this.colReplayCH2,
            this.colReplayCH3,
            this.colReplayCH4,
            this.colReplayCH5,
            this.colReplayCH6,
            this.colReplayCH7,
            this.colReplayCH8});
            this.dgvReplaySamples.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReplaySamples.Location = new System.Drawing.Point(0, 0);
            this.dgvReplaySamples.MultiSelect = false;
            this.dgvReplaySamples.Name = "dgvReplaySamples";
            this.dgvReplaySamples.ReadOnly = true;
            this.dgvReplaySamples.RowHeadersVisible = false;
            this.dgvReplaySamples.RowHeadersWidth = 62;
            this.dgvReplaySamples.RowTemplate.Height = 23;
            this.dgvReplaySamples.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReplaySamples.Size = new System.Drawing.Size(1168, 193);
            this.dgvReplaySamples.TabIndex = 1;
            this.dgvReplaySamples.VirtualMode = true;
            // 
            // colReplayIndex
            // 
            this.colReplayIndex.FillWeight = 55F;
            this.colReplayIndex.HeaderText = "Mẫu #";
            this.colReplayIndex.MinimumWidth = 8;
            this.colReplayIndex.Name = "colReplayIndex";
            this.colReplayIndex.ReadOnly = true;
            // 
            // colReplayCH1
            // 
            this.colReplayCH1.HeaderText = "CH1 (V)";
            this.colReplayCH1.MinimumWidth = 8;
            this.colReplayCH1.Name = "colReplayCH1";
            this.colReplayCH1.ReadOnly = true;
            // 
            // colReplayCH2
            // 
            this.colReplayCH2.HeaderText = "CH2 (V)";
            this.colReplayCH2.MinimumWidth = 8;
            this.colReplayCH2.Name = "colReplayCH2";
            this.colReplayCH2.ReadOnly = true;
            // 
            // colReplayCH3
            // 
            this.colReplayCH3.HeaderText = "CH3 (V)";
            this.colReplayCH3.MinimumWidth = 8;
            this.colReplayCH3.Name = "colReplayCH3";
            this.colReplayCH3.ReadOnly = true;
            // 
            // colReplayCH4
            // 
            this.colReplayCH4.HeaderText = "CH4 (V)";
            this.colReplayCH4.MinimumWidth = 8;
            this.colReplayCH4.Name = "colReplayCH4";
            this.colReplayCH4.ReadOnly = true;
            // 
            // colReplayCH5
            // 
            this.colReplayCH5.HeaderText = "CH5 (V)";
            this.colReplayCH5.MinimumWidth = 8;
            this.colReplayCH5.Name = "colReplayCH5";
            this.colReplayCH5.ReadOnly = true;
            // 
            // colReplayCH6
            // 
            this.colReplayCH6.HeaderText = "CH6 (V)";
            this.colReplayCH6.MinimumWidth = 8;
            this.colReplayCH6.Name = "colReplayCH6";
            this.colReplayCH6.ReadOnly = true;
            // 
            // colReplayCH7
            // 
            this.colReplayCH7.HeaderText = "CH7 (V)";
            this.colReplayCH7.MinimumWidth = 8;
            this.colReplayCH7.Name = "colReplayCH7";
            this.colReplayCH7.ReadOnly = true;
            // 
            // colReplayCH8
            // 
            this.colReplayCH8.HeaderText = "CH8 (V)";
            this.colReplayCH8.MinimumWidth = 8;
            this.colReplayCH8.Name = "colReplayCH8";
            this.colReplayCH8.ReadOnly = true;
            // 
            // tabDc
            // 
            this.tabDc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(251)))));
            this.tabDc.Controls.Add(this.dcRoot);
            this.tabDc.Location = new System.Drawing.Point(4, 45);
            this.tabDc.Name = "tabDc";
            this.tabDc.Padding = new System.Windows.Forms.Padding(9);
            this.tabDc.Size = new System.Drawing.Size(1232, 851);
            this.tabDc.TabIndex = 2;
            this.tabDc.Text = "Đánh giá DC / Sai lệch kênh";
            // 
            // dcRoot
            // 
            this.dcRoot.ColumnCount = 1;
            this.dcRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dcRoot.Controls.Add(this.grpDcSetup, 0, 0);
            this.dcRoot.Controls.Add(this.grpDcChannels, 0, 1);
            this.dcRoot.Controls.Add(this.grpDcResults, 0, 2);
            this.dcRoot.Controls.Add(this.dcFoot, 0, 3);
            this.dcRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dcRoot.Location = new System.Drawing.Point(9, 9);
            this.dcRoot.Name = "dcRoot";
            this.dcRoot.Padding = new System.Windows.Forms.Padding(5);
            this.dcRoot.RowCount = 4;
            this.dcRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 205F));
            this.dcRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.dcRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dcRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.dcRoot.Size = new System.Drawing.Size(1214, 833);
            this.dcRoot.TabIndex = 0;
            // 
            // grpDcSetup
            // 
            this.grpDcSetup.BackColor = System.Drawing.Color.White;
            this.grpDcSetup.Controls.Add(this.dcSetupRows);
            this.grpDcSetup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDcSetup.Location = new System.Drawing.Point(8, 8);
            this.grpDcSetup.Name = "grpDcSetup";
            this.grpDcSetup.Padding = new System.Windows.Forms.Padding(10, 21, 10, 8);
            this.grpDcSetup.Size = new System.Drawing.Size(1198, 199);
            this.grpDcSetup.TabIndex = 0;
            this.grpDcSetup.TabStop = false;
            this.grpDcSetup.Text = "Phân tích file BIN đã đóng / thiết lập điều kiện đánh giá";
            // 
            // dcSetupRows
            // 
            this.dcSetupRows.ColumnCount = 1;
            this.dcSetupRows.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dcSetupRows.Controls.Add(this.dcFileRow, 0, 0);
            this.dcSetupRows.Controls.Add(this.dcRangeRow, 0, 1);
            this.dcSetupRows.Controls.Add(this.dcReferenceRow, 0, 2);
            this.dcSetupRows.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dcSetupRows.Location = new System.Drawing.Point(10, 48);
            this.dcSetupRows.Name = "dcSetupRows";
            this.dcSetupRows.RowCount = 3;
            this.dcSetupRows.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.dcSetupRows.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 51F));
            this.dcSetupRows.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dcSetupRows.Size = new System.Drawing.Size(1178, 143);
            this.dcSetupRows.TabIndex = 0;
            // 
            // dcFileRow
            // 
            this.dcFileRow.AutoScroll = true;
            this.dcFileRow.Controls.Add(this.txtDcPath);
            this.dcFileRow.Controls.Add(this.btnDcChoose);
            this.dcFileRow.Controls.Add(this.btnDcAnalyze);
            this.dcFileRow.Controls.Add(this.btnDcCancel);
            this.dcFileRow.Controls.Add(this.btnDcExport);
            this.dcFileRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dcFileRow.Location = new System.Drawing.Point(3, 3);
            this.dcFileRow.Name = "dcFileRow";
            this.dcFileRow.Padding = new System.Windows.Forms.Padding(3, 8, 0, 0);
            this.dcFileRow.Size = new System.Drawing.Size(1172, 49);
            this.dcFileRow.TabIndex = 0;
            this.dcFileRow.WrapContents = false;
            // 
            // txtDcPath
            // 
            this.txtDcPath.Location = new System.Drawing.Point(5, 12);
            this.txtDcPath.Margin = new System.Windows.Forms.Padding(2, 4, 8, 1);
            this.txtDcPath.Name = "txtDcPath";
            this.txtDcPath.ReadOnly = true;
            this.txtDcPath.Size = new System.Drawing.Size(465, 34);
            this.txtDcPath.TabIndex = 0;
            // 
            // btnDcChoose
            // 
            this.btnDcChoose.AutoSize = true;
            this.btnDcChoose.Location = new System.Drawing.Point(481, 10);
            this.btnDcChoose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 1);
            this.btnDcChoose.Name = "btnDcChoose";
            this.btnDcChoose.Size = new System.Drawing.Size(116, 38);
            this.btnDcChoose.TabIndex = 1;
            this.btnDcChoose.Text = "Chọn BIN...";
            // 
            // btnDcAnalyze
            // 
            this.btnDcAnalyze.AutoSize = true;
            this.btnDcAnalyze.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(235)))), ((int)(((byte)(251)))));
            this.btnDcAnalyze.Location = new System.Drawing.Point(603, 10);
            this.btnDcAnalyze.Margin = new System.Windows.Forms.Padding(3, 2, 3, 1);
            this.btnDcAnalyze.Name = "btnDcAnalyze";
            this.btnDcAnalyze.Size = new System.Drawing.Size(152, 38);
            this.btnDcAnalyze.TabIndex = 2;
            this.btnDcAnalyze.Text = "PHÂN TÍCH DC";
            this.btnDcAnalyze.UseVisualStyleBackColor = false;
            // 
            // btnDcCancel
            // 
            this.btnDcCancel.AutoSize = true;
            this.btnDcCancel.Location = new System.Drawing.Point(761, 10);
            this.btnDcCancel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 1);
            this.btnDcCancel.Name = "btnDcCancel";
            this.btnDcCancel.Size = new System.Drawing.Size(75, 38);
            this.btnDcCancel.TabIndex = 3;
            this.btnDcCancel.Text = "Hủy";
            // 
            // btnDcExport
            // 
            this.btnDcExport.AutoSize = true;
            this.btnDcExport.Location = new System.Drawing.Point(842, 10);
            this.btnDcExport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 1);
            this.btnDcExport.Name = "btnDcExport";
            this.btnDcExport.Size = new System.Drawing.Size(172, 38);
            this.btnDcExport.TabIndex = 4;
            this.btnDcExport.Text = "Xuất kết quả CSV";
            // 
            // dcRangeRow
            // 
            this.dcRangeRow.AutoScroll = true;
            this.dcRangeRow.Controls.Add(this.lblDcSampleHzCaption);
            this.dcRangeRow.Controls.Add(this.nudDcSampleHz);
            this.dcRangeRow.Controls.Add(this.lblDcStartCaption);
            this.dcRangeRow.Controls.Add(this.nudDcStartSec);
            this.dcRangeRow.Controls.Add(this.lblDcDurationCaption);
            this.dcRangeRow.Controls.Add(this.nudDcDurationSec);
            this.dcRangeRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dcRangeRow.Location = new System.Drawing.Point(3, 58);
            this.dcRangeRow.Name = "dcRangeRow";
            this.dcRangeRow.Padding = new System.Windows.Forms.Padding(4, 7, 0, 0);
            this.dcRangeRow.Size = new System.Drawing.Size(1172, 45);
            this.dcRangeRow.TabIndex = 1;
            this.dcRangeRow.WrapContents = false;
            // 
            // lblDcSampleHzCaption
            // 
            this.lblDcSampleHzCaption.AutoSize = true;
            this.lblDcSampleHzCaption.Location = new System.Drawing.Point(8, 15);
            this.lblDcSampleHzCaption.Margin = new System.Windows.Forms.Padding(4, 8, 4, 0);
            this.lblDcSampleHzCaption.Name = "lblDcSampleHzCaption";
            this.lblDcSampleHzCaption.Size = new System.Drawing.Size(155, 28);
            this.lblDcSampleHzCaption.TabIndex = 0;
            this.lblDcSampleHzCaption.Text = "Tần số mẫu (Hz):";
            // 
            // nudDcSampleHz
            // 
            this.nudDcSampleHz.Location = new System.Drawing.Point(169, 11);
            this.nudDcSampleHz.Margin = new System.Windows.Forms.Padding(2, 4, 17, 0);
            this.nudDcSampleHz.Maximum = new decimal(new int[] {
            200000,
            0,
            0,
            0});
            this.nudDcSampleHz.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDcSampleHz.Name = "nudDcSampleHz";
            this.nudDcSampleHz.Size = new System.Drawing.Size(90, 34);
            this.nudDcSampleHz.TabIndex = 1;
            this.nudDcSampleHz.Value = new decimal(new int[] {
            30000,
            0,
            0,
            0});
            // 
            // lblDcStartCaption
            // 
            this.lblDcStartCaption.AutoSize = true;
            this.lblDcStartCaption.Location = new System.Drawing.Point(280, 15);
            this.lblDcStartCaption.Margin = new System.Windows.Forms.Padding(4, 8, 4, 0);
            this.lblDcStartCaption.Name = "lblDcStartCaption";
            this.lblDcStartCaption.Size = new System.Drawing.Size(107, 28);
            this.lblDcStartCaption.TabIndex = 2;
            this.lblDcStartCaption.Text = "Bắt đầu (s):";
            // 
            // nudDcStartSec
            // 
            this.nudDcStartSec.DecimalPlaces = 3;
            this.nudDcStartSec.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.nudDcStartSec.Location = new System.Drawing.Point(393, 11);
            this.nudDcStartSec.Margin = new System.Windows.Forms.Padding(2, 4, 17, 0);
            this.nudDcStartSec.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudDcStartSec.Name = "nudDcStartSec";
            this.nudDcStartSec.Size = new System.Drawing.Size(95, 34);
            this.nudDcStartSec.TabIndex = 3;
            // 
            // lblDcDurationCaption
            // 
            this.lblDcDurationCaption.AutoSize = true;
            this.lblDcDurationCaption.Location = new System.Drawing.Point(509, 15);
            this.lblDcDurationCaption.Margin = new System.Windows.Forms.Padding(4, 8, 4, 0);
            this.lblDcDurationCaption.Name = "lblDcDurationCaption";
            this.lblDcDurationCaption.Size = new System.Drawing.Size(230, 28);
            this.lblDcDurationCaption.TabIndex = 4;
            this.lblDcDurationCaption.Text = "Thời lượng (s, 0 = cả file):";
            // 
            // nudDcDurationSec
            // 
            this.nudDcDurationSec.DecimalPlaces = 3;
            this.nudDcDurationSec.Location = new System.Drawing.Point(745, 11);
            this.nudDcDurationSec.Margin = new System.Windows.Forms.Padding(2, 4, 17, 0);
            this.nudDcDurationSec.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudDcDurationSec.Name = "nudDcDurationSec";
            this.nudDcDurationSec.Size = new System.Drawing.Size(95, 34);
            this.nudDcDurationSec.TabIndex = 5;
            this.nudDcDurationSec.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // dcReferenceRow
            // 
            this.dcReferenceRow.AutoScroll = true;
            this.dcReferenceRow.Controls.Add(this.chkDcReference);
            this.dcReferenceRow.Controls.Add(this.lblDcReferenceCaption);
            this.dcReferenceRow.Controls.Add(this.nudDcReference);
            this.dcReferenceRow.Controls.Add(this.lblDcRelativeCaption);
            this.dcReferenceRow.Controls.Add(this.nudDcRelativeTolerance);
            this.dcReferenceRow.Controls.Add(this.lblDcAbsoluteCaption);
            this.dcReferenceRow.Controls.Add(this.nudDcAbsoluteTolerance);
            this.dcReferenceRow.Controls.Add(this.lblDcInterCaption);
            this.dcReferenceRow.Controls.Add(this.nudDcInterTolerance);
            this.dcReferenceRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dcReferenceRow.Location = new System.Drawing.Point(3, 109);
            this.dcReferenceRow.Name = "dcReferenceRow";
            this.dcReferenceRow.Padding = new System.Windows.Forms.Padding(3, 3, 0, 0);
            this.dcReferenceRow.Size = new System.Drawing.Size(1172, 31);
            this.dcReferenceRow.TabIndex = 2;
            this.dcReferenceRow.WrapContents = false;
            // 
            // chkDcReference
            // 
            this.chkDcReference.AutoSize = true;
            this.chkDcReference.Location = new System.Drawing.Point(6, 11);
            this.chkDcReference.Margin = new System.Windows.Forms.Padding(3, 8, 6, 0);
            this.chkDcReference.Name = "chkDcReference";
            this.chkDcReference.Size = new System.Drawing.Size(189, 32);
            this.chkDcReference.TabIndex = 0;
            this.chkDcReference.Text = "Có điện áp chuẩn";
            // 
            // lblDcReferenceCaption
            // 
            this.lblDcReferenceCaption.AutoSize = true;
            this.lblDcReferenceCaption.Location = new System.Drawing.Point(205, 11);
            this.lblDcReferenceCaption.Margin = new System.Windows.Forms.Padding(4, 8, 4, 0);
            this.lblDcReferenceCaption.Name = "lblDcReferenceCaption";
            this.lblDcReferenceCaption.Size = new System.Drawing.Size(79, 28);
            this.lblDcReferenceCaption.TabIndex = 1;
            this.lblDcReferenceCaption.Text = "Vref (V):";
            // 
            // nudDcReference
            // 
            this.nudDcReference.DecimalPlaces = 4;
            this.nudDcReference.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudDcReference.Location = new System.Drawing.Point(290, 7);
            this.nudDcReference.Margin = new System.Windows.Forms.Padding(2, 4, 12, 0);
            this.nudDcReference.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudDcReference.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            -2147483648});
            this.nudDcReference.Name = "nudDcReference";
            this.nudDcReference.Size = new System.Drawing.Size(83, 34);
            this.nudDcReference.TabIndex = 2;
            // 
            // lblDcRelativeCaption
            // 
            this.lblDcRelativeCaption.AutoSize = true;
            this.lblDcRelativeCaption.Location = new System.Drawing.Point(389, 11);
            this.lblDcRelativeCaption.Margin = new System.Windows.Forms.Padding(4, 8, 4, 0);
            this.lblDcRelativeCaption.Name = "lblDcRelativeCaption";
            this.lblDcRelativeCaption.Size = new System.Drawing.Size(111, 28);
            this.lblDcRelativeCaption.TabIndex = 3;
            this.lblDcRelativeCaption.Text = "Ngưỡng %:";
            // 
            // nudDcRelativeTolerance
            // 
            this.nudDcRelativeTolerance.DecimalPlaces = 3;
            this.nudDcRelativeTolerance.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudDcRelativeTolerance.Location = new System.Drawing.Point(506, 7);
            this.nudDcRelativeTolerance.Margin = new System.Windows.Forms.Padding(2, 4, 12, 0);
            this.nudDcRelativeTolerance.Name = "nudDcRelativeTolerance";
            this.nudDcRelativeTolerance.Size = new System.Drawing.Size(70, 34);
            this.nudDcRelativeTolerance.TabIndex = 4;
            this.nudDcRelativeTolerance.Value = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            // 
            // lblDcAbsoluteCaption
            // 
            this.lblDcAbsoluteCaption.AutoSize = true;
            this.lblDcAbsoluteCaption.Location = new System.Drawing.Point(592, 11);
            this.lblDcAbsoluteCaption.Margin = new System.Windows.Forms.Padding(4, 8, 4, 0);
            this.lblDcAbsoluteCaption.Name = "lblDcAbsoluteCaption";
            this.lblDcAbsoluteCaption.Size = new System.Drawing.Size(164, 28);
            this.lblDcAbsoluteCaption.TabIndex = 5;
            this.lblDcAbsoluteCaption.Text = "Ngưỡng 0V (mV):";
            // 
            // nudDcAbsoluteTolerance
            // 
            this.nudDcAbsoluteTolerance.DecimalPlaces = 2;
            this.nudDcAbsoluteTolerance.Location = new System.Drawing.Point(762, 7);
            this.nudDcAbsoluteTolerance.Margin = new System.Windows.Forms.Padding(2, 4, 12, 0);
            this.nudDcAbsoluteTolerance.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudDcAbsoluteTolerance.Name = "nudDcAbsoluteTolerance";
            this.nudDcAbsoluteTolerance.Size = new System.Drawing.Size(70, 34);
            this.nudDcAbsoluteTolerance.TabIndex = 6;
            this.nudDcAbsoluteTolerance.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblDcInterCaption
            // 
            this.lblDcInterCaption.AutoSize = true;
            this.lblDcInterCaption.Location = new System.Drawing.Point(848, 11);
            this.lblDcInterCaption.Margin = new System.Windows.Forms.Padding(4, 8, 4, 0);
            this.lblDcInterCaption.Name = "lblDcInterCaption";
            this.lblDcInterCaption.Size = new System.Drawing.Size(207, 28);
            this.lblDcInterCaption.TabIndex = 7;
            this.lblDcInterCaption.Text = "Ngưỡng lệch CH (mV):";
            // 
            // nudDcInterTolerance
            // 
            this.nudDcInterTolerance.DecimalPlaces = 2;
            this.nudDcInterTolerance.Location = new System.Drawing.Point(1061, 7);
            this.nudDcInterTolerance.Margin = new System.Windows.Forms.Padding(2, 4, 0, 0);
            this.nudDcInterTolerance.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudDcInterTolerance.Name = "nudDcInterTolerance";
            this.nudDcInterTolerance.Size = new System.Drawing.Size(70, 34);
            this.nudDcInterTolerance.TabIndex = 8;
            this.nudDcInterTolerance.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // grpDcChannels
            // 
            this.grpDcChannels.BackColor = System.Drawing.Color.White;
            this.grpDcChannels.Controls.Add(this.dcChannelRow);
            this.grpDcChannels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDcChannels.Location = new System.Drawing.Point(8, 213);
            this.grpDcChannels.Name = "grpDcChannels";
            this.grpDcChannels.Padding = new System.Windows.Forms.Padding(8, 22, 8, 5);
            this.grpDcChannels.Size = new System.Drawing.Size(1198, 72);
            this.grpDcChannels.TabIndex = 1;
            this.grpDcChannels.TabStop = false;
            this.grpDcChannels.Text = "Chỉ đánh dấu những kênh THỰC SỰ đã nối cùng một nguồn (kênh để hở thì bỏ chọn)";
            // 
            // dcChannelRow
            // 
            this.dcChannelRow.AutoScroll = true;
            this.dcChannelRow.Controls.Add(this.chkDcCH1);
            this.dcChannelRow.Controls.Add(this.chkDcCH2);
            this.dcChannelRow.Controls.Add(this.chkDcCH3);
            this.dcChannelRow.Controls.Add(this.chkDcCH4);
            this.dcChannelRow.Controls.Add(this.chkDcCH5);
            this.dcChannelRow.Controls.Add(this.chkDcCH6);
            this.dcChannelRow.Controls.Add(this.chkDcCH7);
            this.dcChannelRow.Controls.Add(this.chkDcCH8);
            this.dcChannelRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dcChannelRow.Location = new System.Drawing.Point(8, 49);
            this.dcChannelRow.Name = "dcChannelRow";
            this.dcChannelRow.Size = new System.Drawing.Size(1182, 18);
            this.dcChannelRow.TabIndex = 0;
            this.dcChannelRow.WrapContents = false;
            // 
            // chkDcCH1
            // 
            this.chkDcCH1.AutoSize = true;
            this.chkDcCH1.Location = new System.Drawing.Point(10, 7);
            this.chkDcCH1.Margin = new System.Windows.Forms.Padding(10, 7, 17, 0);
            this.chkDcCH1.Name = "chkDcCH1";
            this.chkDcCH1.Size = new System.Drawing.Size(75, 32);
            this.chkDcCH1.TabIndex = 0;
            this.chkDcCH1.Text = "CH1";
            // 
            // chkDcCH2
            // 
            this.chkDcCH2.AutoSize = true;
            this.chkDcCH2.Location = new System.Drawing.Point(112, 7);
            this.chkDcCH2.Margin = new System.Windows.Forms.Padding(10, 7, 17, 0);
            this.chkDcCH2.Name = "chkDcCH2";
            this.chkDcCH2.Size = new System.Drawing.Size(75, 32);
            this.chkDcCH2.TabIndex = 1;
            this.chkDcCH2.Text = "CH2";
            // 
            // chkDcCH3
            // 
            this.chkDcCH3.AutoSize = true;
            this.chkDcCH3.Location = new System.Drawing.Point(214, 7);
            this.chkDcCH3.Margin = new System.Windows.Forms.Padding(10, 7, 17, 0);
            this.chkDcCH3.Name = "chkDcCH3";
            this.chkDcCH3.Size = new System.Drawing.Size(75, 32);
            this.chkDcCH3.TabIndex = 2;
            this.chkDcCH3.Text = "CH3";
            // 
            // chkDcCH4
            // 
            this.chkDcCH4.AutoSize = true;
            this.chkDcCH4.Location = new System.Drawing.Point(316, 7);
            this.chkDcCH4.Margin = new System.Windows.Forms.Padding(10, 7, 17, 0);
            this.chkDcCH4.Name = "chkDcCH4";
            this.chkDcCH4.Size = new System.Drawing.Size(75, 32);
            this.chkDcCH4.TabIndex = 3;
            this.chkDcCH4.Text = "CH4";
            // 
            // chkDcCH5
            // 
            this.chkDcCH5.AutoSize = true;
            this.chkDcCH5.Location = new System.Drawing.Point(418, 7);
            this.chkDcCH5.Margin = new System.Windows.Forms.Padding(10, 7, 17, 0);
            this.chkDcCH5.Name = "chkDcCH5";
            this.chkDcCH5.Size = new System.Drawing.Size(75, 32);
            this.chkDcCH5.TabIndex = 4;
            this.chkDcCH5.Text = "CH5";
            // 
            // chkDcCH6
            // 
            this.chkDcCH6.AutoSize = true;
            this.chkDcCH6.Location = new System.Drawing.Point(520, 7);
            this.chkDcCH6.Margin = new System.Windows.Forms.Padding(10, 7, 17, 0);
            this.chkDcCH6.Name = "chkDcCH6";
            this.chkDcCH6.Size = new System.Drawing.Size(75, 32);
            this.chkDcCH6.TabIndex = 5;
            this.chkDcCH6.Text = "CH6";
            // 
            // chkDcCH7
            // 
            this.chkDcCH7.AutoSize = true;
            this.chkDcCH7.Location = new System.Drawing.Point(622, 7);
            this.chkDcCH7.Margin = new System.Windows.Forms.Padding(10, 7, 17, 0);
            this.chkDcCH7.Name = "chkDcCH7";
            this.chkDcCH7.Size = new System.Drawing.Size(75, 32);
            this.chkDcCH7.TabIndex = 6;
            this.chkDcCH7.Text = "CH7";
            // 
            // chkDcCH8
            // 
            this.chkDcCH8.AutoSize = true;
            this.chkDcCH8.Location = new System.Drawing.Point(724, 7);
            this.chkDcCH8.Margin = new System.Windows.Forms.Padding(10, 7, 17, 0);
            this.chkDcCH8.Name = "chkDcCH8";
            this.chkDcCH8.Size = new System.Drawing.Size(75, 32);
            this.chkDcCH8.TabIndex = 7;
            this.chkDcCH8.Text = "CH8";
            // 
            // grpDcResults
            // 
            this.grpDcResults.BackColor = System.Drawing.Color.White;
            this.grpDcResults.Controls.Add(this.dcPairSplit);
            this.grpDcResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDcResults.Location = new System.Drawing.Point(8, 291);
            this.grpDcResults.Name = "grpDcResults";
            this.grpDcResults.Padding = new System.Windows.Forms.Padding(9, 22, 9, 9);
            this.grpDcResults.Size = new System.Drawing.Size(1198, 429);
            this.grpDcResults.TabIndex = 2;
            this.grpDcResults.TabStop = false;
            this.grpDcResults.Text = "Thống kê từng kênh / đánh giá sai số so với điện áp tham chiếu";
            // 
            // dgvDcResults
            // 
            this.dgvDcResults.AllowUserToAddRows = false;
            this.dgvDcResults.AllowUserToDeleteRows = false;
            this.dgvDcResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDcResults.BackgroundColor = System.Drawing.Color.White;
            this.dgvDcResults.ColumnHeadersHeight = 38;
            this.dgvDcResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDcResults.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDcChannel,
            this.colDcAverage,
            this.colDcNoise,
            this.colDcMin,
            this.colDcMax,
            this.colDcVpp,
            this.colDcError,
            this.colDcRelative,
            this.colDcGroup,
            this.colDcVerdict});
            this.dgvDcResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDcResults.Location = new System.Drawing.Point(9, 49);
            this.dgvDcResults.MultiSelect = false;
            this.dgvDcResults.Name = "dgvDcResults";
            this.dgvDcResults.ReadOnly = true;
            this.dgvDcResults.RowHeadersVisible = false;
            this.dgvDcResults.RowHeadersWidth = 62;
            this.dgvDcResults.RowTemplate.Height = 28;
            this.dgvDcResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDcResults.Size = new System.Drawing.Size(1180, 371);
            this.dgvDcResults.TabIndex = 0;
            // 
            // colDcChannel
            // 
            this.colDcChannel.HeaderText = "Kênh";
            this.colDcChannel.MinimumWidth = 8;
            this.colDcChannel.Name = "colDcChannel";
            this.colDcChannel.ReadOnly = true;
            // 
            // colDcAverage
            // 
            this.colDcAverage.HeaderText = "Trung bình (V)";
            this.colDcAverage.MinimumWidth = 8;
            this.colDcAverage.Name = "colDcAverage";
            this.colDcAverage.ReadOnly = true;
            // 
            // colDcNoise
            // 
            this.colDcNoise.HeaderText = "Nhiễu RMS (mV)";
            this.colDcNoise.MinimumWidth = 8;
            this.colDcNoise.Name = "colDcNoise";
            this.colDcNoise.ReadOnly = true;
            // 
            // colDcMin
            // 
            this.colDcMin.HeaderText = "Nhỏ nhất (V)";
            this.colDcMin.MinimumWidth = 8;
            this.colDcMin.Name = "colDcMin";
            this.colDcMin.ReadOnly = true;
            // 
            // colDcMax
            // 
            this.colDcMax.HeaderText = "Lớn nhất (V)";
            this.colDcMax.MinimumWidth = 8;
            this.colDcMax.Name = "colDcMax";
            this.colDcMax.ReadOnly = true;
            // 
            // colDcVpp
            // 
            this.colDcVpp.HeaderText = "Đỉnh–đỉnh (mV)";
            this.colDcVpp.MinimumWidth = 8;
            this.colDcVpp.Name = "colDcVpp";
            this.colDcVpp.ReadOnly = true;
            // 
            // colDcError
            // 
            this.colDcError.HeaderText = "Sai số có dấu (mV)";
            this.colDcError.MinimumWidth = 8;
            this.colDcError.Name = "colDcError";
            this.colDcError.ReadOnly = true;
            // 
            // colDcRelative
            // 
            this.colDcRelative.HeaderText = "Sai số (%)";
            this.colDcRelative.MinimumWidth = 8;
            this.colDcRelative.Name = "colDcRelative";
            this.colDcRelative.ReadOnly = true;
            // 
            // colDcGroup
            // 
            this.colDcGroup.HeaderText = "Δ nhóm (mV)";
            this.colDcGroup.MinimumWidth = 8;
            this.colDcGroup.Name = "colDcGroup";
            this.colDcGroup.ReadOnly = true;
            // 
            // colDcVerdict
            // 
            this.colDcVerdict.HeaderText = "Đánh giá";
            this.colDcVerdict.MinimumWidth = 8;
            this.colDcVerdict.Name = "colDcVerdict";
            this.colDcVerdict.ReadOnly = true;
            // 
            // dcFoot
            // 
            this.dcFoot.BackColor = System.Drawing.Color.White;
            this.dcFoot.ColumnCount = 1;
            this.dcFoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dcFoot.Controls.Add(this.prgDcProgress, 0, 0);
            this.dcFoot.Controls.Add(this.lblDcSummary, 0, 1);
            this.dcFoot.Controls.Add(this.lblDcDetail, 0, 2);
            this.dcFoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dcFoot.Location = new System.Drawing.Point(8, 726);
            this.dcFoot.Name = "dcFoot";
            this.dcFoot.Padding = new System.Windows.Forms.Padding(12, 4, 12, 4);
            this.dcFoot.RowCount = 3;
            this.dcFoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.dcFoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.dcFoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dcFoot.Size = new System.Drawing.Size(1198, 99);
            this.dcFoot.TabIndex = 3;
            // 
            // prgDcProgress
            // 
            this.prgDcProgress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prgDcProgress.Location = new System.Drawing.Point(15, 7);
            this.prgDcProgress.Name = "prgDcProgress";
            this.prgDcProgress.Size = new System.Drawing.Size(1168, 17);
            this.prgDcProgress.TabIndex = 0;
            // 
            // lblDcSummary
            // 
            this.lblDcSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDcSummary.Location = new System.Drawing.Point(15, 27);
            this.lblDcSummary.Name = "lblDcSummary";
            this.lblDcSummary.Size = new System.Drawing.Size(1168, 32);
            this.lblDcSummary.TabIndex = 1;
            this.lblDcSummary.Text = "Chọn BIN, chọn đúng kênh nối tín hiệu, nhấn PHÂN TÍCH DC.";
            this.lblDcSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDcDetail
            // 
            this.lblDcDetail.AutoEllipsis = true;
            this.lblDcDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDcDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(89)))), ((int)(((byte)(111)))));
            this.lblDcDetail.Location = new System.Drawing.Point(15, 59);
            this.lblDcDetail.Name = "lblDcDetail";
            this.lblDcDetail.Size = new System.Drawing.Size(1168, 36);
            this.lblDcDetail.TabIndex = 2;
            this.lblDcDetail.Text = "Điện áp DC / nhiễu: tính từ file; độ lệch CH chỉ có nghĩa khi các kênh cùng nhận " +
    "một nguồn.";
            //
            // Bố cục DC và chọn kênh trực tiếp – chỉnh trên Form1.Designer.cs
            //
            this.grpRaw.Text = "Đồ thị trực tiếp – đánh dấu ô tại CH1...CH8 để hiển thị";
            this.chkLiveCH1.Name = "chkLiveCH1";
            this.chkLiveCH1.Text = "";
            this.chkLiveCH1.AutoSize = false;
            this.chkLiveCH1.Size = new System.Drawing.Size(26, 25);
            this.chkLiveCH1.Dock = System.Windows.Forms.DockStyle.Right;
            this.chkLiveCH1.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkLiveCH1.Checked = false;
            this.chkLiveCH1.BackColor = System.Drawing.Color.FromArgb(235, 243, 250);
            this.chkLiveCH1.TabStop = true;
            this.liveChannelToolTip.SetToolTip(this.chkLiveCH1, "Bật: hiển thị CH1 trên đồ thị / bảng mẫu. Tắt: ẩn kênh; không phải bộ phát hiện đầu BNC.");
            this.chkLiveCH2.Name = "chkLiveCH2";
            this.chkLiveCH2.Text = "";
            this.chkLiveCH2.AutoSize = false;
            this.chkLiveCH2.Size = new System.Drawing.Size(26, 25);
            this.chkLiveCH2.Dock = System.Windows.Forms.DockStyle.Right;
            this.chkLiveCH2.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkLiveCH2.Checked = false;
            this.chkLiveCH2.BackColor = System.Drawing.Color.FromArgb(235, 243, 250);
            this.chkLiveCH2.TabStop = true;
            this.liveChannelToolTip.SetToolTip(this.chkLiveCH2, "Bật: hiển thị CH2 trên đồ thị / bảng mẫu. Tắt: ẩn kênh; không phải bộ phát hiện đầu BNC.");
            this.chkLiveCH3.Name = "chkLiveCH3";
            this.chkLiveCH3.Text = "";
            this.chkLiveCH3.AutoSize = false;
            this.chkLiveCH3.Size = new System.Drawing.Size(26, 25);
            this.chkLiveCH3.Dock = System.Windows.Forms.DockStyle.Right;
            this.chkLiveCH3.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkLiveCH3.Checked = false;
            this.chkLiveCH3.BackColor = System.Drawing.Color.FromArgb(235, 243, 250);
            this.chkLiveCH3.TabStop = true;
            this.liveChannelToolTip.SetToolTip(this.chkLiveCH3, "Bật: hiển thị CH3 trên đồ thị / bảng mẫu. Tắt: ẩn kênh; không phải bộ phát hiện đầu BNC.");
            this.chkLiveCH4.Name = "chkLiveCH4";
            this.chkLiveCH4.Text = "";
            this.chkLiveCH4.AutoSize = false;
            this.chkLiveCH4.Size = new System.Drawing.Size(26, 25);
            this.chkLiveCH4.Dock = System.Windows.Forms.DockStyle.Right;
            this.chkLiveCH4.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkLiveCH4.Checked = false;
            this.chkLiveCH4.BackColor = System.Drawing.Color.FromArgb(235, 243, 250);
            this.chkLiveCH4.TabStop = true;
            this.liveChannelToolTip.SetToolTip(this.chkLiveCH4, "Bật: hiển thị CH4 trên đồ thị / bảng mẫu. Tắt: ẩn kênh; không phải bộ phát hiện đầu BNC.");
            this.chkLiveCH5.Name = "chkLiveCH5";
            this.chkLiveCH5.Text = "";
            this.chkLiveCH5.AutoSize = false;
            this.chkLiveCH5.Size = new System.Drawing.Size(26, 25);
            this.chkLiveCH5.Dock = System.Windows.Forms.DockStyle.Right;
            this.chkLiveCH5.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkLiveCH5.Checked = false;
            this.chkLiveCH5.BackColor = System.Drawing.Color.FromArgb(235, 243, 250);
            this.chkLiveCH5.TabStop = true;
            this.liveChannelToolTip.SetToolTip(this.chkLiveCH5, "Bật: hiển thị CH5 trên đồ thị / bảng mẫu. Tắt: ẩn kênh; không phải bộ phát hiện đầu BNC.");
            this.chkLiveCH6.Name = "chkLiveCH6";
            this.chkLiveCH6.Text = "";
            this.chkLiveCH6.AutoSize = false;
            this.chkLiveCH6.Size = new System.Drawing.Size(26, 25);
            this.chkLiveCH6.Dock = System.Windows.Forms.DockStyle.Right;
            this.chkLiveCH6.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkLiveCH6.Checked = false;
            this.chkLiveCH6.BackColor = System.Drawing.Color.FromArgb(235, 243, 250);
            this.chkLiveCH6.TabStop = true;
            this.liveChannelToolTip.SetToolTip(this.chkLiveCH6, "Bật: hiển thị CH6 trên đồ thị / bảng mẫu. Tắt: ẩn kênh; không phải bộ phát hiện đầu BNC.");
            this.chkLiveCH7.Name = "chkLiveCH7";
            this.chkLiveCH7.Text = "";
            this.chkLiveCH7.AutoSize = false;
            this.chkLiveCH7.Size = new System.Drawing.Size(26, 25);
            this.chkLiveCH7.Dock = System.Windows.Forms.DockStyle.Right;
            this.chkLiveCH7.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkLiveCH7.Checked = false;
            this.chkLiveCH7.BackColor = System.Drawing.Color.FromArgb(235, 243, 250);
            this.chkLiveCH7.TabStop = true;
            this.liveChannelToolTip.SetToolTip(this.chkLiveCH7, "Bật: hiển thị CH7 trên đồ thị / bảng mẫu. Tắt: ẩn kênh; không phải bộ phát hiện đầu BNC.");
            this.chkLiveCH8.Name = "chkLiveCH8";
            this.chkLiveCH8.Text = "";
            this.chkLiveCH8.AutoSize = false;
            this.chkLiveCH8.Size = new System.Drawing.Size(26, 25);
            this.chkLiveCH8.Dock = System.Windows.Forms.DockStyle.Right;
            this.chkLiveCH8.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkLiveCH8.Checked = false;
            this.chkLiveCH8.BackColor = System.Drawing.Color.FromArgb(235, 243, 250);
            this.chkLiveCH8.TabStop = true;
            this.liveChannelToolTip.SetToolTip(this.chkLiveCH8, "Bật: hiển thị CH8 trên đồ thị / bảng mẫu. Tắt: ẩn kênh; không phải bộ phát hiện đầu BNC.");
            this.dcPairSplit.Name = "dcPairSplit";
            this.dcPairSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dcPairSplit.ColumnCount = 1;
            this.dcPairSplit.RowCount = 2;
            this.dcPairSplit.BackColor = System.Drawing.Color.White;
            this.dcPairSplit.Margin = System.Windows.Forms.Padding.Empty;
            this.dcPairSplit.Padding = System.Windows.Forms.Padding.Empty;
            this.dcPairSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dcPairSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 57F));
            this.dcPairSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 43F));
            this.dcPairSplit.Controls.Add(this.dgvDcResults, 0, 0);
            this.dcPairSplit.Controls.Add(this.dcPairGroup, 0, 1);
            this.dcPairGroup.Name = "dcPairGroup";
            this.dcPairGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dcPairGroup.Text = "SO SÁNH TỪNG MẪU: CH A[n] - CH B[n] (chỉ các kênh cùng nguồn)";
            this.dcPairGroup.BackColor = System.Drawing.Color.White;
            this.dcPairGroup.Padding = new System.Windows.Forms.Padding(6, 16, 6, 5);
            this.dcPairGroup.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.dcPairGroup.Controls.Add(this.dcPairContent);
            this.dcPairContent.Name = "dcPairContent";
            this.dcPairContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dcPairContent.ColumnCount = 1;
            this.dcPairContent.RowCount = 2;
            this.dcPairContent.Margin = System.Windows.Forms.Padding.Empty;
            this.dcPairContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dcPairContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.dcPairContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dcPairContent.Controls.Add(this.dcPairToolbar, 0, 0);
            this.dcPairContent.Controls.Add(this._dgvDcPairs, 0, 1);
            this.dcPairToolbar.Name = "dcPairToolbar";
            this.dcPairToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dcPairToolbar.AutoScroll = true;
            this.dcPairToolbar.WrapContents = false;
            this.dcPairToolbar.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.dcPairToolbar.Margin = System.Windows.Forms.Padding.Empty;
            this.dcPairToolbar.Controls.Add(this.lblDcPairRms);
            this.dcPairToolbar.Controls.Add(this._nudDcPairRmsTolerance);
            this.dcPairToolbar.Controls.Add(this.lblDcPairInfo);
            this.lblDcPairRms.Name = "lblDcPairRms";
            this.lblDcPairRms.Text = "Ngưỡng RMS hiệu tức thời (mV):";
            this.lblDcPairRms.AutoSize = true;
            this.lblDcPairRms.Margin = new System.Windows.Forms.Padding(2, 6, 5, 0);
            this._nudDcPairRmsTolerance.Name = "_nudDcPairRmsTolerance";
            this._nudDcPairRmsTolerance.Minimum = 0M;
            this._nudDcPairRmsTolerance.Maximum = 10000M;
            this._nudDcPairRmsTolerance.Value = 5M;
            this._nudDcPairRmsTolerance.DecimalPlaces = 2;
            this._nudDcPairRmsTolerance.Increment = 0.1M;
            this._nudDcPairRmsTolerance.Width = 85;
            this._nudDcPairRmsTolerance.Margin = new System.Windows.Forms.Padding(0, 2, 20, 0);
            this.lblDcPairInfo.Name = "lblDcPairInfo";
            this.lblDcPairInfo.Text = "RMS(Δ) gồm cả lệch DC và nhiễu; Std(Δ) chỉ phần dao động.";
            this.lblDcPairInfo.AutoSize = true;
            this.lblDcPairInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblDcPairInfo.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this._dgvDcPairs.Name = "_dgvDcPairs";
            this._dgvDcPairs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._dgvDcPairs.ReadOnly = true;
            this._dgvDcPairs.AllowUserToAddRows = false;
            this._dgvDcPairs.AllowUserToDeleteRows = false;
            this._dgvDcPairs.RowHeadersVisible = false;
            this._dgvDcPairs.MultiSelect = false;
            this._dgvDcPairs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._dgvDcPairs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._dgvDcPairs.BackgroundColor = System.Drawing.Color.White;
            this._dgvDcPairs.ColumnHeadersHeight = 32;
            this._dgvDcPairs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._dgvDcPairs.Margin = System.Windows.Forms.Padding.Empty;
            this.colDcPair0.Name = "colDcPair0";
            this.colDcPair0.HeaderText = "Cặp kênh";
            this.colDcPair0.ReadOnly = true;
            this.colDcPair0.FillWeight = 80F;
            this.colDcPair1.Name = "colDcPair1";
            this.colDcPair1.HeaderText = "Lệch TB (mV)";
            this.colDcPair1.ReadOnly = true;
            this.colDcPair2.Name = "colDcPair2";
            this.colDcPair2.HeaderText = "RMS(Δ) (mV)";
            this.colDcPair2.ReadOnly = true;
            this.colDcPair3.Name = "colDcPair3";
            this.colDcPair3.HeaderText = "Std(Δ) (mV)";
            this.colDcPair3.ReadOnly = true;
            this.colDcPair4.Name = "colDcPair4";
            this.colDcPair4.HeaderText = "Max |Δ| (mV)";
            this.colDcPair4.ReadOnly = true;
            this.colDcPair5.Name = "colDcPair5";
            this.colDcPair5.HeaderText = "Vpp(Δ) (mV)";
            this.colDcPair5.ReadOnly = true;
            this.colDcPair6.Name = "colDcPair6";
            this.colDcPair6.HeaderText = "Kết luận";
            this.colDcPair6.ReadOnly = true;
            this.colDcPair6.FillWeight = 150F;
            this._dgvDcPairs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colDcPair0, this.colDcPair1, this.colDcPair2, this.colDcPair3, this.colDcPair4, this.colDcPair5, this.colDcPair6 });
            // Bảng trạng thái rút gọn (tương đương bố cục chạy đã kiểm thử).
            this.grpStats.Text = "Trạng thái thu và ghi dữ liệu";
            this.grpStats.Padding = new System.Windows.Forms.Padding(10, 19, 10, 5);
            this.statsFlow.WrapContents = true;
            this.statsFlow.AutoScroll = false;
            this.lblSequence.Visible = false;
            this.lblDiscarded.Visible = false;
            this.lblDiagLine2.Visible = false;
            this.lblDiagLine3.Visible = false;
            this.lblDiagLatency.Visible = false;
            this.lblDiagCpuUsbLast.Visible = false;
            this.lblDiagCpuUsbPeak.Visible = false;
            this.lblDiagChunkLast.Visible = false;
            this.lblDiagChunkPeak.Visible = false;
            this.lblRecordTitle.Visible = false;
            this.lblRawInfo.Visible = false;
            this.lblDiagLine1.Size = new System.Drawing.Size(455, 28);
            this.lblDiagLine1.Margin = new System.Windows.Forms.Padding(5, 3, 8, 1);
            this.lblPacket.Size = new System.Drawing.Size(151, 28);
            this.lblPacket.Margin = new System.Windows.Forms.Padding(5, 3, 5, 1);
            this.lblLost.Size = new System.Drawing.Size(145, 28);
            this.lblLost.Margin = new System.Windows.Forms.Padding(5, 3, 5, 1);
            this.lblChecksum.Size = new System.Drawing.Size(120, 28);
            this.lblChecksum.Margin = new System.Windows.Forms.Padding(5, 3, 5, 1);
            this.lblRecordInfo.Size = new System.Drawing.Size(690, 31);
            this.lblRecordInfo.Margin = new System.Windows.Forms.Padding(5, 3, 0, 0);
            this.statsFlow.SetFlowBreak(this.lblChecksum, true);
            this.lblDiagLine1.Text = "Chờ dữ liệu chẩn đoán STM32...";
            this.lblPacket.Text = "Khối RAW: 0";
            this.lblLost.Text = "SEQ gián đoạn: 0";
            this.lblChecksum.Text = "CRC16: 0";

            // 
            // Đánh giá AC / Pha đa kênh – thuộc Form1.Designer.cs
            // 
            //
            // _tabAc (Đánh giá AC / Pha đa kênh)
            //
            this._tabAc.BackColor = System.Drawing.Color.White;
            this._tabAc.Controls.Add(this.acRoot);
            this._tabAc.Location = new System.Drawing.Point(4, 45);
            this._tabAc.Name = "_tabAc";
            this._tabAc.Padding = new System.Windows.Forms.Padding(7);
            this._tabAc.Size = new System.Drawing.Size(1232, 851);
            this._tabAc.TabIndex = 3;
            this._tabAc.Text = "Đánh giá AC / Pha đa kênh";
            this.acRoot.BackColor = System.Drawing.Color.White;
            this.acRoot.Name = "acRoot";
            this.acRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acRoot.ColumnCount = 1;
            this.acRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.acRoot.RowCount = 6;
            this.acRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.acRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 91F));
            this.acRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 39F));
            this.acRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.acRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.acRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 59F));
            this.acRoot.Padding = new System.Windows.Forms.Padding(5);
            this.acRoot.Controls.Add(this.acFileRow, 0, 0);
            this.acRoot.Controls.Add(this.acOptions, 0, 1);
            this.acRoot.Controls.Add(this.acChannelRow, 0, 2);
            this.acRoot.Controls.Add(this.acChannelGroup, 0, 3);
            this.acRoot.Controls.Add(this.acPairGroup, 0, 4);
            this.acRoot.Controls.Add(this.acFoot, 0, 5);
            this.acFileRow.Name = "acFileRow";
            this.acFileRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acFileRow.ColumnCount = 5;
            this.acFileRow.RowCount = 1;
            this.acFileRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.acFileRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.acFileRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.acFileRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.acFileRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.acFileRow.Controls.Add(this._acPath, 0, 0);
            this.acFileRow.Controls.Add(this._acChoose, 1, 0);
            this.acFileRow.Controls.Add(this._acAnalyze, 2, 0);
            this.acFileRow.Controls.Add(this._acCancel, 3, 0);
            this.acFileRow.Controls.Add(this._acExport, 4, 0);
            this._acPath.Name = "_acPath";
            this._acPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this._acPath.ReadOnly = true;
            this._acPath.Margin = new System.Windows.Forms.Padding(3, 10, 5, 9);
            this._acPath.Text = "Chưa chọn file BIN. Chỉ phân tích file đã dừng ghi.";
            this._acChoose.Name = "_acChoose";
            this._acChoose.Text = "Chọn BIN...";
            this._acChoose.Dock = System.Windows.Forms.DockStyle.Fill;
            this._acChoose.Margin = new System.Windows.Forms.Padding(2, 6, 2, 6);
            this._acAnalyze.Name = "_acAnalyze";
            this._acAnalyze.Text = "PHÂN TÍCH AC";
            this._acAnalyze.Dock = System.Windows.Forms.DockStyle.Fill;
            this._acAnalyze.Margin = new System.Windows.Forms.Padding(2, 6, 2, 6);
            this._acCancel.Name = "_acCancel";
            this._acCancel.Text = "Hủy";
            this._acCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._acCancel.Margin = new System.Windows.Forms.Padding(2, 6, 2, 6);
            this._acExport.Name = "_acExport";
            this._acExport.Text = "Xuất CSV";
            this._acExport.Dock = System.Windows.Forms.DockStyle.Fill;
            this._acExport.Margin = new System.Windows.Forms.Padding(2, 6, 2, 6);
            this._acAnalyze.BackColor = System.Drawing.Color.FromArgb(211, 233, 246);
            this.acOptions.Name = "acOptions";
            this.acOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acOptions.AutoScroll = true;
            this.acOptions.WrapContents = true;
            this.acOptions.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this._acSampleHz.Name = "_acSampleHz";
            this._acSampleHz.Minimum = 1M;
            this._acSampleHz.Maximum = 200000M;
            this._acSampleHz.Value = 30000M;
            this._acSampleHz.DecimalPlaces = 0;
            this._acSampleHz.Increment = 1000M;
            this._acSampleHz.Width = 84;
            this._acSampleHz.Margin = new System.Windows.Forms.Padding(1, 4, 7, 0);
            this._acStartSec.Name = "_acStartSec";
            this._acStartSec.Minimum = 0M;
            this._acStartSec.Maximum = 999999999M;
            this._acStartSec.Value = 0M;
            this._acStartSec.DecimalPlaces = 3;
            this._acStartSec.Increment = 0.1M;
            this._acStartSec.Width = 84;
            this._acStartSec.Margin = new System.Windows.Forms.Padding(1, 4, 7, 0);
            this._acDurationSec.Name = "_acDurationSec";
            this._acDurationSec.Minimum = 0.1M;
            this._acDurationSec.Maximum = 10M;
            this._acDurationSec.Value = 2M;
            this._acDurationSec.DecimalPlaces = 2;
            this._acDurationSec.Increment = 0.5M;
            this._acDurationSec.Width = 78;
            this._acDurationSec.Margin = new System.Windows.Forms.Padding(1, 4, 7, 0);
            this._acAutoFrequency.Name = "_acAutoFrequency";
            this._acAutoFrequency.Text = "Tự tìm f";
            this._acAutoFrequency.AutoSize = true;
            this._acAutoFrequency.Checked = true;
            this._acAutoFrequency.Margin = new System.Windows.Forms.Padding(10, 8, 2, 0);
            this._acAutoReference.Name = "_acAutoReference";
            this._acAutoReference.Text = "Tự chọn CH chuẩn";
            this._acAutoReference.AutoSize = true;
            this._acAutoReference.Checked = true;
            this._acAutoReference.Margin = new System.Windows.Forms.Padding(10, 8, 2, 0);
            this._acTargetHz.Name = "_acTargetHz";
            this._acTargetHz.Minimum = 1M;
            this._acTargetHz.Maximum = 50000M;
            this._acTargetHz.Value = 1000M;
            this._acTargetHz.DecimalPlaces = 2;
            this._acTargetHz.Increment = 100M;
            this._acTargetHz.Width = 82;
            this._acTargetHz.Margin = new System.Windows.Forms.Padding(1, 4, 7, 0);
            this._acMinVppMv.Name = "_acMinVppMv";
            this._acMinVppMv.Minimum = 1M;
            this._acMinVppMv.Maximum = 10000M;
            this._acMinVppMv.Value = 50M;
            this._acMinVppMv.DecimalPlaces = 1;
            this._acMinVppMv.Increment = 10M;
            this._acMinVppMv.Width = 78;
            this._acMinVppMv.Margin = new System.Windows.Forms.Padding(1, 4, 7, 0);
            this._acFreqTol.Name = "_acFreqTol";
            this._acFreqTol.Minimum = 0.01M;
            this._acFreqTol.Maximum = 100M;
            this._acFreqTol.Value = 1M;
            this._acFreqTol.DecimalPlaces = 2;
            this._acFreqTol.Increment = 0.1M;
            this._acFreqTol.Width = 72;
            this._acFreqTol.Margin = new System.Windows.Forms.Padding(1, 4, 7, 0);
            this._acAmpTol.Name = "_acAmpTol";
            this._acAmpTol.Minimum = 0.01M;
            this._acAmpTol.Maximum = 100M;
            this._acAmpTol.Value = 5M;
            this._acAmpTol.DecimalPlaces = 2;
            this._acAmpTol.Increment = 0.5M;
            this._acAmpTol.Width = 72;
            this._acAmpTol.Margin = new System.Windows.Forms.Padding(1, 4, 7, 0);
            this._acPhaseTol.Name = "_acPhaseTol";
            this._acPhaseTol.Minimum = 0.01M;
            this._acPhaseTol.Maximum = 180M;
            this._acPhaseTol.Value = 3M;
            this._acPhaseTol.DecimalPlaces = 2;
            this._acPhaseTol.Increment = 0.5M;
            this._acPhaseTol.Width = 72;
            this._acPhaseTol.Margin = new System.Windows.Forms.Padding(1, 4, 7, 0);
            this._acReference.Name = "_acReference";
            this._acReference.Width = 72;
            this._acReference.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._acReference.Margin = new System.Windows.Forms.Padding(1, 5, 7, 0);
            this._acReference.Items.AddRange(new object[] { "CH1", "CH2", "CH3", "CH4", "CH5", "CH6", "CH7", "CH8" });
            this._acReference.SelectedIndex = 1;
            this.lblAcFs.Name = "lblAcFs";
            this.lblAcFs.Text = "Fs (Hz):";
            this.lblAcFs.AutoSize = true;
            this.lblAcFs.Margin = new System.Windows.Forms.Padding(10, 9, 3, 2);
            this.acOptions.Controls.Add(this.lblAcFs);
            this.acOptions.Controls.Add(this._acSampleHz);
            this.lblAcStart.Name = "lblAcStart";
            this.lblAcStart.Text = "Bắt đầu (s):";
            this.lblAcStart.AutoSize = true;
            this.lblAcStart.Margin = new System.Windows.Forms.Padding(10, 9, 3, 2);
            this.acOptions.Controls.Add(this.lblAcStart);
            this.acOptions.Controls.Add(this._acStartSec);
            this.lblAcDuration.Name = "lblAcDuration";
            this.lblAcDuration.Text = "Dài (s, tối đa 10):";
            this.lblAcDuration.AutoSize = true;
            this.lblAcDuration.Margin = new System.Windows.Forms.Padding(10, 9, 3, 2);
            this.acOptions.Controls.Add(this.lblAcDuration);
            this.acOptions.Controls.Add(this._acDurationSec);
            this.lblAcTarget.Name = "lblAcTarget";
            this.lblAcTarget.Text = "f thủ công (Hz):";
            this.lblAcTarget.AutoSize = true;
            this.lblAcTarget.Margin = new System.Windows.Forms.Padding(10, 9, 3, 2);
            this.acOptions.Controls.Add(this._acAutoFrequency);
            this.acOptions.Controls.Add(this.lblAcTarget);
            this.acOptions.Controls.Add(this._acTargetHz);
            this.lblAcReference.Name = "lblAcReference";
            this.lblAcReference.Text = "CH chuẩn:";
            this.lblAcReference.AutoSize = true;
            this.lblAcReference.Margin = new System.Windows.Forms.Padding(10, 9, 3, 2);
            this.acOptions.Controls.Add(this._acAutoReference);
            this.acOptions.Controls.Add(this.lblAcReference);
            this.acOptions.Controls.Add(this._acReference);
            this.lblAcMinVpp.Name = "lblAcMinVpp";
            this.lblAcMinVpp.Text = "Vpp tối thiểu (mV):";
            this.lblAcMinVpp.AutoSize = true;
            this.lblAcMinVpp.Margin = new System.Windows.Forms.Padding(10, 9, 3, 2);
            this.acOptions.Controls.Add(this.lblAcMinVpp);
            this.acOptions.Controls.Add(this._acMinVppMv);
            this.lblAcFreqTol.Name = "lblAcFreqTol";
            this.lblAcFreqTol.Text = "Ngưỡng f (%):";
            this.lblAcFreqTol.AutoSize = true;
            this.lblAcFreqTol.Margin = new System.Windows.Forms.Padding(10, 9, 3, 2);
            this.acOptions.Controls.Add(this.lblAcFreqTol);
            this.acOptions.Controls.Add(this._acFreqTol);
            this.lblAcAmpTol.Name = "lblAcAmpTol";
            this.lblAcAmpTol.Text = "Ngưỡng biên độ (%):";
            this.lblAcAmpTol.AutoSize = true;
            this.lblAcAmpTol.Margin = new System.Windows.Forms.Padding(10, 9, 3, 2);
            this.acOptions.Controls.Add(this.lblAcAmpTol);
            this.acOptions.Controls.Add(this._acAmpTol);
            this.lblAcPhaseTol.Name = "lblAcPhaseTol";
            this.lblAcPhaseTol.Text = "Ngưỡng pha (°):";
            this.lblAcPhaseTol.AutoSize = true;
            this.lblAcPhaseTol.Margin = new System.Windows.Forms.Padding(10, 9, 3, 2);
            this.acOptions.Controls.Add(this.lblAcPhaseTol);
            this.acOptions.Controls.Add(this._acPhaseTol);
            this._acApplyDelayCorrection.Name = "_acApplyDelayCorrection";
            this._acApplyDelayCorrection.Text = "TN5: Bù thử pha";
            this._acApplyDelayCorrection.AutoSize = true;
            this._acApplyDelayCorrection.Checked = false;
            this._acApplyDelayCorrection.Margin = new System.Windows.Forms.Padding(14, 8, 4, 0);
            this._acEditDelayCorrection.Name = "_acEditDelayCorrection";
            this._acEditDelayCorrection.Text = "Hệ số bù (ns)...";
            this._acEditDelayCorrection.AutoSize = true;
            this._acEditDelayCorrection.Margin = new System.Windows.Forms.Padding(1, 4, 7, 0);
            this.acOptions.Controls.Add(this._acApplyDelayCorrection);
            this.acOptions.Controls.Add(this._acEditDelayCorrection);
            this.acChannelRow.Name = "acChannelRow";
            this.acChannelRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acChannelRow.WrapContents = false;
            this.acChannelRow.AutoScroll = true;
            this.lblAcSelectionHint.Name = "lblAcSelectionHint";
            this.lblAcSelectionHint.Text = "Kênh cần khảo sát (tự phân nhóm theo f):";
            this.lblAcSelectionHint.AutoSize = true;
            this.lblAcSelectionHint.Margin = new System.Windows.Forms.Padding(1, 9, 12, 0);
            this.acChannelRow.Controls.Add(this.lblAcSelectionHint);
            this.chkAcCH1.Name = "chkAcCH1";
            this.chkAcCH1.Text = "CH1";
            this.chkAcCH1.AutoSize = true;
            this.chkAcCH1.Checked = true;
            this.chkAcCH1.Margin = new System.Windows.Forms.Padding(9, 8, 10, 0);
            this.acChannelRow.Controls.Add(this.chkAcCH1);
            this.chkAcCH2.Name = "chkAcCH2";
            this.chkAcCH2.Text = "CH2";
            this.chkAcCH2.AutoSize = true;
            this.chkAcCH2.Checked = true;
            this.chkAcCH2.Margin = new System.Windows.Forms.Padding(9, 8, 10, 0);
            this.acChannelRow.Controls.Add(this.chkAcCH2);
            this.chkAcCH3.Name = "chkAcCH3";
            this.chkAcCH3.Text = "CH3";
            this.chkAcCH3.AutoSize = true;
            this.chkAcCH3.Checked = true;
            this.chkAcCH3.Margin = new System.Windows.Forms.Padding(9, 8, 10, 0);
            this.acChannelRow.Controls.Add(this.chkAcCH3);
            this.chkAcCH4.Name = "chkAcCH4";
            this.chkAcCH4.Text = "CH4";
            this.chkAcCH4.AutoSize = true;
            this.chkAcCH4.Checked = true;
            this.chkAcCH4.Margin = new System.Windows.Forms.Padding(9, 8, 10, 0);
            this.acChannelRow.Controls.Add(this.chkAcCH4);
            this.chkAcCH5.Name = "chkAcCH5";
            this.chkAcCH5.Text = "CH5";
            this.chkAcCH5.AutoSize = true;
            this.chkAcCH5.Checked = true;
            this.chkAcCH5.Margin = new System.Windows.Forms.Padding(9, 8, 10, 0);
            this.acChannelRow.Controls.Add(this.chkAcCH5);
            this.chkAcCH6.Name = "chkAcCH6";
            this.chkAcCH6.Text = "CH6";
            this.chkAcCH6.AutoSize = true;
            this.chkAcCH6.Checked = true;
            this.chkAcCH6.Margin = new System.Windows.Forms.Padding(9, 8, 10, 0);
            this.acChannelRow.Controls.Add(this.chkAcCH6);
            this.chkAcCH7.Name = "chkAcCH7";
            this.chkAcCH7.Text = "CH7";
            this.chkAcCH7.AutoSize = true;
            this.chkAcCH7.Checked = true;
            this.chkAcCH7.Margin = new System.Windows.Forms.Padding(9, 8, 10, 0);
            this.acChannelRow.Controls.Add(this.chkAcCH7);
            this.chkAcCH8.Name = "chkAcCH8";
            this.chkAcCH8.Text = "CH8";
            this.chkAcCH8.AutoSize = true;
            this.chkAcCH8.Checked = true;
            this.chkAcCH8.Margin = new System.Windows.Forms.Padding(9, 8, 10, 0);
            this.acChannelRow.Controls.Add(this.chkAcCH8);
            this.acChannelGroup.Name = "acChannelGroup";
            this.acChannelGroup.Text = "KẾT QUẢ AC TỪ DỮ LIỆU BIN (Vpp, RMS AC, tần số, thành phần cơ bản)";
            this.acChannelGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acChannelGroup.Padding = new System.Windows.Forms.Padding(7, 20, 7, 7);
            this.acChannelGroup.Controls.Add(this._acChannelGrid);
            this.acPairGroup.Name = "acPairGroup";
            this.acPairGroup.Text = "SO SÁNH AC SO VỚI KÊNH CHUẨN (chỉ khi cùng dạng sóng, đồng thời)";
            this.acPairGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acPairGroup.Padding = new System.Windows.Forms.Padding(7, 20, 7, 7);
            this.acPairGroup.Controls.Add(this._acPairGrid);
            this._acChannelGrid.Name = "_acChannelGrid";
            this._acChannelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._acChannelGrid.ReadOnly = true;
            this._acChannelGrid.AllowUserToAddRows = false;
            this._acChannelGrid.AllowUserToDeleteRows = false;
            this._acChannelGrid.AllowUserToResizeRows = false;
            this._acChannelGrid.RowHeadersVisible = false;
            this._acChannelGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._acChannelGrid.MultiSelect = false;
            this._acChannelGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._acChannelGrid.BackgroundColor = System.Drawing.Color.White;
            this._acChannelGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._acChannelGrid.EnableHeadersVisualStyles = false;
            this._acChannelGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._acChannelGrid.AllowUserToOrderColumns = false;
            this.colAcChannel0.Name = "colAcChannel0";
            this.colAcChannel0.HeaderText = "Kênh";
            this.colAcChannel0.ReadOnly = true;
            this.colAcChannel1.Name = "colAcChannel1";
            this.colAcChannel1.HeaderText = "DC (V)";
            this.colAcChannel1.ReadOnly = true;
            this.colAcChannel2.Name = "colAcChannel2";
            this.colAcChannel2.HeaderText = "AC RMS (V)";
            this.colAcChannel2.ReadOnly = true;
            this.colAcChannel3.Name = "colAcChannel3";
            this.colAcChannel3.HeaderText = "Vpp (V)";
            this.colAcChannel3.ReadOnly = true;
            this.colAcChannel4.Name = "colAcChannel4";
            this.colAcChannel4.HeaderText = "f đo (Hz)";
            this.colAcChannel4.ReadOnly = true;
            this.colAcChannel5.Name = "colAcChannel5";
            this.colAcChannel5.HeaderText = "A1 đỉnh (V)";
            this.colAcChannel5.ReadOnly = true;
            this.colAcChannel6.Name = "colAcChannel6";
            this.colAcChannel6.HeaderText = "A1/RMS (%)";
            this.colAcChannel6.ReadOnly = true;
            this.colAcChannel7.Name = "colAcChannel7";
            this.colAcChannel7.HeaderText = "Lệch pha (°)";
            this.colAcChannel7.ReadOnly = true;
            this.colAcChannel8.Name = "colAcChannel8";
            this.colAcChannel8.HeaderText = "Trạng thái";
            this.colAcChannel8.ReadOnly = true;
            this._acChannelGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {this.colAcChannel0, this.colAcChannel1, this.colAcChannel2, this.colAcChannel3, this.colAcChannel4, this.colAcChannel5, this.colAcChannel6, this.colAcChannel7, this.colAcChannel8 });
            this._acPairGrid.Name = "_acPairGrid";
            this._acPairGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._acPairGrid.ReadOnly = true;
            this._acPairGrid.AllowUserToAddRows = false;
            this._acPairGrid.AllowUserToDeleteRows = false;
            this._acPairGrid.AllowUserToResizeRows = false;
            this._acPairGrid.RowHeadersVisible = false;
            this._acPairGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._acPairGrid.MultiSelect = false;
            this._acPairGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._acPairGrid.BackgroundColor = System.Drawing.Color.White;
            this._acPairGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._acPairGrid.EnableHeadersVisualStyles = false;
            this._acPairGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._acPairGrid.AllowUserToOrderColumns = false;
            this.colAcPair0.Name = "colAcPair0";
            this.colAcPair0.HeaderText = "Cặp";
            this.colAcPair0.ReadOnly = true;
            this.colAcPair1.Name = "colAcPair1";
            this.colAcPair1.HeaderText = "A1 chuẩn (Vpk)";
            this.colAcPair1.ReadOnly = true;
            this.colAcPair2.Name = "colAcPair2";
            this.colAcPair2.HeaderText = "A1 kênh (Vpk)";
            this.colAcPair2.ReadOnly = true;
            this.colAcPair3.Name = "colAcPair3";
            this.colAcPair3.HeaderText = "Lệch A1 (%)";
            this.colAcPair3.ReadOnly = true;
            this.colAcPair4.Name = "colAcPair4";
            this.colAcPair4.HeaderText = "Δpha (°)";
            this.colAcPair4.ReadOnly = true;
            this.colAcPair5.Name = "colAcPair5";
            this.colAcPair5.HeaderText = "Trễ tương đối (µs)";
            this.colAcPair5.ReadOnly = true;
            this.colAcPair6.Name = "colAcPair6";
            this.colAcPair6.HeaderText = "Kết luận";
            this.colAcPair6.ReadOnly = true;
            this.colAcPair7.Name = "colAcPair7";
            this.colAcPair7.HeaderText = "Pha sau bù (°)";
            this.colAcPair7.ReadOnly = true;
            this.colAcPair7.Visible = false;
            this.colAcPair8.Name = "colAcPair8";
            this.colAcPair8.HeaderText = "Trễ sau bù (µs)";
            this.colAcPair8.ReadOnly = true;
            this.colAcPair8.Visible = false;
            this._acPairGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {this.colAcPair0, this.colAcPair1, this.colAcPair2, this.colAcPair3, this.colAcPair4, this.colAcPair5, this.colAcPair6, this.colAcPair7, this.colAcPair8 });
            this.acFoot.Name = "acFoot";
            this.acFoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acFoot.ColumnCount = 1;
            this.acFoot.RowCount = 3;
            this.acFoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 9F));
            this.acFoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.acFoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._acProgress.Name = "_acProgress";
            this._acProgress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acFoot.Controls.Add(this._acProgress, 0, 0);
            this._acStatus.Name = "_acStatus";
            this._acStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acFoot.Controls.Add(this._acStatus, 0, 1);
            this._acDetail.Name = "_acDetail";
            this._acDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acFoot.Controls.Add(this._acDetail, 0, 2);
            this._acProgress.Minimum = 0;
            this._acProgress.Maximum = 100;
            this._acStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._acStatus.Text = "Chọn BIN, thiết lập f đặt và các kênh có cùng nguồn. Không dùng kết quả mô phỏng làm số liệu thực nghiệm.";
            this._acDetail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._acDetail.ForeColor = System.Drawing.Color.FromArgb(67, 89, 111);
            this._acDetail.AutoEllipsis = true;
            this._acDetail.Text = "Tự nhận f và CH chuẩn; chỉ so pha giữa các kênh cùng tần số. Đổi CH chuẩn sau phân tích không đọc lại BIN.";

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(248)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(1240, 900);
            this.Controls.Add(this.tabMain);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1040, 740);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DATN – STM32 AD7606 | Thu trực tiếp / Xem BIN / Đánh giá DC / Đánh giá AC";
            this.tabMain.ResumeLayout(false);
            this.tabLive.ResumeLayout(false);
            this.root.ResumeLayout(false);
            this.grpConnect.ResumeLayout(false);
            this.captureControlsLayout.ResumeLayout(false);
            this.connectionFlow.ResumeLayout(false);
            this.captureTimerFlow.ResumeLayout(false);
            this.captureTimerFlow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCaptureDurationSec)).EndInit();
            this.connectionFlow.PerformLayout();
            this.grpValues.ResumeLayout(false);
            this.channelGrid.ResumeLayout(false);
            this.grpFrequency.ResumeLayout(false);
            this.frequencyGrid.ResumeLayout(false);
            this.grpRaw.ResumeLayout(false);
            this.liveSplit.ResumeLayout(false);
            this.liveChartLayout.ResumeLayout(false);
            this.liveWaveTools.ResumeLayout(false);
            this.liveWaveTools.PerformLayout();
            this.liveTableHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSamples)).EndInit();
            this.grpStats.ResumeLayout(false);
            this.statsFlow.ResumeLayout(false);
            this.tabReplay.ResumeLayout(false);
            this.replayRoot.ResumeLayout(false);
            this.grpReplay.ResumeLayout(false);
            this.replayLayout.ResumeLayout(false);
            this.replayControls.ResumeLayout(false);
            this.replayControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudReplayHz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReplaySeconds)).EndInit();
            this.replayCsvTools.ResumeLayout(false);
            this.replayPositionPanel.ResumeLayout(false);
            this.replayPositionPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkReplay)).EndInit();
            this.grpReplayValues.ResumeLayout(false);
            this.replayValuesGrid.ResumeLayout(false);
            this.grpReplayRaw.ResumeLayout(false);
            this.replaySplit.ResumeLayout(false);
            this.replayChartLayout.ResumeLayout(false);
            this.replayTools.ResumeLayout(false);
            this.replayTools.PerformLayout();
            this.replayTableHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReplaySamples)).EndInit();
            this.tabDc.ResumeLayout(false);
            this.dcPairSplit.ResumeLayout(false);
            this.dcPairGroup.ResumeLayout(false);
            this.dcPairContent.ResumeLayout(false);
            this.dcPairToolbar.ResumeLayout(false);
            this.dcPairToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._nudDcPairRmsTolerance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._dgvDcPairs)).EndInit();
            this._tabAc.ResumeLayout(false);
            this.acRoot.ResumeLayout(false);
            this.acFileRow.ResumeLayout(false);
            this.acFileRow.PerformLayout();
            this.acOptions.ResumeLayout(false);
            this.acOptions.PerformLayout();
            this.acChannelRow.ResumeLayout(false);
            this.acChannelRow.PerformLayout();
            this.acChannelGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._acChannelGrid)).EndInit();
            this.acPairGroup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._acPairGrid)).EndInit();
            this.acFoot.ResumeLayout(false);
            this.dcRoot.ResumeLayout(false);
            this.grpDcSetup.ResumeLayout(false);
            this.dcSetupRows.ResumeLayout(false);
            this.dcFileRow.ResumeLayout(false);
            this.dcFileRow.PerformLayout();
            this.dcRangeRow.ResumeLayout(false);
            this.dcRangeRow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcSampleHz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcStartSec)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcDurationSec)).EndInit();
            this.dcReferenceRow.ResumeLayout(false);
            this.dcReferenceRow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcReference)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcRelativeTolerance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcAbsoluteTolerance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDcInterTolerance)).EndInit();
            this.grpDcChannels.ResumeLayout(false);
            this.dcChannelRow.ResumeLayout(false);
            this.dcChannelRow.PerformLayout();
            this.grpDcResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDcResults)).EndInit();
            this.dcFoot.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
