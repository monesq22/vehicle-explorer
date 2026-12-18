using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VehicleExplorer.Api.Contracts;
using VehicleExplorer.Api.Vpic;

namespace VehicleExplorer.Api.Tests;

public class MakesEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly FakeVpicClient _vpic = new();
    private readonly HttpClient _client;

    public MakesEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory
            .WithWebHostBuilder(b => b.ConfigureServices(services =>
            {
                services.RemoveAll<IVpicClient>();
                services.AddSingleton<IVpicClient>(_vpic);
            }))
            .CreateClient();
    }

    [Fact]
    public async Task Search_returns_matching_makes()
    {
        var makes = await _client.GetFromJsonAsync<List<MakeDto>>("/api/makes?search=toy");

        Assert.NotNull(makes);
        Assert.Equal("TOYOTA", Assert.Single(makes).Name);
    }

    [Fact]
    public async Task Models_returns_payload_for_valid_year()
    {
        var response = await _client.GetFromJsonAsync<ModelsResponse>("/api/makes/474/models?year=2015&vehicleType=car");

        Assert.NotNull(response);
        Assert.Equal(2, response.Count);
        Assert.Equal("car", response.VehicleType);
    }

    [Theory]
    [InlineData("/api/makes/474/models")]
    [InlineData("/api/makes/474/models?year=1900")]
    [InlineData("/api/makes/474/models?year=3000")]
    [InlineData("/api/makes?limit=0")]
    public async Task Invalid_input_returns_400(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Upstream_failure_returns_502_problem_details()
    {
        _vpic.Fail = true;

        var response = await _client.GetAsync("/api/makes/448/vehicle-types");

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Health_endpoint_is_up()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
