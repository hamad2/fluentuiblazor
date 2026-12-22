using CCFluentBlazor.Admin.UI.Core.Http;

namespace CCFluentBlazor.Admin.UI.Extensions
{
    public static class ApiClientExtensions
    {
        public const string ClientName = "ApplicationApi";

        public static void AddApiClient(this WebApplicationBuilder builder)
        {
            var configuredAddress = builder.Configuration["Endpoints:Api"];
            if (string.IsNullOrWhiteSpace(configuredAddress) ||
                !Uri.TryCreate(configuredAddress.TrimEnd('/') + "/", UriKind.Absolute, out var address))
                throw new InvalidOperationException("Endpoints:Api must be an absolute HTTPS URI.");

            builder.Services.AddSingleton(new ApiRequestCredential(
                builder.Configuration[ApiAuthenticationHeaders.ConfigurationKey], address));

            var apiClient = builder.Services.AddHttpClient(ClientName, client =>
            {
                client.BaseAddress = address;
                client.Timeout = TimeSpan.FromSeconds(100);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false })
            .RedactLoggedHeaders(_ => true);

            apiClient.AddApplicationScopeHandler<ApiAuthorizationHandler>();
        }
    }
}
