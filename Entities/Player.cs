using System.Numerics;
using Raylib_cs;
using WastelandKnight.Systems;

namespace WastelandKnight.Entities;

public class Player
{
    public Vector2 Position = new(160, 520 - 64);
    public int MaxHp = 100;
    public int Hp = 100;
    public float Speed = 175f;
    public bool FacingLeft = false;
    public bool IsMoving = false;
    public float AimAngleDeg = 0f;
    private float _fireTimer = 0f;
    private float _walkAnimTimer = 0f;

    public string GetRequiredAmmoId(string weaponId) => weaponId switch
    {
        "shotgun_pump" => "shotgun_ammo",
        "rifle_m16" => "rifle_ammo",
        _ => "pistol_ammo"
    };

    public void Update(float dt, Vector2 worldMousePos, int mapLength, InventorySystem inv, List<Projectile> projectiles, List<VisualEffect> effects)
    {
        if (_fireTimer > 0) _fireTimer -= dt;

        float moveX = 0f;
        if (Raylib.IsKeyDown(KeyboardKey.A) || Raylib.IsKeyDown(KeyboardKey.Left)) moveX -= 1f;
        if (Raylib.IsKeyDown(KeyboardKey.D) || Raylib.IsKeyDown(KeyboardKey.Right)) moveX += 1f;

        IsMoving = moveX != 0f;
        _walkAnimTimer = IsMoving ? _walkAnimTimer + dt * 8f : 0f;
        Position.X = Math.Clamp(Position.X + moveX * Speed * dt, 32f, mapLength - 96f);

        Vector2 shoulderPos = Position + new Vector2(32, 34);
        Vector2 aimDir = worldMousePos - shoulderPos;
        FacingLeft = aimDir.X < 0;
        AimAngleDeg = MathF.Atan2(aimDir.Y, aimDir.X) * (180f / MathF.PI);

        if (Raylib.IsMouseButtonDown(MouseButton.Left) && _fireTimer <= 0 && aimDir != Vector2.Zero)
        {
            string wId = inv.EquippedWeapon.Id;
            string ammoId = GetRequiredAmmoId(wId);

            if (inv.RemoveItem(ammoId, 1))
            {
                Vector2 dirNorm = Vector2.Normalize(aimDir);
                float barrelLen = wId is "shotgun_pump" or "rifle_m16" ? 42f : 28f;
                Vector2 muzzle = shoulderPos + dirNorm * barrelLen;

                // Вспышка у дула
                effects.Add(new VisualEffect(muzzle, Vector2.Zero, 0.06f, "muzzle_flash"));

                // Вылет латунной гильзы из затвора
                Vector2 shellVel = new((FacingLeft ? 1 : -1) * (45f + Random.Shared.Next(30)), -110f - Random.Shared.Next(40));
                effects.Add(new VisualEffect(shoulderPos + dirNorm * 12f, shellVel, 1.4f, "shell", gravity: true));

                // Дробовик выпускает 5 дробин веером, остальное оружие — 1 пулю
                if (wId == "shotgun_pump")
                {
                    int pelletDmg = inv.EquippedWeapon.Value / 4;
                    for (int i = -2; i <= 2; i++)
                    {
                        float spread = i * 0.07f;
                        Vector2 pDir = new(dirNorm.X * MathF.Cos(spread) - dirNorm.Y * MathF.Sin(spread),
                                           dirNorm.X * MathF.Sin(spread) + dirNorm.Y * MathF.Cos(spread));
                        projectiles.Add(new Projectile(muzzle, pDir, pelletDmg));
                    }
                }
                else
                {
                    projectiles.Add(new Projectile(muzzle, dirNorm, inv.EquippedWeapon.Value));
                }

                _fireTimer = inv.EquippedWeapon.FireRate;
            }
        }

        if (Raylib.IsKeyPressed(KeyboardKey.H) && Hp < MaxHp && inv.RemoveItem("bandage", 1))
            Hp = Math.Min(MaxHp, Hp + 25);
    }

    public void TakeDamage(int rawDamage, int armorDefense)
    {
        Hp = Math.Max(0, Hp - Math.Max(1, rawDamage - armorDefense));
    }

    public void Draw(Texture2D idleTex, Texture2D walkTex, Texture2D gunTex)
    {
        bool useWalkFrame = IsMoving && ((int)_walkAnimTimer % 2 == 1);
        Texture2D activeBody = useWalkFrame ? walkTex : idleTex;

        Raylib.DrawTexturePro(activeBody, new Rectangle(0, 0, FacingLeft ? -64 : 64, 64), new Rectangle(Position.X, Position.Y, 64, 64), Vector2.Zero, 0f, Color.White);

        Vector2 handPos = Position + new Vector2(32, useWalkFrame ? 36 : 35);
        Rectangle srcGun = new(0, 0, gunTex.Width, FacingLeft ? -gunTex.Height : gunTex.Height);
        Rectangle dstGun = new(handPos.X, handPos.Y, gunTex.Width, gunTex.Height);
        Raylib.DrawTexturePro(gunTex, srcGun, dstGun, new Vector2(8, gunTex.Height / 2f), AimAngleDeg, Color.White);
    }
}
