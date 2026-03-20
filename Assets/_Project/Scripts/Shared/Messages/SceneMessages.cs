using Mirror;

namespace Empire2.Shared.Messages
{
    /// <summary>
    /// Sent by server to a specific client after character selection succeeds.
    /// Signals the client to load the World scene. No fields needed — the client
    /// knows which scene to load.
    /// </summary>
    public struct EnterWorldMessage : NetworkMessage { }
}
