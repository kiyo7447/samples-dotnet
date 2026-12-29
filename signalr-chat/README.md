# SignalR を使った簡単なチャットのサンプル

ASP.NET Core SignalRの基本を試した、簡単なチャットのサンプルです。

## 構成

`Abe.Chat.SignalR/` の主なファイルは次のとおりです。

- `ChatHub.cs`: SignalRのハブ
- `Program.cs`: SignalRの設定
- `wwwroot/`: 画面

## 環境

- .NET 10 SDK

## 実行方法

```sh
dotnet run --project Abe.Chat.SignalR
```

http://localhost:5080/ を2つのタブで開くと、送信したメッセージが両方に表示されます。

## 補足

2014年に作った.NET Framework版から移植しました。`packages/` と `Abe.Chat.SignalR/Scripts/` は当時のファイルで、現在は使っていません。
