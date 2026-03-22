using Mirror;
using Empire2.ScriptableObjects;
using Empire2.Shared.Data;
using Empire2.Shared.Events;
using Empire2.Shared.Utility;
using UnityEngine;

namespace Empire2.NetworkBehaviours
{
    /// <summary>
    /// Mob resources — HP and Mana. Server-authoritative.
    /// Provides ModifyHP/ModifyMana for combat and effects systems.
    /// </summary>
    public class MobResources : NetworkBehaviour
    {
        [SyncVar] public int syncMaxHP;
        [SyncVar] public int syncCurrentHP;
        [SyncVar] public int syncMaxMana;
        [SyncVar] public int syncCurrentMana;

        public bool IsAlive => syncCurrentHP > 0;

        [Server]
        public void Initialize(MobDefinition def)
        {
            // Mobs pass stamina/wisdom as both current and base — intentional.
            // This makes the stat bonus term zero: (stamina - baseStamina) * 2 = 0.
            // Mob HP is tuned purely via baseHP + hpPerLevel, not stat allocation.
            syncMaxHP = StatCalculator.CalculateMaxHP(
                def.baseHP, def.level, def.hpPerLevel,
                def.baseStats.stamina, def.baseStats.stamina);
            syncCurrentHP = syncMaxHP;

            syncMaxMana = StatCalculator.CalculateMaxMana(
                def.baseMana, def.level, def.manaPerLevel,
                def.baseStats.wisdom, def.baseStats.wisdom);
            syncCurrentMana = syncMaxMana;
        }

        [Server]
        public void ModifyHP(int delta)
        {
            int oldHP = syncCurrentHP;
            syncCurrentHP = Mathf.Clamp(syncCurrentHP + delta, 0, syncMaxHP);

            if (oldHP != syncCurrentHP)
            {
                EventBus.Publish(new ResourceChangedEvent(
                    entityNetId: netId,
                    resourceType: ResourceType.HP,
                    oldValue: oldHP,
                    newValue: syncCurrentHP,
                    maxValue: syncMaxHP));
            }
        }

        [Server]
        public void ModifyMana(int delta)
        {
            syncCurrentMana = Mathf.Clamp(syncCurrentMana + delta, 0, syncMaxMana);
        }

        [Server]
        public void ResetToFull()
        {
            syncCurrentHP = syncMaxHP;
            syncCurrentMana = syncMaxMana;
        }
    }
}
