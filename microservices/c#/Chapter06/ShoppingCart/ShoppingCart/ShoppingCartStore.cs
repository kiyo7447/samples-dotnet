namespace ShoppingCart.ShoppingCart
{
  using Microsoft.Data.SqlClient;
  using System;
  using System.Linq;
  using System.Threading.Tasks;
  using Dapper;
  using Microsoft.Extensions.Configuration;

  public interface IShoppingCartStore
  {
    Task<ShoppingCart>Get(int userId);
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

    private const string InsertShoppingCartSql =
@"insert into ShoppingCart (UserId) OUTPUT inserted.ID VALUES (@UserId)";

    private const string DeleteAllForShoppingCartSql =
@"delete item from ShoppingCartItem item
inner join ShoppingCart cart on item.ShoppingCartId = cart.ID
where cart.UserId=@UserId";

    private const string AddAllForShoppingCartSql =
@"insert into ShoppingCartItem
(ShoppingCartId, ProductCatalogId, ProductName,
ProductDescription, Amount, Currency)
values
(@ShoppingCartId, @ProductCatalogueId, @ProductName,
@ProductDescription, @Amount, @Currency)";

    public async Task Save(ShoppingCart shoppingCart)
    {
      await using var conn = new SqlConnection(this.connectionString);
      await conn.OpenAsync();
      await using (var tx = conn.BeginTransaction())
      {
        var shoppingCartId =
          shoppingCart.Id ?? await conn.QuerySingleAsync<int>(InsertShoppingCartSql, new {shoppingCart.UserId}, tx);

        await conn.ExecuteAsync(
          DeleteAllForShoppingCartSql,
          new {UserId = shoppingCart.UserId},
          tx);
        await conn.ExecuteAsync(
          AddAllForShoppingCartSql,
          shoppingCart.Items.Select(x =>
            new
            {
              shoppingCartId,
              x.ProductCatalogueId,
              Productdescription = x.Description,
              x.ProductName,
              x.Price.Amount,
              x.Price.Currency
            }),
          tx);
        await tx.CommitAsync();
      }
    }
  }
}