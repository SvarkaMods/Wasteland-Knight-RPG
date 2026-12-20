using System.Net.Sockets;
using System.Text;
using Raylib_cs;

namespace WastelandKnight.Core;

public class AssetManager
{
    private readonly Dictionary<string, Texture2D> _textures = new();
    private readonly UdpClient _soundUdp = new();
    public Font RussianFont { get; private set; }

    public Texture2D Get(string key) => _textures[key];

    public void PlaySound(string soundName)
    {
        try
        {
            byte[] bytes = Encoding.UTF8.GetBytes(soundName);
            _soundUdp.Send(bytes, bytes.Length, "127.0.0.1", 45123);
        }
        catch { }
    }

    public void LoadFontWithCyrillic()
    {
        // Загружаем символы ASCII + Кириллица
        List<int> codepoints = new();
        for (int i = 32; i <= 126; i++) codepoints.Add(i);
        for (int i = 0x0400; i <= 0x04FF; i++) codepoints.Add(i);

        string[] fontCandidates =
        {
            @"C:\Windows\Fonts\consola.ttf",
            @"C:\Windows\Fonts\arial.ttf",
            @"C:\Windows\Fonts\segoeui.ttf"
        };

        string? found = fontCandidates.FirstOrDefault(File.Exists);
        if (found != null)
        {
            RussianFont = Raylib.LoadFontEx(found, 24, codepoints.ToArray(), codepoints.Count);
            Raylib.SetTextureFilter(RussianFont.Texture, TextureFilter.Point);
        }
        else
        {
            RussianFont = Raylib.GetFontDefault();
        }
    }

    public void LoadAllTextures()
    {
        (string Key, string File, int W, int H, Color Fallback)[] list =
        {
            ("player", "player_idle.png", 64, 64, Color.Orange),
            ("player_walk", "player_walk.png", 64, 64, Color.Orange),
            ("pistol", "pistol.png", 36, 18, Color.DarkGray),
            ("pistol_heavy", "pistol_heavy.png", 36, 18, Color.Gray),
            ("shotgun", "shotgun.png", 52, 18, Color.Brown),
            ("m16", "m16.png", 56, 20, Color.DarkGray),
            ("shell", "shell_casing.png", 8, 4, Color.Gold),
            ("muzzle_flash", "muzzle_flash.png", 24, 24, Color.Yellow),
            ("blood", "blood_splat.png", 24, 24, Color.Red),
            ("ground", "ground_road.png", 64, 64, Color.Brown),
            ("crate", "loot_crate.png", 48, 48, Color.Gold),
            ("mutant", "mutant.png", 64, 64, Color.Green),
            ("mutant_brute", "mutant_brute.png", 64, 64, Color.DarkGreen),
            ("mountain", "mountains.png", 360, 180, Color.DarkGray),
            ("supermarket", "supermarket.png", 260, 150, Color.Blue),
            ("gas_station", "gas_station.png", 200, 125, Color.Red),
            ("radio_tower", "radio_tower.png", 90, 260, Color.DarkGray),
            ("ruin", "ruin_prop.png", 96, 96, Color.Gray),
            ("barrel", "barrel_rust.png", 48, 48, Color.Maroon),
            ("campfire", "campfire.png", 48, 48, Color.Orange),
            ("tree", "dead_tree.png", 96, 128, Color.DarkBrown),
            ("sign", "road_sign.png", 48, 80, Color.Yellow),
            ("rad_sign", "radiation_sign.png", 48, 80, Color.Yellow),
            ("grass", "dry_grass.png", 32, 24, Color.Beige),
            ("snag", "snag_log.png", 64, 32, Color.Brown),
            ("skyscraper", "skyscraper_ruin.png", 160, 280, Color.DarkGray),
            ("tower", "water_tower.png", 110, 220, Color.DarkGray),
            ("house", "abandoned_house.png", 160, 130, Color.Brown),
            ("bunker", "bunker_entrance.png", 160, 140, Color.Gray),
            ("car", "wrecked_car.png", 128, 56, Color.Maroon),
            ("sun", "wasteland_sun.png", 96, 96, Color.Gold),
            ("cloud", "dust_cloud.png", 128, 48, Color.LightGray),
            ("scrap", "scrap_pile.png", 64, 40, Color.Orange),
            ("pebbles", "road_pebbles.png", 32, 16, Color.DarkBrown)
        };

        foreach (var item in list)
        {
            string path = Path.Combine("Assets", "Sprites", item.File);
            if (File.Exists(path))
            {
                var tex = Raylib.LoadTexture(path);
                Raylib.SetTextureFilter(tex, TextureFilter.Point);
                _textures[item.Key] = tex;
            }
            else
            {
                var img = Raylib.GenImageColor(item.W, item.H, item.Fallback);
                _textures[item.Key] = Raylib.LoadTextureFromImage(img);
                Raylib.UnloadImage(img);
            }
        }
    }
}
