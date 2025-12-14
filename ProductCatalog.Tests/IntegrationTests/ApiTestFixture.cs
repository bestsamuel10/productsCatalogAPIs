using System.Net.Http;
using Xunit;

namespace ProductCatalog.Tests.IntegrationTests
{
    public class ApiTestFixture : IClassFixture<TestWebApplicationFactory<Program>>
    {
        public HttpClient Client { get; }

        public ApiTestFixture(TestWebApplicationFactory<Program> factory)
        {
            Client = factory.CreateClient();
        }
    }
}