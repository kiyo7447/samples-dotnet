using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using WebAppdotNet6JWT.Models;
using WebAppdotNet6JWT.Services;

namespace SamplesDotnet.Tests;

/// <summary>jwt-authのログインと認可</summary>
[TestClass]
public class JwtAuthTests
{
    private static WebApplicationFactory<UserStore> factory = null!;

    [ClassInitialize]
    public static void Start(TestContext _) =>
        factory = new WebApplicationFactory<UserStore>().WithWebHostBuilder(b => b.UseEnvironment("Development"));

    [ClassCleanup]
    public static void Stop() => factory.Dispose();

    private static Task<HttpResponseMessage> Login(HttpClient client, string userName, string password) =>
        client.PostAsJsonAsync("/api/Account/GetToken", new UserLogins { UserName = userName, Password = password });

    [TestMethod]
    public async Task 発行したトークンで一覧を取得できる()
    {
        using var client = factory.CreateClient();
        using var login = await Login(client, "admin", "Admin");
        var tokens = await login.Content.ReadFromJsonAsync<UserTokens>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens!.Token);

        var json = await client.GetStringAsync("/api/Account/GetList");

        StringAssert.Contains(json, "admin@example.com");
        Assert.IsFalse(json.Contains("password", StringComparison.OrdinalIgnoreCase), "パスワードの情報を返してはいけない");
    }

    [TestMethod]
    [DataRow("Admin", "wrong")]
    [DataRow("nobody", "Admin")]
    public async Task パスワードかユーザー名が違うとトークンを発行しない(string userName, string password)
    {
        using var client = factory.CreateClient();
        using var response = await Login(client, userName, password);

        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task 開発環境以外では公開済みのパスワードでログインできない()
    {
        using var production = new WebApplicationFactory<UserStore>().WithWebHostBuilder(b =>
        {
            b.UseEnvironment("Production");
            b.UseSetting("JsonWebTokenKeys:IssuerSigningKey", Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"));
        });
        using var client = production.CreateClient();
        using var response = await Login(client, "Admin", "Admin");

        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task 署名キーを固定すると再起動した後もトークンを使える()
    {
        var key = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
        using var before = Create("Development", key);
        using var client = before.CreateClient();
        using var login = await Login(client, "Admin", "Admin");
        var tokens = await login.Content.ReadFromJsonAsync<UserTokens>();

        using var after = Create("Development", key);
        Assert.AreEqual(HttpStatusCode.OK, await GetListStatus(after, tokens!.Token));

        // 開発環境以外では、このユーザーを登録しない。署名が正しくても拒否する。
        using var withoutUser = Create("Production", key);
        Assert.AreEqual(HttpStatusCode.Unauthorized, await GetListStatus(withoutUser, tokens.Token));
    }

    private static WebApplicationFactory<UserStore> Create(string environment, string key) =>
        new WebApplicationFactory<UserStore>().WithWebHostBuilder(b =>
        {
            b.UseEnvironment(environment);
            b.UseSetting("JsonWebTokenKeys:IssuerSigningKey", key);
        });

    private static async Task<HttpStatusCode> GetListStatus(WebApplicationFactory<UserStore> server, string token)
    {
        using var client = server.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await client.GetAsync("/api/Account/GetList");
        return response.StatusCode;
    }

    [TestMethod]
    public async Task トークンがないか改変されていると拒否する()
    {
        using var client = factory.CreateClient();
        using var withoutToken = await client.GetAsync("/api/Account/GetList");
        Assert.AreEqual(HttpStatusCode.Unauthorized, withoutToken.StatusCode);

        using var login = await Login(client, "Admin", "Admin");
        var token = (await login.Content.ReadFromJsonAsync<UserTokens>())!.Token.Split('.');
        // 署名の先頭の文字を変える。
        token[2] = (token[2][0] == 'A' ? 'B' : 'A') + token[2][1..];
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", string.Join('.', token));
        using var tampered = await client.GetAsync("/api/Account/GetList");
        Assert.AreEqual(HttpStatusCode.Unauthorized, tampered.StatusCode);
    }
}
