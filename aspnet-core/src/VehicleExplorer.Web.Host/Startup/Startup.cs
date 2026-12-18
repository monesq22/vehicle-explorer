using VehicleExplorer.Application;
using VehicleExplorer.Infrastructure;
using VehicleExplorer.Web.Host.ExceptionHandling;

namespace VehicleExplorer.Web.Host.Startup
{
    public class Startup
    {
        private const string DefaultCorsPolicyName = "localhost";

        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public Startup(IConfiguration configuration, IWebHostEnvironment hostingEnvironment)
        {
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddProblemDetails();
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddHealthChecks();

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            // Only used when the Angular dev server calls the API directly.
            // In Docker, nginx serves the UI and proxies /api, so the browser sees one origin.
            services.AddCors(options => options.AddPolicy(DefaultCorsPolicyName, policy => policy
                .WithOrigins(_configuration.GetSection("App:CorsOrigins").Get<string[]>() ?? Array.Empty<string>())
                .AllowAnyHeader()
                .WithMethods("GET")));

            // Layers register themselves, the host just wires the modules together.
            services.AddVehicleExplorerApplication();
            services.AddVehicleExplorerInfrastructure(_configuration);
        }

        public void Configure(IApplicationBuilder app)
        {
            app.UseExceptionHandler();
            app.UseStatusCodePages();

            if (_hostingEnvironment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseRouting();
            app.UseCors(DefaultCorsPolicyName);

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHealthChecks("/health");
            });
        }
    }
}
