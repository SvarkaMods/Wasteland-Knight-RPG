using System.Numerics;
using Raylib_cs;
using WastelandKnight.Core;
using WastelandKnight.Entities;
using WastelandKnight.Systems;

namespace WastelandKnight.UI;

public class HudRenderer
{
    public void Draw(Font font, Player player, InventorySystem inv, string statusMsg)
    {
        Raylib.DrawRectangle(12, 12, 470, 122, new Color(20, 18, 18, 220));
        Raylib.DrawRectangleLines(12, 12, 470, 122, new Color(156, 152, 148, 255));

        string ammoStr = $"9мм: {inv.GetItemCount("pistol_ammo")} | 12к: {inv.GetItemCount("shotgun_ammo")} | M16: {inv.GetItemCount("rifle_ammo")}";
        Raylib.DrawTextEx(font, $"Здоровье: {player.Hp}/{player.MaxHp}  |  Бинты: {inv.GetItemCount("bandage")}", new Vector2(22, 18), 18, 1, Color.RayWhite);
        Raylib.DrawTextEx(font, $"Патроны: {ammoStr}", new Vector2(22, 42), 16, 1, Color.Gold);
        Raylib.DrawTextEx(font, $"Броня: {inv.EquippedArmor.Name} (+{inv.EquippedArmor.Value} защ.)", new Vector2(22, 64), 16, 1, Color.LightGray);
        Raylib.DrawTextEx(font, $"Оружие [{inv.ActiveWeaponIndex + 1}/{inv.OwnedWeapons.Count}]: {inv.EquippedWeapon.Name} ({inv.EquippedWeapon.Value} урон)", new Vector2(22, 86), 16, 1, Color.SkyBlue);
        Raylib.DrawTextEx(font, $"Рюкзак: {inv.Slots.Count}/{inv.MaxSlots} | [1-3] Оружие [E] Лут [C] Крафт [H] Бинт [F11] Экран", new Vector2(22, 110), 14, 1, Color.Orange);

        if (!string.IsNullOrEmpty(statusMsg))
            Raylib.DrawTextEx(font, statusMsg, new Vector2(18, Raylib.GetScreenHeight() - 38), 20, 1, Color.Gold);
    }
}
