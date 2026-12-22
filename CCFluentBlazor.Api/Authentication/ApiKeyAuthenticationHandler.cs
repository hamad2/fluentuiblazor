using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace CCFluentBlazor.Api.Authentication
{
    public sealed class ApiKeyAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ApiKeyCredential credential)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        public const string AuthenticationScheme = "ApiKey";

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue(ApiAuthenticationHeaders.ApiKey, out var keys))
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            if (keys.Count != 1 || !credential.Matches(keys[0]))
            {
                return Task.FromResult(
                    AuthenticateResult.Fail("Invalid application credential."));
            }

            List<Claim> claims = [];

            if (Request.Headers.TryGetValue(ApiAuthenticationHeaders.UserId, out var users))
            {
                if (users.Count != 1 || !ApiAuthenticationHeaders.IsUsableUserId(users[0]))
                {
                    return Task.FromResult(
                        AuthenticateResult.Fail("Invalid employee identifier."));
                }

                claims.Add(new Claim(ClaimTypes.NameIdentifier, users[0]!));
                claims.Add(new Claim(ClaimTypes.Name, users[0]!));
            }

            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name));
            return Task.FromResult(
                AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
        }
    }
}
