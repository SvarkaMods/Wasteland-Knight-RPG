using System.Numerics;
using Raylib_cs;
using WastelandKnight.Entities;
using WastelandKnight.Systems;
using WastelandKnight.UI;

namespace WastelandKnight.Core;

public class GameEngine
{
    private readonly XmlDataLoader _data = new();
    private readonly WorldGenerator _world = new();
    private readonly AssetManager _assets = new();
    private readonly HudRenderer _hud = new();
    private readonly CraftMenuUI _craftMenu = new();
    private readonly Player _player = new();
    private readonly List<LootContainer> _crates = new();
    private readonly List<Mutant> _mutants = new();
    private readonly List<Projectile> _projectiles = new();
    private readonly List<VisualEffect> _effects = new();

    private InventorySystem _inv = null!;
    private CraftingSystem _craft = null!;
    private FollowCamera _cam = null!;
    private string _statusMsg = "Ходьба [A/D] | Стрельба [ЛКМ] | Оружие [1-3/Колёсико] | Лут [E] | Крафт [C] | Костёр [R]";
    private float _msgTimer = 8f, _cloudOffset = 0f;
    private string _fatalError = "";

    public void Run()
    {
        Raylib.SetConfigFlags(ConfigFlags.VSyncHint | ConfigFlags.UndecoratedWindow);
        int sw = Math.Max(1280, Raylib.GetMonitorWidth(0)), sh = Math.Max(720, Raylib.GetMonitorHeight(0));
        Raylib.InitWindow(sw, sh, "Wasteland Knight RPG (.NET 10)");
        Raylib.SetTargetFPS(60);
        Raylib.SetExitKey(KeyboardKey.Null);

        try
        {
            Directory.SetCurrentDirectory(AppContext.BaseDirectory);
            _assets.LoadFontWithCyrillic();
            _data.LoadAll();
            _world.LoadFromPythonXml(_data, _crates, _mutants);
            _inv = new InventorySystem(_data);
            _craft = new CraftingSystem(_data, _inv);
            _cam = new FollowCamera(sw, sh);
            _assets.LoadAllTextures();
        }
        catch (Exception ex) { File.WriteAllText("error_log.txt", _fatalError = ex.ToString()); }

        while (!Raylib.WindowShouldClose() && !Raylib.IsKeyPressed(KeyboardKey.F10))
        {
            Update(Math.Min(Raylib.GetFrameTime(), 0.05f));
            Draw();
        }

        _assets.PlaySound("EXIT");
        Raylib.CloseWindow();
        Environment.Exit(0);
    }

    private void Update(float dt)
    {
        if (!string.IsNullOrEmpty(_fatalError)) return;
        if (Raylib.IsKeyPressed(KeyboardKey.F11)) Raylib.ToggleFullscreen();
        if (Raylib.IsKeyPressed(KeyboardKey.C)) _craftMenu.IsOpen = !_craftMenu.IsOpen;

        _cloudOffset += dt * 10f;
        if ((_msgTimer -= dt) <= 0) _statusMsg = "";
        if (_craftMenu.IsOpen || _player.Hp <= 0) return;

        // Переключение оружия (1-3 или колёсико)
        float wheel = Raylib.GetMouseWheelMove();
        bool switched = (Raylib.IsKeyPressed(KeyboardKey.One) && _inv.SelectWeapon(0)) ||
                        (Raylib.IsKeyPressed(KeyboardKey.Two) && _inv.SelectWeapon(1)) ||
                        (Raylib.IsKeyPressed(KeyboardKey.Three) && _inv.SelectWeapon(2)) ||
                        (wheel != 0 && _inv.CycleWeapon(wheel > 0 ? 1 : -1));
        if (switched) { _assets.PlaySound("switch_weapon"); ShowMsg($"Оружие: {_inv.EquippedWeapon.Name}"); }

        int prevBullets = _projectiles.Count, prevHp = _player.Hp;
        _player.Update(dt, _cam.ScreenToWorld(Raylib.GetMousePosition()), _world.MapLength, _inv, _projectiles, _effects);
        _cam.Update(_player.Position, dt);

        if (_projectiles.Count > prevBullets)
            _assets.PlaySound(_inv.EquippedWeapon.Id switch { "shotgun_pump" => "shotgun", "rifle_m16" => "m16", _ => "pistol" });

        if (_player.Hp > prevHp) { _assets.PlaySound("heal"); ShowMsg("Использован бинт (+25 HP)"); }

        if (Raylib.IsKeyPressed(KeyboardKey.R) && _world.CampfirePositions.Any(fx => MathF.Abs(fx - _player.Position.X) < 70f))
        {
            _player.Hp = _player.MaxHp;
            _assets.PlaySound("heal");
            ShowMsg("Вы отдохнули у костра. HP восстановлено!");
        }

        if (Raylib.IsKeyPressed(KeyboardKey.E)) HandleLooting();
        UpdateCombat(dt);

        foreach (var ef in _effects) ef.Update(dt, _world.GroundY);
        _effects.RemoveAll(e => e.LifeTime <= 0);
    }

    private void HandleLooting()
    {
        float sx = _world.SupermarketPositions.FirstOrDefault(x => !_world.LootedSupermarkets.Contains(x) && MathF.Abs(x + 130f - _player.Position.X) < 110f, -1f);
        if (sx >= 0)
        {
            _world.LootedSupermarkets.Add(sx);
            _assets.PlaySound("loot");
            string[] pool = ["gun_parts", "shotgun_ammo", "rifle_ammo", "bandage", "scrap_metal"];
            for (int i = 0; i < 3; i++) _inv.AddItem(pool[Random.Shared.Next(pool.Length)], 3);
            ShowMsg("Супермаркет обыскан: получены припасы!");
            return;
        }

        foreach (var crate in _crates.Where(c => !c.IsEmpty && MathF.Abs(c.Position.X - _player.Position.X) < 60f))
            foreach (var kv in crate.Items.ToList())
                if (_inv.AddItem(kv.Key, kv.Value)) { _assets.PlaySound("loot"); ShowMsg($"Найдено: {_data.Items[kv.Key].Name} x{kv.Value}"); crate.Items.Remove(kv.Key); }
                else ShowMsg("Рюкзак полон! Улучшите его [C].");
    }

    private void UpdateCombat(float dt)
    {
        foreach (var p in _projectiles)
        {
            p.Update(dt);
            var hit = _mutants.FirstOrDefault(m => m.IsAlive && Vector2.Distance(p.Position, m.Position + new Vector2(32, 32)) < 26f);
            if (hit == null) continue;

            hit.Hp -= p.Damage;
            hit.HasSpottedPlayer = true;
            p.LifeTime = 0;
            _effects.Add(new VisualEffect(p.Position, Vector2.Zero, 0.22f, "blood"));

            if (!hit.IsAlive)
            {
                _assets.PlaySound("mutant_die");
                string drop = hit.Def.LootTable[Random.Shared.Next(hit.Def.LootTable.Length)];
                _inv.AddItem(drop, 2);
                ShowMsg($"Мутант убит! Добыча: {_data.Items[drop].Name} x2");
            }
            else _assets.PlaySound("mutant_hit");
        }
        _projectiles.RemoveAll(p => !p.IsAlive);

        foreach (var m in _mutants)
            m.Update(_player.Position, dt, dmg => { _player.TakeDamage(dmg, _inv.EquippedArmor.Value); _assets.PlaySound("player_hurt"); });
    }

    private void Draw()
    {
        Raylib.BeginDrawing();
        if (!string.IsNullOrEmpty(_fatalError))
        {
            Raylib.ClearBackground(Color.Black);
            Raylib.DrawText($"ERROR (error_log.txt, F10 exit):\n{_fatalError}", 20, 20, 16, Color.Red);
            Raylib.EndDrawing();
            return;
        }

        int sw = Raylib.GetScreenWidth(), sh = Raylib.GetScreenHeight();
        Raylib.DrawRectangleGradientV(0, 0, sw, sh, new Color(46, 38, 42, 255), new Color(112, 82, 64, 255));
        Raylib.DrawTexture(_assets.Get("sun"), sw - 260, 75, Color.White);
        for (int cx = -200; cx < sw + 400; cx += 360)
            Raylib.DrawTexture(_assets.Get("cloud"), (int)((cx + _cloudOffset) % (sw + 500)) - 150, 90 + (Math.Abs(cx) % 55), Color.White);

        Raylib.BeginMode2D(_cam.Camera);

        (IEnumerable<float> Pos, string Key, int H, Color Tint)[] bgLayers =
        [
            (_world.MountainPositions, "mountain", 180, new Color(165, 155, 150, 255)),
            (_world.SkyscraperPositions, "skyscraper", 280, new Color(175, 165, 160, 255)),
            (_world.WaterTowerPositions, "tower", 220, new Color(185, 175, 170, 255)),
            (_world.RadioTowerPositions, "radio_tower", 260, new Color(185, 175, 170, 255)),
            (_world.SupermarketPositions, "supermarket", 150, Color.White),
            (_world.GasStationPositions, "gas_station", 125, Color.White),
            (_world.HousePositions, "house", 130, new Color(210, 200, 195, 255)),
            (_world.BunkerPositions, "bunker", 140, Color.White),
            (_world.RuinPositions, "ruin", 96, new Color(195, 185, 175, 255)),
            (_world.TreePositions, "tree", 128, Color.White),
            (_world.SignPositions, "sign", 80, Color.White),
            (_world.RadSignPositions, "rad_sign", 80, Color.White)
        ];
        foreach (var l in bgLayers) DrawProps(l.Pos, l.Key, l.H, l.Tint);

        for (int x = -320; x < _world.MapLength + 320; x += 64)
        {
            Raylib.DrawTexture(_assets.Get("ground"), x, (int)_world.GroundY, Color.White);
            Raylib.DrawRectangle(x, (int)_world.GroundY + 64, 64, 300, new Color(46, 38, 32, 255));
        }

        (IEnumerable<float> Pos, string Key, int H)[] fgLayers =
        [
            (_world.PebblePositions, "pebbles", 6), (_world.CarPositions, "car", 56),
            (_world.SnagPositions, "snag", 32), (_world.GrassPositions, "grass", 24),
            (_world.ScrapPositions, "scrap", 40), (_world.CampfirePositions, "campfire", 48),
            (_world.BarrelPositions, "barrel", 48)
        ];
        foreach (var l in fgLayers) DrawProps(l.Pos, l.Key, l.H, Color.White);

        foreach (var crate in _crates) crate.Draw(_assets.Get("crate"));
        foreach (var m in _mutants) m.Draw(_assets.Get(m.IsBrute ? "mutant_brute" : "mutant"));

        string gunKey = _inv.EquippedWeapon.Id switch { "shotgun_pump" => "shotgun", "rifle_m16" => "m16", "pistol_heavy" => "pistol_heavy", _ => "pistol" };
        _player.Draw(_assets.Get("player"), _assets.Get("player_walk"), _assets.Get(gunKey));

        foreach (var p in _projectiles) p.Draw();
        foreach (var ef in _effects) ef.Draw(_assets.Get(ef.TextureKey));

        Raylib.EndMode2D();

        _hud.Draw(_assets.RussianFont, _player, _inv, _statusMsg);
        _craftMenu.DrawAndHandle(_assets.RussianFont, _data, _inv, _craft, _assets);
        if (_player.Hp <= 0) Raylib.DrawTextEx(_assets.RussianFont, "ВЫ ПОГИБЛИ В ПУСТОШИ ([F10] выход)", new Vector2(sw / 2 - 210, sh / 2), 28, 1, Color.Red);

               Raylib.EndDrawing();
    }

    private void DrawProps(IEnumerable<float> positions, string key, int height, Color tint)
    {
        var tex = _assets.Get(key);
        int y = (int)_world.GroundY - height;
        foreach (float x in positions)
            Raylib.DrawTexture(tex, (int)x, y, tint);
    }

    private void ShowMsg(string msg)
    {
        _statusMsg = msg;
        _msgTimer = 4.5f;
    }
}

