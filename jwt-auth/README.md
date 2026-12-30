# ASP.NET Core Web API の JWT 認証サンプル

ASP.NET CoreのWeb APIで、JWTトークンによる認証と認可を試したサンプルです。

## 構成

`WebAppdotNet6JWT/` の主なファイルは次のとおりです。

- `Controllers/AccountController.cs`: アカウント関連のAPI
- `Controllers/WeatherForecastController.cs`: サンプルAPI
- `Services/UserStore.cs`: ユーザーの一覧とパスワードの検証
- `JwtHelpers/`: JWT関連の補助処理
- `Extensions/`: サービス登録の拡張メソッド

## 環境

.NET 10 SDK

## 実行方法

```sh
dotnet run --project WebAppdotNet6JWT
```

1. `/swagger` を開き、`GetToken` にユーザー名 `Admin`、パスワード `Admin` を指定してトークンを受け取ります。
2. 「Authorize」にトークンを入力すると、`GetList` を呼び出せます。

開発環境では、署名キーを起動のたびに自動で作ります。それ以外の環境では、32バイト以上のキーを環境変数 `JsonWebTokenKeys__IssuerSigningKey` で指定してください。設定ファイルには書かないでください。

キーを固定すると、再起動した後も発行済みのトークンを使えます。トークンのユーザーが登録されていないときは拒否します。サンプルのユーザーは開発環境だけで登録するため、それ以外の環境でログインするには `UserStore` を書き換えてください。

## 参考

- [JWT Token Authentication And Authorizations In .Net Core 6.0 Web API](https://www.c-sharpcorner.com/article/jwt-token-authentication-and-authorizations-in-net-core-6-0-web-api/)
