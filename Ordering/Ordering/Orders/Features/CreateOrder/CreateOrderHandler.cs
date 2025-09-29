

using Ordering.Data;
using Ordering.Orders.Models;
using Ordering.Orders.ValueObjects;

namespace Ordering.Orders.Features.CreateOrder
{
    public record CreateOrderCommand(OrderDto OrderDto) : ICommand<CreateOrderResult>;

    public record CreateOrderResult(Guid OrderId);

    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderCommandValidator()
        {
            RuleFor(o => o.OrderDto.OrderName).NotEmpty().WithMessage("Order Name is Required");
        }
    }
    internal class CreateOrderHandler(OrderDbContext dbContext) : ICommandHandler<CreateOrderCommand, CreateOrderResult>
    {
        public async Task<CreateOrderResult> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var order = CreateNewOrder(request.OrderDto);

            dbContext.Orders.Add(order);
           await dbContext.SaveChangesAsync();

            return new CreateOrderResult(order.Id);

        }

        private Order CreateNewOrder(OrderDto orderDto)
        {
            var shippingAddress = Address.Of(orderDto.ShippingAddress.FirstName,
                orderDto.ShippingAddress.LastName,
                orderDto.ShippingAddress.EmailAddress,
                orderDto.ShippingAddress.AddressLine,
                orderDto.ShippingAddress.Country,
                orderDto.ShippingAddress.State,
                orderDto.ShippingAddress.ZipCode
                );

            var billingAddress = Address.Of(orderDto.BillingAddress.FirstName,
                orderDto.BillingAddress.LastName,
                orderDto.BillingAddress.EmailAddress,
                orderDto.BillingAddress.AddressLine,
                orderDto.BillingAddress.Country,
                orderDto.BillingAddress.State,
                orderDto.BillingAddress.ZipCode
                );

            var paymnet = Payment.Of(orderDto.Payment.CardNumber,
                               orderDto.Payment.CardName,
                                              orderDto.Payment.Expiration,
                                                             orderDto.Payment.Cvv,
                                                                            orderDto.Payment.PaymentMethod
                                                                                           );

            var newOrder = Order.Create(
                    Guid.NewGuid(),
                    orderDto.CustomerId,
                    $"{orderDto.OrderName}_{new Random().Next()}",
                    shippingAddress,
                    billingAddress,
                    paymnet
                );

            foreach (var item in orderDto.Items)
            {
                newOrder.Add(item.ProductId, item.Quantity, item.Price);
            }

            return newOrder;
        }
    }
}
