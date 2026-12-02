using System.Net;
using RetailHub.IntegrationTests.Infrastructure;

namespace RetailHub.IntegrationTests.Products;

public class ProductApiTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ShouldReturn200()
    {
        var response = await _client.GetAsync("/api/Product");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_WithInvalidId_ShouldReturn404()
    {
        var response = await _client.GetAsync(
            "/api/Product/999999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}