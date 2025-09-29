namespace Catalog.Data.Seeder
{
    public static class InitialData
    {
        public static IEnumerable<Product> Products =>
            new List<Product>
            {
                Product.Create(Guid.NewGuid(),"IPhone X",["Category1"],"longDescription","Image File",400),
                Product.Create(Guid.NewGuid(),"Sumsing 10",["Category1"],"longDescription","Image File",500),
                Product.Create(Guid.NewGuid(),"Huawie plus",["Category2"],"longDescription","Image File",650),
                Product.Create(Guid.NewGuid(),"Xaiomi Mi",["Category2"],"longDescription","Image File",350)
            };
    }
}
