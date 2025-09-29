
using Catalog.Products.Exceptions;
using Catalog.Products.Features.CreateProduct;

namespace Catalog.Products.Features.UpdateProduct
{
    public record UpdateProduct(ProductDto Product) : ICommand<UpdateProductResult>;

    public record UpdateProductResult(bool IsSucess);

    public class UpdateProductCommandValidator : AbstractValidator<UpdateProduct>
    {
        public UpdateProductCommandValidator()
        {
            RuleFor(x => x.Product.Id).NotEmpty().WithMessage("Product Id is required.");
            RuleFor(x => x.Product.Name).NotEmpty().WithMessage("Product name is required.");
            RuleFor(x => x.Product.Price).GreaterThan(0).WithMessage("Product price must be greater than zero.");
        }
    }

    internal class UpdateProductHandler(CatalogDBContext dBContext)
        : ICommandHandler<UpdateProduct, UpdateProductResult>
    {
        public async Task<UpdateProductResult> Handle(UpdateProduct command, CancellationToken cancellationToken)
        {
            var product = await dBContext.Products
                            .FindAsync(command.Product.Id, cancellationToken);

            if (product is null)
                throw new ProductNotFound(command.Product.Id);

            UpdateProductWithNewData(product, command.Product);

            dBContext.Products.Update(product);
            await dBContext.SaveChangesAsync(cancellationToken);

            return new UpdateProductResult(IsSucess: true);
        }
        private void UpdateProductWithNewData(Product product, ProductDto productDto)
        {
            product.Update(productDto.Name, productDto.Category, productDto.Description, productDto.ImageUrl, productDto.Price);
        }
    }
}
