# Changelog

All notable changes to the PowerToys Run SpeedTest Plugin will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.4.0](https://github.com/ruslanlap/PowerToysRun-SpeedTest/compare/v1.3.0...v1.4.0) - 2026-12-02

### Changed
- The test reads the Ookla CLI's JSON Lines output instead of matching human-readable text. The overlay shows live latency; Details now has ISP, jitter and the shareable result link.
- `spt history` lists the last 10 results in the launcher (Enter copies one) instead of a message box.
- Launcher queries use in-memory history instead of reading the history file on every keystroke.
- History moved to PowerToys Run's plugin settings folder, so reinstalling the plugin keeps it. The old file is migrated automatically.
- Added a "Preferred server ID" setting.

### Removed
- "Quick Speed Test": it ran the same full test without the overlay, cancel button or history.
- The "Show notifications" setting and the plugin's own `settings.json`; PowerToys stores the remaining settings itself.

### Fixed
- Saved speeds lost their decimals (integer division).

## [1.3.0](https://github.com/ruslanlap/PowerToysRun-SpeedTest/compare/v1.2.0...v1.3.0) - 2026-12-02

### Changed
- The speed test panel is now a full-screen overlay: the monitor under the cursor dims and the test appears in a centered card.
- New animated speedometers with a glowing value arc, scale marks and a smoothly moving needle. The active phase is highlighted.
- After the test, clicking the dimmed area closes the overlay. During a test only Esc or Cancel stops it.
- Animations follow the Windows animation setting; high-contrast themes get a plain, opaque overlay.

## [1.2.0](https://github.com/ruslanlap/PowerToysRun-SpeedTest/compare/v1.1.0...v1.2.0) - 2026-11-23

### Changed
- Replaced the loading screen with one compact panel for live and final download and upload speeds.
- Added Run again in the same panel. Closing the panel or pressing Esc stops a running test.

## [1.0.7] - 2025-09-09

### Added
- Pressing `Esc` now cancels a running speed test or closes the results window
- Improved error handling for network connectivity issues
- Better feedback when test is canceled by user

### Changed
- Optimized resource usage during speed tests
- Enhanced UI responsiveness during long-running tests

## [1.0.6] - 2025-01-15

### Added
- Beautiful new loading animation with classic "running dots" spinner (like Speedtest.net)
- Window flash notification when speed test results are ready
- Dynamic center text that updates based on test stage (Connecting → Testing latency → Testing download → Testing upload → Complete)
- Enhanced window positioning - results window now centers on screen
- Optimized animation timing for smoother visual experience

### Changed
- Improved loading window UI with better text layout and positioning
- Enhanced animation performance with faster, more responsive dot animations
- Better visual feedback during different test phases
- Refined window management and positioning logic

### Fixed
- Fixed animation resource conflicts that caused application crashes
- Resolved text overlap issues in loading window
- Improved window positioning consistency
- Fixed animation cleanup on window close

## [1.0.5] - 2025-01-14

### Added
- Beautiful new loading animation with classic "running dots" spinner (like Speedtest.net)
- Window flash notification when speed test results are ready
- Dynamic center text that updates based on test stage (Connecting → Testing latency → Testing download → Testing upload → Complete)
- Enhanced window positioning - results window now centers on screen
- Optimized animation timing for smoother visual experience

### Changed
- Improved loading window UI with better text layout and positioning
- Enhanced animation performance with faster, more responsive dot animations
- Better visual feedback during different test phases
- Refined window management and positioning logic

### Fixed
- Fixed animation resource conflicts that caused application crashes
- Resolved text overlap issues in loading window
- Improved window positioning consistency
- Fixed animation cleanup on window close

## [1.0.4] - 2024-12-XX

### Added
- Real-time CLI output in UI
- Live progress tracking and updates
- Proper speedtest CLI integration

### Changed
- Removed hardcoded demo data
- Improved error handling and user feedback
- Better CLI argument handling

### Fixed
- Fixed issues with fake/demo data being displayed
- Resolved CLI execution problems
- Improved reliability of speed test results

## [1.0.3] - 2024-03-XX

### Added
- New setting option to control clipboard behavior
- Settings persistence through JSON file
- Better error handling in disposal process
- Enhanced UI feedback for speed test results

### Changed
- Made clipboard copying optional (disabled by default)
- Improved button styling in results window:
  - Better padding and margins
  - Consistent button sizes
  - Enhanced visual feedback (hover/pressed states)
  - More modern look with larger corner radius
- Refined disposal process to prevent unnecessary notifications

### Fixed
- Issue with unnecessary notifications when closing PowerToys
- UI inconsistencies in button layouts
- Potential null reference exceptions in cleanup process

## [1.0.2] - Previous Version

### Initial Features
- Internet speed testing using Ookla's Speedtest CLI
- Display of download, upload, and ping metrics
- Results window with detailed information
- Ability to copy results as text or image URL
- Dark/Light theme support
- Basic error handling and user feedback 