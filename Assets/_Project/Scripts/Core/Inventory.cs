using System;
using CastleRPG.Data;
using CastleRPG.Save;

namespace CastleRPG.Core
{
    /// <summary>Item counts stored in the save file by id.</summary>
    public sealed class Inventory
    {
        private readonly SaveData save;
        public event Action<ItemDef, int> Changed;

        public Inventory(SaveData save) { this.save = save; }

        public int Count(ItemDef item)
        {
            foreach (var s in save.inventory)
                if (s.itemId == item.Id) return s.count;
            return 0;
        }

        public void Add(ItemDef item, int amount)
        {
            if (item == null || amount == 0) return;
            for (int i = 0; i < save.inventory.Count; i++)
            {
                if (save.inventory[i].itemId != item.Id) continue;
                var s = save.inventory[i];
                s.count = Math.Max(0, s.count + amount);
                if (s.count == 0) save.inventory.RemoveAt(i); else save.inventory[i] = s;
                Changed?.Invoke(item, s.count);
                return;
            }
            if (amount > 0)
            {
                save.inventory.Add(new ItemStack { itemId = item.Id, count = amount });
                Changed?.Invoke(item, amount);
            }
        }

        public bool TryRemove(ItemDef item, int amount)
        {
            if (Count(item) < amount) return false;
            Add(item, -amount);
            return true;
        }
    }
}
