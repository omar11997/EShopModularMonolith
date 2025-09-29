using Shared.Exceptions;

namespace Catalog.Products.Exceptions
{
    internal class ProductNotFound : NotFoundException
    {
        public ProductNotFound(Guid id) : base($"Product  {id} was Not Found")
        {
        }
    }
}
