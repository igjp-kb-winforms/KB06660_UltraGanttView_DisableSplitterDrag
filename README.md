# UltraGanttView グリッド部分とチャート部分の分割線をドラッグできないようにする方法

UltraGanttView のグリッド部分とチャート部分を分ける分割線を、ドラッグできないようにするサンプルです。
`UltraGanttView` の `VerticalSplitterDragging` イベントのハンドラーを実装し、イベントをキャンセルすると、分割線を動かせなくなります。

詳しい解説は、KB 記事「[UltraGanttView グリッド部分とチャート部分の分割線をドラッグできないようにする方法](https://kb.jp.infragistics.com/?p=6660)」を参照してください。

## ポイント

- [Form1.cs](KB6660-SampleApp1/Form1.cs): `ultraGanttView1_VerticalSplitterDragging` で、`e.Cancel` を `true` にしています。

## 実行方法

Visual Studio でソリューション `KB6660-SampleApp1.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 で、Infragistics Windows Forms v21.1 (Infragistics4.Win.UltraWinGanttView.v21.1 など) を参照しています。参照先の DLL は含まれていないため、Infragistics Ultimate UI for Windows Forms をインストールしたうえで、参照を解決してください。
作成時点の版のまま保存してあります。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
