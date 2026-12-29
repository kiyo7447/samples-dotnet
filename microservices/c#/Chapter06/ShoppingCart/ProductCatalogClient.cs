namespace ShoppingCart
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Net.Http;
  using System.Net.Http.Headers;
  using System.Text.Json;
  using System.Threading.Tasks;
  using Microsoft.Extensions.Configuration;
  using ShoppingCart;

  public interface IProductCatalogClient
  {
    Task<IEnumerable<ShoppingCartItem>> GetShoppingCartItems(int[] productCatalogueIds);
  }

  public class ProductCatalogClient : IProductCatalogClient
  {
    private readonly HttpClient client;
    private readonly ICache cache;
    private static string getProductPathTemplate = "?productIds=[{0}]";

    public ProductCatalogClient(HttpClient client, ICache cache, IConfiguration configuration)
    {
      client.BaseAddress = new Uri(configuration["ProductCatalogUrl"]!);
      client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
      this.client = client;
      this.cache = cache;
    }
    
    public async Task<IEnumerable<ShoppingCartItem>> GetShoppingCartItems(int[] productCatalogIds)
    {
      var productsResource = string.Format(getProductPathTemplate, string.Join(",", productCatalogIds));
      if (this.cache.Get(productsResource) is List<ShoppingCartItem> cached)
        return cached;

      using var response = await this.client.GetAsync(productsResource);
      var items = (await ConvertToShoppingCartItems(response)).ToList();

      // 応答のCache-Controlに従って、変換した結果をキャッシュする。
      if (response.Headers.CacheControl?.MaxAge is { } maxAge)
        this.cache.Add(productsResource, items, maxAge);
      return items;
    }


    private static async Task<IEnumerable<ShoppingCartItem>> ConvertToShoppingCartItems(HttpResponseMessage response)
    {
      response.EnsureSuccessStatusCode();
      var products = await
        JsonSerializer.DeserializeAsync<List<ProductCatalogProduct>>(
          await response.Content.ReadAsStreamAsync(),
          new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        ?? new();
      return products
        .Select(p => 
          new ShoppingCartItem(
            p.ProductId,
            p.ProductName,
            p.ProductDescription,
            p.Price
        ));
    }

    private record ProductCatalogProduct(int ProductId, string ProductName, string ProductDescription, Money Price);
  }
}