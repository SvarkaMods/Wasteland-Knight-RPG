using System.Numerics;
using Raylib_cs;

namespace WastelandKnight.Entities;

public class LootContainer
{
    public Vector2 Position;
    public Dictionary<string, int> Items;
    public bool IsEmpty => Items.Count == 0;

    public LootContainer(Vector2 pos, Dictionary<string, int> items)
    {
        Position = pos;
        Items = items;
    }

    public void Draw(Texture2D sprite)
    {
        Color tint = IsEmpty ? new Color(120, 120, 120, 180) : Color.White;
        Raylib.DrawTextureV(sprite, Position, tint);
    }
}
