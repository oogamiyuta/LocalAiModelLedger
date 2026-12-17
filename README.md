# ローカルAIモデル台帳 (無料版)

Ollamaやllama.cpp、Stable Diffusion系などで使うローカルAIモデルファイル
(.gguf / .safetensors等)が「どこに・何GB・いつから」あるかを一覧化する
Windowsツールです。読み取り専用で、モデルファイルの削除・移動はしません。

- 言語/環境: VB.NET、.NET 10(net10.0-windows)WinForms、日本語UIのみ
- このリポジトリは無料版です。ライセンスはGPL-3.0です([LICENSE](LICENSE)参照)。
  有料版は別ライセンス(EULA)でBOOTHで販売されます。
- 外部ライブラリは使っていません(.NET標準ライブラリのみ)。

## できること(無料版)

- モデルフォルダを選んで再帰走査し、モデルファイルだけを一覧表示
  (名前 / 容量 / 形式 / 更新日 / 相対パス、容量の大きい順)
- 合計容量と件数の表示
- 対象形式: .gguf / .safetensors / .ggml / .onnx / .ckpt / .pt / .pth / .bin、
  Ollamaのblobファイル(sha256-...)
- アクセスできない項目は数えて飛ばし、全体は止めません

## 無料版/有料版の違い

| 機能 | 無料版 | 有料版 |
| --- | --- | --- |
| フォルダ走査+一覧+合計容量 | ○ | ○ |
| 重複検出(サイズ+SHA-256ハッシュ) | - | ○ |
| VRAM適合判定(搭載VRAM入力に対する目安) | - | ○ |
| レポートCSV出力 | - | ○ |
| 未使用候補の提示(削除はしない) | - | ○ |

## 使い方

1. モデルフォルダ(Ollamaのmodelsフォルダ、.gguf等を置いたフォルダ)を選びます。
2. 「走査する」を押すと一覧と合計容量が出ます。

コマンドライン: `LocalAiModelLedger.exe --scan <フォルダ>`

## 注意

- 読み取り専用です。モデルファイルの削除・移動・名前変更は行いません。
- Ollamaのblobはファイル名だけではモデル名が分かりません。
  Ollama側の `ollama list` と合わせて確認してください。

## 動作環境

- Windows 10 / 11 (64bit)
- .NET 10 Desktop Runtime (x64)

## ビルド手順

.NET 10 SDK が必要です。

```powershell
dotnet build LocalAiModelLedger.vbproj -c Release
.\bin\Release\net10.0-windows\LocalAiModelLedger.exe --selftest selftest-output
```

`--selftest` はダミーモデルファイルだけを使い、走査・形式判定・合計容量を
検証し、全合格で終了コード0を返します。実モデルフォルダには触れません。

## インストーラー

1. `Installer\build.ps1` を実行する(publishとselftest)。
2. Inno Setupで `Installer\LocalAiModelLedger.iss` をコンパイルする。

## ライセンス

無料版はGPL-3.0です。詳細は [LICENSE](LICENSE) を参照してください。
有料版は別ライセンス(EULA)で提供されます。

外部からのコントリビューション(プルリクエストなど)を取り込む場合は、
有料版への組み込み可否を含め、権利関係の確認が必要になります。
