using CCFluentBlazor.Public.UI.Extensions;
using Injectio.Attributes;

namespace CCFluentBlazor.Public.UI.Services
{
    public interface IApiVersionProvider
    {
        Task<string> GetReleaseVersionAsync(CancellationToken cancellationToken = default);
    }

    // Example of consuming the configured scoped API client. Applications may add their own clients.
    [RegisterScoped(ServiceType = typeof(IApiVersionProvider))]
    public sealed class ApiVersionProvider([FromKeyedServices(ApiClientExtensions.ClientName)] HttpClient client) : IApiVersionProvider
    {
        public async Task<string> GetReleaseVersionAsync(CancellationToken cancellationToken = default)
        {
            using var response = await client.GetAsync("about", cancellationToken);
            response.EnsureSuccessStatusCode();
            var version = await response.Content.ReadAsStringAsync(cancellationToken);
            return string.IsNullOrWhiteSpace(version) ? "Unknown" : version;
        }
    }
}
