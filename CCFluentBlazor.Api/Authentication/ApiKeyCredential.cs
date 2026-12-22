using System.Security.Cryptography;
using System.Text;

namespace CCFluentBlazor.Api.Authentication
{
    public sealed class ApiKeyCredential
    {
        private readonly byte[] _keyHash;

        public ApiKeyCredential(string? accessKey)
        {
            if (!ApiAuthenticationHeaders.IsUsableApiKey(accessKey))
            {
                throw new InvalidOperationException(
                    $"{ApiAuthenticationHeaders.ConfigurationKey} must be " +
                    "configured as a nonempty, valid HTTP header value without commas.");
            }

            _keyHash = SHA256.HashData(Encoding.UTF8.GetBytes(accessKey!));
        }

        public bool Matches(string? suppliedKey) =>
            ApiAuthenticationHeaders.IsUsableApiKey(suppliedKey) &&
            CryptographicOperations.FixedTimeEquals(
                _keyHash,
                SHA256.HashData(Encoding.UTF8.GetBytes(suppliedKey!)));
    }
}
