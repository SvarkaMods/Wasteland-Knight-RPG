using System.Numerics;
using Raylib_cs;

namespace WastelandKnight.Entities;

public class Projectile
{
    public Vector2 Position;
    public Vector2 Velocity;
    public int Damage;
    public float LifeTime = 1.2f;
    public bool IsAlive => LifeTime > 0;

    public Projectile(Vector2 pos, Vector2 dir, int damage)
    {
        Position = pos;
        Velocity = Vector2.Normalize(dir) * 260f;
        Damage = damage;
    }

    public void Update(float dt)
    {
        Position += Velocity * dt;
        LifeTime -= dt;
    }

    public void Draw()
    {
        Raylib.DrawRectangle((int)Position.X - 1, (int)Position.Y - 1, 3, 3, Color.Yellow);
    }
}
