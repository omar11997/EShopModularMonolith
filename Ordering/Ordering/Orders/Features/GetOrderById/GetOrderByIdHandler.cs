using Mapster;
using Microsoft.EntityFrameworkCore;
using Ordering.Data;
using Ordering.Orders.Exceptions;
using Ordering.Orders.Models;

namespace Ordering.Orders.Features.GetOrderById
{
    public record GetOrderById(Guid OrderId): IQuery<GetOrderByIdResult>;

    public record GetOrderByIdResult(OrderDto Order);

    internal class GetOrderByIdHandler(OrderDbContext dbContext) : IQueryHandler<GetOrderById, GetOrderByIdResult>
    {
        public async Task<GetOrderByIdResult> Handle(GetOrderById request, CancellationToken cancellationToken)
        {
            var order = await dbContext.Orders
                                .AsNoTracking()
                                .Include(x => x.Item)
                                .SingleOrDefaultAsync(o => o.Id ==  request.OrderId, cancellationToken);

            if(order is null)
            {
                throw new OrderNotFoundException(request.OrderId);
            }

            var orderDto = order.Adapt<OrderDto>();

            return new GetOrderByIdResult(orderDto);
        }
       
    }
}
