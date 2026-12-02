# PowerToys Run: SpeedTest Plugin

<div align="center">
  <img src="SpeedTest/data/logo.png" alt="SpeedTest Icon" width="128" height="128">
  <h3>⚡ Run internet speed tests directly from PowerToys Run ⚡</h3>
  
  <!-- Badges -->
  <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/actions/workflows/build-and-release.yml">
    <img src="https://github.com/ruslanlap/PowerToysRun-SpeedTest/actions/workflows/build-and-release.yml/badge.svg" alt="Build Status">
  </a>
  <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/releases/latest">
    <img src="https://img.shields.io/github/v/release/ruslanlap/PowerToysRun-SpeedTest?label=latest" alt="Latest Release">
  </a>
  <img src="https://img.shields.io/maintenance/yes/2026" alt="Maintenance">
  <img src="https://img.shields.io/badge/C%23-.NET-512BD4" alt="C# .NET">
  <img src="https://img.shields.io/badge/version-v1.4.0-brightgreen" alt="Version">
  <img src="https://img.shields.io/badge/PRs-welcome-brightgreen.svg" alt="PRs Welcome">
  <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/stargazers">
    <img src="https://img.shields.io/github/stars/ruslanlap/PowerToysRun-SpeedTest" alt="GitHub stars">
  </a>
  <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/issues">
    <img src="https://img.shields.io/github/issues/ruslanlap/PowerToysRun-SpeedTest" alt="GitHub issues">
  </a>
  <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/releases/latest">
    <img src="https://img.shields.io/github/downloads/ruslanlap/PowerToysRun-SpeedTest/total" alt="GitHub all releases">
  </a>
  <img src="https://img.shields.io/badge/Made%20with-❤️-red" alt="Made with Love">
  <img src="https://img.shields.io/badge/Awesome-Yes-orange" alt="Awesome">
  <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/releases/latest">
    <img src="https://img.shields.io/github/v/release/ruslanlap/PowerToysRun-SpeedTest?style=for-the-badge" alt="Latest Release">
  </a>
  <img src="https://img.shields.io/badge/PowerToys-Compatible-blue" alt="PowerToys Compatible">
  <img src="https://img.shields.io/badge/platform-Windows-lightgrey" alt="Platform">
  <a href="https://opensource.org/licenses/MIT">
    <img src="https://img.shields.io/badge/License-MIT-yellow.svg" alt="License">
  </a>
  <a href="https://github.com/hlaueriksson/awesome-powertoys-run-plugins">
    <img src="https://awesome.re/mentioned-badge.svg" alt="Mentioned in Awesome PowerToys Run Plugins">
  </a>
</div>

<div align="center">
  <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/releases/download/v1.4.0/SpeedTest-1.4.0-x64.zip">
    <img src="https://img.shields.io/badge/⬇️_DOWNLOAD-x64-blue?style=for-the-badge&logo=github" alt="Download x64">
  </a>
  <a href="https://github.com/ruslanlap/PowerToysRun-SpeedTest/releases/download/v1.4.0/SpeedTest-1.4.0-ARM64.zip">
    <img src="https://img.shields.io/badge/⬇️_DOWNLOAD-ARM64-blue?style=for-the-badge&logo=github" alt="Download ARM64">
  </a>
</div>

## 📊 Download Statistics

<div align="center">
  <img src="https://img.shields.io/github/downloads/ruslanlap/PowerToysRun-SpeedTest/total?style=for-the-badge&label=Total%20Downloads" height="42" alt="Total Downloads">
  <img src="https://img.shields.io/github/downloads/ruslanlap/PowerToysRun-SpeedTest/latest/total?style=for-the-badge&label=Latest%20Release" height="42"  alt="Latest Release Downloads">
</div>

## 📝 Overview

**SpeedTest** is a PowerToys Run plugin that lets you check your internet speed instantly from your keyboard. Just type `spt` in PowerToys Run and launch a test—no browser required!

- **Plugin ID:** `5A0F7ED1D3F24B0A900732839D0E43DB`
- **Action Keyword:** `spt` or change to `speedtest`
- **Platform:** Windows 10/11 (x64, ARM64)
- **Tech:** C#/.NET, WPF, PowerToys Run API

## ✨ Features
- ⚡ One-command internet speed test from PowerToys Run
- 📊 Shows download, upload, ping, server info, and shareable result URL
- 🖼️ Full-screen overlay: the screen dims and two animated speedometers show live download and upload. **Run again** retests; **Esc** cancels or closes. The test still uses Ookla's CLI.
- 🎨 Dark/light launcher icons and Windows high-contrast support in the test panel
- 📋 Optional clipboard integration (configurable in settings)
- 🛡️ Improved stability and error handling
- 🔧 Persistent user settings
- 📝 Copy/share results instantly (optional)
- 🛠️ Robust error handling and informative messages

## 🎬 Demo

<div align="center">
  <img src="SpeedTest/data/overlay-live.png" alt="Speed test overlay over a dimmed desktop: the download speedometer shows the finished result while the upload speedometer is still measuring" width="800">
  <img src="SpeedTest/data/overlay-result.png" alt="Completed speed test overlay: download, upload and latency, with Run again, Details and Close buttons" width="800">
</div>

The overlay on Windows, rendered with example measurements: **while testing** and **after completion**.

## ⚡ Installation

### Prerequisites
- Windows 10/11 on x64; Windows 11 on ARM64 (the bundled Ookla CLI uses x64 emulation)
- PowerToys installed and running

### Steps
1. Download the appropriate ZIP file for your platform:
   - [x64 version](https://github.com/ruslanlap/PowerToysRun-SpeedTest/releases/download/v1.4.0/SpeedTest-1.4.0-x64.zip)
   - [ARM64 version](https://github.com/ruslanlap/PowerToysRun-SpeedTest/releases/download/v1.4.0/SpeedTest-1.4.0-ARM64.zip)

2. Extract the ZIP file to your PowerToys plugins directory:
   ```
   %LOCALAPPDATA%\Microsoft\PowerToys\PowerToys Run\Plugins\
   ```
   
3. Restart PowerToys completely:
   - Right-click PowerToys in system tray → Exit
   - Start PowerToys again

4. Test the plugin:
   - Press `Alt+Space` to open PowerToys Run
   - Type `spt` and hit Enter
   - Configure clipboard settings in PowerToys settings if needed

## 🚀 Usage     
- Open PowerToys Run (`Alt+Space`)
- Type `spt` and select **Run speed test**
- The screen dims and two animated speedometers show latency, download and upload live. Results stay on the overlay.
- Select **Run again** to retest, or press `Esc` to cancel or close. After the test, clicking the dimmed area also closes it.
- Select **Details** to see ISP, jitter and the shareable Speedtest result link
- `spt last` — your most recent result; Enter copies it
- `spt history` — the last 10 results; Enter copies one (with its result link)
- `spt stats` — average and best speeds across saved tests
- While a test runs, `spt` shows its live progress and a **Cancel** command
- PowerToys settings → PowerToys Run → SpeedTest: copy results to clipboard, save history, and an optional preferred server ID

## 📢 What's New in v1.4.0

- **More reliable tests** — parses Ookla CLI JSONL output; overlay shows live latency, and **Details** adds ISP, jitter, and the shareable result link.
- **Inline history (`spt history`)** — lists your last 10 results right in the launcher; press Enter to copy one with its link.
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

> See [CHANGELOG.md](docs/CHANGELOG.md) for the full release history.

## 🛠️ Building from Source
- Requires .NET 6+ SDK and Windows 10/11
- Clone the repo and open `Templates.sln` in Visual Studio
- Build the `SpeedTest` project (x64 or ARM64)
- Output: `SpeedTest-x64.zip` or `SpeedTest-ARM64.zip` in the root directory

## 📊 Project Structure
```
SpeedTest/
├── Community.PowerToys.Run.Plugin.SpeedTest/    # Plugin source code
├── data/                                       # Demo assets and icons
├── tests/                                      # Unit & integration tests
├── Publish/                                    # Build output
├── CHANGELOG.md                                # Version history
├── CONTRIBUTE.md                               # Contributing guidelines
├── RELEASE.md                                  # Release notes
```

## ❓ FAQ
<details>
<summary><b>How do I change the plugin's theme?</b></summary>
<p>Theme adapts automatically to your system. Dark and light icons are included.</p>
</details>
<details>
<summary><b>Where are my results stored?</b></summary>
<p>Results are not stored persistently; you can copy or share them after each test.</p>
</details>
<details>
<summary><b>How do I enable/disable clipboard copying?</b></summary>
<p>Go to PowerToys settings, find the SpeedTest plugin section, and toggle the clipboard option.</p>
</details>
<details>
<summary><b>Does it work offline?</b></summary>
<p>No, an internet connection is required to run speed tests.</p>
</details>
<details>
<summary><b>Can I choose a specific server?</b></summary>
<p>Not yet, but server selection support is planned for future releases.</p>
</details>

## 🛠️ Troubleshooting

- **Plugin does not appear in PowerToys Run**  
  Make sure you extracted the plugin to the correct folder and restarted PowerToys.
- **Icons do not update**  
  Try deleting the old plugin folder before copying the new version.
- **Speed test does not run**  
  Ensure you have an active internet connection and permission to run speedtest.exe.
- **Clipboard copying not working**  
  Check if clipboard copying is enabled in PowerToys settings.

## 🔒 Security & Privacy

- Test history (last 50 results) is stored only on your PC, in PowerToys Run's plugin settings folder; turn it off in settings
- All tests are performed locally using the official speedtest CLI
- No third-party APIs or data collection
- Optional clipboard integration (disabled by default)

## 🧑‍💻 Tech Stack

- C# / .NET 9.0
- WPF (UI)
- PowerToys Run API
- GitHub Actions (CI/CD)
- JSON for settings storage

## 🤝 Contributing
Contributions are welcome! Please read our [Contributing Guide](CONTRIBUTING.md) before submitting a pull request.

### Contributors
- [ruslanlap](https://github.com/ruslanlap) - Project creator and maintainer

## ☕ Support
Enjoying SpeedTest? ☕ Buy me a coffee to support development:

[![Buy me a coffee](https://img.shields.io/badge/Buy%20me%20a%20coffee-☕️-FFDD00?style=for-the-badge&logo=buy-me-a-coffee)](https://ruslanlap.github.io/ruslanlap_buymeacoffe/)

## 📄 License
MIT License. See [LICENSE](LICENSE).

## 🙏 Acknowledgements
- [Microsoft PowerToys](https://github.com/microsoft/PowerToys) team
- [Ookla Speedtest CLI](https://www.speedtest.net/apps/cli)
- All contributors and users!

---

<div align="center">
  <sub>Made with ❤️ by <a href="https://github.com/ruslanlap">ruslanlap</a></sub>
</div>