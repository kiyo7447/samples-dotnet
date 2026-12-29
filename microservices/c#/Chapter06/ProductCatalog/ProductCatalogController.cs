namespace ProductCatalog
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using Microsoft.AspNetCore.Mvc;

  [Route("/products")]
  public class ProductCatalogController : ControllerBase
  {
    private readonly IProductStore productStore;

    public ProductCatalogController(IProductStore productStore) => this.productStore = productStore;

    [HttpGet("")]
    [ResponseCache(Duration = 86400)]
    public ActionResult<IEnumerable<ProductCatalogProduct>> Get([FromQuery] string productIds)
    {
      if (!TryParseProductIds(productIds, out var ids))
        return BadRequest("productIdsは、[1,2,3]の形で指定してください。");
      return Ok(this.productStore.GetProductsByIds(ids));
    }

    private static bool TryParseProductIds(string? value, out List<int> ids)
    {
      ids = new List<int>();
      foreach (var part in (value ?? "").Trim('[', ']').Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
      {
        if (!int.TryParse(part, out var id) || id <= 0)
          return false;
        ids.Add(id);
      }
      return ids.Count > 0;
    }
  }

  public interface IProductStore
  {
    IEnumerable<ProductCatalogProduct> GetProductsByIds(IEnumerable<int> productIds);
  }

  public class ProductStore : IProductStore
  {
    public IEnumerable<ProductCatalogProduct> GetProductsByIds(IEnumerable<int> productIds) =>
      productIds.Select(id => new ProductCatalogProduct(id, "foo" + id, "bar", new Money("JPY", 100m * id)));
  }

  public record ProductCatalogProduct(int ProductId, string ProductName, string ProductDescription, Money Price);

  public record Money(string Currency, decimal Amount);
}