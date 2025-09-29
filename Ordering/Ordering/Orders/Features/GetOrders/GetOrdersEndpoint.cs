using Shared.Pagination;

namespace Ordering.Orders.Features.GetOrders
{
    public record GetOrdersResponse(PaginatedResult<OrderDto> orders);
    internal class GetOrdersEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/orders", async ([AsParameters]PaginatedRequest request, ISender sender) =>
            {
                var result = sender.Send(new GetOrdersQuery(request));

                var response = result.Adapt<GetOrdersResponse>();

                return Results.Ok(response);
            })
                .WithName("GetOrders")
                .Produces<GetOrdersResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .WithSummary("Get Orders")
                .WithDescription("Get Orders");
        }
    }
}
