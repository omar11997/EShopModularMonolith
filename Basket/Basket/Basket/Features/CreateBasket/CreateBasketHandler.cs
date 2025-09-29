



namespace Basket.Basket.Features.CreateBasket
{
    public record CreateBasketCommand(ShoppingCartDto ShoppingCart) : ICommand<CreateBasketResult>;

    public record CreateBasketResult(Guid NewBasketId);

    public class CreateBasketCommandValidator : AbstractValidator<CreateBasketCommand>
    {
        public CreateBasketCommandValidator()
        {
            RuleFor(b => b.ShoppingCart.UserName).NotEmpty().WithMessage("Username is required.");
        }
    }

    internal class CreateBasketHandler(IBasketRepository repository) 
        : ICommandHandler<CreateBasketCommand, CreateBasketResult>
    {
        public async Task<CreateBasketResult> Handle(CreateBasketCommand request, CancellationToken cancellationToken)
        {
            var newBasket = CreateNewBasket(request.ShoppingCart);

            await repository.CreateBasket(newBasket,cancellationToken);

            return new CreateBasketResult(newBasket.Id);
        }
        private ShoppingCart CreateNewBasket(ShoppingCartDto shoppingCartDto)
        {
            var newBasket = ShoppingCart.Create(Guid.NewGuid(), shoppingCartDto.UserName);

            foreach (var item in shoppingCartDto.Items)
            {
                newBasket.AddItem(item.ProductId, item.Color, item.ProductName, item.Quantity, item.Price);
            }

            return newBasket;
        }
    }
    
}
