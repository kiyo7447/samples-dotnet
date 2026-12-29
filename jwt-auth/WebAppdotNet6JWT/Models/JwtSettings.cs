namespace WebAppdotNet6JWT.Models;

public class JwtSettings
{
    /// <summary>署名キー。HMAC-SHA256では32バイト以上が必要。ソースには書かず、user-secretsや環境変数で渡す。</summary>
    public string IssuerSigningKey { get; set; } = "";

    public string ValidIssuer { get; set; } = "";

    public string ValidAudience { get; set; } = "";

    /// <summary>トークンの有効期間（分）</summary>
    public int ExpiresInMinutes { get; set; } = 60;
}
