namespace Empire2.Shared.Data
{
    public enum ChatChannel
    {
        // ── Social ──
        Say,
        Shout,
        OOC,
        Group,
        Guild,
        Tell,

        // ── Combat (outgoing) ──
        MyHits,
        MyMisses,

        // ── Combat (incoming) ──
        IncomingHits,
        IncomingMisses,

        // ── Combat (other) ──
        OtherHits,
        OtherMisses,

        // ── Items & rewards ──
        Loot,

        // ── System ──
        System,
        GameMessages
    }
}
