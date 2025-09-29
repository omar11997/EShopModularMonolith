
namespace Catalog.Products.Features.CreateProduct
{
    public record CreateProductCommand(ProductDto Product)
        : ICommand<CreateProductResult>;
    public record CreateProductResult(Guid Id);

    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Product.Name).NotEmpty().WithMessage("Product name is required.");
            RuleFor(x => x.Product.Category).NotEmpty().WithMessage("Product category is required.");
            RuleFor(x => x.Product.Description).NotEmpty().WithMessage("Product description is required.");
            RuleFor(x => x.Product.ImageUrl).NotEmpty().WithMessage("Product image URL is required.");
            RuleFor(x => x.Product.Price).GreaterThan(0).WithMessage("Product price must be greater than zero.");
        }
    }   
    internal class CreateProductHandler
        (CatalogDBContext dbContext)
        : ICommandHandler<CreateProductCommand, CreateProductResult>
    {
        public async Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {
            var product = CreateProduct(command.Product);
            dbContext.Products.Add(product);
            await dbContext.SaveChangesAsync(cancellationToken);

            return new CreateProductResult(product.Id);
        }
        private Product CreateProduct(ProductDto productDto)
        {
            var product = Product.Create(
                               Guid.NewGuid(),
                               productDto.Name,
                               productDto.Category,
                               productDto.Description,
                               productDto.ImageUrl,
                               productDto.Price
                                 );
            return product;
        }
    }
}
