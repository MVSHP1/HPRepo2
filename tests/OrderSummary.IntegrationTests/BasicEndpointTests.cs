using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace OrderSummary.IntegrationTests;

public class BasicEndpointTests : IClassFixture<WebApplicationFactory<OrderSummary.Api.Program>>
{
    private readonly WebApplicationFactory<OrderSummary.Api.Program> _factory;

    public BasicEndpointTests(WebApplicationFactory<OrderSummary.Api.Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}