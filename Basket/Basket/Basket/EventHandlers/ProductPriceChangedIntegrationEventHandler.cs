using Basket.Basket.Features.UpdateItemPriceInBasket;
using MassTransit;
using Microsoft.Extensions.Logging;
using Shared.Messaging.Events;

namespace Basket.Basket.EventHandlers
{
    public class ProductPriceChangedIntegrationEventHandler(ISender sender,ILogger<ProductPriceChangedIntegrationEventHandler> logger) 
        : IConsumer<ProductPriceChangedIntegrationEvent>
    {
        public async Task Consume(ConsumeContext<ProductPriceChangedIntegrationEvent> context)
        {
            logger.LogInformation("Integration Event Handled:{integrationEvent}", context.Message.GetType().Name);

            var command = new UpdateItemPriceInBasketCommand(context.Message.ProductId, context.Message.Price);

            var result =await sender.Send(command);

            if (!result.IsSuccess)
                logger.LogError("Failed to update price for product {productid}", context.Message.ProductId);

            logger.LogInformation("Products price changed Successfully");
        }
    }
}
