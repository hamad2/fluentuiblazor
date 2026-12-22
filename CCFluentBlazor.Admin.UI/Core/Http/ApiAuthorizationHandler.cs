using CCFluentBlazor.Admin.UI.Core.Auth.Sessions;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net;
using System.Security.Claims;

namespace CCFluentBlazor.Admin.UI.Core.Http
{
    public sealed class ApiAuthorizationHandler(
        AuthenticationStateProvider authenticationStateProvider,
        AdminSessionStore sessions,
        ApiRequestCredential credential,
        ILogger<ApiAuthorizationHandler> logger) : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var user = (await authenticationStateProvider.GetAuthenticationStateAsync()).User;
            var sessionId = user.FindFirstValue(AdminSessionClaimTypes.SessionId);
            if (user.Identity?.IsAuthenticated != true || !sessions.IsActive(sessionId))
                throw new ApiAuthenticationException("Your session has expired. Sign in again to continue.", sessionExpired: true);

            credential.Apply(request, AdminEmployeeIdentity.FindIdentifier(user));
            // Renew only valid, employee-initiated API requests, never circuit revalidation.
            if (!sessions.IsActive(sessionId, renew: true))
                throw new ApiAuthenticationException("Your session has expired. Sign in again to continue.", sessionExpired: true);


            var response = await base.SendAsync(request, cancellationToken);
            if (response.StatusCode != HttpStatusCode.Unauthorized) return response;

            response.Dispose();
            logger.LogWarning("The API rejected application authentication (401). No retry will be attempted.");
            throw new ApiAuthenticationException("The API rejected application authentication. Check the configured API key and API authorization requirements.");
        }
    }
}
