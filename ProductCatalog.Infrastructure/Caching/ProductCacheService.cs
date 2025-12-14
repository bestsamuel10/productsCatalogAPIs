using Microsoft.Extensions.Caching.Memory;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Infrastructure.Caching
{
    public class ProductCacheService
    {
        private readonly IMemoryCache _cache;

        public ProductCacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Product? Get(Guid id) =>
            _cache.TryGetValue(id, out Product product) ? product : null;

        public void Set(Product product) =>
            _cache.Set(product.Id, product, TimeSpan.FromMinutes(10));
    }
}
