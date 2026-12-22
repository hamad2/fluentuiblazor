using CCFluentBlazor.Api.DependencyChecks;
using CCSystemStatus;
using CCSystemStatus.Extensions;

namespace CCFluentBlazor.Api.Extensions
{
    public static class CCSystemStatusExtensions
    {
        public static void AddCCSystemStatus(this WebApplicationBuilder builder)
        {
            var connectionString = builder.Configuration["KSM:CHANGE_ME_CONNECTION_STRING"];
            var timeoutSeconds = builder.Configuration.GetValue("SystemStatus:DependencyTimeoutSeconds", 30);
            if (timeoutSeconds <= 0)
            {
                throw new InvalidOperationException("SystemStatus:DependencyTimeoutSeconds must be positive.");
            }

            builder.Services.AddScoped<DatabaseDependencyCheck>(serviceProvider =>
                new DatabaseDependencyCheck(
                    connectionString,
                    timeoutSeconds,
                    serviceProvider.GetRequiredService<ILogger<DatabaseDependencyCheck>>()));

            builder.Services.AddScoped<DependencyChecker>(serviceProvider =>
            {
                var dependencyChecker = new DependencyChecker();
                dependencyChecker.RegisterDependency(
                    serviceProvider.GetRequiredService<DatabaseDependencyCheck>());
                // Register additional application dependency checks here.
                return dependencyChecker;
            });
        }

        public static WebApplication MapCCSystemStatusEndpoint(this WebApplication app)
        {
            // The CCSystemStatus package maps /status with AllowAnonymous metadata.
            return app.MapSystemStatusEndpoint();
        }
    }
}
