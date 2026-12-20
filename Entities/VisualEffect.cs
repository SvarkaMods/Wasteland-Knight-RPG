using System.Numerics;
using Raylib_cs;

namespace WastelandKnight.Entities;

public class VisualEffect
{
    public Vector2 Position;
    public Vector2 Velocity;
    public float Rotation;
    public float AngularSpeed;
    public float LifeTime;
    public bool HasGravity;
    public string TextureKey;

    public VisualEffect(Vector2 pos, Vector2 vel, float life, string texKey, bool gravity = false)
    {
        Position = pos;
        Velocity = vel;
        LifeTime = life;
        TextureKey = texKey;
        HasGravity = gravity;
        AngularSpeed = gravity ? (Random.Shared.NextSingle() - 0.5f) * 720f : 0f;
    }

    public void Update(float dt, float groundY)
    {
        LifeTime -= dt;
        if (HasGravity)
        {
            Velocity.Y += 480f * dt;
            if (Position.Y >= groundY - 3)
            {
                Position.Y = groundY - 3;
                Velocity.X *= 0.6f;
                Velocity.Y = -Velocity.Y * 0.35f;
                AngularSpeed *= 0.4f;
            }
        }
        Position += Velocity * dt;
        Rotation += AngularSpeed * dt;
    }

    public void Draw(Texture2D tex)
    {
        Rectangle src = new(0, 0, tex.Width, tex.Height);
        Rectangle dst = new(Position.X, Position.Y, tex.Width, tex.Height);
        Raylib.DrawTexturePro(tex, src, dst, new Vector2(tex.Width / 2f, tex.Height / 2f), Rotation, Color.White);
    }
}
