# msfs2020-saitek-flight-panels-controller

A Windows tool that maps input from **Saitek Pro Flight** hardware panels to **Microsoft Flight Simulator 2020 (MSFS 2020)** via the SimConnect SDK.

Inspired by [DCS-Skunkworks/DCSFlightpanels](https://github.com/DCS-Skunkworks/DCSFlightpanels) and the official [Logitech MSFS 2020 Plugin](https://download01.logi.com/web/ftp/pub/techsupport/simulation/MSFS_Plugin_x64_Software_8.0.313.0.exe).

---

## Supported Panels

| Panel | USB PID | Input | Output |
|---|---|---|---|
| **Pro Flight Radio Panel (PZ69)** | `0x0D05` | Dual rotary encoders, freq swap button, mode selector | Dual 5-digit LCD display |
| **Pro Flight Multi Panel (PZ70)** | `0x0D06` | Autopilot buttons, trim wheel, flap lever, main knob | 5-digit LCD display |
| **Pro Flight Switch Panel (PZ55)** | `0x0D67` | Master switches, lights, magneto, landing gear lever | 3 landing gear LEDs (green/red) |

Up to **two Radio Panels** can be used simultaneously (Slot 1 and Slot 2).

All panels share the **Saitek USB Vendor ID `0x06A3`**.

---

## Features

- **Automatic USB HID panel detection** – plug in any combination of the supported panels and they are detected at startup. Hot-plug / removal is handled gracefully.
- **SimConnect integration** – connects to MSFS 2020 via the SimConnect SDK; sends key events (frequencies, autopilot commands, gear, lights, …) and reads simulation variables for display updates.
- **JSON mapping profiles** – define which panel input triggers which SimConnect event or simulation variable. Multiple profiles can be saved and switched at runtime.
- **Default profile** – a sensible default binding set for generic MSFS 2020 aircraft is generated on first run and can be customized in the built-in profile editor.
- **LCD display updates** – Radio Panel and Multi Panel LCD displays are automatically updated with live sim data (COM/NAV frequencies, heading bug, etc.).
- **Landing gear LEDs** – Switch Panel gear LEDs go green when gear is down-and-locked and red while in transit.
- **System-tray resident** – the app minimizes to the system tray; double-click the icon to show/hide the status window.

---

## Requirements

- **Windows 10/11 x64**
- **.NET 8.0 Runtime** – [download here](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Microsoft Flight Simulator 2020** (installed and running for SimConnect features)
- **MSFS SDK** (optional, needed only when building from source with SimConnect support)
  - Default install path: `C:\MSFS SDK\SimConnect SDK\lib\managed\`
  - The app will run in "offline / demo mode" without it

---

## Getting Started

### Run from release

1. Download and extract the latest release ZIP.
2. Run `SaitekMSFS.App.exe`.
3. Plug in your Saitek panels – they appear in the *Connected Panels* list.
4. Start MSFS 2020 – the status indicator turns green when connected.
5. Choose a mapping profile and click **Load**.

### Build from source

```bash
git clone https://github.com/gtraines/msfs2020-saitek-flight-panels-controller.git
cd msfs2020-saitek-flight-panels-controller/src
dotnet build SaitekMSFS.slnx
```

Run the tests:
```bash
dotnet test SaitekMSFS.Tests/SaitekMSFS.Tests.csproj
```

---

## Project Structure

```
src/
  SaitekMSFS.slnx              Solution file
  SaitekMSFS.Core/             Core library – no UI, no sim dependency
    Constants/                 USB VID/PID constants and HID report sizes
    Devices/                   HID device abstraction (ISaitekDevice, adapters, panel classes)
    Enums/                     Panel input enumerations (switches, knobs, LEDs)
    Mapping/                   MappingProfile, PanelBinding, ProfileManager, DefaultProfileFactory
    Services/                  IFlightSimService interface + well-known SimVariables/SimEvents
  SaitekMSFS.App/              WinForms application
    Controllers/               PanelController – wires devices to sim actions via the active profile
    Forms/                     MainForm (status window) + ProfileEditorForm
    Services/                  SimConnectService – runtime SimConnect integration via reflection
  SaitekMSFS.Tests/            xUnit unit tests (no physical hardware required)
    Mocks/                     MockFlightSimService
```

---

## Mapping Profiles

Profiles are JSON files stored in `%APPDATA%\SaitekMSFS\Profiles\`.

Each profile contains a list of `PanelBinding` objects:

```json
{
  "Name": "Cessna 172",
  "Description": "Default bindings for Cessna 172",
  "Version": 1,
  "Bindings": [
    {
      "Name": "AP Master Toggle",
      "PanelType": "MultiPanel",
      "InputName": "ApMaster",
      "OnPress": true,
      "ActionType": "SimEvent",
      "EventName": "AP_MASTER"
    },
    {
      "Name": "Landing Gear Down",
      "PanelType": "SwitchPanel",
      "InputName": "GearDown",
      "OnPress": true,
      "ActionType": "SimEvent",
      "EventName": "GEAR_DOWN"
    },
    {
      "Name": "COM1 Frequency Swap",
      "PanelType": "RadioPanel",
      "InputName": "UpperFreqActStby",
      "OnPress": true,
      "ActionType": "SimEvent",
      "EventName": "COM_STBY_RADIO_SWAP"
    }
  ]
}
```

**ActionType values:**
- `SimEvent` – transmit a named SimConnect key event (most common)
- `SimVariable` – directly set a simulation variable
- `KeyStroke` – send keystrokes to the active window (uses `SendKeys` syntax)

**Panel input names** correspond to enum member names:
- MultiPanel → `MultiPanelSwitch` enum values (e.g. `Alt`, `Vs`, `ApMaster`, `KnobPlus`)
- SwitchPanel → `SwitchPanelSwitch` enum values (e.g. `BatMaster`, `GearDown`, `LandingLights`)
- RadioPanel → `RadioPanelKnob` enum values (e.g. `UpperFreqActStby`, `UpperLargeKnobIncrease`)

---

## SimConnect Integration

The app loads `Microsoft.FlightSimulator.SimConnect.dll` at runtime from these locations (in order):
1. The application directory
2. `C:\MSFS SDK\SimConnect SDK\lib\managed\Microsoft.FlightSimulator.SimConnect.dll`
3. `C:\Program Files (x86)\Microsoft Games\Microsoft Flight Simulator\SimConnect.dll`

If none are found, the app runs in **offline / demo mode** – panel inputs are parsed and bindings are evaluated, but no events are sent to the simulator.

---

## Contributing

Pull requests are welcome! Please ensure all tests pass before submitting:

```bash
dotnet test src/SaitekMSFS.Tests/SaitekMSFS.Tests.csproj
```

---

## License

MIT
