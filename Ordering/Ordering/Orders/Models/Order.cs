
using Ordering.Orders.Events;
using Ordering.Orders.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace Ordering.Orders.Models
{
    public class Order : Aggregate<Guid>
    {
        private readonly List<OrderItem> _items = new();

        public IReadOnlyList<OrderItem> Item => _items.AsReadOnly();

        public Guid CustomerId { get; private set; } = default!;

        public string OrderName { get; private set; } = default!;

        public decimal TotalPrice => _items.Sum(x => x.Price * x.Quantity);

        public Address ShippingAddress { get; private set; } = default!;
        public Address BillingAddress { get; private set; } = default!;

        public Payment Payment { get; private set; } = default!;

        public static Order Create(Guid id, Guid customerId, string orderName, Address shippingAddress, Address billingAddress, Payment payment)
        {
            var order = new Order 
            {
                Id = id,
                CustomerId = customerId,
                OrderName = orderName,
                ShippingAddress = shippingAddress,
                BillingAddress = billingAddress,
                Payment = payment
               
            };
            ////add domain event
            order.AddDomainEvent(new OrderCreatedEvent(order));

            return order;
        }
        public void Add(Guid productId,int quantity,decimal price)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

            var existingOrder = _items.FirstOrDefault(x => x.ProductId == productId);

            if(existingOrder != null)
            {
                existingOrder.Quantity += quantity;
            }
            else
            {
                var orderItem = new OrderItem(Id, productId, quantity, price);
               
                _items.Add(orderItem);
            }
        }
        public void Remove(Guid productId)
        {
            var orderItem = _items.FirstOrDefault(x => x.ProductId == productId);
            if (orderItem != null)
            {
                _items.Remove(orderItem);
            }
        }
    }
}
