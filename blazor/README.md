# Blazor WebAssembly のサンプル

Blazor WebAssemblyの画面、JavaScriptとの連携、SignalRのチャット、画面とサーバーで共通の入力チェックを試すサンプルです。2018年の実験版で作ったものを、.NET 10へ移植しました。

## 構成

- `BlazorTest.Client/`: 画面。カウンター、双方向バインディング、ToDo、チャット、従業員の一覧と編集、位置情報など
- `BlazorTest.Server/`: APIとチャット用の `ChatHub`。画面の配信も行う
- `BlazorTest.Shared/`: 共通のモデル
- `BlazorTest.Library/`: コンポーネントとJavaScript連携のライブラリ
- `BlazorTest.Pages/`: ページを含むライブラリ（`/libtest`）
- `BlazorTest.ConsoleApps/`: 画面と同じ入力チェックを使い、APIを呼び出すコンソールアプリ

## 環境

.NET 10 SDK

## 実行方法

```sh
dotnet run --project BlazorTest.Server --launch-profile BlazorTest.Server
```

http://localhost:40297/ を開きます。起動したまま、別のターミナルでコンソールアプリも試せます。

```sh
dotnet run --project BlazorTest.ConsoleApps
```

従業員の更新は、サーバーのメモリーに保存します（`EmployeeStore`）。サーバーを再起動すると、最初の3件に戻ります。
