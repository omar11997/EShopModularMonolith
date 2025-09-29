
using Ordering.Data;
using Ordering.Orders.Exceptions;

namespace Ordering.Orders.Features.DeleteOrder
{
    public record DeleteOrderCommand(Guid OrderId): ICommand<DeleteOrderResult>;
    public record DeleteOrderResult(bool IsSuccess);

    internal class DeleteOrderHandler(OrderDbContext dbContext) : ICommandHandler<DeleteOrderCommand, DeleteOrderResult>
    {
        public async Task<DeleteOrderResult> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await dbContext.Orders.FindAsync(request.OrderId, cancellationToken);
            if (order == null)
            {
                throw new OrderNotFoundException(request.OrderId);
            }
            dbContext.Orders.Remove(order);
           await dbContext.SaveChangesAsync();
            return new DeleteOrderResult(true);
        }
    }
}
