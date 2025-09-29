using Catalog.Products.Events;

namespace Catalog.Products.Models
{
    public class Product : Aggregate<Guid>
    {
        public string Name { get; private set; } = default!;
        public List<string> Category { get; private set; } = new();
        public string Description { get; private set; } = default!;

        public string? ImageUrl { get; private set; } = default!;
        public decimal Price { get; private set; }


        public static Product Create(Guid id, string name, List<string> category, string description, string iamgeUrl, decimal price)
        {
            ArgumentNullException.ThrowIfNullOrEmpty(name);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

            var produce = new Product
            {
                Id = id,
                Name = name,
                Category = category,
                Description = description,
                ImageUrl = iamgeUrl,
                Price = price
            };
            ////raise the created event
            produce.AddDomainEvent(new ProductCreatedEvent(produce));
            return produce;
        }
        public void Update(string name, List<string> category, string description, string iamgeUrl, decimal price)
        {
            ArgumentNullException.ThrowIfNullOrEmpty(name);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

            Name = name;
            Category = category;
            Description = description;
            ImageUrl = iamgeUrl;
            

            ////to do : invoke price changed event 
            ///raise the upadate price event 
            if(Price != price)
            {
                Price = price;
                AddDomainEvent(new ProductPriceChangedEvent(this));
            }
        }
    }
}
