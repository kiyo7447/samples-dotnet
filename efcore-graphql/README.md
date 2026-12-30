# Entity Framework Core と GraphQL のサンプル

MySQLを使うWeb APIで、Entity Framework CoreとGraphQLを試したサンプルです。

## 構成

- `EntityFrameworkCoreWebApplication/`: Entity Framework CoreでMySQLに接続するWeb API。Swaggerに対応
- `GraphQLWebApplication/`: GraphQLのAPI。ブラウザーで試せるGraphiQLに対応

## 環境

- .NET 10 SDK
- MySQL 8.4（`MySql.EntityFrameworkCore` を使用）。Dockerがあれば `compose.yml` で起動できます

## 実行方法

```sh
docker compose up -d

# GraphQL。開発環境では、employeeテーブルがなければサンプルデータと一緒に自動で作成
dotnet run --project GraphQLWebApplication/GraphQLWebApplication

# Entity Framework Core。先にテーブルを作成（dotnet-efが必要）
cd EntityFrameworkCoreWebApplication/EntityFrameworkCoreWebApplication
dotnet ef database update
dotnet run
```

GraphQLは https://localhost:5001/ui/graphiql で試せます。Entity Framework Coreの方は https://localhost:5003 で起動します。

```graphql
{ employees { id name } employee(id: 1) { name } }
```

接続先を変えるときは、`appsettings.json` の `DefaultConnection` を変更してください。
