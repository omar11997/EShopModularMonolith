namespace Basket.Basket.Features.ReomveItemFromBasket
{
    public record RemoveItemFromBasketResponse(Guid Id);
    public class RemoveItemFromBasketEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/basket/{userName}/Items/{ItemId}", async (string userName, Guid itemId, ISender sender) =>
            {
                var command = new RemoveItemFromBasketCommand(userName, itemId);

                var result = await sender.Send(command);

                var response = result.Adapt<RemoveItemFromBasketResponse>();

                return Results.Ok(response);
            })
                .Produces(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .WithDescription("Remove item from basket")
                .WithName("Remove item from basket")
                .RequireAuthorization();
        }
    }
}
