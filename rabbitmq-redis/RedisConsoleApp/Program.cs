using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;

// 接続先は、最初の引数で変更できる。
var server = args.FirstOrDefault() ?? "localhost:6379";

using var cache = new RedisCache(new RedisCacheOptions
{
    Configuration = server,
    // キーの先頭に付ける名前。同じRedisにある、ほかのアプリの値を上書きしないようにする。
    InstanceName = "samples-dotnet:"
});

// セットとゲット
const string expected = "Hello world";
await cache.SetStringAsync("key00000003", expected);
Console.WriteLine($"set={expected}, get={await cache.GetStringAsync("key00000003")}");

// 有効期限を付けると、時間が過ぎたら自動で消える。
await cache.SetStringAsync("expiring", "1秒で消える値", new DistributedCacheEntryOptions
{
    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(1)
});
Console.WriteLine($"直後={await cache.GetStringAsync("expiring") ?? "なし"}");
await Task.Delay(1500);
Console.WriteLine($"1.5秒後={await cache.GetStringAsync("expiring") ?? "なし"}");

// 1000件の値をまとめて書き込み、ランダムに読み出す。
const int count = 1000;
await Task.WhenAll(Enumerable.Range(0, count).Select(i => cache.SetStringAsync($"key{i:D8}", $"{expected}{i:D8}")));

var start = TimeProvider.System.GetTimestamp();
var hit = 0;
for (var i = 0; i < count; i++)
{
    // 半分は存在しないキーになる。
    if (await cache.GetStringAsync($"key{Random.Shared.Next(count * 2):D8}") is not null)
    {
        hit++;
    }
}
Console.WriteLine($"{count}件の読み出し: ヒット={hit}, 処理時間={TimeProvider.System.GetElapsedTime(start).TotalMilliseconds:N0}ms");
