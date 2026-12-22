using CCSystemStatus;
using CCSystemStatus.Extensions;

namespace CCFluentBlazor.Public.UI.Extensions
{
    public static class CCSystemStatusExtensions
    {
        public static void AddCCSystemStatus(this WebApplicationBuilder builder)
        {
            // The API aggregates subsystem status. Never check the API's /status here.
            builder.Services.AddScoped<DependencyChecker>();
        }

        public static WebApplication MapCCSystemStatusEndpoint(this WebApplication app)
            => app.MapSystemStatusEndpoint();
    }
}
