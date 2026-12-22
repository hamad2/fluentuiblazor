using Injectio.Attributes;

namespace CCFluentBlazor.Public.UI.Services
{
    public interface IReleaseVersionProvider
    {
        string GetReleaseVersion();
    }

    // Example: Injectio registers this interface and implementation automatically.
    [RegisterScoped(ServiceType = typeof(IReleaseVersionProvider))]
    public sealed class ReleaseVersionProvider(IConfiguration configuration) : IReleaseVersionProvider
    {
        public string GetReleaseVersion()
        {
            var releaseVersion = configuration["ReleaseVersion"];
            return string.IsNullOrWhiteSpace(releaseVersion) ? "Unknown" : releaseVersion;
        }
    }
}
