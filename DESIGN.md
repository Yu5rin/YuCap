---
name: YuCap
description: 映像を主役にする、暗がりのようなキャプチャービューア
colors:
  accent: "#4DA3FF"
  accent-hot: "#6CB4FF"
  accent-fill: "#0E639C"
  accent-down: "#0B4F7D"
  danger: "#F1707B"
  back: "#1E1E1E"
  surface: "#252526"
  field: "#2B2B2B"
  field-alt: "#303031"
  button-face: "#2D2D30"
  hover: "#3A3D41"
  button-down: "#45494E"
  track: "#4A4A50"
  border: "#3F3F46"
  button-edge: "#54545C"
  text: "#E6E6E6"
  key-text: "#C8C8C8"
  sub-text: "#A6A6A6"
  disabled: "#949494"
  overlay-back: "rgba(16, 16, 16, 0.82)"
typography:
  title:
    fontFamily: "system message font (Yu Gothic UI on Japanese Windows)"
    fontSize: "13pt"
    fontWeight: 700
  heading:
    fontFamily: "system message font (Yu Gothic UI on Japanese Windows)"
    fontSize: "10.5pt"
    fontWeight: 700
  body:
    fontFamily: "system message font (Yu Gothic UI on Japanese Windows)"
    fontSize: "9pt"
    fontWeight: 400
rounded:
  button: "4px"
spacing:
  gap: "8px"
  pad: "16px"
components:
  button:
    backgroundColor: "{colors.button-face}"
    textColor: "{colors.text}"
    rounded: "{rounded.button}"
    height: "28px"
    width: "88px"
  button-hover:
    backgroundColor: "{colors.hover}"
  button-down:
    backgroundColor: "{colors.button-down}"
  button-primary:
    backgroundColor: "{colors.accent-fill}"
    textColor: "#FFFFFF"
    rounded: "{rounded.button}"
  button-primary-hover:
    backgroundColor: "{colors.accent-hot}"
  button-primary-down:
    backgroundColor: "{colors.accent-down}"
  menu-item-selected:
    backgroundColor: "{colors.hover}"
    textColor: "{colors.text}"
---

# Design System: YuCap

## Overview

**Creative North Star: "映画館の暗がり"**

周りを暗く沈め、光っているのは映像だけにする。ウィンドウ、メニュー、ダイアログは同じ暗い一色の系統で、呼ばれるまで目立たない。青は客席の非常灯のような合図で、選ばれているもの・押せる主役・焦点にだけ使う。

部品は平らで控えめ。影は使わず、面の濃淡と 1px の線で区切る。どの画面も `Ui.Colors` と `UiControls.cs` の部品から作り、窓ごとの独自配色は持たない。

**Key Characteristics:**
- 暗い無彩色の面に、青のアクセントを 1 色
- 影なし。濃淡と細い線で区切る
- 文字は OS の標準フォント。大きさは 3 段階
- 余白は 8px / 16px

## Colors

暗い無彩色の階段に、青を 1 色だけ置く。

### Primary
- **非常灯の青** (#4DA3FF): チェック印、ラジオの点、リンク、焦点の枠。
- **非常灯の青（明）** (#6CB4FF): 主ボタンのホバーと枠。
- **主ボタンの青** (#0E639C): 主ボタンの塗り。白文字で約 6:1。
- **主ボタンの青（押下）** (#0B4F7D)。

### Tertiary
- **注意の赤** (#F1707B): 入力の誤りを知らせる文言。

### Neutral
- **客席の黒** (#1E1E1E): ウィンドウ、メニューバー、ステータスバーの地。
- **面** (#252526): ドロップダウン、パネル、ツールチップ。
- **入力欄** (#2B2B2B) / **交互の行** (#303031): テキスト欄と一覧、表の行。
- **ボタン面** (#2D2D30) / **ホバー** (#3A3D41) / **押下** (#45494E)。
- **溝** (#4A4A50): スライダーと進捗の溝。
- **罫** (#3F3F46) / **縁** (#54545C): 区切り線と、ボタン・入力欄の縁。
- **文字** (#E6E6E6, 地に対して約 14:1) / **キー名** (#C8C8C8) / **補足** (#A6A6A6, 約 7:1) / **無効** (#949494, 約 5.5:1。無効でも読める)。
- **映像の上の下敷き** (rgba(16,16,16,0.82)): OSD と情報パネル。

### Named Rules
**The 非常灯 Rule.** 青は「選ばれている」「主役の操作」「焦点がある」だけに使う。飾りに使わない。

## Typography

**Fonts:** OS の標準メッセージフォント（日本語 Windows では Yu Gothic UI）。日本語の太字が本物になることを優先する。

### Hierarchy
- **Title** (700, 13pt): 「このアプリについて」などの題名。
- **Heading** (700, 10.5pt): ダイアログの見出し。
- **Body** (400, 9pt): 本文、ボタン、ツールチップ、メニュー。

大きさは画面の拡大率（DPI）に合わせて作り直す。

## Layout

- 窓の外周とグループの間は 16px、関係する部品の間は 8px（96dpi 基準。DPI に比例）。
- ボタンは最小 88×28px。文言が長ければ広がる。
- ダイアログは内容に合わせて大きさを決め、呼び出し元の窓の中央に出る。
- 主画面は映像がすべてで、メニューバーとステータスバーは隠せる。

## Elevation & Depth

影は使わない。前後は面の濃淡（地 → 面 → ホバー）と 1px の罫で表す。映像の上に重ねるものだけ、半透明の下敷きで浮かせる。

## Shapes

角丸はボタンの 4px（DPI に比例）。区切りは 1px の直線。チェックは丸い端の線、ラジオは点。

## Components

### Buttons
平らで、縁が 1px。
- **形:** 角丸 4px。
- **通常:** ボタン面に文字色、縁は #54545C。
- **ホバー / 押下:** #3A3D41 / #45494E。
- **主ボタン:** #0E639C に白文字、縁は #6CB4FF。
- **無効:** 文字 #949494、縁 #3F3F46。
- **焦点:** 内側に点線の枠。

### Inputs
#2B2B2B の地。縁は通常 #54545C、焦点があると #4DA3FF、無効は #3F3F46。

### Menus
地は #252526、選択は #3A3D41。チェックと選択中の印は青。無効な項目は #A6A6A6。区切りは #3F3F46 の 1px。メニューバーと右クリックメニューは同じ内容で、状態が同期する。

### Status bar
地は #1E1E1E。上辺に 1px の罫。区画の間だけに縦線を引く。

### OSD / 情報パネル
映像の上に 82% の黒の下敷き。映像を必要以上に隠さない。

## Do's and Don'ts

### Do:
- **Do** 色は `Ui.Colors` から取る。新しい色が要るときはそこに足す。
- **Do** 部品は `UiControls.cs` のものを使う。
- **Do** 余白は 8px / 16px にそろえ、DPI に比例させる。
- **Do** 無効な文字も読める明るさにする。

### Don't:
- **Don't** 影やグラデーションで立体感を足さない。
- **Don't** 青を飾りに使わない。
- **Don't** 映像の上の部品を大きく・不透明にしない。
