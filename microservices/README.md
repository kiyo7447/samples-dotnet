# マイクロサービスのサンプル（C# / Node.js）

マイクロサービスの作り方を、C#とNode.jsで章ごとに試した学習用のサンプルです。

## 構成

- `c#/`: ショッピングカートを題材にしたC#のサンプル
  - `Chapter01`: 最初のマイクロサービス
  - `Chapter02`: `ShoppingCart`
  - `Chapter03`: コンテナー化とKubernetes（AKS）への配置
  - `Chapter05`: `LoyaltyProgram`、`SpecialOffers`、`ApiGatewayMock`
  - `Chapter06`: `ShoppingCart`、`ProductCatalog`
- `nodejs/`: Node.jsのサンプル
  - [`chapter-5`](./nodejs/chapter-5)
  - [`chapter-6`](./nodejs/chapter-6)

## 環境

- C#: .NET 10 SDK。`Chapter06` はSQL Serverも必要
- Node.js: 22以降とDocker。`chapter-5` はMongoDBとRabbitMQを `docker compose` で起動

## C#の `Chapter06` の実行方法

1. `MSSQL_SA_PASSWORD` を環境変数に設定し、`Chapter06` で `docker compose up -d` を実行します。SQL ServerのEULAへの同意が必要です。
2. `ShoppingCart/databse-scripts/create-shopping-cart-db.sql` を実行して、データベースを作成します。
3. 接続文字列を環境変数 `ConnectionStrings__ShoppingCart` に設定し、`ProductCatalog` と `ShoppingCart` を起動します。

## Kubernetesへの配置

`Chapter03` と `Chapter05` のAPIには認証がないため、Serviceはクラスターの外に公開しない設定（`ClusterIP`）にしています。手元からは次のように接続します。

```sh
kubectl port-forward service/shopping-cart 5000:5000
kubectl port-forward service/loyalty-program 5001:5001
kubectl port-forward service/special-offers 5002:5002
```

`Chapter05` の `EventConsumer` は、読み終えた位置を保存しない仮の実装です。実行するたびに、先頭から100件未満のイベントだけを読みます。

## `Chapter06` のイベントの保存先

設定 `EventStore=KurrentDB` を指定すると、イベントの読み取り元をKurrentDB（旧EventStoreDB）に切り替えます。

どちらの設定でも、イベントはカートと同じトランザクションでSQL Serverの `EventStore` テーブルに記録します。KurrentDBを使うときは、記録したイベントを `KurrentDbEventPublisher` が番号の順に送るため、少し遅れて反映されます。

## 確認していないこと

- `chapter-5` は、MongoDBを簡易的な代替に置き換えて動作を確認しました。コンテナーでの起動は確認していません。
- KurrentDBへの切り替えは、ビルドだけを確認しました。
- `chapter-6`（Terraform）とAKSへの配置は、更新も実行もしていません。

## ライセンス

`nodejs/chapter-5` には、元のサンプルの `LICENSE` が含まれています。
