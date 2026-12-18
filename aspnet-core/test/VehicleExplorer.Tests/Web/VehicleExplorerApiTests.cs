using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VehicleExplorer.Application.Contracts.Makes.Dto;
using VehicleExplorer.Application.Contracts.Shared.Dto;
using VehicleExplorer.Application.Contracts.VehicleModels.Dto;
using VehicleExplorer.Infrastructure.ExternalServices.Vpic;
using VehicleExplorer.Tests.Fakes;
using VehicleExplorer.Web.Host;

namespace VehicleExplorer.Tests.Web
{
    /// <summary>
    /// Full HTTP pipeline (routing, validation, exception handling) with vPIC replaced by a fake.
    /// </summary>
    public class VehicleExplorerApiTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly FakeVpicApiClient _vpic = new();
        private readonly HttpClient _client;

        public VehicleExplorerApiTests(WebApplicationFactory<Program> factory)
        {
            _client = factory
                .WithWebHostBuilder(builder => builder.ConfigureServices(services =>
                {
                    services.RemoveAll<IVpicApiClient>();
                    services.AddSingleton<IVpicApiClient>(_vpic);
                }))
                .CreateClient();
        }

        [Fact]
        public async Task Get_makes_returns_matches()
        {
            var result = await _client.GetFromJsonAsync<ListResultDto<MakeDto>>("/api/makes?search=toy");

            Assert.Equal("TOYOTA", Assert.Single(result!.Items).Name);
        }

        [Fact]
        public async Task Get_models_returns_criteria_and_items()
        {
            var result = await _client.GetFromJsonAsync<VehicleModelsResultDto>("/api/makes/474/models?year=2015&vehicleType=Passenger%20Car");

            Assert.Equal(2, result!.Items.Count);
            Assert.Equal("Passenger Car", result.VehicleType);
        }

        [Theory]
        [InlineData("/api/makes")]                         // search is required
        [InlineData("/api/makes?search=a")]                // too short
        [InlineData("/api/makes?search=hon&maxResultCount=0")]
        [InlineData("/api/makes/474/models")]              // year is required
        [InlineData("/api/makes/474/models?year=1900")]    // domain rule
        [InlineData("/api/makes/0/vehicle-types")]         // domain rule
        public async Task Invalid_requests_return_400(string url)
        {
            var response = await _client.GetAsync(url);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        }

        [Fact]
        public async Task Vpic_outage_returns_502()
        {
            _vpic.IsDown = true;

            var response = await _client.GetAsync("/api/makes/448/vehicle-types");

            Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        }

        [Fact]
        public async Task Health_endpoint_is_up()
        {
            var response = await _client.GetAsync("/health");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
