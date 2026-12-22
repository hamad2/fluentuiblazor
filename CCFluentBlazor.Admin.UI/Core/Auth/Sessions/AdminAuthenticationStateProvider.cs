using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using System.Security.Claims;

namespace CCFluentBlazor.Admin.UI.Core.Auth.Sessions
{
    // Circuit revalidation never counts as employee activity.
    public sealed class AdminAuthenticationStateProvider(
        ILoggerFactory loggerFactory, AdminSessionStore sessions)
        : RevalidatingServerAuthenticationStateProvider(loggerFactory)
    {
        protected override TimeSpan RevalidationInterval => TimeSpan.FromSeconds(15);
        public bool SessionExpired { get; private set; }

        protected override Task<bool> ValidateAuthenticationStateAsync(
            AuthenticationState authenticationState, CancellationToken cancellationToken)
        {
            var active = sessions.IsActive(authenticationState.User.FindFirstValue(AdminSessionClaimTypes.SessionId));
            SessionExpired = !active;
            return Task.FromResult(active);
        }
    }
}
