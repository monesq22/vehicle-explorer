using Microsoft.Extensions.Options;
using VehicleExplorer.Api.Infrastructure;
using VehicleExplorer.Api.Services;
using VehicleExplorer.Api.Vpic;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<VpicExceptionHandler>();
builder.Services.AddHealthChecks();
builder.Services.AddMemoryCache();

builder.Services.Configure<VpicOptions>(builder.Configuration.GetSection(VpicOptions.SectionName));

builder.Services
    .AddHttpClient<IVpicClient, VpicClient>((sp, client) =>
    {
        var options = sp.GetRequiredService<IOptions<VpicOptions>>().Value;
        client.BaseAddress = new Uri(options.BaseUrl);
    })
    .AddStandardResilienceHandler(resilience =>
    {
        // getallmakes returns ~12k rows and vPIC can be slow, so allow more than the 10s default per attempt.
        resilience.AttemptTimeout.Timeout = TimeSpan.FromSeconds(20);
        resilience.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(60);
        resilience.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(60);
    });

builder.Services.AddScoped<IVehicleCatalogService, VehicleCatalogService>();

// Only needed if the Angular dev server calls the API directly; in Docker nginx proxies /api (same origin).
const string DevCors = "dev";
builder.Services.AddCors(o => o.AddPolicy(DevCors, p => p
    .WithOrigins("http://localhost:4200")
    .AllowAnyHeader()
    .WithMethods("GET")));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors(DevCors);
}

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

// Lets the integration tests use WebApplicationFactory<Program>.
public partial class Program;
