using Shared.Data.Seed;

namespace Catalog.Data.Seeder
{
    public class CatalogDataSeeder(CatalogDBContext dbContext) 
        : IDataSeeder
    {
        public async Task SeedAsync()
        {
            if (!await dbContext.Products.AnyAsync())
            {
                dbContext.Products.AddRange(InitialData.Products);
               await dbContext.SaveChangesAsync();
            }
        }
    }
}
