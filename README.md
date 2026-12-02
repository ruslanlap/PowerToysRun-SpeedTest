# PowerToys Run: SpeedTest Plugin

<div align="center">
  <img src="SpeedTest/data/logo.png" alt="SpeedTest Icon" width="128" height="128">
  <p><strong>Run internet speed tests directly from PowerToys Run.</strong></p>

  <p>
    <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/actions/workflows/build-and-release.yml">
      <img src="https://github.com/ruslanlap/PowerToysRun-SpeedTest/actions/workflows/build-and-release.yml/badge.svg" alt="Build Status">
    </a>
    <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/releases/latest">
      <img src="https://img.shields.io/github/v/release/ruslanlap/PowerToysRun-SpeedTest?label=release" alt="Latest Release">
    </a>
    <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/releases">
      <img src="https://img.shields.io/github/downloads/ruslanlap/PowerToysRun-SpeedTest/total?label=downloads" alt="Total Downloads">
    </a>
    <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/stargazers">
      <img src="https://img.shields.io/github/stars/ruslanlap/PowerToysRun-SpeedTest" alt="GitHub stars">
    </a>
    <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/issues">
      <img src="https://img.shields.io/github/issues/ruslanlap/PowerToysRun-SpeedTest" alt="GitHub issues">
    </a>
    <img src="https://img.shields.io/badge/C%23-.NET%209-512BD4" alt="C# .NET 9">
    <img src="https://img.shields.io/badge/PowerToys-Compatible-0078D4" alt="PowerToys Compatible">
    <img src="https://img.shields.io/badge/platform-Windows%2010%2F11-lightgrey" alt="Platform">
    <img src="https://img.shields.io/maintenance/yes/2026" alt="Maintenance">
    <img src="https://img.shields.io/badge/PRs-welcome-brightgreen.svg" alt="PRs Welcome">
    <a href="https://opensource.org/licenses/MIT">
      <img src="https://img.shields.io/badge/license-MIT-blue.svg" alt="License">
    </a>
    <a href="https://github.com/hlaueriksson/awesome-powertoys-run-plugins">
      <img src="https://awesome.re/mentioned-badge.svg" alt="Mentioned in Awesome PowerToys Run Plugins">
    </a>
  </p>

  <p>
    <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/releases/download/v1.4.0/SpeedTest-1.4.0-x64.zip">
      <img src="https://img.shields.io/badge/Download-x64-0078D4?style=for-the-badge&logo=github" alt="Download x64">
    </a>
    <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/releases/download/v1.4.0/SpeedTest-1.4.0-ARM64.zip">
      <img src="https://img.shields.io/badge/Download-ARM64-0078D4?style=for-the-badge&logo=github" alt="Download ARM64">
    </a>
  </p>
</div>

## Overview

**SpeedTest** is a PowerToys Run plugin for measuring your internet connection directly from the keyboard. Type `spt` in PowerToys Run to launch a test without opening a browser.

| Property | Value |
| :--- | :--- |
| **Plugin ID** | `5A0F7ED1D3F24B0A900732839D0E43DB` |
| **Action Keyword** | `spt` (configurable in PowerToys settings) |
| **Platform** | Windows 10/11 (x64, ARM64) |
| **Stack** | C# / .NET 9.0, WPF, PowerToys Run API, Ookla Speedtest CLI |

## Features

- **One-command speed testing** — launch download, upload, and latency tests directly from PowerToys Run.
- **Full-screen overlay** — dims the active monitor and displays live animated speedometers; supports **Run again**, **Details**, and `Esc` to cancel or close.
- **Detailed metrics** — view latency, jitter, ISP, server info, and the shareable Speedtest result URL.
- **Inline history & stats** — inspect recent results (`spt last`, `spt history`) and aggregate averages/bests (`spt stats`) without leaving the launcher.
- **System-aware UI** — adapts to Windows light/dark themes, animation preferences, and high-contrast mode.
- **Configurable settings** — optional clipboard auto-copy, local history persistence, and preferred Speedtest server ID.

## Demo

<div align="center">
  <img src="SpeedTest/data/overlay-live.png" alt="Speed test overlay over a dimmed desktop: the download speedometer shows the finished result while the upload speedometer is still measuring" width="800">
  <img src="SpeedTest/data/overlay-result.png" alt="Completed speed test overlay: download, upload and latency, with Run again, Details and Close buttons" width="800">
</div>

*The overlay on Windows, rendered with example measurements while testing and after completion.*

## Installation

### Prerequisites

- Windows 10/11 on x64, or Windows 11 on ARM64 (the bundled Ookla CLI runs via x64 emulation)
- [Microsoft PowerToys](https://github.com/microsoft/PowerToys) installed and running

### Steps

1. Download the release archive for your architecture:
   - [SpeedTest-1.4.0-x64.zip](https://github.com/ruslanlap/PowerToysRun-SpeedTest/releases/download/v1.4.0/SpeedTest-1.4.0-x64.zip)
   - [SpeedTest-1.4.0-ARM64.zip](https://github.com/ruslanlap/PowerToysRun-SpeedTest/releases/download/v1.4.0/SpeedTest-1.4.0-ARM64.zip)
2. Extract the archive into your PowerToys Run plugins directory:
   ```
   %LOCALAPPDATA%\Microsoft\PowerToys\PowerToys Run\Plugins\
   ```
3. Restart PowerToys completely (right-click the system tray icon → **Exit**, then launch PowerToys again).
4. Press `Alt+Space`, type `spt`, and press `Enter`.

## Usage

| Command | Action |
| :--- | :--- |
| `spt` | Launch a speed test (or view live progress and **Cancel** while a test is running) |
| `spt last` | Show your most recent result; press `Enter` to copy it |
| `spt history` | List the last 10 results inline; press `Enter` to copy a result with its link |
| `spt stats` | Show average and best speeds across saved tests |

During or after a test, use **Run again** to retest, **Details** to view ISP, jitter, and the shareable result link, or press `Esc` (or click the dimmed backdrop after completion) to close the overlay.

Configure clipboard copying, history saving, and an optional preferred server ID under **PowerToys Settings → PowerToys Run → SpeedTest**.

## What's New in v1.4.0

- **More reliable tests** — parses Ookla CLI JSONL output; overlay shows live latency, and **Details** adds ISP, jitter, and the shareable result link.
- **Inline history (`spt history`)** — lists your last 10 results right in the launcher; press `Enter` to copy one with its link.
- **Faster launcher** — searches no longer hit the disk, and the CLI is located without spawning extra processes.
- **Persistent history** — stored in PowerToys' plugin settings folder so it survives reinstalls (legacy history migrates automatically).
- **Preferred server ID** — new optional setting in PowerToys Run → SpeedTest.
- **Removed "Quick Speed Test"** — it ran the same full test, only without the overlay.

<details>
<summary><b>Previous releases (v1.0.7 – v1.3.0)</b></summary>

### v1.3.0
- Full-screen dimmed overlay with centered card and animated speedometers (glowing arc, scale marks, smooth needle).
- Active download/upload phase highlight, pulsing status indicator, and respect for Windows animation & high-contrast settings.

### v1.2.0
- Compact panel with live download/upload dials, inline **Run again**, and cancel-on-close.

### v1.1.0
- Inline `spt last` (most recent result) and `spt stats` (avg/best speeds) directly in search results.

### v1.0.7
- `Esc` to cancel/close, improved error handling, lower resource usage, and clearer cancellation feedback.

</details>

See [docs/CHANGELOG.md](docs/CHANGELOG.md) for the full release history.

## Building from Source

- Requires the .NET 9.0 SDK on Windows 10/11.
- Clone the repository and build `SpeedTest/SpeedTest.sln` in `Release` configuration for `x64` or `arm64`:
  ```powershell
  dotnet build SpeedTest/SpeedTest.sln -c Release -p:Platform=x64
  ```

## FAQ

<details>
<summary><b>How do I change the plugin's theme?</b></summary>
<p>The theme adapts automatically to your Windows light/dark mode and high-contrast settings.</p>
</details>

<details>
<summary><b>Where are my results stored?</b></summary>
<p>Up to 50 recent results are stored locally in PowerToys Run's plugin settings folder so history persists across reinstalls. You can disable history saving in PowerToys settings.</p>
</details>

<details>
<summary><b>How do I enable or disable clipboard copying?</b></summary>
<p>Open PowerToys Settings → PowerToys Run → SpeedTest and toggle the clipboard option.</p>
</details>

<details>
<summary><b>Can I choose a specific Speedtest server?</b></summary>
<p>Yes. Set a numeric <b>Preferred server ID</b> in PowerToys Settings → PowerToys Run → SpeedTest.</p>
</details>

<details>
<summary><b>Does it work offline?</b></summary>
<p>No. An active internet connection is required to run speed tests.</p>
</details>

## Troubleshooting

- **Plugin does not appear in PowerToys Run** — verify that the ZIP was extracted into `%LOCALAPPDATA%\Microsoft\PowerToys\PowerToys Run\Plugins\` and restart PowerToys completely.
- **Icons do not update** — delete the existing `SpeedTest` plugin folder before extracting the new release.
- **Speed test fails to start** — confirm you have an active internet connection and permission to execute `speedtest.exe`.
- **Clipboard copying does not work** — check that clipboard copying is enabled in PowerToys settings.

## Security & Privacy

- All tests run locally via the official Ookla Speedtest CLI; no third-party APIs or telemetry are added by this plugin.
- Test history (up to 50 entries) is stored solely on your machine in PowerToys Run's plugin settings folder and can be disabled in settings.
- Clipboard auto-copy is optional and disabled by default.

## Contributing

Contributions are welcome. Please read [CONTRIBUTING.md](CONTRIBUTING.md) before opening a pull request.

## Support

If you find this plugin useful, you can support its development:

[![Buy me a coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-FFDD00?style=for-the-badge&logo=buy-me-a-coffee&logoColor=black)](https://ruslanlap.github.io/ruslanlap_buymeacoffe/)

## License

MIT License. See [LICENSE](LICENSE) for details.

## Acknowledgements

- [Microsoft PowerToys](https://github.com/microsoft/PowerToys)
- [Ookla Speedtest CLI](https://www.speedtest.net/apps/cli)