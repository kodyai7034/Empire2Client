using UnityEngine;

namespace Empire2.Client.UI
{
    // Stat allocation is handled inline by CharacterCreateUI.
    // This component can be attached to the stat allocation panel
    // to forward +/- button clicks to CharacterCreateUI.
    public class StatAllocationUI : MonoBehaviour
    {
        [SerializeField] private CharacterCreateUI createUI;

        public void OnAddStat(int statIndex) => createUI.AddStat(statIndex);
        public void OnRemoveStat(int statIndex) => createUI.RemoveStat(statIndex);
    }
}
