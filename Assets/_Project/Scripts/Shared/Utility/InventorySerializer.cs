using System.Collections.Generic;
using System.Text;
using Empire2.Shared.Data;

namespace Empire2.Shared.Utility
{
    /// <summary>
    /// Serializes/deserializes inventory and equipment data to/from JSON strings.
    /// Format is compact for Supabase TEXT columns.
    /// Inventory: [{"i":itemId,"n":stackCount,"s":slotIndex},...]
    /// Equipment: {"0":itemId,"6":itemId,...} (EquipSlot int → itemId, empty slots omitted)
    /// </summary>
    public static class InventorySerializer
    {
        // ── Inventory ────────────────────────────────────────────

        public static string SerializeInventory(InventorySlot[] slots)
        {
            if (slots == null) return "[]";

            var sb = new StringBuilder("[");
            bool first = true;

            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].IsEmpty) continue;

                if (!first) sb.Append(',');
                sb.Append($"{{\"i\":{slots[i].ItemId},\"n\":{slots[i].StackCount},\"s\":{i}}}");
                first = false;
            }

            sb.Append(']');
            return sb.ToString();
        }

        public static InventorySlot[] DeserializeInventory(string json, int slotCount)
        {
            var slots = new InventorySlot[slotCount];
            for (int i = 0; i < slotCount; i++)
                slots[i] = InventorySlot.Empty;

            if (string.IsNullOrEmpty(json) || json == "[]")
                return slots;

            // Simple JSON array parser for our known format: [{"i":X,"n":Y,"s":Z},...]
            int pos = 0;
            while (pos < json.Length)
            {
                int objStart = json.IndexOf('{', pos);
                if (objStart < 0) break;
                int objEnd = json.IndexOf('}', objStart);
                if (objEnd < 0) break;

                string obj = json.Substring(objStart, objEnd - objStart + 1);

                int itemId = ParseIntField(obj, "\"i\":");
                int count = ParseIntField(obj, "\"n\":");
                int slot = ParseIntField(obj, "\"s\":");

                if (slot >= 0 && slot < slotCount && itemId >= 0)
                {
                    slots[slot] = new InventorySlot { ItemId = itemId, StackCount = count };
                }

                pos = objEnd + 1;
            }

            return slots;
        }

        // ── Equipment ────────────────────────────────────────────

        public static string SerializeEquipment(int[] equippedItems)
        {
            if (equippedItems == null) return "{}";

            var sb = new StringBuilder("{");
            bool first = true;

            for (int i = 0; i < equippedItems.Length; i++)
            {
                if (equippedItems[i] < 0) continue;

                if (!first) sb.Append(',');
                sb.Append($"\"{i}\":{equippedItems[i]}");
                first = false;
            }

            sb.Append('}');
            return sb.ToString();
        }

        public static int[] DeserializeEquipment(string json, int slotCount)
        {
            var equipment = new int[slotCount];
            for (int i = 0; i < slotCount; i++)
                equipment[i] = -1;

            if (string.IsNullOrEmpty(json) || json == "{}")
                return equipment;

            // Simple JSON object parser for our known format: {"0":5,"6":12,...}
            string inner = json.Trim('{', '}');
            if (string.IsNullOrEmpty(inner))
                return equipment;

            string[] pairs = inner.Split(',');
            foreach (string pair in pairs)
            {
                string[] kv = pair.Split(':');
                if (kv.Length != 2) continue;

                string key = kv[0].Trim().Trim('"');
                string val = kv[1].Trim();

                if (int.TryParse(key, out int slotIndex) && int.TryParse(val, out int itemId))
                {
                    if (slotIndex >= 0 && slotIndex < slotCount)
                        equipment[slotIndex] = itemId;
                }
            }

            return equipment;
        }

        // ── Helpers ──────────────────────────────────────────────

        private static int ParseIntField(string json, string fieldPrefix)
        {
            int idx = json.IndexOf(fieldPrefix);
            if (idx < 0) return -1;

            int start = idx + fieldPrefix.Length;
            int end = start;
            while (end < json.Length && (char.IsDigit(json[end]) || json[end] == '-'))
                end++;

            if (end > start && int.TryParse(json.Substring(start, end - start), out int val))
                return val;

            return -1;
        }
    }
}
