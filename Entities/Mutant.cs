using System.Numerics;
using Raylib_cs;
using WastelandKnight.Core;

namespace WastelandKnight.Entities;

public class Mutant
{
    public Vector2 Position;
    public MutantDef Def;
    public int Hp;
    public int MaxHp;
    public float AttackCooldown;
    public bool FacingRight;
    public bool HasSpottedPlayer;
    public bool IsBrute;
    private float _lookTimer;
    public bool IsAlive => Hp > 0;

    public Mutant(Vector2 pos, MutantDef def, bool isBrute = false)
    {
        Position = pos;
        Def = def;
        IsBrute = isBrute;
        MaxHp = isBrute ? def.Hp * 2 : def.Hp;
        Hp = MaxHp;
        FacingRight = Random.Shared.Next(2) == 0;
        _lookTimer = Random.Shared.Next(1, 4);
    }

    public void Update(Vector2 playerPos, float dt, Action<int> onAttackPlayer)
    {
        if (!IsAlive) return;
        if (AttackCooldown > 0) AttackCooldown -= dt;

        float dx = playerPos.X - Position.X;
        float dist = MathF.Abs(dx);
        bool playerIsInFront = (dx > 0 && FacingRight) || (dx < 0 && !FacingRight);

        if (!HasSpottedPlayer)
        {
            _lookTimer -= dt;
            if (_lookTimer <= 0)
            {
                FacingRight = !FacingRight;
                _lookTimer = 2.5f + Random.Shared.NextSingle() * 2f;
            }

            float detectRange = playerIsInFront ? 380f : 95f;
            if (dist <= detectRange)
                HasSpottedPlayer = true;
            else
                return;
        }

        if (dist > 650f)
        {
            HasSpottedPlayer = false;
            return;
        }

        FacingRight = dx > 0;

        if (dist > 38f)
        {
            Position.X += MathF.Sign(dx) * Def.Speed * dt;
        }
        else if (AttackCooldown <= 0)
        {
            int dmg = IsBrute ? (int)(Def.Damage * 1.5f) : Def.Damage;
            onAttackPlayer(dmg);
            AttackCooldown = 1.1f;
        }
    }

    public void Draw(Texture2D sprite)
    {
        if (!IsAlive) return;
        Rectangle src = new(0, 0, FacingRight ? -64 : 64, 64);
        Rectangle dst = new(Position.X, Position.Y, 64, 64);
        Raylib.DrawTexturePro(sprite, src, dst, Vector2.Zero, 0f, Color.White);

        if (HasSpottedPlayer)
            Raylib.DrawText("!", (int)Position.X + 29, (int)Position.Y - 24, 16, Color.Orange);

        float hpRatio = (float)Hp / MaxHp;
        Raylib.DrawRectangle((int)Position.X + 8, (int)Position.Y - 8, (int)(48 * hpRatio), 4, Color.Red);
    }
}
