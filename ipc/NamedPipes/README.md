# 実行方法

このフォルダー（`ipc/NamedPipes`）で、サーバー側と受信側を先に起動し、もう一方を別のターミナルで実行します。

```powershell
# 片方向: サーバー
dotnet run --project NamedPipeServer

# 片方向: クライアント
dotnet run --project NamedPipeClient

# 双方向: サーバー
dotnet run --project TwoWayNamedPipeServer

# 双方向: クライアント
dotnet run --project TwoWayNamedPipeClient
```

以下は、プロジェクトを最初から作ったときの記録です。作成済みのため、実行する必要はありません。

# Named Pipes Version 1
## 新しく作る手順（記録）
```powershell
# サーバサイド
dotnet new console -o NamedPipeServer
cd NamedPipeServer
dotnet build && dotnet run
# クライアントサイド
dotnet new console -o NamedPipeClient
cd NamedPipeClient
dotnet build && dotnet run
```
# Named Pipes Version 2
## 新しく作る手順（記録）
```powershell
# サーバサイド
dotnet new console -o TwoWayNamedPipeServer
cd TwoWayNamedPipeServer
dotnet build && dotnet run
# クライアントサイド
dotnet new console -o TwoWayNamedPipeClient
cd TwoWayNamedPipeClient
dotnet build && dotnet run
```
# 日本語の文字化けについて

コンソールの文字コードが原因で、双方向のサンプルの日本語が化けることがあります。サーバーとクライアントの両方で、`Console.InputEncoding` と `Console.OutputEncoding` をUTF-8にして対応しています。パイプの通信は、`StreamReader` と `StreamWriter` の既定でUTF-8になります。
