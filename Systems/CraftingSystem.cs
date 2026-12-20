using WastelandKnight.Core;

namespace WastelandKnight.Systems;

public class CraftingSystem
{
    private readonly XmlDataLoader _data;
    private readonly InventorySystem _inv;

    public CraftingSystem(XmlDataLoader data, InventorySystem inv)
    {
        _data = data;
        _inv = inv;
    }

    public bool CanCraft(RecipeDef recipe)
    {
        return recipe.Ingredients.All(ing => _inv.GetItemCount(ing.ItemId) >= ing.Count);
    }

    public bool TryCraft(RecipeDef recipe)
    {
        if (!CanCraft(recipe)) return false;

        foreach (var ing in recipe.Ingredients)
            _inv.RemoveItem(ing.ItemId, ing.Count);

        if (_data.Equipment.TryGetValue(recipe.ResultId, out var eq))
        {
            switch (eq.Category)
            {
                case "Armor":
                    _inv.EquippedArmor = eq;
                    break;
                case "Backpack":
                    _inv.EquippedBackpack = eq;
                    break;
                case "Weapon":
                    _inv.UnlockOrEquipWeapon(eq);
                    break;
            }
            return true;
        }

        if (_data.Items.ContainsKey(recipe.ResultId))
        {
            int amount = recipe.ResultId switch
            {
                "pistol_ammo" => 15,
                "shotgun_ammo" => 8,
                "rifle_ammo" => 25,
                _ => 2
            };
            _inv.AddItem(recipe.ResultId, amount);
            return true;
        }

        return false;
    }
}
