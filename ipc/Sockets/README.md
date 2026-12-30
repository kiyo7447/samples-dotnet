# 実行方法

このフォルダー（`ipc/Sockets`）で、サーバー側と受信側を先に起動し、もう一方を別のターミナルで実行します。

```powershell
# サーバー
dotnet run --project SocketServer

# クライアント
dotnet run --project SocketClient
```

以下は、プロジェクトを最初から作ったときの記録です。作成済みのため、実行する必要はありません。

# 新しく作る手順（記録）
```powershell
# 書き込み側
dotnet new console -o SocketServer
cd SocketServer
dotnet build && dotnet run
# 読み込み側
dotnet new console -o SocketClient
cd SocketClient
dotnet build && dotnet run
```
