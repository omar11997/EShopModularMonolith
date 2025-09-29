namespace Basket.Basket.Features.CheckoutBasket
{
    public record CheckoutBasketRequest(BasketCheckoutDto CheckoutDto);
    public record CheckoutBasketResponse(bool IsSuccess);

    public class CheckoutBasketEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/basket/checkout", async (CheckoutBasketRequest request, ISender sender) =>
            {
                var command = request.Adapt<CheckoutBasketCommand>();

                var result = await sender.Send(command);

                return Results.Ok(new CheckoutBasketResponse(result.IsSuccess));
            })
              .WithName("Checkout Basket")
              .Produces<CheckoutBasketResponse>(StatusCodes.Status200OK)
              .ProducesProblem(StatusCodes.Status400BadRequest)
              .WithDescription("Checkout Basket")
              .RequireAuthorization();

        }
    }
}
