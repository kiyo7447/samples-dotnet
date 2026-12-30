using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using WebAppdotNet6JWT.Models;
using WebAppdotNet6JWT.Services;

namespace WebAppdotNet6JWT.Extensions;

public static class AddJWTTokenServicesExtensions
{
    public static void AddJWTTokenServices(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var settings = configuration.GetSection("JsonWebTokenKeys").Get<JwtSettings>() ?? new JwtSettings();

        if (settings.IssuerSigningKey.Length == 0 && environment.IsDevelopment())
        {
            // 開発時にキーが未設定なら、起動のたびに作る（再起動すると、発行済みのトークンは無効になる）。
            settings.IssuerSigningKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        }

        if (Encoding.UTF8.GetByteCount(settings.IssuerSigningKey) < 32)
        {
            throw new InvalidOperationException("JsonWebTokenKeys:IssuerSigningKey に32バイト以上のキーを設定してください。");
        }

        services.AddSingleton(settings);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = !environment.IsDevelopment();
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = JwtHelpers.JwtHelpers.CreateKey(settings),
                ValidateIssuer = true,
                ValidIssuer = settings.ValidIssuer,
                ValidateAudience = true,
                ValidAudience = settings.ValidAudience,
                RequireExpirationTime = true,
                ValidateLifetime = true,
                // サーバー間の時計のずれだけを許容する。
                ClockSkew = TimeSpan.FromSeconds(30),
            };
            options.Events = new JwtBearerEvents
            {
                // 署名が正しくても、削除されたユーザーのトークンは受け付けない。
                OnTokenValidated = context =>
                {
                    var users = context.HttpContext.RequestServices.GetRequiredService<UserStore>();
                    if (!users.Exists(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier)))
                    {
                        context.Fail("ユーザーが見つかりません。");
                    }
                    return Task.CompletedTask;
                },
            };
        });
        services.AddAuthorization();
    }
}
