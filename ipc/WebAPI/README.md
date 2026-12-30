# 実行方法

このフォルダー（`ipc/WebAPI`）で、サーバー側と受信側を先に起動し、もう一方を別のターミナルで実行します。

```powershell
# サーバー
dotnet run --project WebAPIServer

# クライアント
dotnet run --project WebAPIClient
```

以下は、プロジェクトを最初から作ったときの記録です。作成済みのため、実行する必要はありません。

# 新しく作る手順（記録）
```powershell
# サーバ側
dotnet new -l
dotnet new webapi -n WebAPIServer
cd WebAPIServer
dotnet build && dotnet run
# クライアント側
dotnet new console -o WebAPIClient
cd WebAPIClient
dotnet build && dotnet run
```
