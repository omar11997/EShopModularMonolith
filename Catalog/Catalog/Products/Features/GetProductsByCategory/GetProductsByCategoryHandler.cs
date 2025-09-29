
namespace Catalog.Products.Features.GetProductsByCategory
{
    public record GetProductsByCategoryQuery(string Category) : IQuery<GetProductsByCategoryResult>;

    public record GetProductsByCategoryResult(IEnumerable<ProductDto> Products);
    internal class GetProductsByCategoryHandler(CatalogDBContext dBContext)
        : IQueryHandler<GetProductsByCategoryQuery, GetProductsByCategoryResult>
    {
        public async Task<GetProductsByCategoryResult> Handle(GetProductsByCategoryQuery request, CancellationToken cancellationToken)
        {
            var products =await dBContext.Products
                .AsNoTracking()
                .Where(p => p.Category.Contains(request.Category))
                .ToListAsync(cancellationToken);

            var productDtos = products.Adapt<List<ProductDto>>();

            return new GetProductsByCategoryResult(productDtos);
        }
    }
}
