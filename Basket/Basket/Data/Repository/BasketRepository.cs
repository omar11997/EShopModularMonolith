namespace Basket.Data.Repository
{
    public class BasketRepository(BasketDbContext dbContext) : IBasketRepository
    {
        public async Task<ShoppingCart> CreateBasket(ShoppingCart shoppingCart, CancellationToken cancellationToken = default)
        {
            dbContext.ShoppingCarts.Add(shoppingCart);
            await dbContext.SaveChangesAsync(cancellationToken);

            return shoppingCart;
        }

        public async Task<bool> DeleteBasket(string userName, CancellationToken cancellationToken = default)
        {
            var basket = await dbContext.ShoppingCarts
                .SingleOrDefaultAsync(b => b.UserName == userName, cancellationToken);

            if(basket is null)
            {
                throw new BasketNotFoundException(userName);
                
            }

            dbContext.ShoppingCarts.Remove(basket);
            await dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<ShoppingCart> GetBasket(string userName, bool AsNoTracking, CancellationToken cancellationToken = default)
        {
            var query = dbContext.ShoppingCarts
                .Include(b => b.Items);

            if (AsNoTracking)
            {
                query.AsNoTracking();
            }

            var basket =await query.SingleOrDefaultAsync(b => b.UserName == userName, cancellationToken);

            return basket ?? throw new BasketNotFoundException(userName);
        }

        public async Task<int> SaveChangesAsync(string userName = null,CancellationToken cancellationToken = default)
        {
            return await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
