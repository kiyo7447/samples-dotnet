# .NET マイクロサービスのサンプル（Dapr / Kubernetes）

.NETで作る、シンプルなマイクロサービスのサンプルです。

## 構成

| フォルダ | 内容 |
|---|---|
| [`SimpleAPI`](./SimpleAPI/SimpleAPI) | Minimal APIによる最小構成のWeb API |
| `SimpleDaprAPI` | Daprを使ったフロントエンドとバックエンド。`dapr.yaml` でまとめて起動 |
| `SimpleDaprKubernetesAPI` | Kubernetesで試すために分けた、`SimpleDaprAPI` の写し。DeploymentやServiceの定義はまだなく、現在はDapr CLIで起動する |
| `ReactAnd.NETCore6.0WebAPISample` | Reactから呼び出すことを想定したWeb API（`MoviesAPI`）。SQL Serverを使用 |

`SimpleDaprAPI` と `SimpleDaprKubernetesAPI` の `components/` には、Daprのpub/subと状態ストアの設定があります。

## 環境

- .NET 10 SDK
- `SimpleDaprAPI`、`SimpleDaprKubernetesAPI`: [Dapr CLI](https://docs.dapr.io/getting-started/install-dapr-cli/)、Docker、Redis（`localhost:6379`）
- `MoviesAPI`: SQL Server

## 実行方法

```sh
# 最小構成のWeb API
dotnet run --project SimpleAPI/SimpleAPI

# Daprの初期設定（最初に1回だけ。Dockerを起動してから実行）
dapr init

# Dapr（SimpleDaprAPIフォルダで実行）
dapr run -f dapr.yaml
```

`dapr init` は、Daprのランタイムを入れ、Redisなどのコンテナーを起動します。`components/` の設定は、このRedisに接続します。`docker ps` に `dapr_redis` がないときは、`docker start dapr_redis` で起動してください。

`MoviesAPI` の接続文字列は、環境変数 `ConnectionStrings__MovieConnection` かuser-secretsで指定します。テーブルは `dotnet ef database update` で作成します。以前のバージョンで作ったデータベースも、同じコマンドで `RowVersion` 列を追加します。認証がないため、外部に公開しないでください。ブラウザーから呼び出せるのは `http://localhost:3000` の画面だけで、設定 `CorsOrigins` で変更できます。

`MoviesAPI` の更新（PUT）では、取得したときの `rowVersion` をそのまま送ります。その間にほかの利用者が更新していると、上書きせずに409を返します。

Daprを経由する呼び出しは、代わりの簡易サーバーを使って確認しました。実際のDaprとKubernetesでの動作は確認していません。
