
using Catalog.Products.Exceptions;

namespace Catalog.Products.Features.DeleteProduct
{
    public record DeleteProductCommand(Guid Id) : ICommand<DeleteProductResutl>;

    public record DeleteProductResutl(bool IsDeleted);

    public class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
    {
        public DeleteProductCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Product Id is required.");
        }
    }
    internal class DeleteProductHandler(CatalogDBContext dBContext)
        : ICommandHandler<DeleteProductCommand, DeleteProductResutl>
    {
        public async Task<DeleteProductResutl> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await dBContext.Products
                .FindAsync(request.Id,cancellationToken);

            if (product is null)
                throw new ProductNotFound(request.Id);

            dBContext.Products.Remove(product);

            await dBContext.SaveChangesAsync(cancellationToken);

            return new DeleteProductResutl(true);
        }
    }
}
