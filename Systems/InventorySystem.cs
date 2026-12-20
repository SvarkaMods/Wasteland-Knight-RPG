using WastelandKnight.Core;

namespace WastelandKnight.Systems;

public class InventorySlot
{
    public string ItemId { get; set; } = "";
    public int Count { get; set; }
}

public class InventorySystem
{
    private readonly XmlDataLoader _data;
    public List<InventorySlot> Slots { get; } = new();

    public EquipmentDef EquippedArmor { get; set; }
    public EquipmentDef EquippedBackpack { get; set; }
    public List<EquipmentDef> OwnedWeapons { get; } = new();
    public int ActiveWeaponIndex { get; private set; } = 0;

    public EquipmentDef EquippedWeapon => OwnedWeapons[ActiveWeaponIndex];
    public int MaxSlots => EquippedBackpack.Value;

    public InventorySystem(XmlDataLoader data)
    {
        _data = data;
        EquippedArmor = _data.Equipment["armor_rags"];
        EquippedBackpack = _data.Equipment["bag_small"];
        OwnedWeapons.Add(_data.Equipment["pistol_rusty"]);

        AddItem("pistol_ammo", 30);
        AddItem("bandage", 2);
    }

    public void UnlockOrEquipWeapon(EquipmentDef weapon)
    {
        int existing = OwnedWeapons.FindIndex(w => w.Id == weapon.Id);
        if (existing >= 0)
        {
            ActiveWeaponIndex = existing;
            return;
        }

        // Если это улучшенный пистолет — заменяем базовый пистолет
        if (weapon.Id == "pistol_heavy")
        {
            int oldPistol = OwnedWeapons.FindIndex(w => w.Id == "pistol_rusty");
            if (oldPistol >= 0) { OwnedWeapons[oldPistol] = weapon; ActiveWeaponIndex = oldPistol; return; }
        }

        OwnedWeapons.Add(weapon);
        ActiveWeaponIndex = OwnedWeapons.Count - 1;
    }

    public bool SelectWeapon(int index)
    {
        if (index < 0 || index >= OwnedWeapons.Count || index == ActiveWeaponIndex) return false;
        ActiveWeaponIndex = index;
        return true;
    }

    public bool CycleWeapon(int delta)
    {
        if (OwnedWeapons.Count <= 1) return false;
        ActiveWeaponIndex = (ActiveWeaponIndex + delta + OwnedWeapons.Count) % OwnedWeapons.Count;
        return true;
    }

    public bool AddItem(string itemId, int amount)
    {
        if (!_data.Items.TryGetValue(itemId, out var def)) return false;

        foreach (var slot in Slots.Where(s => s.ItemId == itemId && s.Count < def.MaxStack))
        {
            int space = def.MaxStack - slot.Count;
            int toAdd = Math.Min(space, amount);
            slot.Count += toAdd;
            amount -= toAdd;
            if (amount <= 0) return true;
        }

        while (amount > 0 && Slots.Count < MaxSlots)
        {
            int toAdd = Math.Min(def.MaxStack, amount);
            Slots.Add(new InventorySlot { ItemId = itemId, Count = toAdd });
            amount -= toAdd;
        }

        return amount == 0;
    }

    public int GetItemCount(string itemId) => Slots.Where(s => s.ItemId == itemId).Sum(s => s.Count);

    public bool RemoveItem(string itemId, int amount)
    {
        if (GetItemCount(itemId) < amount) return false;

        for (int i = Slots.Count - 1; i >= 0 && amount > 0; i--)
        {
            if (Slots[i].ItemId != itemId) continue;
            int take = Math.Min(Slots[i].Count, amount);
            Slots[i].Count -= take;
            amount -= take;
            if (Slots[i].Count <= 0) Slots.RemoveAt(i);
        }
        return true;
    }
}
