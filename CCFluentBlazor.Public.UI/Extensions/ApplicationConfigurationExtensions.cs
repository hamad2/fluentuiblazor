namespace CCFluentBlazor.Public.UI.Extensions
{
    public static class ApplicationConfigurationExtensions
    {
        public static void AddApplicationConfiguration(this WebApplicationBuilder builder)
        {
            // Environment variables must be available to Keeper during bootstrap.
            builder.Configuration
                .AddEnvironmentVariables()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .AddUserSecrets<Program>(optional: true)
                .AddEnvironmentVariables();
        }
    }
}
