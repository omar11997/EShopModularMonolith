using MassTransit;
using Microsoft.Extensions.Logging;
using Ordering.Orders.Features.CreateOrder;
using Shared.Messaging.Events;

namespace Ordering.Orders.EventHandlers
{
    public class BasketCheckoutIntegrationEventHandler(ISender sender, ILogger<BasketCheckoutIntegrationEventHandler> logger) 
        : IConsumer<BasketCheckoutIntegrationEvent>
    {
        public async Task Consume(ConsumeContext<BasketCheckoutIntegrationEvent> context)
        {
            logger.LogInformation("Integration Event Handled {event}", context.Message.GetType().Name);

            ///create new order to start new order process
            var createOrderCommand = MapToCreateEventCommand(context.Message);
            await sender.Send(createOrderCommand);
        }

        private CreateOrderCommand MapToCreateEventCommand(BasketCheckoutIntegrationEvent message)
        {
            var addressDto = new AddressDto(message.FirstName, message.LastName, message.EmailAddress,
                               message.AddressLine, message.Country, message.State, message.ZipCode);

            var paymentDto = new PaymentDto(message.CardNumber,message.CardName, message.Expiration, message.Cvv, message.PaymentMethod);

            var orderId = Guid.NewGuid();
            var orderDto = new OrderDto(
               orderId,
                message.CustomerId,
                message.UserName,
                addressDto,
                addressDto,
                paymentDto,
                [
                    new OrderItemDto(orderId ,Guid.Parse("CD7ABCD5-3636-4F1D-8084-72D25D775D32"), 1, 2),
                    new OrderItemDto(orderId ,Guid.Parse("CD7ABCD5-3636-4F1D-8084-72D25D775D53"), 1, 4)
                    ]
                );

            return new CreateOrderCommand(orderDto);
        }
    }
}
