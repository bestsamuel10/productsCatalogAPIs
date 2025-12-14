using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using ProductCatalog.Api.DTOs; // ✅ corrected namespace

namespace ProductCatalog.Tests.IntegrationTests
{
    public class OrderApiTests : IClassFixture<ApiTestFixture>
    {
        private readonly HttpClient _client;

        public OrderApiTests(ApiTestFixture fixture)
        {
            _client = fixture.Client;
        }

        [Fact]
        public async Task GetOrders_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/api/v1/orders");
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task CreateOrder_ReturnsCreated()
        {
            var order = new OrderCreateDto
            {
                CustomerId = Guid.NewGuid(),
                ProductIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() }
            };

            var response = await _client.PostAsJsonAsync("/api/v1/orders", order);
            response.EnsureSuccessStatusCode();
        }
    }
}
