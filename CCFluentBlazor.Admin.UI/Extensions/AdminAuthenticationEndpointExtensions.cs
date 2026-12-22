using CCFluentBlazor.Admin.UI.Core.Auth.Sessions;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using System.Security.Claims;

namespace CCFluentBlazor.Admin.UI.Extensions
{
    public static class AdminAuthenticationEndpointExtensions
    {
        public static void MapAdminAuthenticationEndpoints(this WebApplication app)
        {
            app.MapGet("/authentication/login", (HttpContext context) =>
                context.ChallengeAsync(OpenIdConnectDefaults.AuthenticationScheme,
                    new AuthenticationProperties { RedirectUri = $"{context.Request.PathBase}/" }))
                .AllowAnonymous();

            app.MapPost("/authentication/logout", async (HttpContext context, IAntiforgery antiforgery,
                AdminSessionStore sessions) =>
            {
                try { await antiforgery.ValidateRequestAsync(context); }
                catch (AntiforgeryValidationException)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    return;
                }

                var idToken = await context.GetTokenAsync(CookieAuthenticationDefaults.AuthenticationScheme, "id_token");
                sessions.Remove(context.User.FindFirstValue(AdminSessionClaimTypes.SessionId));
                var properties = new AuthenticationProperties { RedirectUri = $"{context.Request.PathBase}/" };
                if (!string.IsNullOrWhiteSpace(idToken)) properties.Items["logout-id-token"] = idToken;
                await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme, properties);
                await context.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme, properties);
            }).RequireAuthorization();
        }
    }
}
