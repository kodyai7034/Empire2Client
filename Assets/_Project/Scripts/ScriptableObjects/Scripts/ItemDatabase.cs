using UnityEngine;

namespace Empire2.ScriptableObjects
{
    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "Empire2/Item Database")]
    public class ItemDatabase : ScriptableObject
    {
        public ItemDefinition[] items;

        public ItemDefinition GetItem(int id)
        {
            if (items == null || id < 0 || id >= items.Length)
                return null;
            return items[id];
        }

        public int Count => items != null ? items.Length : 0;

        private void OnValidate()
        {
            if (items == null) return;
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] == null) continue;
                if (items[i].itemId != i)
                    Debug.LogWarning($"[ItemDatabase] Item '{items[i].itemName}' at index {i} has itemId={items[i].itemId}. Array index must match itemId.");
            }
        }
    }
}
