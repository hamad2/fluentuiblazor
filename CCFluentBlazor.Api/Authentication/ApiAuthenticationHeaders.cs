namespace CCFluentBlazor.Api.Authentication
{
    public static class ApiAuthenticationHeaders
    {
        public const string ApiKey = "ApiKey";
        public const string UserId = "UserId";
        public const string ConfigurationKey = "KSM:ApiAccessKey";

        // Reject commas because intermediaries may combine repeated header fields.
        public static bool IsUsableApiKey(string? value) =>
            !string.IsNullOrWhiteSpace(value) &&
            string.Equals(value, value.Trim(), StringComparison.Ordinal) &&
            value.All(character =>
                character is >= ' ' and <= '~' && character != ',');

        public static bool IsUsableUserId(string? value) =>
            !string.IsNullOrWhiteSpace(value) &&
            value.Length <= 256 &&
            string.Equals(value, value.Trim(), StringComparison.Ordinal) &&
            value.All(character =>
                character is >= ' ' and <= '~' && character != ',');
    }
}
