using Xunit;
using ProductCatalog.Application.Services;
using ProductCatalog.Tests.Mocks;

namespace ProductCatalog.Tests.UnitTests
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task CreateCategory_ShouldReturnCategoryId()
        {
            var uow = new FakeUnitOfWork();
            var service = new CategoryService(uow);

            var id = await service.CreateCategoryAsync("Electronics");

            Assert.NotEqual(Guid.Empty, id);
        }
    }
}
