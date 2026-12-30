# .NET Core のサンプル集

.NETで、Webアプリ、gRPC、メッセージング、ログ出力などを試したサンプル集です。

## 構成

| フォルダ | 内容 |
|---|---|
| [`ASPNETCoreAction`](./ASPNETCoreAction) | ASP.NET Coreの基本 |
| `CloudNative` | RabbitMQの送受信、Amazon S3 |
| `DatabaseSample` | Entity Framework Coreによるデータベース操作 |
| `GrpcSamples` | gRPCのサービスとクライアント |
| `LogSamples` | NLog、Serilog、log4netによるログ出力 |
| [`Microservices`](./Microservices) | マイクロサービス（`RetailService`） |
| `MySQLWebApp` | MySQLを使うWebアプリ |
| `WindowsServiceSample` | Windowsサービス |

## 環境

.NET 10 SDK。使用するサンプルによって、RabbitMQ、MySQL、SQL Server、S3互換のストレージが必要です。

## 実行方法

`dotNetCore.sln` をVisual Studioで開くか、プロジェクトを指定して `dotnet run --project <フォルダ>` で実行します。`GrpcServiceRecursive` は控えのプロジェクトも同じフォルダーにあるため、`dotnet run --project GrpcSamples/GrpcServiceRecursive/GrpcServiceRecursive.csproj` のようにファイル名まで指定します。

| サンプル | 接続先の設定 |
|---|---|
| `CloudNative/RabbitMQSend`、`RabbitMQReceive` | `localhost:5672`（guest / guest） |
| `CloudNative/S3` | 環境変数 `S3_SERVICE_URL`、`S3_ACCESS_KEY`、`S3_SECRET_KEY` |
| `MySQLWebApp` | 環境変数 `ConnectionStrings__schoolContext` かuser-secretsで指定。現在の画面はデータベースを使わないため、MySQLがなくても起動可能 |
| `DatabaseSample/DataStore` | 環境変数 `SCHOOL_DB`。`dotnet ef database update` でテーブルを作成 |
| `GrpcSamples/WebApiApp.GropClient` | 引数で接続先を指定。HTTPSの場合は、先に `dotnet dev-certs https --trust` を実行 |
| `GrpcSamples/WebApiApp`（Docker） | Web APIは8080、gRPCは8081（どちらも暗号化なし） |
| `WindowsServiceSample` | `appsettings.json` の `AppSettings:WatchFolder`。ログの出力先（`logs`）は指定できない |
