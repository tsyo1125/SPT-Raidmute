# SPT-Raidmute

[English](../README.md)

RaidMuteは、レイドに出撃するとWebブラウザをミュートし、レイドが終わると解除するSPTのクライアントMODです。動画や音楽が、ゲームの音をかき消すのを防ぎます。

## 動作環境

- SPT 5.0
- Windows
- Chrome、Edge、Firefox、Brave、Opera

## 導入

1. ゲームを閉じます
2. [Releases](https://github.com/tsyo1125/SPT-Raidmute/releases)からzipをダウンロードします
3. SPTフォルダ（`EscapeFromTarkov.exe`がある場所）に展開します

## 機能

| タイミング       | ブラウザ   |
| ---------------- | ---------- |
| 出撃             | ミュート   |
| 操作キャラの死亡 | 解除       |
| 脱出・途中離脱   | 解除       |

- イベント方式：プレイ中に定期的な確認をしません
- 隠れ家とBotの死亡には反応しません
- 事前にミュートしていたブラウザには手を加えません

## 注意

- タブ単位ではなく、Windowsの音量ミキサーでブラウザ全体をミュートします
- 出撃前に一度も音を出していないブラウザは、レイド中に再生を始めてもミュートされないことがあります
- ゲームが強制終了すると、ミュートが残ることがあります。音量ミキサーから解除してください

## アンインストール

`BepInEx\plugins\RaidMute.dll`を削除します。

## AIの使用について

このMODは、コードとこのREADMEを含め、AI（AnthropicのClaude）を使って作成しました。

## ライセンス

[LICENSE](../LICENSE)を参照してください。
