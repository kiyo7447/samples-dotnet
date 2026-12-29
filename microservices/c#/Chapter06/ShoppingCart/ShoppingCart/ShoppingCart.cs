namespace ShoppingCart.ShoppingCart
{
  using System;
  using System.Collections.Generic;
  using System.Linq;

  public class ShoppingCart
  {
    private readonly HashSet<ShoppingCartItem> items = new HashSet<ShoppingCartItem>();
    private readonly List<ShoppingCartItem> addedItems = new();
    private readonly HashSet<int> removedProductIds = new();

    public int? Id { get; }
    public int UserId { get; }
    public IEnumerable<ShoppingCartItem> Items => this.items;

    // 読み込んだ後の変更。保存するときは、この差分だけをデータベースに反映する。
    public IReadOnlyCollection<ShoppingCartItem> AddedItems => this.addedItems;
    public IReadOnlyCollection<int> RemovedProductIds => this.removedProductIds;

    public ShoppingCart(int userId) => this.UserId = userId;

    public ShoppingCart(int? id, int userId, IEnumerable<ShoppingCartItem> items)
    {
      this.Id = id;
      this.UserId = userId;
      this.items = new HashSet<ShoppingCartItem>(items);
    }

    public void AddItems(IEnumerable<ShoppingCartItem> shoppingCartItems)
    {
      foreach (var item in shoppingCartItems)
        if (this.items.Add(item))
          this.addedItems.Add(item);
    }

    public void RemoveItems(int[] productCatalogueIds)
    {
      this.items.RemoveWhere(i => productCatalogueIds.Contains(i.ProductCatalogueId));
      this.removedProductIds.UnionWith(productCatalogueIds);
    }
  }

  public record ShoppingCartItem(
    int ProductCatalogueId,
    string ProductName,
    string Description,
    Money Price)
  {
    public virtual bool Equals(ShoppingCartItem? obj) =>
      obj != null && this.ProductCatalogueId.Equals(obj.ProductCatalogueId);

    public override int GetHashCode() => this.ProductCatalogueId.GetHashCode();
  }

  public record Money(string Currency, decimal Amount);
}