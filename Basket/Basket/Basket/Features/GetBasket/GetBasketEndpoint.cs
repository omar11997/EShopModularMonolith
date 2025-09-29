using Basket.Basket.Features.CreateBasket;

namespace Basket.Basket.Features.GetBasket
{
    public record GetBasketResponse(ShoppingCartDto ShoppingCartDto);
    public class GetBasketEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/basket/{userName}", async (string userName, ISender sender) =>
            {
                var result  = await sender.Send(new GetBasketQuery(userName));

                var response = result.Adapt<GetBasketResponse>();

                return Results.Ok(response);
            })
              .Produces<GetBasketResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .WithName("Get Basket")
                .WithDescription("Get Basket by UserName")
                .RequireAuthorization();
        }
    }
}
