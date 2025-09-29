using Shared.Messaging.Events;
using System.Text.Json;

namespace Basket.Basket.Features.CheckoutBasket
{
    public record CheckoutBasketCommand(BasketCheckoutDto CheckoutDto): ICommand<CheckoutBasketResult>;

    public record CheckoutBasketResult(bool IsSuccess);
    public class CheckoutBasketHandler(BasketDbContext dbContext)
        : ICommandHandler<CheckoutBasketCommand, CheckoutBasketResult>
    {
        public async Task<CheckoutBasketResult> Handle(CheckoutBasketCommand command, CancellationToken cancellationToken)
        {
            /////////////////////////CheckoutBasket Without Outbox Pattern/////////////////////////
            // var basket = await repository.GetBasket(command.CheckoutDto.UserName, true, cancellationToken);

            // var checkoutEvent = command.CheckoutDto.Adapt<BasketCheckoutIntegrationEvent>();

            // checkoutEvent.TotalPrice = basket.TotalPrice;

            //await bus.Send(checkoutEvent,cancellationToken);

            // await repository.DeleteBasket(command.CheckoutDto.UserName, cancellationToken);

            // return new CheckoutBasketResult(true);


            ///////////////////////////CheckoutBasket With Outbox Pattern/////////////////////////
            
            using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var basket = await dbContext.ShoppingCarts
                    .Include(b => b.Items)
                    .SingleOrDefaultAsync(b => b.UserName == command.CheckoutDto.UserName,cancellationToken);

                if(basket is null)
                {
                    throw new BasketNotFoundException(command.CheckoutDto.UserName);
                }

                var eventMessage = command.CheckoutDto.Adapt<BasketCheckoutIntegrationEvent>();
                eventMessage.TotalPrice = basket.TotalPrice;

                var outboxMessage = new OutboxMessage
                {
                    Id = Guid.NewGuid(),
                    Type = typeof(BasketCheckoutIntegrationEvent).AssemblyQualifiedName!,
                    Content =JsonSerializer.Serialize(eventMessage),
                    OccurredOn = DateTime.UtcNow
                };

                dbContext.OutboxMessages.Add(outboxMessage);
                dbContext.ShoppingCarts.Remove(basket);

                await dbContext.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return new CheckoutBasketResult(true);   
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                return new CheckoutBasketResult(false);
            }

        }
    }
}
