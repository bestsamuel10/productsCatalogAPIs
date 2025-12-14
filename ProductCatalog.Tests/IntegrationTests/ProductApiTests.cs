using System.Net.Http.Json;
using Xunit;
using Production_Grade_C_Web_API.DTOs;

namespace ProductCatalog.Tests.IntegrationTests
{
    public class ProductApiTests : IClassFixture<ApiTestFixture>
    {
        private readonly HttpClient _client;

        public ProductApiTests(ApiTestFixture fixture)
        {
            _client = fixture.Client;
        }

        [Fact]
        public async Task PostProduct_ShouldReturnProductId()
        {
            var dto = new ProductDto
            {
                Name = "Phone",
                SkuCode = "SKU98765",
                Price = 800,
                Currency = "USD",
                CategoryId = Guid.NewGuid()
            };

            var response = await _client.PostAsJsonAsync("/api/products", dto);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<dynamic>();
            Assert.NotNull(result.ProductId);
        }
    }
}
