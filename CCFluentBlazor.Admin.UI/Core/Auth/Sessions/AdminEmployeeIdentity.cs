using CCFluentBlazor.Admin.UI.Core.Http;
using System.Security.Claims;

namespace CCFluentBlazor.Admin.UI.Core.Auth.Sessions
{
    public static class AdminEmployeeIdentity
    {
        public static string? FindIdentifier(ClaimsPrincipal principal)
        {
            if (principal.Identity?.IsAuthenticated != true) return null;
            var claims = principal.FindAll("preferred_username").ToArray();
            return claims.Length == 1 && ApiAuthenticationHeaders.IsUsableUserId(claims[0].Value)
                ? claims[0].Value : null;
        }

        public static void WriteDevelopmentDiagnostics(ClaimsPrincipal principal)
        {
            Console.WriteLine("Development Okta employee claims (no tokens):");
            foreach (var claim in principal.Claims.Where(claim => claim.Type is
                "preferred_username" or "name" or "email" or "sub" or "groups"))
            {
                Console.WriteLine($"  {claim.Type}: {System.Text.Json.JsonSerializer.Serialize(claim.Value)}");
            }
            Console.WriteLine($"  UserId available: {FindIdentifier(principal) is not null}");
        }
    }
}
