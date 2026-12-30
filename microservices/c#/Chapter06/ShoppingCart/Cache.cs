namespace ShoppingCart
{
  using System;
  using Microsoft.Extensions.Caching.Memory;

  public interface ICache
  {
    void Add(string key, object value, TimeSpan ttl);
    object? Get(string key);
  }

  public class Cache : ICache
  {
    // 期限の切れた値は、参照されなくても自動で消える。件数の上限を超えたときも、古い値から消える。
    private static readonly MemoryCache cache = new(new MemoryCacheOptions { SizeLimit = 1000 });

    public void Add(string key, object value, TimeSpan ttl)
    {
      if (ttl <= TimeSpan.Zero)
        return;
      cache.Set(key, value, new MemoryCacheEntryOptions { Size = 1, AbsoluteExpirationRelativeToNow = ttl });
    }

    public object? Get(string productsResource) => cache.Get(productsResource);
  }
}