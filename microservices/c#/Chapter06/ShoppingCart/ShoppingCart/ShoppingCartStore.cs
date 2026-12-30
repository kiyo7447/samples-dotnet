namespace ShoppingCart.ShoppingCart
{
  using Microsoft.Data.SqlClient;
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Text.Json;
  using System.Threading.Tasks;
  using Dapper;
  using Microsoft.Extensions.Configuration;

  public interface IShoppingCartStore
  {
    Task<ShoppingCart>Get(int userId);
    /// <summary>変更した商品だけを保存し、実際に追加された商品のイベントを記録する。</summary>
    Task Save(ShoppingCart shoppingCart);
  }

  public class ShoppingCartStore : IShoppingCartStore
  {
    private readonly string connectionString;

    public ShoppingCartStore(IConfiguration configuration) =>
      this.connectionString = configuration.GetConnectionString("ShoppingCart") is { Length: > 0 } value
        ? value
        : throw new InvalidOperationException("ConnectionStrings:ShoppingCart を設定してください。");

    private const string ReadItemsSql =
      @"
select cart.ID, item.ProductCatalogId, item.ProductName, item.ProductDescription, item.Currency, item.Amount
from ShoppingCart cart
left join ShoppingCartItem item on item.ShoppingCartId = cart.ID
where cart.UserId=@UserId";

    public async Task<ShoppingCart> Get(int userId)
    {
      await using var conn = new SqlConnection(this.connectionString);
      var items = (await
          conn.QueryAsync(
            ReadItemsSql,
            new {UserId = userId}))
        .ToList();
      return new ShoppingCart(
        items.FirstOrDefault()?.ID,
        userId,
        // 商品のないカートでも、カートのIDを取得できる。
        items.Where(x => x.ProductCatalogId != null).Select(x =>
          new ShoppingCartItem(
            (int) x.ProductCatalogId,
            x.ProductName,
            x.ProductDescription,
            new Money(x.Currency, x.Amount))));
    }

    // カートがなければ作り、IDを返す。カートの行をロックするため、同じユーザーの保存は1件ずつ順番に進む。
    private const string EnsureShoppingCartSql =
@"insert into ShoppingCart (UserId)
select @UserId where not exists (select 1 from ShoppingCart with (updlock, holdlock) where UserId=@UserId);
select ID from ShoppingCart where UserId=@UserId;";

    private const string RemoveFromShoppingCartSql =
@"delete from ShoppingCartItem
where ShoppingCartId=@ShoppingCartId and ProductCatalogId in @ProductCatalogueIds";

    private const string AddToShoppingCartSql =
@"insert into ShoppingCartItem
(ShoppingCartId, ProductCatalogId, ProductName,
ProductDescription, Amount, Currency)
select @ShoppingCartId, @ProductCatalogueId, @ProductName,
@ProductDescription, @Amount, @Currency
where not exists (
  select 1 from ShoppingCartItem
  where ShoppingCartId=@ShoppingCartId and ProductCatalogId=@ProductCatalogueId)";

    // カートとイベントを同じトランザクションで保存する。片方だけが残ることはない（Transactional Outbox）。
    // テーブルをロックして、番号の順にコミットする。ロックしないと、後の番号が先に見え、読み手が前の番号を読み飛ばす。
    private const string AddEventSql =
@"insert into EventStore with (tablockx) (Name, OccurredAt, Content)
values (@Name, @OccurredAt, @Content)";

    // 全件を消して書き直すと、同時に届いた別の要求が追加した商品まで消える。
    // そのため、このカートに加えた変更だけを反映する。
    public async Task Save(ShoppingCart shoppingCart)
    {
      await using var conn = new SqlConnection(this.connectionString);
      await conn.OpenAsync();
      await using var tx = conn.BeginTransaction();

      var shoppingCartId = await conn.QuerySingleAsync<int>(EnsureShoppingCartSql, new {shoppingCart.UserId}, tx);

      if (shoppingCart.RemovedProductIds.Count > 0)
        await conn.ExecuteAsync(
          RemoveFromShoppingCartSql,
          new {ShoppingCartId = shoppingCartId, ProductCatalogueIds = shoppingCart.RemovedProductIds},
          tx);

      var added = new List<ShoppingCartItem>();
      foreach (var item in shoppingCart.AddedItems)
      {
        var count = await conn.ExecuteAsync(
          AddToShoppingCartSql,
          new
          {
            ShoppingCartId = shoppingCartId,
            item.ProductCatalogueId,
            item.ProductName,
            ProductDescription = item.Description,
            item.Price.Amount,
            item.Price.Currency
          },
          tx);
        if (count > 0)
          added.Add(item);
      }

      foreach (var item in added)
        await conn.ExecuteAsync(
          AddEventSql,
          new
          {
            Name = "ShoppingCartItemAdded",
            OccurredAt = DateTimeOffset.Now,
            Content = JsonSerializer.Serialize(new {shoppingCart.UserId, item})
          },
          tx);

      await tx.CommitAsync();
    }
  }
}
