using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using WebAppdotNet6JWT.Models;

namespace WebAppdotNet6JWT.JwtHelpers;

public static class JwtHelpers
{
    public static SymmetricSecurityKey CreateKey(JwtSettings settings) =>
        new(Encoding.UTF8.GetBytes(settings.IssuerSigningKey));

    /// <summary>ユーザーの情報をクレームにして、署名したトークンを作る。</summary>
    public static UserTokens CreateToken(Users user, JwtSettings settings)
    {
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(settings.ExpiresInMinutes);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = settings.ValidIssuer,
            Audience = settings.ValidAudience,
            Subject = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.EmailId),
            ]),
            NotBefore = now,
            Expires = expires,
            SigningCredentials = new SigningCredentials(CreateKey(settings), SecurityAlgorithms.HmacSha256),
        });

        return new UserTokens(token, user.UserName, user.Id, expires);
    }
}
