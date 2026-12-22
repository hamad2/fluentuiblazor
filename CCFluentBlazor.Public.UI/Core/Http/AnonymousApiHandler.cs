namespace CCFluentBlazor.Public.UI.Core.Http
{
    /// <summary>Restricts the Public UI's application API client to anonymous HTTPS requests.</summary>
    public sealed class AnonymousApiHandler(Uri apiBaseAddress) : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var target = request.RequestUri;
            if (target is null || !target.IsAbsoluteUri || target.Scheme != Uri.UriSchemeHttps ||
                !string.Equals(target.IdnHost, apiBaseAddress.IdnHost, StringComparison.OrdinalIgnoreCase) ||
                target.Port != apiBaseAddress.Port || !string.IsNullOrEmpty(target.UserInfo) ||
                !apiBaseAddress.IsBaseOf(target))
                throw new HttpRequestException("Request target is outside the configured HTTPS API base address.");

            // The Public UI must not pass credentials to the application API.
            request.Headers.Authorization = null;
            request.Headers.Remove("ApiKey");
            request.Headers.Remove("UserId");
            request.Headers.Remove("Cookie");

            return base.SendAsync(request, cancellationToken);
        }
    }
}
