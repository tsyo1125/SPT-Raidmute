# RaidMute

[English](../README.md) | 日本語

SPTのレイドが始まるとブラウザをミュートし、レイドが終わると解除するクライアントMODです。動画や音楽がゲームの音をかき消さなくなります。

## 必要環境

- SPT 5.0
- Windows
- Chrome、Edge、Firefox、Brave、Operaのいずれか

## インストール

1. ゲームを終了します
2. [Releases](https://github.com/tsyo1125/SPT-Raidmute/releases) からzipをダウンロードします
3. 解凍して `RaidMute.dll` をSPTフォルダ（`EscapeFromTarkov.exe` があるフォルダ）の `BepInEx\plugins\` にコピーします

## 仕様

| タイミング | ブラウザ |
| --- | --- |
| 出撃 | ミュート |
| 操作キャラの死亡 | 解除 |
| 脱出・途中離脱 | 解除 |
| ゲーム終了 | 解除 |

- イベント方式で、プレイ中の定期確認はありません
- 隠れ家とボットの死亡は無視します
- 事前にミュートしていたブラウザには手を加えません

## 注意事項

- ミュートされるのはタブ単位ではなく、Windowsの音量ミキサー上のブラウザ全体です
- 出撃時に音声セッションがないブラウザは、レイド中に再生を始めてもミュートされないことがあります
- ゲームが強制終了するとミュートが残ることがあります。その場合はWindowsの音量ミキサーで解除してください

## アンインストール

`BepInEx\plugins\RaidMute.dll` を削除してください。

## ソースからビルド

- .NET SDKが必要です
- `build.bat` を実行し、聞かれたらSPTフォルダを入力してください。ビルド後、`RaidMute.dll` が `BepInEx\plugins\` にコピーされます

## AI開示

このMODは、コードとREADMEを含め、AI（AnthropicのClaude）の助けを借りて作成しました。

## ライセンス

MIT License。[LICENSE](../LICENSE) を参照してください。
