using Mapster;
using Microsoft.EntityFrameworkCore;
using Ordering.Data;
using Shared.Pagination;

namespace Ordering.Orders.Features.GetOrders
{
    public record GetOrdersQuery(PaginatedRequest PaginatedRequest):IQuery<GetOrdersResult>;
    public record GetOrdersResult(PaginatedResult<OrderDto> Orders);
    internal class GetOrdersHandler(OrderDbContext dbContext) : IQueryHandler<GetOrdersQuery, GetOrdersResult>
    {
        public async Task<GetOrdersResult> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
        {
            var pageIndex = request.PaginatedRequest.PageIndex;
            var pageSize = request.PaginatedRequest.PageSize;

            var totalCount =await dbContext.Orders.LongCountAsync(cancellationToken);

            var orders = await dbContext.Orders
                        .AsNoTracking()
                                .Include(x => x.Item)
                                .Skip(pageIndex * pageSize)
                                .Take(pageSize)
                                .ToListAsync(cancellationToken);

            var orderDtos = orders.Adapt<List<OrderDto>>();


            return new GetOrdersResult(new PaginatedResult<OrderDto>(pageIndex, pageSize, totalCount, orderDtos));
        }
    }
}
