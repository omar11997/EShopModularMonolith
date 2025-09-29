
namespace Basket.Basket.Features.DeleteBasket
{
    public record DeleteBasketCommand(string UserName) : ICommand<DeleteBasketResult>; 
    public record DeleteBasketResult(bool IsSuccess);
    internal class DeleteBasketHnadler(IBasketRepository repository)
        : ICommandHandler<DeleteBasketCommand, DeleteBasketResult>
    {
        public async Task<DeleteBasketResult> Handle(DeleteBasketCommand request, CancellationToken cancellationToken)
        {
           await repository.DeleteBasket(request.UserName);

            return new DeleteBasketResult(true);
        }
    }
}
