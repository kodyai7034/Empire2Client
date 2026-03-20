using Mirror;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Player identity — name, race, class, level. Server-only IDs for persistence.
    /// Does NOT contain resources (HP/Mana/End) or visuals (model spawning).
    /// Publishes LocalPlayerSpawnedEvent on client when this is the local player.
    /// </summary>
    public class PlayerCharacter : NetworkBehaviour
    {
        [SyncVar] public string characterName;
        [SyncVar] public RaceType race;
        [SyncVar] public ClassType classType;
        [SyncVar] public int level;
        [SyncVar] public int experience;
        [SyncVar] public CharacterStats baseStats;
        [SyncVar] public int gold;
        [SyncVar] public string guildName;

        // Cross-assembly setters required by Mirror Weaver
        // (SyncVars can't be modified from a different assembly directly)
        [Server] public void SetGold(int value) { gold = value; }
        [Server] public void SetGuildName(string value) { guildName = value; }

        // Server-only: database IDs for persistence
        [HideInInspector] public int characterId;
        [HideInInspector] public string accountUuid;

        public override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();
            EventBus.Publish(new LocalPlayerSpawnedEvent(gameObject));
        }

        public void Initialize(CharacterData data)
        {
            characterId = data.Id;
            accountUuid = data.AccountUuid;
            characterName = data.Name;
            race = data.Race;
            classType = data.Class;
            level = data.Level;
            experience = data.Experience;
            baseStats = data.Stats;
            gold = data.Gold;
        }
    }
}
