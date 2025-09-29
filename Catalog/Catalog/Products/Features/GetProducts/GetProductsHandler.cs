using Shared.Pagination;

namespace Catalog.Products.Features.GetProducts
{
    public record GetProductsQuery(PaginatedRequest PaginatedRequest) : IQuery<GetProductsResult>;

    public record GetProductsResult(PaginatedResult<ProductDto> Products);
    internal class GetProductsHandler(CatalogDBContext dBContext)
        : IQueryHandler<GetProductsQuery, GetProductsResult>
    {
        public async Task<GetProductsResult> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var pageIndex = request.PaginatedRequest.PageIndex;
            var pageSize = request.PaginatedRequest.PageSize;

            var totalCount = await dBContext.Products
                .AsNoTracking()
                .CountAsync(cancellationToken);

           
            var products = await dBContext.Products
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var productsDto = products.Adapt<List<ProductDto>>();

            return new GetProductsResult(new PaginatedResult<ProductDto>(
                pageIndex,
                pageSize,
                totalCount,
                productsDto
                ));
        }
    }
}
