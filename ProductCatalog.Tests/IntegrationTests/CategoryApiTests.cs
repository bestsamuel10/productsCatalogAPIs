using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using ProductCatalog.Api.DTOs;

namespace ProductCatalog.Tests.IntegrationTests
{
    public class CategoryApiTests : IClassFixture<ApiTestFixture>
    {
        private readonly HttpClient _client;

        public CategoryApiTests(ApiTestFixture fixture)
        {
            _client = fixture.Client;
        }

        [Fact]
        public async Task GetCategories_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/api/v1/categories");
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task CreateCategory_ReturnsCreated()
        {
            var category = new CategoryCreateDto
            {
                Name = "Electronics"
            };

            var response = await _client.PostAsJsonAsync("/api/v1/categories", category);
            response.EnsureSuccessStatusCode();
        }
    }
}



