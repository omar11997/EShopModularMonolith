
namespace Ordering.Orders.Models
{
    public class OrderItem : Entity<Guid>
    {
        public Guid ProductId { get; private set; } = default!;
        public Guid OrderId { get; private set; } = default!;

        public int Quantity { get; internal set; } = default!;

        public decimal Price { get; private set; } = default!;

        internal OrderItem(Guid orderId, Guid productId,  int quantity, decimal price)
        {
            ProductId = productId;
            OrderId = orderId;
            Quantity = quantity;
            Price = price;
        }
    }
}
