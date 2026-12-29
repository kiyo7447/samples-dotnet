# チャットサービスのサンプル（SignalR）

SignalRを使ったチャットのサンプルです。送信したメッセージを、接続中のすべてのクライアントに配信します。

## 構成

`Chat/` の主なファイルは次のとおりです。

- `ChatHub.cs`: SignalRのハブ
- `Program.cs`: SignalRの設定
- `wwwroot/index.html`、`index.ts`: 画面

## 環境

- .NET 10 SDK
- Node.js（`index.ts` を変更するときだけ必要）

## 実行方法

```sh
dotnet run --project Chat
```

http://localhost:5081/ を2つのタブで開くと、送信したメッセージが両方に表示されます。

`index.ts` を変更したときは、`Chat` フォルダで `npm ci` と `npm run build` を実行して `wwwroot/index.js` を作り直します。

## 補足

2014年に作った.NET Framework版から移植しました。`packages/` と `Chat/Scripts/` は当時のファイルで、現在は使っていません。
