
namespace Basket.Basket.Features.UpdateItemPriceInBasket;

public record UpdateItemPriceInBasketCommand(Guid ProductId,decimal Price) : ICommand<UpdateItemPriceInBasketResult>;

public record UpdateItemPriceInBasketResult(bool IsSuccess);

internal class UpdateItemPriceInBasketCommandHandler(BasketDbContext dbContext) 
    : ICommandHandler<UpdateItemPriceInBasketCommand, UpdateItemPriceInBasketResult>
{
    public async Task<UpdateItemPriceInBasketResult> Handle(UpdateItemPriceInBasketCommand request, CancellationToken cancellationToken)
    {
        var itemsToUpdate =await dbContext.ShoppingCartItems
            .Where(item => item.ProductId == request.ProductId)
            .ToListAsync(cancellationToken);

        if (!itemsToUpdate.Any())
            return new UpdateItemPriceInBasketResult(false);

        foreach (var item in itemsToUpdate)
        {
            item.UpdatePrice(request.Price);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return new UpdateItemPriceInBasketResult(true);

    }
}
