
namespace Catalog.Products.Features.GetProductById
{
    ///public record GetProductByIdQuery(Guid Id) : IQuery<GetProductByIdResult>;

    //public record GetProductByIdResult(ProductDto Product);
    internal class GetProductByIdHandler(CatalogDBContext dBContext)
        : IQueryHandler<GetProductByIdQuery, GetProductByIdResult>
    {
        public async Task<GetProductByIdResult> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await dBContext.Products
                .AsNoTracking()
                .SingleOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

            if (product == null)
            {
                throw new ProductNotFound(request.Id);
            }

            var productDto = product.Adapt<ProductDto>();

            return new GetProductByIdResult(productDto);

        }
    }
}
