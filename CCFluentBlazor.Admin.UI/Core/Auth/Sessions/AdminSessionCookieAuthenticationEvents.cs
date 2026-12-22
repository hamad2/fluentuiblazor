using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace CCFluentBlazor.Admin.UI.Core.Auth.Sessions
{
    public sealed class AdminSessionCookieAuthenticationEvents(
        AdminSessionStore sessionStore,
        ILogger<AdminSessionCookieAuthenticationEvents> logger) : CookieAuthenticationEvents
    {
        public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
        {
            if (context.Principal?.Identity?.IsAuthenticated != true)
            {
                return;
            }

            var sessionId = context.Principal.FindFirstValue(AdminSessionClaimTypes.SessionId);
            if (sessionStore.IsActive(sessionId))
            {
                return;
            }

            logger.LogWarning("Rejecting Admin UI auth cookie because the application session is missing or expired.");
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
