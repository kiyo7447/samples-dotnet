# クラウドネイティブアプリのサンプル（RabbitMQ / Redis）

RabbitMQとRedisを.NETから使うコンソールアプリのサンプルです。

## 構成

- `RabbitMQConsoleApp/`: メッセージの送受信。引数 `s` で送信、`r` で受信
- `RedisConsoleApp/`: Redisを使った分散キャッシュ。接続先は `localhost:6379`

## 環境

- .NET 10 SDK
- RabbitMQとRedis

```sh
docker run -d --rm --name rabbitmq -p 127.0.0.1:5672:5672 rabbitmq:4-management
docker run -d --rm --name redis -p 127.0.0.1:6379:6379 redis:8
```

## 実行例

```sh
dotnet run --project RabbitMQConsoleApp -- r
dotnet run --project RabbitMQConsoleApp -- s
dotnet run --project RedisConsoleApp
```

送信側は、入力した行を1件ずつ送ります。空行で終了します。
