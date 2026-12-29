namespace ShoppingCart.ShoppingCart
{
  using System.Collections.Concurrent;

  public interface IShoppingCartStore
  {
    ShoppingCart Get(int userId);
    void Save(ShoppingCart shoppingCart);
  }

  public class ShoppingCartStore : IShoppingCartStore
  {
    private static readonly ConcurrentDictionary<int, ShoppingCart> Database = new();

    public ShoppingCart Get(int userId) => 
      Database.GetOrAdd(userId, id => new ShoppingCart(id));

    public void Save(ShoppingCart shoppingCart) => 
      Database[shoppingCart.UserId] = shoppingCart;
  }
}