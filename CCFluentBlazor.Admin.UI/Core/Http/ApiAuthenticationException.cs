namespace CCFluentBlazor.Admin.UI.Core.Http
{
    public sealed class ApiAuthenticationException : Exception
    {
        public ApiAuthenticationException(string message, bool sessionExpired = false)
            : base(message)
        {
            SessionExpired = sessionExpired;
        }

        public bool SessionExpired { get; }

        public ApiAuthenticationException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
