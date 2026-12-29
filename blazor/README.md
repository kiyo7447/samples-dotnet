# Blazor（プレビュー期）のサンプル

2018年当時の実験的なBlazorを試したサンプルです。現在のBlazorとはパッケージ名やAPIが異なります。

## 構成

- `BlazorTest.Client/`: 画面。カウンター、双方向バインディング、ToDo、チャット、従業員の一覧と編集、位置情報など
- `BlazorTest.Server/`: サーバー。チャット用の `ChatHub` を含む
- `BlazorTest.Shared/`: 共通のモデル
- `BlazorTest.Library/`: コンポーネントとJavaScript連携のライブラリ
- `BlazorTest.Pages/`: ライブラリの動作確認用ページ
- `BlazorTest.ConsoleApps/`: コンソールアプリ

## 環境

- .NET Core 2.1 / .NET Standard 2.0
- `Microsoft.AspNetCore.Blazor`（プレビュー版）

## 開き方

`BlazorTest.sln` をVisual Studioで開きます。
