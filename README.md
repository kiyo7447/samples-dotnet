# .NET のサンプル集

.NETのWebアプリ、通信、マイクロサービスのサンプルを、1つにまとめたリポジトリです。C#の言語機能や小さなツールは [samples-csharp](https://github.com/kiyo7447/samples-csharp) にあります。

## Webアプリ・Web API

| フォルダ | 内容 | 環境 | 統合元 |
|---|---|---|---|
| [`blazor`](./blazor) | Blazor WebAssemblyの画面、JavaScript連携、チャット | .NET 10 | [samples-blazor](https://github.com/kiyo7447/samples-blazor) |
| [`efcore-graphql`](./efcore-graphql) | Entity Framework CoreとGraphQL | .NET 10 | [samples-dotnet5-efcore-graphql](https://github.com/kiyo7447/samples-dotnet5-efcore-graphql) |
| [`jwt-auth`](./jwt-auth) | Web APIのJWT認証と認可 | .NET 10 | [samples-dotnet6-jwt-auth](https://github.com/kiyo7447/samples-dotnet6-jwt-auth) |
| [`static-content`](./static-content) | 静的コンテンツ配信の高速化 | .NET 10 | [samples-aspnetcore-static-content](https://github.com/kiyo7447/samples-aspnetcore-static-content) |

## 通信・メッセージング

| フォルダ | 内容 | 環境 | 統合元 |
|---|---|---|---|
| [`grpc-data-ingestion`](./grpc-data-ingestion) | gRPCによる大量の受信データの取り込み | .NET 10（一部は.NET Framework 4.8） | [samples-dotnet-grpc-data-ingestion](https://github.com/kiyo7447/samples-dotnet-grpc-data-ingestion) |
| [`ipc`](./ipc) | プロセス間通信（gRPC、Kafka、名前付きパイプ、ソケットなど） | .NET 10 | [samples-ipc](https://github.com/kiyo7447/samples-ipc) |
| [`rabbitmq-redis`](./rabbitmq-redis) | RabbitMQとRedis | .NET 10 | [samples-dotnet-rabbitmq-redis](https://github.com/kiyo7447/samples-dotnet-rabbitmq-redis) |
| [`signalr-chat`](./signalr-chat) | SignalRの簡単なチャット | .NET 10 | [samples-signalr-chat](https://github.com/kiyo7447/samples-signalr-chat) |
| [`signalr-chat-service`](./signalr-chat-service) | SignalRとTypeScriptによるチャット | .NET 10 | [samples-signalr-chat-service](https://github.com/kiyo7447/samples-signalr-chat-service) |

## マイクロサービス・総合

| フォルダ | 内容 | 環境 | 統合元 |
|---|---|---|---|
| [`core`](./core) | Web、gRPC、メッセージング、ログ出力などの総合サンプル | .NET 10 | [samples-dotnet-core](https://github.com/kiyo7447/samples-dotnet-core) |
| [`dapr-microservice`](./dapr-microservice) | DaprとKubernetesを使ったマイクロサービス | .NET 10 | [samples-dotnet-dapr-microservice](https://github.com/kiyo7447/samples-dotnet-dapr-microservice) |
| [`microservices`](./microservices) | マイクロサービスを章ごとに試した学習用サンプル（C# / Node.js） | .NET 10 / Node.js 22以降 | [samples-microservices](https://github.com/kiyo7447/samples-microservices) |

## 使い方

[.NET 10 SDK](https://dotnet.microsoft.com/download) を用意します。フォルダごとに独立したサンプルなので、実行方法は各フォルダのREADMEを参照してください。

全体をまとめてビルドし、テストするには次のコマンドを使います。`grpc-data-ingestion` には.NET Framework 4.8のプロジェクトが含まれるため、Windowsで実行してください。

```sh
dotnet build samples-dotnet.slnx
dotnet test tests/SamplesDotnet.Tests
```

## 補足

- 2026年12月に.NET 10へ更新しました。更新前のコードは、コミット履歴か統合元のリポジトリで確認できます。
- 学習用のサンプルです。設定ファイルやREADMEのパスワードは手元での確認用なので、公開する環境では使わないでください。
- `microservices/c#/Chapter02_bak`、名前に `Backup` が付くプロジェクト、`blazor/_$BlazorTest.Pages` は当時の控えです。更新もビルドもしていません。
- フォルダ内に残っている `bin`、`obj`、`packages` の一部は、過去にコミットされたファイルです。
- Windowsでクローンしたときに `Filename too long` と表示された場合は、`git config --global core.longpaths true` を設定するか、短いパスにクローンしてください。
- 統合元のコミット履歴を引き継いでいます。フォルダを移したため、コミットIDは統合元と異なります。
