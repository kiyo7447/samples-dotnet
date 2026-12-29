# チャットサービスのサンプル（SignalR）

SignalRを使ったチャットのサンプルです。送信したメッセージを、接続中のすべてのクライアントに配信します。

## 構成

`Chat/` の主なファイルは次のとおりです。

- `ChatHub.cs`: SignalRのハブ
- `Startup.cs`: SignalRの設定
- `index.html`、`index.ts`: 画面

## 環境

- .NET Framework 4.5.1
- ASP.NET SignalR / jQuery / TypeScript

## 開き方

`Chat.sln` をVisual Studioで開きます。
