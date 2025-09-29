namespace Basket.Basket.Dtos
{
    public  record ShoppingCartItemDto(
        Guid ShoppingCartId,
        Guid ProductId,
        string ProductName,
        int Quantity,
        string Color,
        decimal Price
        );
}
