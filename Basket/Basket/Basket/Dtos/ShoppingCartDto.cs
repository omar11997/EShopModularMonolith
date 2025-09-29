using System.Security.Cryptography.X509Certificates;

namespace Basket.Basket.Dtos
{
    public record ShoppingCartDto(Guid Id,
        string UserName,
        List<ShoppingCartItemDto> Items
        );

}
