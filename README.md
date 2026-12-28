[README.md](https://github.com/user-attachments/files/36926785/README.md)
# SPT-Raidmute

[日本語](docs/README.ja.md)

RaidMute is an SPT client mod that mutes Google Chrome when your raid starts and unmutes it when the raid is over, so your videos and music don't cover the sounds of the game.

## Requirements

- SPT 5.0
- Windows
- Google Chrome

## Install

1. Close the game
2. Download the zip from [Releases](https://github.com/tsyo1125/SPT-Raidmute/releases)
3. Extract it into your SPT folder (the one with `EscapeFromTarkov.exe`)

## Features

| When                    | Chrome  |
| ----------------------- | ------- |
| Your raid starts        | Muted   |
| Your character dies     | Unmuted |
| You extract or leave    | Unmuted |

- Event driven: no periodic checks during gameplay
- Ignores the hideout and bot deaths
- Leaves Chrome alone if you had already muted it

## Notes

- The whole browser is muted in the Windows volume mixer, not a single tab
- If Chrome has not played any sound before the raid starts, sound started mid-raid may not be muted
- If the game crashes, Chrome may stay muted. Unmute it in the Windows volume mixer

## Uninstall

Delete `BepInEx\plugins\RaidMute.dll`.

## AI disclosure

This mod, including its code and this README, was made with the help of AI (Claude by Anthropic).

## License

See [LICENSE](LICENSE).
