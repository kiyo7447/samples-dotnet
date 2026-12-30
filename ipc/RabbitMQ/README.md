# 実行方法

このフォルダー（`ipc/RabbitMQ`）で、サーバー側と受信側を先に起動し、もう一方を別のターミナルで実行します。先に、下の「RabbitMQの起動」の手順でRabbitMQを起動してください。

```powershell
# 受信側（起動したままにする）
dotnet run --project Consumer

# 送信側（1件送って終了する）
dotnet run --project Producer
```

以下は、プロジェクトを最初から作ったときの記録です。作成済みのため、実行する必要はありません。

## プロデュサー（送信側）の作成）
```powershell
dotnet new console -n Producer
cd Producer
dotnet add package RabbitMQ.Client
dotnet build && dotnet run

```

## コンシュマー（受信側）の作成
```powershell
dotnet new console -n Consumer
cd Consumer
dotnet add package RabbitMQ.Client
dotnet build && dotnet run

```

## RabbitMQの起動（イメージをビルドする方法）
```powershell
docker build -t rabbitmq-image .
docker run -d --rm --hostname rabbitmq --name rabbitmq -v rabbitmq-data:/var/lib/rabbitmq -p 127.0.0.1:5672:5672 -p 127.0.0.1:15672:15672 rabbitmq-image
```

## RabbitMQの起動（公式のイメージを使う方法。こちらが一般的です）
```powershell
docker run -d --rm --hostname rabbitmq --name rabbitmq -v rabbitmq-data:/var/lib/rabbitmq -e RABBITMQ_DEFAULT_USER=admin -e RABBITMQ_DEFAULT_PASS=admin -p 127.0.0.1:15672:15672 -p 127.0.0.1:5672:5672 rabbitmq:4-management
```

2つの方法は、どちらか一方だけを使います。キューとメッセージは、名前付きボリューム `rabbitmq-data` に保存するため、コンテナーを作り直しても残ります。RabbitMQはホスト名ごとに保存先を分けるので、`--hostname` は変えないでください。ユーザー名とパスワードは、ボリュームを最初に作るときだけ設定されます。

保存したデータも消すときは、コンテナーを止めてから次を実行します。

```powershell
docker volume rm rabbitmq-data
```

