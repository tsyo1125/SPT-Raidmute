# SPT-Raidmute[README.md](https://github.com/user-attachments/files/36926488/README.md)
# SPT-Raidmute

[日本語](docs/README.ja.md)

RaidMute is an SPT client mod that mutes Google Chrome when your raid starts and unmutes it when the raid is over, so your videos and music don't cover the sounds of the game.

## Requirements

- SPT 5.0
- Windows
- Google Chrome

## Install

1. Start SPT 5.0 at least once, then close the game
2. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
3. Download this repository (**Code** → **Download ZIP**) and extract it
4. Run `build.bat` and enter your SPT folder (the one with `EscapeFromTarkov.exe`)

The mod is built and copied to `BepInEx\plugins`.

## Features

| When                    | Chrome  |
| ----------------------- | ------- |[README.ja.md](https://github.com/user-attachments/files/36926493/README.ja.md)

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

## For developers

```
dotnet build RaidMute.csproj -c Release -p:SPTPath="C:\Games\SPT"
```

## AI disclosure

This mod, including its code and this README, was made with the help of AI (Claude by Anthropic).

## License

See [LICENSE](LICENSE).

# SPT-Raidmute

[English](../README.md)

RaidMuteは、レイドに出撃するとGoogle Chromeをミュートし、レイドが終わると解除するSPTのクライアントMODです。動画や音楽が、ゲームの音をかき消すのを防ぎます。

## 動作環境

- SPT 5.0
- Windows
- Google Chrome

## 導入

1. SPT 5.0を一度起動してから、ゲームを閉じます
2. [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)をインストールします
3. このリポジトリをダウンロード（**Code** → **Download ZIP**）して展開します
4. `build.bat`を実行し、SPTフォルダ（`EscapeFromTarkov.exe`がある場所）を入力します

ビルドされたMODが`BepInEx\plugins`にコピーされます。

## 機能

| タイミング       | Chrome     |
| ---------------- | ---------- |
| 出撃             | ミュート   |
| 操作キャラの死亡 | 解除       |
| 脱出・途中離脱   | 解除       |

- イベント方式：プレイ中に定期的な確認をしません
- 隠れ家とBotの死亡には反応しません
- 事前にミュートしていたChromeには手を加えません

## 注意

- タブ単位ではなく、Windowsの音量ミキサーでブラウザ全体をミュートします
- 出撃前に一度も音を出していないChromeは、レイド中に再生を始めてもミュートされないことがあります
- ゲームが強制終了すると、ミュートが残ることがあります。音量ミキサーから解除してください

## アンインストール

`BepInEx\plugins\RaidMute.dll`を削除します。

## 開発者向け

```
dotnet build RaidMute.csproj -c Release -p:SPTPath="C:\Games\SPT"
```

## AIの使用について

このMODは、コードとこのREADMEを含め、AI（AnthropicのClaude）を使って作成しました。

## ライセンス

[LICENSE](../LICENSE)を参照してください。
