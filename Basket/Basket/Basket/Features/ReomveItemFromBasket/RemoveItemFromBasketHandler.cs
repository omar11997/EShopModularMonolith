namespace Basket.Basket.Features.ReomveItemFromBasket
{
    public record RemoveItemFromBasketCommand(string UserName,Guid ProductId) : ICommand<RemoveItemFromBasketResult>;
    public record RemoveItemFromBasketResult(Guid Id);

    public class RemoveItemFromBasketCommandValidator : AbstractValidator<RemoveItemFromBasketCommand>
    {
        public RemoveItemFromBasketCommandValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty()
                .WithMessage("User name is required.");

            RuleFor(s => s.ProductId).NotEmpty().WithMessage("Product Id is required.");
        }
    }
    internal class RemoveItemFromBasketHandler(IBasketRepository repository) 
        : ICommandHandler<RemoveItemFromBasketCommand, RemoveItemFromBasketResult>
    {
        public async Task<RemoveItemFromBasketResult> Handle(RemoveItemFromBasketCommand request, CancellationToken cancellationToken)
        {
            var shoppingCart = await repository.GetBasket(request.UserName, false, cancellationToken);  

            shoppingCart.RemoveItem(request.ProductId);

            await repository.SaveChangesAsync(request.UserName, cancellationToken);

            return new RemoveItemFromBasketResult(shoppingCart.Id);
        }
    }
}
