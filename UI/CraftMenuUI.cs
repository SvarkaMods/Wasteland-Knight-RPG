using System.Numerics;
using Raylib_cs;
using WastelandKnight.Core;
using WastelandKnight.Systems;

namespace WastelandKnight.UI;

public class CraftMenuUI
{
    public bool IsOpen { get; set; }
    private int _scrollOffset = 0;

    public void DrawAndHandle(Font font, XmlDataLoader data, InventorySystem inv, CraftingSystem crafting, AssetManager assets)
    {
        if (!IsOpen) return;

        float wheel = Raylib.GetMouseWheelMove();
        if (wheel != 0)
            _scrollOffset = Math.Clamp(_scrollOffset - (int)wheel, 0, Math.Max(0, data.Recipes.Count - 5));

        int w = 780, h = 500;
        int x = (Raylib.GetScreenWidth() - w) / 2;
        int y = (Raylib.GetScreenHeight() - h) / 2;

        Raylib.DrawRectangle(x, y, w, h, new Color(26, 22, 22, 242));
        Raylib.DrawRectangleLines(x, y, w, h, Color.Gold);
        Raylib.DrawTextEx(font, "РЮКЗАК И ВЕРСТАК ПУСТОШИ ([C] закрыть, колёсико — прокрутка)", new Vector2(x + 20, y + 16), 18, 1, Color.Gold);

        Raylib.DrawTextEx(font, $"Инвентарь ({inv.Slots.Count}/{inv.MaxSlots} слотов):", new Vector2(x + 20, y + 52), 17, 1, Color.RayWhite);
        for (int i = 0; i < inv.Slots.Count; i++)
        {
            var slot = inv.Slots[i];
            string name = data.Items[slot.ItemId].Name;
            Raylib.DrawTextEx(font, $"• {name} x{slot.Count}", new Vector2(x + 25, y + 82 + i * 24), 16, 1, Color.LightGray);
        }

        Raylib.DrawTextEx(font, "Крафт и улучшения (Клик для создания):", new Vector2(x + 360, y + 52), 17, 1, Color.RayWhite);
        int visible = Math.Min(5, data.Recipes.Count - _scrollOffset);
        for (int i = 0; i < visible; i++)
        {
            var rec = data.Recipes[i + _scrollOffset];
            bool can = crafting.CanCraft(rec);
            Rectangle btn = new(x + 360, y + 84 + i * 78, 395, 68);

            Color bg = can ? new Color(52, 78, 48, 255) : new Color(48, 40, 40, 255);
            Raylib.DrawRectangleRec(btn, bg);
            Raylib.DrawRectangleLinesEx(btn, 1, can ? Color.Green : Color.DarkGray);

            Raylib.DrawTextEx(font, rec.Name, new Vector2(btn.X + 10, btn.Y + 8), 16, 1, Color.White);
            string reqText = string.Join(", ", rec.Ingredients.Select(ing => $"{data.Items[ing.ItemId].Name} x{ing.Count}"));
            Raylib.DrawTextEx(font, reqText, new Vector2(btn.X + 10, btn.Y + 36), 15, 1, Color.LightGray);

            if (can && Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), btn) && Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                if (crafting.TryCraft(rec))
                    assets.PlaySound("craft");
            }
        }
    }
}
