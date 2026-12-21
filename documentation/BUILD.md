# Build and setup guide

## Firmware

- Project generator: STM32CubeMX, firmware package STM32Cube FW_F1 V1.8.7 (as indicated in `Adc.ioc`).
- Build project: Keil MDK-ARM / µVision, `firmware/MDK-ARM/Adc.uvprojx`.
- Project configuration references Arm Compiler 6.24 and Keil STM32F1xx DFP 2.4.1.
- Device: STM32F103C8.
- Open the project in µVision, install the required device pack/toolchain if needed, build, and program the target through the appropriate programmer.
- Read `firmware/Core/Src/main.c` for the application logic and `firmware/Adc.ioc` for the CubeMX configuration. The final project is a Keil project, not an STM32CubeIDE project. Do not regenerate over the supplied source without a backup.

## Windows application

- Open `software/DATN.sln` using Visual Studio on Windows.
- The project targets .NET Framework 4.7.2 and Windows Forms.
- Build and run the application; select the USB CDC serial port after connecting the hardware.
- For offline analysis, open a compatible BIN recording produced by this system. Large original BIN recordings are not included here.

## Hardware

- Open `hardware/DATN.PrjPcb` in Altium Designer.
- The project includes the main schematic documents and `PCB_DATN.PcbDoc`. Design outputs and old revisions have been excluded.
- Review library dependencies, hardware connections, and project-specific output settings before regenerating manufacturing files.

## Verification and sharing

Project file references were checked in the submitted source snapshot. A new Keil/Visual Studio build and physical hardware validation have not been performed as part of this repository cleanup. Third-party library license notices remain in their source folders. Review the rights to share all files before changing this repository to public.
