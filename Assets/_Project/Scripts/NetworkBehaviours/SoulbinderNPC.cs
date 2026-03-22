using Mirror;
using Empire2.ScriptableObjects;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Soulbinder NPC — visual entity with SyncVar name.
    /// The actual bind affinity logic is handled server-side by CorpseManager
    /// (Server assembly) which registers the BindAffinityRequestMessage handler.
    /// This component just provides the SyncVar for client display and the
    /// definition reference for the server handler to read.
    /// </summary>
    public class SoulbinderNPC : NetworkBehaviour
    {
        [SerializeField] private SoulbinderDefinition definition;
        [SerializeField] private float interactionRange = 10f;

        [SyncVar] public string npcName;

        public SoulbinderDefinition Definition => definition;
        public float InteractionRange => interactionRange;

        public override void OnStartServer()
        {
            base.OnStartServer();
            if (definition != null)
                npcName = definition.npcName;
        }
    }
}
