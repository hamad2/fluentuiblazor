using CCFluentBlazor.Admin.UI.Core.Auth.Sessions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Security.Claims;

namespace CCFluentBlazor.Admin.UI.Extensions
{
    public static class AdminAuthenticationExtensions
    {
        private static readonly TimeSpan AbsoluteLifetime = TimeSpan.FromHours(12);

        public static void AddAdminAuthentication(this WebApplicationBuilder builder)
        {
            var configuration = builder.Configuration;
            var authority = configuration["Okta:Domain"]?.TrimEnd('/');
            var clientId = configuration["Okta:ClientId"];
            var clientSecret = configuration["KSM:Okta:ClientSecret"];
            if (!Uri.TryCreate(authority, UriKind.Absolute, out var issuer) ||
                issuer.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(issuer.UserInfo) ||
                !string.IsNullOrEmpty(issuer.Query) || !string.IsNullOrEmpty(issuer.Fragment))
                throw new InvalidOperationException("Okta:Domain must be the HTTPS OIDC issuer URL.");
            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
                throw new InvalidOperationException("Okta:ClientId and KSM:Okta:ClientSecret are required.");

            var idleMinutes = configuration.GetValue("Okta:SessionTimeoutMinutes", 30);
            if (idleMinutes <= 0 || idleMinutes > 720)
                throw new InvalidOperationException("Okta:SessionTimeoutMinutes must be between 1 and 720.");
            var idleTimeout = TimeSpan.FromMinutes(idleMinutes);
            var diagnostics = builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment("Local");

            builder.Services.AddSingleton(TimeProvider.System);
            builder.Services.AddSingleton<AdminSessionStore>();
            builder.Services.AddScoped<AdminSessionCookieAuthenticationEvents>();
            builder.Services.AddScoped<AuthenticationStateProvider, AdminAuthenticationStateProvider>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultSignOutScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                options.Cookie.Name = ".CCFluentBlazor.Admin.UI.Auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.ExpireTimeSpan = AbsoluteLifetime;
                options.SlidingExpiration = false;
                options.LoginPath = "/authentication/login";
                options.AccessDeniedPath = "/access-denied";
                options.EventsType = typeof(AdminSessionCookieAuthenticationEvents);
            })
            .AddOpenIdConnect(options =>
            {
                options.Authority = authority;
                options.ClientId = clientId;
                options.ClientSecret = clientSecret;
                options.CallbackPath = "/authorization-code/callback";
                options.SignedOutCallbackPath = "/signout-callback-oidc";
                options.ResponseType = OpenIdConnectResponseType.Code;
                options.UsePkce = true;
                options.RequireHttpsMetadata = true;
                options.MapInboundClaims = false;
                options.SaveTokens = true;
                options.GetClaimsFromUserInfoEndpoint = true;
                options.Scope.Clear();
                foreach (var scope in new[] { "openid", "profile", "email", "groups", "phone" })
                    options.Scope.Add(scope);
                options.ClaimActions.MapUniqueJsonKey("preferred_username", "preferred_username");
                options.TokenValidationParameters.ValidateIssuer = true;
                options.TokenValidationParameters.NameClaimType = "name";
                options.Events = new OpenIdConnectEvents
                {
                    OnAccessDenied = context =>
                    {
                        context.Response.Redirect($"{context.Request.PathBase}/access-denied");
                        context.HandleResponse();
                        return Task.CompletedTask;
                    },
                    OnRemoteFailure = context =>
                    {
                        context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>()
                            .CreateLogger("AdminAuthentication").LogWarning("Okta authentication failed.");
                        context.HandleResponse();
                        context.Response.Redirect($"{context.Request.PathBase}/error");
                        return Task.CompletedTask;
                    },
                    OnRedirectToIdentityProviderForSignOut = context =>
                    {
                        if (context.Properties.Items.Remove("logout-id-token", out var idToken))
                            context.ProtocolMessage.IdTokenHint = idToken;
                        return Task.CompletedTask;
                    },
                    OnTicketReceived = context =>
                    {
                        if (context.Principal?.Identity is not ClaimsIdentity { IsAuthenticated: true } identity)
                        {
                            context.Fail("Okta did not return an authenticated identity.");
                            return Task.CompletedTask;
                        }

                        if (context.Properties is not { } properties)
                        {
                            context.Fail("Okta authentication properties are missing.");
                            return Task.CompletedTask;
                        }

                        if (diagnostics)
                            AdminEmployeeIdentity.WriteDevelopmentDiagnostics(context.Principal);

                        var services = context.HttpContext.RequestServices;
                        var now = services.GetRequiredService<TimeProvider>().GetUtcNow();
                        var expires = now.Add(AbsoluteLifetime);

                        properties.IssuedUtc = now;
                        properties.ExpiresUtc = expires;
                        properties.IsPersistent = true;

                        var sessionId = Guid.NewGuid().ToString("N");
                        services.GetRequiredService<AdminSessionStore>().Create(sessionId, idleTimeout, expires);

                        foreach (var previous in identity.FindAll(AdminSessionClaimTypes.SessionId).ToArray())
                            identity.RemoveClaim(previous);

                        identity.AddClaim(new Claim(AdminSessionClaimTypes.SessionId, sessionId));

                        // Keep only the ID token for RP-initiated Okta logout.
                        var idToken = properties.GetTokenValue("id_token");
                        properties.StoreTokens(string.IsNullOrWhiteSpace(idToken)
                            ? Array.Empty<AuthenticationToken>()
                            : [new AuthenticationToken { Name = "id_token", Value = idToken }]);

                        return Task.CompletedTask;
                    }
                };
            });

            builder.Services.AddAuthorization(options =>
            {
                options.FallbackPolicy = new AuthorizationPolicyBuilder(CookieAuthenticationDefaults.AuthenticationScheme)
                    .RequireAuthenticatedUser().Build();
            });
        }
    }
}
