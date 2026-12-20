# Elden Ring Trainer

**elden-ring-trainer** is a standalone Windows trainer for Elden Ring that attaches to the running game process and writes to known memory offsets for health, FP, stamina, runes and item counts. It reads a plain config.json next to the .exe, applies a fixed set of toggles from a small Win32 control panel, and detaches cleanly when the game closes. Free and open-source, built by one person for offline play.

<p align="center"><img src="docs/screenshots/elden-ring-trainer-main.png" alt="Elden Ring Trainer" width="100%" /></p>
<p align="center"><sub>Small dark Win32 panel, ~420×520, header reads 'Elden Ring Trainer' with a green [attached] badge and 'Process: eldenring.exe  PID: 12345' beneath it; a tight c</sub></p>

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![License](https://img.shields.io/badge/license-MIT-lightgrey)
![Status](https://img.shields.io/badge/status-active-brightgreen)

- [Download](#download)
- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Usage](#usage)
- [Configuration](#configuration)
- [Links](#links)
- [Building from source](#building-from-source)
- [Roadmap](#roadmap)
- [Disclaimer](#disclaimer)
- [License](#license)
- [Contributing](#contributing)

## Download

**[Get Elden Ring Trainer](../../releases/latest)**


**[Get Elden Ring Trainer](../../releases/latest)**


**[Get Elden Ring Trainer](../../releases/latest)**


**[Get Elden Ring Trainer](../../releases/latest)**


All builds are published on the official releases page.

**../../releases/latest**

1. Open the releases page linked above.
2. Click the latest release and download the archive.
3. Extract the archive anywhere, then right-click the .exe and choose Run as administrator.

> [!NOTE]
> The releases page always points to the latest stable build. Third-party mirrors of this tool may be modified and are not safe to run.

**[Get Elden Ring Trainer](../../releases/latest)**

## Features

- **Frozen health** — writes a fixed value to the local player HP pointer each tick while the toggle is on.
- **Frozen FP and stamina** — same pointer write pattern as health, one address per resource.
- **Rune multiplier** — multiplies the rune drop value before it is added to the rune counter, range 1 to 50.
- **Item count editor** — sets a chosen inventory slot to a specific quantity via a single memory write.
- **God mode toggle** — short-circuits incoming damage by rewriting the damage value back to zero on the read path.
- **One-hit kill** — writes a high damage value into the outgoing attack calculation for the player only.
- **Infinite consumables** — keeps flask charges at max by resetting the charge counter after use.
- **Teleport to map marker** — reads the marker coordinates from game memory and writes them into the player position fields.
- **Game speed slider** — scales the internal timer multiplier, range 0.25 to 5.0.
- **Hotkey binding** — each toggle has an optional keybind stored in config.json as a virtual key code.
- **Offset table file** — reads game offsets from a separate offsets.txt so game patches can be handled without a rebuild.
- **Clean detach** — closes handles and pauses all writes when the game process exits or the panel is closed.

> [!WARNING]
> Using this trainer in Elden Ring online modes can get your account banned or soft-banned. Use it offline only, and accept that the risk is yours.

## Requirements

- Windows 10 or Windows 11, 64-bit.
- Administrator rights to run the .exe (needed for handle access to the game process).
- Microsoft Visual C++ Redistributable 2015–2022 (x64).
- Elden Ring running in windowed or borderless mode; exclusive fullscreen is not supported.
- Offset table matching your game version, stored in offsets.txt next to the .exe.

## Installation

1. Open the releases page at the link in the Download section.
2. Download the latest archive.
3. Extract the archive to a folder you control, for example `C:\trainers\elden-ring-trainer`.
4. Right-click the .exe and choose Run as administrator.
5. Follow the on-screen prompts to confirm the target process.
6. Keep offsets.txt in the same folder as the .exe, or the trainer will refuse to attach.

## Usage

1. Launch Elden Ring and load into a save.
2. Start the .exe as administrator.
3. Wait for the panel to report `attached` next to the process name.
4. Toggle the features you want; each one flips immediately and writes once per tick.
5. Close the panel or exit the game when done; the trainer detaches on process exit.

```text
+------------------------------------------+
| Elden Ring Trainer        [attached]     |
| Process: .exe  PID: 12345       |
+------------------------------------------+
| [x] Freeze health              F1        |
| [ ] Freeze FP                  F2        |
| [ ] Freeze stamina             F3        |
| [x] Rune multiplier  x10                 |
| [ ] God mode                   F5        |
| [ ] One-hit kill               F6        |
| [ ] Teleport to marker         F7        |
| Speed: [====|====]  1.00                 |
+------------------------------------------+
|              [Apply]  [Detach]           |
+------------------------------------------+
```

## Configuration

Settings are stored in config.json next to the executable.

```json
{
  "hotkeys": {
    "freeze_health": 112,
    "freeze_fp": 113,
    "god_mode": 116
  },
  "rune_multiplier": 10,
  "game_speed": 1.0,
  "tick_ms": 50,
  "offsets_file": "offsets.txt",
  "detach_on_exit": true
}
```

## Links

- Downloads: **../../releases/latest**
- Source code: https://github.com/SandyM727/elden-ring-trainer
- Issue tracker: https://github.com/SandyM727/elden-ring-trainer/issues

## Building from source

Source is published for transparency; end users should use the ready build from the releases page.

```bash
git clone https://github.com/SandyM727/elden-ring-trainer.git
cd elden-ring-trainer
msbuild elden-ring-trainer.sln /p:Configuration=Release /p:Platform=x64
```

## Roadmap

- [x] Health, FP and stamina pointer writes
- [x] Rune multiplier and item count editor
- [x] Offset table file loaded at startup
- [ ] Auto-detect game version from the PE header and pick the matching offsets file
- [ ] Save and load named presets for toggle sets
- [ ] Overlay panel drawn over the game window instead of a separate window
- [ ] Not planned: support for online play or anti-cheat bypasses
- [ ] Known issue: teleport to marker fails when the marker is on a different map layer

## Disclaimer

This trainer is provided as is, with no warranty of any kind. You are responsible for how you use it and for any consequences that follow, including account bans. It writes directly to game memory and can crash the game if offsets do not match your version.

## License

MIT License — see the LICENSE file.

**[Get Elden Ring Trainer](../../releases/latest)**

## Contributing

Open an issue before sending a pull request so the change can be discussed first. Match the existing code style and keep changes small.