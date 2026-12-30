namespace ShoppingCart.ShoppingCart
{
  using System.Linq;
  using System.Threading.Tasks;
  using Microsoft.AspNetCore.Mvc;

  [Route("/shoppingcart")]
  public class ShoppingCartController
  {
    private readonly IShoppingCartStore shoppingCartStore;
    private readonly IProductCatalogClient productCatalog;

    public ShoppingCartController(
      IShoppingCartStore shoppingCartStore,
      IProductCatalogClient productCatalog)
    {
      this.shoppingCartStore = shoppingCartStore;
      this.productCatalog = productCatalog;
    }

    [HttpGet("{userId:int}")]
    public async Task<ShoppingCart> Get(int userId) => await this.shoppingCartStore.Get(userId);

    [HttpPost("{userId:int}/items")]
    public async Task<ActionResult<ShoppingCart>> Post(int userId, [FromBody] int[] productIds)
    {
      if (!IsValid(productIds))
        return new BadRequestObjectResult("1以上の商品IDを、1つ以上指定してください。");

      var shoppingCart = await shoppingCartStore.Get(userId);
      var shoppingCartItems = await this.productCatalog.GetShoppingCartItems(productIds);
      shoppingCart.AddItems(shoppingCartItems);

      // 追加した商品のイベントも、同じトランザクションで記録する。
      await this.shoppingCartStore.Save(shoppingCart);

      // 採番されたIDと、同時に追加された商品を含めて返す。
      return await this.shoppingCartStore.Get(userId);
    }

    [HttpDelete("{userid:int}/items")]
    public async Task<ActionResult<ShoppingCart>> Delete(int userId, [FromBody] int[] productIds)
    {
      if (!IsValid(productIds))
        return new BadRequestObjectResult("1以上の商品IDを、1つ以上指定してください。");

      var shoppingCart = await this.shoppingCartStore.Get(userId);
      shoppingCart.RemoveItems(productIds);
      await this.shoppingCartStore.Save(shoppingCart);
      return await this.shoppingCartStore.Get(userId);
    }

    private static bool IsValid(int[]? productIds) => productIds is { Length: > 0 } && productIds.All(id => id > 0);
  }
}