# STM32 + AD7606 Multi-Channel Data Acquisition System

A graduation engineering project for acquiring, transferring, recording, and analyzing eight analog signals with an STM32F103C8T6 Blue Pill, an AD7606 simultaneous-sampling ADC, and a C# Windows Forms desktop application.

**Author:** Le Phuong Dong  
**University:** University of Engineering and Technology (UET), Vietnam National University, Hanoi  
**Major:** Control and Automation Engineering  
**Project:** Graduation thesis, 2026 — defense score: 8.8/10

## Project overview

The objective is to build a compact data acquisition system that can acquire multiple analog signals simultaneously, preserve their relative timing, stream the samples to a computer, and support both real-time monitoring and offline analysis.

This project combines embedded firmware, electronic hardware integration, PCB design, desktop software development, signal processing, and experimental validation.

## Key specifications

| Parameter | Description |
| --- | --- |
| Microcontroller | STM32F103C8T6 (Blue Pill development module) |
| ADC | AD7606 |
| Analog input channels | 8, simultaneous sampling |
| ADC resolution | 16 bits per channel |
| Target sampling rate | 30 kS/s per channel |
| Target aggregate sampling rate | 240 kS/s across 8 channels |
| Raw sample payload rate | 480,000 bytes/s (3.84 Mbit/s), excluding protocol overhead |
| Host interface | USB CDC |
| Data integrity monitoring | CRC-16 and frame sequence numbers |
| Desktop application | C# / Windows Forms |
| Recording format | Binary (BIN) |
| Analysis | Voltage, frequency, amplitude, inter-channel phase and timing differences |

> The listed acquisition rate is the design target. The system monitors and reports data losses; lossless continuous acquisition is not guaranteed under all operating conditions.

## System architecture

```mermaid
flowchart LR
    A["8 analog input signals"] --> B["AD7606: simultaneous 16-bit sampling"]
    B --> C["STM32F103C8T6"]
    C --> D["Buffering, CRC-16, frame sequence"]
    D --> E["USB CDC"]
    E --> F["C# Windows Forms application"]
    F --> G["Real-time monitoring"]
    F --> H["Binary recording"]
    H --> I["Offline replay and analysis"]
```

The STM32 uses hardware timing to trigger periodic ADC conversions, retrieves each group of eight samples, and moves data through buffers to the USB transport. The host application reconstructs and checks the incoming data stream before displaying or recording it.

## Embedded firmware

- Hardware timer-based sampling control.
- ADC interfacing and acquisition of eight-channel sample groups.
- Interrupt-driven processing and use of DMA where applicable.
- Double-buffering and buffered USB transmission.
- CRC-16/CCITT-FALSE for data integrity checks.
- Frame sequence numbers and diagnostic counters to detect missing data.
- Continuous acquisition mode with error reporting and recovery, alongside a stricter monitoring mode.

An important design challenge was balancing a high-throughput ADC data stream against the limited memory and processing resources of the STM32F103C8T6.

## Hardware

The system uses a Blue Pill development board as the main controller and integrates the AD7606 with the supporting electronics and input connections on a custom PCB designed using Altium Designer.

The hardware development process included schematic design, PCB layout, system integration, and investigation of signal interference and channel-to-channel timing differences.

## Desktop application

The Windows Forms application provides two main workflows:

| Live acquisition | Offline analysis |
| --- | --- |
| Connect to the acquisition hardware | Open recorded BIN files |
| Display data in real time | Replay and inspect recorded signals |
| Monitor transport and acquisition errors | Analyze voltage, amplitude, frequency and phase |
| Save incoming data to a binary file | Apply inter-channel timing compensation in analysis |

The application monitors diagnostic counters such as dropped samples, buffer overflow, USB busy conditions, CRC errors, and missing frame sequence numbers.

## Experimental validation

The project evaluated:

- Continuous eight-channel acquisition at the target sampling rate.
- Data integrity, buffering behavior, and dropped sample monitoring.
- DC voltage measurements at selected reference levels.
- Relative phase and equivalent time-delay measurements between channels.
- Software compensation of inter-channel phase differences while preserving the original ADC data.

### Representative development test

A two-minute recording test at the target rate produced the following reported counters:

| Metric | Recorded value |
| --- | ---: |
| Acquired sample groups (reported IRQ counter) | 3,599,377 |
| Stored sample groups | 3,599,360 |
| Reported dropped groups | 17 |
| CRC errors | 0 |
| Missing frame sequence count | 0 |

These values describe one recorded development test, not a guaranteed performance specification. The underlying test log and measurement setup will be added after review.

## Engineering challenges and lessons learned

1. Maintaining throughput while working within the microcontroller's memory and timing constraints.
2. Distinguishing transmission corruption from missing acquisitions and buffer overruns.
3. Investigating noise and stability issues when multiple input channels are connected.
4. Evaluating relative phase differences and applying offline compensation without changing raw samples.

## Repository status

This portfolio repository is being assembled from the completed graduation project. Source code, hardware design files, screenshots, and validation materials will be added after checking their final versions and sharing permissions.

Planned organization:

```text
firmware/        STM32CubeIDE project and firmware source
software/        C# Windows Forms application
hardware/        Schematic and PCB documentation
documentation/   System architecture and operating guide
test-results/    Selected validation results and sample data
images/          Hardware and application screenshots
README.md
```

## Current limitations

- The system does not guarantee zero sample loss under every acquisition condition.
- Sampling timing was derived from the timer configuration and acquired data counts; independent timing verification is a further step.
- DC accuracy was evaluated at selected reference levels, rather than across the entire bipolar input range.
- Inter-channel timing compensation uses measured coefficients; additional independent validation is needed across operating conditions.
- The system depends on a USB-connected host computer for recording and analysis.

## Technical skills demonstrated

Embedded C, STM32, ADC interfacing, hardware timers, DMA, interrupts, USB CDC, buffering, CRC, C# Windows Forms, PCB design, measurement, signal analysis, debugging, and technical documentation.
