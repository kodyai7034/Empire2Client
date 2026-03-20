using Mirror;

namespace Empire2.Shared.Messages
{
    /// <summary>
    /// Client sends JWT token to game server for validation.
    /// The token comes from Supabase Auth HTTPS — the game server never sees passwords.
    /// </summary>
    public struct AuthRequestMessage : NetworkMessage
    {
        public string token;
    }

    public struct AuthResponseMessage : NetworkMessage
    {
        public bool success;
        public string message;
    }
}
