namespace CCFluentBlazor.Admin.UI.Core.Http
{
    public sealed class ApiRequestCredential
    {
        private readonly string _accessKey;
        private readonly Uri _apiBaseAddress;

        public ApiRequestCredential(string? accessKey, Uri apiBaseAddress)
        {
            if (!ApiAuthenticationHeaders.IsUsableApiKey(accessKey))
                throw new InvalidOperationException("KSM:ApiAccessKey must be a nonempty valid HTTP header value.");
            if (!apiBaseAddress.IsAbsoluteUri || apiBaseAddress.Scheme != Uri.UriSchemeHttps ||
                !string.IsNullOrEmpty(apiBaseAddress.UserInfo) || !string.IsNullOrEmpty(apiBaseAddress.Query) ||
                !string.IsNullOrEmpty(apiBaseAddress.Fragment) || !apiBaseAddress.AbsolutePath.EndsWith('/'))
                throw new InvalidOperationException("Endpoints:Api must be an absolute HTTPS base URI ending in '/'.");
            _accessKey = accessKey!;
            _apiBaseAddress = apiBaseAddress;
        }

        public void Apply(HttpRequestMessage request, string? userId)
        {
            var target = request.RequestUri;
            if (target is null || !target.IsAbsoluteUri || target.Scheme != Uri.UriSchemeHttps ||
                !string.Equals(target.IdnHost, _apiBaseAddress.IdnHost, StringComparison.OrdinalIgnoreCase) ||
                target.Port != _apiBaseAddress.Port || !string.IsNullOrEmpty(target.UserInfo) ||
                !_apiBaseAddress.IsBaseOf(target))
                throw new ApiAuthenticationException("Request target is outside the configured HTTPS API base address.");

            request.Headers.Authorization = null;
            request.Headers.Remove(ApiAuthenticationHeaders.ApiKey);
            request.Headers.Remove(ApiAuthenticationHeaders.UserId);
            request.Headers.Add(ApiAuthenticationHeaders.ApiKey, _accessKey);
            if (ApiAuthenticationHeaders.IsUsableUserId(userId))
                request.Headers.Add(ApiAuthenticationHeaders.UserId, userId!);
        }
    }
}
