# RaidMute

English | [日本語](docs/README.ja.md)

An SPT client mod that mutes your web browser when your raid starts and unmutes it when the raid is over, so your videos and music don't cover the sounds of the game.

## Requirements

- SPT 5.0
- Windows
- Chrome, Edge, Firefox, Brave or Opera

## Install

1. Close the game
2. Download the zip from [Releases](https://github.com/tsyo1125/SPT-Raidmute/releases)
3. Extract it and copy `RaidMute.dll` into `BepInEx\plugins\` in your SPT folder (the one with `EscapeFromTarkov.exe`)

## Features

| When | Browser |
| --- | --- |
| Your raid starts | Muted |
| Your character dies | Unmuted |
| You extract or leave | Unmuted |
| The game closes | Unmuted |

- Event driven: no periodic checks during gameplay
- Ignores the hideout and bot deaths
- Leaves a browser alone if you had already muted it

## Notes

- The whole browser is muted in the Windows volume mixer, not a single tab
- If a browser has not played any sound before the raid starts, sound started mid-raid may not be muted
- If the game crashes, the browser may stay muted. Unmute it in the Windows volume mixer

## Uninstall

Delete `BepInEx\plugins\RaidMute.dll`.

## Building from source

- Requires the .NET SDK
- Run `build.bat` and enter your SPT folder when asked. It builds the plugin and copies `RaidMute.dll` into `BepInEx\plugins\`

## AI disclosure

This mod, including its code and this README, was made with the help of AI (Claude by Anthropic).

## License

MIT License. See [LICENSE](LICENSE).
