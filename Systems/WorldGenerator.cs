using System.Numerics;
using System.Xml.Linq;
using WastelandKnight.Core;
using WastelandKnight.Entities;

namespace WastelandKnight.Systems;

public class WorldGenerator
{
    public int MapLength { get; private set; } = 9600;
    public float GroundY { get; private set; } = 520f;
    public List<float> SkyscraperPositions { get; } = new();
    public List<float> WaterTowerPositions { get; } = new();
    public List<float> HousePositions { get; } = new();
    public List<float> BunkerPositions { get; } = new();
    public List<float> RuinPositions { get; } = new();
    public List<float> TreePositions { get; } = new();
    public List<float> SignPositions { get; } = new();
    public List<float> MountainPositions { get; } = new();
    public List<float> SupermarketPositions { get; } = new();
    public List<float> GasStationPositions { get; } = new();
    public List<float> RadioTowerPositions { get; } = new();
    public HashSet<float> LootedSupermarkets { get; } = new();
    public List<float> RadSignPositions { get; } = new();
    public List<float> CarPositions { get; } = new();
    public List<float> ScrapPositions { get; } = new();
    public List<float> GrassPositions { get; } = new();
    public List<float> PebblePositions { get; } = new();
    public List<float> SnagPositions { get; } = new();
    public List<float> CampfirePositions { get; } = new();
    public List<float> BarrelPositions { get; } = new();

    public void LoadFromPythonXml(XmlDataLoader data, List<LootContainer> crates, List<Mutant> mutants)
    {
        var doc = XDocument.Load("Data/WorldMap.xml");
        var root = doc.Root!;
        MapLength = int.Parse(root.Attribute("length")!.Value);
        GroundY = float.Parse(root.Attribute("groundY")!.Value);

        ReadList(root, "Skyscraper", SkyscraperPositions);
        ReadList(root, "WaterTower", WaterTowerPositions);
        ReadList(root, "House", HousePositions);
        ReadList(root, "Bunker", BunkerPositions);
        ReadList(root, "Ruin", RuinPositions);
        ReadList(root, "DeadTree", TreePositions);
        ReadList(root, "Mountain", MountainPositions);
        ReadList(root, "Supermarket", SupermarketPositions);
        ReadList(root, "GasStation", GasStationPositions);
        ReadList(root, "RadioTower", RadioTowerPositions);
        ReadList(root, "RoadSign", SignPositions);
        ReadList(root, "RadSign", RadSignPositions);
        ReadList(root, "WreckedCar", CarPositions);
        ReadList(root, "ScrapPile", ScrapPositions);
        ReadList(root, "DryGrass", GrassPositions);
        ReadList(root, "Pebble", PebblePositions);
        ReadList(root, "Snag", SnagPositions);
        ReadList(root, "Campfire", CampfirePositions);
        ReadList(root, "Barrel", BarrelPositions);

        foreach (var c in root.Elements("Crate"))
        {
            float x = float.Parse(c.Attribute("x")!.Value);
            var loot = new Dictionary<string, int>();
            foreach (var d in c.Elements("Drop"))
            {
                string id = d.Attribute("id")!.Value;
                int cnt = int.Parse(d.Attribute("count")!.Value);
                loot[id] = loot.GetValueOrDefault(id, 0) + cnt;
            }
            crates.Add(new LootContainer(new Vector2(x, GroundY - 48), loot));
        }

        var mutantDef = data.Mutants.First();
        foreach (var m in root.Elements("MutantSpawn"))
        {
            float x = float.Parse(m.Attribute("x")!.Value);
            bool isBrute = m.Attribute("spriteType")?.Value == "brute";
            mutants.Add(new Mutant(new Vector2(x, GroundY - 64), mutantDef, isBrute));
        }
    }

    private static void ReadList(XElement root, string tag, List<float> target)
    {
        foreach (var el in root.Elements(tag))
            target.Add(float.Parse(el.Attribute("x")!.Value));
    }
}
