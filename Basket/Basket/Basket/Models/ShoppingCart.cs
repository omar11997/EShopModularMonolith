namespace Basket.Basket.Models
{
    public class ShoppingCart : Aggregate<Guid>
    {
        public string UserName { get; private set; } = default!;
        private  List<ShoppingCartItem> _items = new List<ShoppingCartItem>();

        public IReadOnlyList<ShoppingCartItem> Items => _items.AsReadOnly();

        public decimal TotalPrice => Items.Sum(i => i.Price * i.Quantity);

        public static ShoppingCart Create(Guid id, string username)
        {
            ArgumentException.ThrowIfNullOrEmpty(username);

            var shoppingCart = new ShoppingCart
            {
                Id = id,
                UserName = username
            };

            return shoppingCart;
        }

        public void AddItem(Guid productId, string color,string productName, int quantity,decimal price)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

            var item = _items.FirstOrDefault(i => i.ProductId == productId);
            if (item is not null)
            {
                item.Quantity += quantity;
            }
            else
            {
                item = new ShoppingCartItem(Id, productId, quantity, color, price, productName);
                _items.Add(item);
            }
        } 

        public void RemoveItem(Guid productId)
        {
            var item = _items.FirstOrDefault(i => i.ProductId == productId);

            if(item is not null)
            {
                _items.Remove(item);
            }
        }

    }
}
