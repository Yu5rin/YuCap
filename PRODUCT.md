# Product

<!-- impeccable:product-schema 1 -->

## Platform

windows-desktop

(impeccable の標準値 web / ios / android / adaptive のどれでもない。C# / .NET 8 の WinForms アプリで、Web ではない。)

## Users

ゲーム機で遊ぶ人。レトロ機から最新機まで、キャプチャーボードをつないだ PC の画面で遊ぶ。主に個人で、映像は大画面・全画面で見る。
遊んでいる最中の操作（全画面・一時停止・ミュート・スナップショット）をすばやく行えることが重要。
複数のゲーム機やキャプチャー機器を使い分ける人もいる。

## Product Purpose

キャプチャーボードの映像と音声を、低遅延で見やすく表示する Windows 用ビューア。
成功とは、つないで起動すればすぐ遊べて、機器を変えても設定を考え直さずに済むこと。

## Positioning

- 低遅延と「なめらか（フレーム補間）」を、遊びながらワンキーで切り替えられる
- 高画質な拡大（FSR・くっきり・AI 拡大・自分専用モデルの学習）
- 機器ごとのプロファイルと、入力に合わせた自動切り替え。映像デバイスに合わせた音声の切り替え
- 軽くて単一の exe。インストール不要で、自動更新に対応

## Operating Context

- Windows 11 のデスクトップ。ゲーム機を HDMI でキャプチャーボードにつなぎ、PC のモニターで見る
- 全画面・PiP・配信用ウィンドウ（OBS が取り込む）でも使う
- 設定は `%APPDATA%\YuCap` に保存。ログは `yucap.log`

## Capabilities and Constraints

- C# / .NET 8、WinForms。映像は Media Foundation と Direct3D 11 の 2 経路
- UI は日本語と英語の両対応（`Strings.cs` が日本語の文字列をキーにしている）
- 外部通信は GitHub への更新確認のみ
- メニューバーと右クリックメニューは同じ内容で、状態を id で同期している

## Brand Commitments

- 名前は YuCap。作者は YUGO
- アイコンは 2 色のリボンで組んだ Y（v1.19.1）

## Product Principles

- 映像が主役。画面の部品は映像を邪魔しない
- 遊んでいる最中に必要なものは、1 クリックで届く場所に置く
- 設定は機器ごとに覚えさせ、毎回やり直させない
- 利用者の設定とデータを失わない

## Accessibility & Inclusion

- 日本語と英語。メニューの文字は画面の拡大率に合わせて大きさが変わる
- 暗い配色が前提（ユーザーが指定）
