namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Static bridge for passing the JWT token from ClientAuthService (Client assembly)
    /// to ServerAuthenticator (Server assembly) without cross-assembly references.
    /// Set by Client before Connect(), read by Server in OnClientAuthenticate().
    /// </summary>
    public static class AuthTokenBridge
    {
        public static string PendingToken { get; set; }
    }
}
