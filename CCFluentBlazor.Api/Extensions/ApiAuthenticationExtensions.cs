using CCFluentBlazor.Api.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace CCFluentBlazor.Api.Extensions
{
    public static class ApiAuthenticationExtensions
    {
        public static void AddApiAuthentication(this WebApplicationBuilder builder)
        {
            var credential = new ApiKeyCredential(
                builder.Configuration[ApiAuthenticationHeaders.ConfigurationKey]);

            builder.Services.AddSingleton(credential);

            builder.Services
                .AddAuthentication(ApiKeyAuthenticationHandler.AuthenticationScheme)
                .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
                    ApiKeyAuthenticationHandler.AuthenticationScheme,
                    _ => { });

            builder.Services.AddAuthorization(options =>
            {
                options.FallbackPolicy =
                    new AuthorizationPolicyBuilder(ApiKeyAuthenticationHandler.AuthenticationScheme)
                        .RequireAuthenticatedUser()
                        .Build();
            });
        }
    }
}
