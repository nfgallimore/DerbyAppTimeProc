# DerbyAppTimeProc

A Windows Forms application that reads timing data from a serial port connected to a talking timer device and sends it to the Electron-based web application for display in real-time.

## Overview

DerbyAppTimeProc bridges the gap between physical timing hardware (a talking timer connected via serial port) and the web-based Derby racing application. It continuously reads timing data, parses it, and broadcasts it to the local Electron app via UDP on port 41234.

## Hardware Requirements

### Serial Port Connection
- **COM Port Configuration**: COM3 (configurable in App.config)
- **Baud Rate**: 9600
- **Data Bits**: 8
- **Parity**: None
- **Stop Bits**: 1

### Null Modem Cable
A null modem cable is required to connect the talking timer device to the computer's serial port. This cable crosses the TX/RX lines to enable proper communication between the timer and the application.

**Null Modem Cable Pinout:**
```
Pin 2 (TX) <--> Pin 3 (RX)
Pin 3 (RX) <--> Pin 2 (TX)
Pin 5 (GND) <--> Pin 5 (GND)
```

> **Note**: Most modern computers lack serial ports. You may need a USB-to-Serial adapter with null modem configuration.

## Configuration

Edit `App.config` to change the COM port:
```xml
<DerbyAppTimeProc.Settings1>
    <setting name="ComPort" serializeAs="String">
        <value>COM3</value>
    </setting>
</DerbyAppTimeProc.Settings1>
```

## Data Flow

1. **Serial Input**: Timing data arrives from the talking timer via serial port
2. **Parsing**: Data is parsed to extract lane number and race time
3. **File Logging**: Data is written to `C:\DerbyFiles\DerbyTims.txt`
4. **UDP Broadcasting**: Data is sent to localhost:41234 for the Electron app
5. **Console Logging**: All activity is logged to the console for debugging

## Serial Data Format

The application expects data in the format:
```
LANE X  MM.SSS sec.
```

Example:
```
LANE 1  00.065 sec.
LANE 2  00.123 SEC
```

## Output & Logging

### Log File
- **Location**: `C:\DerbyFiles\DerbyTims.txt`
- **Format**: Timestamp + Raw Serial Data
- **Auto-creation**: Directory is created automatically on first run

### Console Output
```
[UDP SEND] Sent XXX bytes to 127.0.0.1:41234: LANE 1  00.065 sec.
```

## Troubleshooting

### "Port does not exist" Error
- Verify the COM port number in App.config matches your hardware
- Check Device Manager to see available serial ports
- Ensure null modem cable is properly connected

### No Data Received
- Verify the talking timer is powered on and connected
- Check that the null modem cable is correctly wired
- Try changing the baud rate if using a different timer model

### UDP Messages Not Reaching Electron App
- Ensure port 41234 is not blocked by firewall
- Verify the Electron app is running with dev tools open (check console)
- Check console output for `[UDP SEND]` messages

## Building & Running

### Prerequisites
- .NET 10.0 or later
- Windows 10/11

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run
```

### Release Build
```bash
dotnet publish -c Release
```

## System Architecture

```
Physical Timer
     |
     | (Serial/RS-232)
     |
Null Modem Cable
     |
     |
DerbyAppTimeProc (C#)
     |
     | (UDP:41234)
     |
Electron App
     |
     | (Custom DOM Event)
     |
Web Browser (https://go.rr1.us)
```

## Dependencies

- `System.IO.Ports` (v10.0.2) - For serial port communication
- `.NET 10.0-windows` - Framework

## License

See LICENSE.txt

