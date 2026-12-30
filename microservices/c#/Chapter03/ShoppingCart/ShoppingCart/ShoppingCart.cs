namespace ShoppingCart.ShoppingCart
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using EventFeed;

    public class ShoppingCart
    {
        private readonly HashSet<ShoppingCartItem> items = new HashSet<ShoppingCartItem>();
        // 同じカートを複数のリクエストが同時に使うため、itemsを読み書きするときは必ずロックする。
        private readonly object gate = new();
        public ShoppingCart(int userId) => this.UserId = userId;

        public int UserId { get; }
        public IEnumerable<ShoppingCartItem> Items
        {
            get
            {
                // 応答をJSONに変換している間に変更されても困らないように、複製を返す。
                lock (this.gate)
                    return this.items.ToList();
            }
        }

        public string Memo { get; } = "hgoehgoe1.0.3";


        public void AddItems(IEnumerable<ShoppingCartItem> shoppingCartItems, IEventStore eventStore)
        {
            lock (this.gate)
                foreach (var item in shoppingCartItems)
                    if (this.items.Add(item))
                        eventStore.Raise("ShoppingCartItemAdded", new { this.UserId, item });
        }

        public void RemoveItems(int[] productCatalogueIds, IEventStore eventStore)
        {
            lock (this.gate)
                this.items.RemoveWhere(i => productCatalogueIds.Contains(i.ProductCatalogueId));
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