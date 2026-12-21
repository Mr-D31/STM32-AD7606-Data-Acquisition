# Experimental results

The CSV files in this directory are exports from the submitted graduation project. They are analysis reports, not raw continuous ADC recordings. Machine-specific paths to the source BIN recordings have been shortened to filenames; numeric results have not been changed.

## Eight-channel sine-wave comparison

- Configured Fs: 30,000 samples/s/channel; 2-second analysis window; 60,000 samples per channel.
- Reference channel: CH1; measured reference frequency: approximately 1241.996 Hz.
- Maximum absolute phase difference: 0.057935° before compensation; 0.006518° after compensation.
- Maximum absolute equivalent delay: 0.129575 µs before compensation; 0.014579 µs after compensation.

These maxima are calculated over the seven comparisons against CH1 using the exported comparison table. The compensated result is based on fixed coefficients from a combined measurement path, not a direct measurement of intrinsic ADC timing skew.

Other CSV files cover DC measurement, different AC frequencies, RC measurement, pairwise phase comparisons and selected windows from longer recordings. A file labeled as a 10- or 30-minute test contains an analyzed window; it is not evidence by itself of zero data loss throughout the entire recording.

The original BIN files are omitted due to size and to keep the portfolio focused.
