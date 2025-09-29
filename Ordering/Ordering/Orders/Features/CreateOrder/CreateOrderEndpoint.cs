

namespace Ordering.Orders.Features.CreateOrder
{
    public record CreateOrderRequest(OrderDto OrderDto);
    public record CreateOrderResponse(Guid OrderId);
    internal class CreateOrderEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/orders", async (CreateOrderRequest request, ISender sender) =>
            {
                var command = request.Adapt<CreateOrderCommand>();

                var result = await sender.Send(command);

                var respose = result.Adapt<CreateOrderResponse>();

                return Results.Created($"/orders/{respose.OrderId}", respose);
            })
              .WithName("CreateOrder")
              .Produces<CreateOrderResponse>(StatusCodes.Status201Created)
              .ProducesProblem(StatusCodes.Status400BadRequest)
              .WithSummary("Created Order")
              .WithDescription("Created Order");


        }
    }
}
