# 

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

## RabbitMQのコンテナをビルドして、起動する。
```powershell
docker build -t rabbitmq-image .
docker run -d --rm --hostname rabbitms --name rabbitmq -p 127.0.0.1:5672:5672 -p 127.0.0.1:15672:15672 rabbitmq-image
```

## 実際は、公式のRabbitMQイメージを使用する方が一般的です。（公式）
```powershell
docker run -d --rm --hostname rabbitmq --name rabbitmq-official -e RABBITMQ_DEFAULT_USER=admin -e RABBITMQ_DEFAULT_PASS=admin -p 127.0.0.1:15672:15672 -p 127.0.0.1:5672:5672 rabbitmq:4-management
```

