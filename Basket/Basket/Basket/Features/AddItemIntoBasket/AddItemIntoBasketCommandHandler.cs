
using Catalog.Contracts.Products.Features.GetProductById;

namespace Basket.Basket.Features.AddItemIntoBasket
{
    public record AddItemIntoBasketCommand(string UserName, ShoppingCartItemDto ShoppingCartItem) : ICommand<AddItemIntoBasketResult>;

    public record AddItemIntoBasketResult(Guid Id);

    public class AddItemIntoBasketCommandValidator : AbstractValidator<AddItemIntoBasketCommand> 
    { 
        public AddItemIntoBasketCommandValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty()
                .WithMessage("User name is required.");

            RuleFor(s => s.ShoppingCartItem.ProductId).NotEmpty().WithMessage("Product Id is required.");
            RuleFor(s => s.ShoppingCartItem.Quantity).GreaterThan(0).WithMessage("Quantity Id is required.");
        }



    }
    internal class AddItemIntoBasketCommandHandler(IBasketRepository repository,ISender sender) 
        : ICommandHandler<AddItemIntoBasketCommand, AddItemIntoBasketResult>
    {
        public async Task<AddItemIntoBasketResult> Handle(AddItemIntoBasketCommand request, CancellationToken cancellationToken)
        {
            var basket = await repository.GetBasket(request.UserName, false, cancellationToken);

            ///make sync communication with catalog module to prevent adding non-existing product & get the last updated product name and price
            var product = await sender.Send(new GetProductByIdQuery(request.ShoppingCartItem.ProductId));

            basket.AddItem(request.ShoppingCartItem.ProductId,
                request.ShoppingCartItem.Color,
                product.Product.Name,
                request.ShoppingCartItem.Quantity,
                product.Product.Price
                );

            await repository.SaveChangesAsync(request.UserName, cancellationToken);

            return new AddItemIntoBasketResult(basket.Id);
        }
    }
}
