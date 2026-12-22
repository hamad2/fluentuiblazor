using CCFluentBlazor.Public.UI.Core.Http;

namespace CCFluentBlazor.Public.UI.Extensions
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

            if (address.Scheme != Uri.UriSchemeHttps ||
                !string.IsNullOrEmpty(address.UserInfo) || !string.IsNullOrEmpty(address.Query) ||
                !string.IsNullOrEmpty(address.Fragment) || !address.AbsolutePath.EndsWith('/'))
                throw new InvalidOperationException("Endpoints:Api must be an absolute HTTPS base URI ending in '/'.");

            var apiClient = builder.Services.AddHttpClient(ClientName, client =>
            {
                client.BaseAddress = address;
                client.Timeout = TimeSpan.FromSeconds(100);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false })
            .RedactLoggedHeaders(_ => true);

            apiClient.AddHttpMessageHandler(() => new AnonymousApiHandler(address))
                .AddAsKeyed();
        }
    }
}
