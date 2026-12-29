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
- `SimpleDaprAPI`、`SimpleDaprKubernetesAPI`: [Dapr CLI](https://docs.dapr.io/getting-started/install-dapr-cli/)
- `MoviesAPI`: SQL Server

## 実行方法

```sh
# 最小構成のWeb API
dotnet run --project SimpleAPI/SimpleAPI

# Dapr（SimpleDaprAPIフォルダで実行）
dapr run -f dapr.yaml
```

`MoviesAPI` の接続文字列は、環境変数 `ConnectionStrings__MovieConnection` かuser-secretsで指定します。テーブルは `dotnet ef database update` で作成します。認証がないため、外部に公開しないでください。ブラウザーから呼び出せるのは `http://localhost:3000` の画面だけで、設定 `CorsOrigins` で変更できます。

Daprを経由する呼び出しは、代わりの簡易サーバーを使って確認しました。実際のDaprとKubernetesでの動作は確認していません。
