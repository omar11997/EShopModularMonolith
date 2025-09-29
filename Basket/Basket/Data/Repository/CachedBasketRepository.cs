using Basket.Data.JsonConverter;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Basket.Data.Repository
{
    public class CachedBasketRepository(IBasketRepository repository,IDistributedCache cache) 
        : IBasketRepository
    {
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions { 
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters ={ new ShoppingCartConverter(), new ShoppingCartItemConverter() }
        };

        public async Task<ShoppingCart> GetBasket(string userName, bool AsNoTracking = true, CancellationToken cancellationToken = default)
        {
            if (!AsNoTracking)
            {
                return await repository.GetBasket(userName, false, cancellationToken);
            }
            var cachedBasket = cache.GetString(userName);

            if(!string.IsNullOrEmpty(cachedBasket))
                return JsonSerializer.Deserialize<ShoppingCart>(cachedBasket, _options)!;

            var basket =  await repository.GetBasket(userName, AsNoTracking, cancellationToken);

            await cache.SetStringAsync(basket.UserName, JsonSerializer.Serialize(basket, _options), cancellationToken);

            return basket;
        }

        public async Task<ShoppingCart> CreateBasket(ShoppingCart shoppingCart, CancellationToken cancellationToken = default)
        {
            await repository.CreateBasket(shoppingCart, cancellationToken);

            await cache.SetStringAsync(shoppingCart.UserName, JsonSerializer.Serialize(shoppingCart, _options), cancellationToken);

            return shoppingCart;
        }

        public async Task<bool> DeleteBasket(string userName, CancellationToken cancellationToken = default)
        {
            await repository.DeleteBasket(userName, cancellationToken);

            await cache.RemoveAsync(userName, cancellationToken);

            return true;
        }
        public async Task<int> SaveChangesAsync(string? userName = null,CancellationToken cancellationToken = default)
        {
            var result =   await repository.SaveChangesAsync(userName, cancellationToken);

            /////remove data from cache to make the cached data async with the real db
            if (!string.IsNullOrEmpty(userName))
            {
                await cache.RemoveAsync(userName, cancellationToken);
            }

            return result;
        }
    }
}
