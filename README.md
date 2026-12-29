# .NET のサンプル集

.NETのWebアプリ、通信、マイクロサービスのサンプルを、1つにまとめたリポジトリです。C#の言語機能や小さなツールは [samples-csharp](https://github.com/kiyo7447/samples-csharp) にあります。

## Webアプリ・Web API

| フォルダ | 内容 | 環境 | 統合元 |
|---|---|---|---|
| [`blazor`](./blazor) | 2018年当時の実験的なBlazor | .NET Core 2.1 | [samples-blazor](https://github.com/kiyo7447/samples-blazor) |
| [`efcore-graphql`](./efcore-graphql) | Entity Framework CoreとGraphQL | .NET 5 | [samples-dotnet5-efcore-graphql](https://github.com/kiyo7447/samples-dotnet5-efcore-graphql) |
| [`jwt-auth`](./jwt-auth) | Web APIのJWT認証と認可 | .NET 6 | [samples-dotnet6-jwt-auth](https://github.com/kiyo7447/samples-dotnet6-jwt-auth) |
| [`static-content`](./static-content) | 静的コンテンツ配信の高速化 | .NET 5 | [samples-aspnetcore-static-content](https://github.com/kiyo7447/samples-aspnetcore-static-content) |

## 通信・メッセージング

| フォルダ | 内容 | 環境 | 統合元 |
|---|---|---|---|
| [`grpc-data-ingestion`](./grpc-data-ingestion) | gRPCによる大量の受信データの取り込み | .NET Core 3.1 | [samples-dotnet-grpc-data-ingestion](https://github.com/kiyo7447/samples-dotnet-grpc-data-ingestion) |
| [`ipc`](./ipc) | プロセス間通信（gRPC、Kafka、名前付きパイプ、ソケットなど） | .NET 7 | [samples-ipc](https://github.com/kiyo7447/samples-ipc) |
| [`rabbitmq-redis`](./rabbitmq-redis) | RabbitMQとRedis | .NET 5 | [samples-dotnet-rabbitmq-redis](https://github.com/kiyo7447/samples-dotnet-rabbitmq-redis) |
| [`signalr-chat`](./signalr-chat) | SignalRの簡単なチャット | .NET Framework 4.5.1 | [samples-signalr-chat](https://github.com/kiyo7447/samples-signalr-chat) |
| [`signalr-chat-service`](./signalr-chat-service) | SignalRとTypeScriptによるチャット | .NET Framework 4.5.1 | [samples-signalr-chat-service](https://github.com/kiyo7447/samples-signalr-chat-service) |

## マイクロサービス・総合

| フォルダ | 内容 | 環境 | 統合元 |
|---|---|---|---|
| [`core`](./core) | Web、gRPC、メッセージング、ログ出力などの総合サンプル | .NET Core 3.1 / .NET 5 | [samples-dotnet-core](https://github.com/kiyo7447/samples-dotnet-core) |
| [`dapr-microservice`](./dapr-microservice) | DaprとKubernetesを使ったマイクロサービス | .NET 6 / .NET 7 | [samples-dotnet-dapr-microservice](https://github.com/kiyo7447/samples-dotnet-dapr-microservice) |
| [`microservices`](./microservices) | マイクロサービスを章ごとに試した学習用サンプル（C# / Node.js） | .NET 5 / Node.js | [samples-microservices](https://github.com/kiyo7447/samples-microservices) |

## 使い方

フォルダごとに独立したサンプルです。開き方や実行方法は、各フォルダのREADMEを参照してください。

## 補足

- 作成当時のバージョンのままです。サポートが終了した.NETや、脆弱性が見つかっている古いライブラリを含むため、学習用としてご利用ください。
- 接続文字列などの設定は、自分の環境に合わせて変更してください。
- Windowsでクローンしたときに `Filename too long` と表示された場合は、`git config --global core.longpaths true` を設定するか、短いパスにクローンしてください。
- 統合元のコミット履歴を引き継いでいます。フォルダを移したため、コミットIDは統合元と異なります。
