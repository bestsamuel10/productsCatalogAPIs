using Xunit;
using ProductCatalog.Application.Services;
using ProductCatalog.Tests.Mocks;

namespace ProductCatalog.Tests.UnitTests
{
    public class OrderServiceTests
    {
        [Fact]
        public async Task PlaceOrder_ShouldReturnOrderId()
        {
            var uow = new FakeUnitOfWork();
            var service = new OrderService(uow);

            var items = new List<(Guid, int, decimal, string)>
            {
                (Guid.NewGuid(), 2, 500, "USD")
            };

            var id = await service.PlaceOrderAsync("John Doe", items);

            Assert.NotEqual(Guid.Empty, id);
        }
    }
}
