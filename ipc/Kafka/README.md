# Kafka
## 概要
Kafkaは、分散ストリーミングプラットフォームです。Kafkaは、ストリームデータを高速にパブリッシュ、サブスクライブ、ストアすることができます。
## Kafkaの構成
Kafkaは、以下の3つの要素で構成されています。
* Producer: メッセージを送信するアプリケーション
* Consumer: メッセージを受信するアプリケーション
* Broker: メッセージを受信し、ProducerからConsumerへメッセージを配信するサーバー
## Kafkaの特徴
1. ***高スループット***: Kafkaは高いスループットを持っており、一秒あたりに数百万件のメッセージを処理することができます。
1. ***スケーラビリティ***: Kafkaは水平スケーリングが可能であり、クラスター内のノード数を増やすことで容量やスループットを簡単に増加させることができます。
1. ***デュラビリティと信頼性***: データは分散されたサーバーに保存され、レプリケーションによってデータロスのリスクが軽減されます。
1. ***順序保証***: 一つのパーティション内でのメッセージの順序は保証されます。
1. ***低レイテンシ***: リアルタイムのデータ処理が可能です。
1. ***フルトレント***: 既存のデータを保存しながら新しいデータをリアルタイムで処理することができます。
1. ***プロデューサーとコンシューマの分離***: データの生成（プロデューサー）とデータの消費（コンシューマ）は独立しており、それぞれが異なるペースで動作することができます。
1. ***多機能なクエリ言語***: Kafka自体はデータのストレージと転送に特化していますが、KSQLやKafka Streamsのようなツールを用いることで、データのストリーミング処理やリアルタイムの分析も可能です。
# ZooKeeperについて

以前のKafkaは、クラスターの管理にZooKeeperが必要でした。Kafka 4でこの依存はなくなり、Kafkaだけで動きます（KRaftモード）。このサンプルもZooKeeperを使いません。

# 実行方法
## Kafkaの起動
```powershell
docker compose up -d
```
## サンプルの実行

```powershell
# 受信側（別のターミナルで起動したままにする）
dotnet run --project KafkaConsumer

# 送信側（100件送信して終了する）
dotnet run --project KafkaProducer
```

## Kafkaデータの確認
Kafkaコンシューマーの利用: Kafka自体が提供するコンシューマーコマンドを使用して、データを読み出すことができます
```powershell
#docker compose exec kafka /opt/kafka/bin/kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic [トピック名] --from-beginning
docker compose exec kafka /opt/kafka/bin/kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic test-topic --from-beginning

```
Kafkaトピックの確認: Kafka自体が提供するトピックコマンドを使用して、トピックを確認することができます
```powershell
#docker compose exec kafka /opt/kafka/bin/kafka-topics.sh --list --bootstrap-server localhost:9092
docker compose exec kafka /opt/kafka/bin/kafka-topics.sh --list --bootstrap-server localhost:9092
```
Kafkaトピックの削除: Kafka自体が提供するトピックコマンドを使用して、トピックを削除することができます
```powershell
#docker compose exec kafka /opt/kafka/bin/kafka-topics.sh --delete --bootstrap-server localhost:9092 --topic [トピック名]
docker compose exec kafka /opt/kafka/bin/kafka-topics.sh --delete --bootstrap-server localhost:9092 --topic test-topic
```
Kafkaトピックの作成: Kafka自体が提供するトピックコマンドを使用して、トピックを作成することができます
```powershell
#docker compose exec kafka /opt/kafka/bin/kafka-topics.sh --create --bootstrap-server localhost:9092 --replication-factor 1 --partitions 1 --topic [トピック名]
docker compose exec kafka /opt/kafka/bin/kafka-topics.sh --create --bootstrap-server localhost:9092 --replication-factor 1 --partitions 1 --topic test-topic
```
Kafkaトピックの詳細確認: Kafka自体が提供するトピックコマンドを使用して、トピックの詳細を確認することができます
```powershell
#docker compose exec kafka /opt/kafka/bin/kafka-topics.sh --describe --bootstrap-server localhost:9092 --topic [トピック名]
docker compose exec kafka /opt/kafka/bin/kafka-topics.sh --describe --bootstrap-server localhost:9092 --topic test-topic
```
