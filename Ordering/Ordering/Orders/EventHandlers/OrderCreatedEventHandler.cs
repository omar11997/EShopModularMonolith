using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Orders.Events;

namespace Ordering.Orders.EventHandlers
{
    internal class OrderCreatedEventHandler(ILogger<OrderCreatedEventHandler> logger) : INotificationHandler<OrderCreatedEvent>
    {
        public Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
        {
            logger.LogInformation("Domain Event Handled {DomainEvent}", notification.GetType().Name);

            return Task.CompletedTask;
        }
    }
}
