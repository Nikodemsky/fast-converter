# Fast Converter

A minimalist converter for px / rem / em, image proportions, and percentage calculations. Windows, WPF, .NET Framework 4.8.

![Screenshot 1](/screenshots/screenshot-1.png) &nbsp; ![Screenshot 2](/screenshots/screenshot-4.png) <br>

![Screenshot 3](/screenshots/screenshot-2.png) &nbsp; ![Screenshot 4](/screenshots/screenshot-3.png)


## Requirements
- Visual Studio 2022 with the **.NET desktop development** workload
- Nothing needs to be installed on the target machine: .NET Framework 4.8 is built into Windows 10 and 11.

## Building
1. Open `PxRemConverter.csproj` in Visual Studio.
2. Select the **Release** configuration and choose **Build → Build Solution** (Ctrl+Shift+B).
3. The output file is `bin\Release\FastConverter.exe`. It is a single file you can copy and run.

## Language and theme
- The language is detected automatically from the system settings (Polish or English). The **PL / EN** button in the header switches it manually.
- The light bulb in the header switches the theme: lit bulb = light theme, unlit bulb = dark theme. By default the theme follows the Windows setting.

## Usage
**Units**: enter a value, choose px / rem / em, set the base font size (16 px by default), and click **Copy**.

**Proportions**: enter the original size and a new dimension. The other dimension is calculated from the original's proportions. The mouse wheel over a field scales the new size when **scale automatically** is on.

**Percent**: four calculators: percentage of a number, what percent one number is of another, adding a percentage, and subtracting a percentage.

**Mouse wheel** over any field changes its value: step 1, Shift 0.1, Ctrl 10.
