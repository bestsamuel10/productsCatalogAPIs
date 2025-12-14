using Xunit;
using ProductCatalog.Application.Services;
using ProductCatalog.Tests.Mocks;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Tests.UnitTests
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task CreateProduct_ShouldReturnNewProductId()
        {
            var uow = new FakeUnitOfWork();
            var service = new ProductService(uow);

            var id = await service.CreateProductAsync("Laptop", "SKU12345", 1200, "USD", Guid.NewGuid());

            Assert.NotEqual(Guid.Empty, id);
        }
    }
}
