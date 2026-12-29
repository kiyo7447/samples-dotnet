namespace ShoppingCart.ShoppingCart
{
  using System.Linq;
  using System.Threading.Tasks;
  using EventFeed;
  using Microsoft.AspNetCore.Mvc;

  [Route("/shoppingcart")]
  public class ShoppingCartController
  {
    private readonly IShoppingCartStore shoppingCartStore;
    private readonly IProductCatalogClient productCatalog;
    private readonly IEventStore eventStore;

    public ShoppingCartController(
      IShoppingCartStore shoppingCartStore,
      IProductCatalogClient productCatalog,
      IEventStore eventStore)
    {
      this.shoppingCartStore = shoppingCartStore;
      this.productCatalog = productCatalog;
      this.eventStore = eventStore;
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

      // 保存に成功した商品だけを、イベントとして記録する。
      // 保存とイベントの記録は別の処理なので、間で停止するとイベントは残らない。
      // 確実に記録するには、イベントも同じトランザクションで保存する（Transactional Outbox）。
      foreach (var item in await this.shoppingCartStore.Save(shoppingCart))
        await this.eventStore.Raise("ShoppingCartItemAdded", new {shoppingCart.UserId, item});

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