using System.Globalization;
using System.Xml.Linq;

namespace WastelandKnight.Core;

public record ItemDef(string Id, string Name, string Type, int MaxStack, int Heal = 0);
public record EquipmentDef(string Id, string Name, string Category, int Tier, int Value, float FireRate = 0.5f);
public record IngredientDef(string ItemId, int Count);
public record RecipeDef(string Id, string ResultId, string ResultType, string Name, List<IngredientDef> Ingredients);
public record MutantDef(string Id, string Name, int Hp, int Damage, float Speed, string[] LootTable);

public class XmlDataLoader
{
    public Dictionary<string, ItemDef> Items { get; } = new();
    public Dictionary<string, EquipmentDef> Equipment { get; } = new();
    public List<RecipeDef> Recipes { get; } = new();
    public List<MutantDef> Mutants { get; } = new();

    private static XDocument SafeLoad(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Не найден XML-файл: {path}");
        string text = File.ReadAllText(path).Trim();
        if (string.IsNullOrWhiteSpace(text))
            throw new InvalidDataException($"XML-файл пустой (0 байт): {path}");
        return XDocument.Parse(text);
    }

    public void LoadAll(string dataFolder = "Data")
    {
        var itemsDoc = SafeLoad(Path.Combine(dataFolder, "Items.xml"));
        foreach (var el in itemsDoc.Root!.Elements("Item"))
        {
            string id = el.Attribute("id")!.Value;
            Items[id] = new ItemDef(
                id,
                el.Attribute("name")!.Value,
                el.Attribute("type")!.Value,
                int.Parse(el.Attribute("maxStack")!.Value),
                int.Parse(el.Attribute("heal")?.Value ?? "0")
            );
        }

        var eqDoc = SafeLoad(Path.Combine(dataFolder, "Equipment.xml"));
        foreach (var el in eqDoc.Root!.Elements())
        {
            string id = el.Attribute("id")!.Value;
            string cat = el.Name.LocalName;
            int val = cat switch
            {
                "Armor" => int.Parse(el.Attribute("defense")!.Value),
                "Backpack" => int.Parse(el.Attribute("slots")!.Value),
                "Weapon" => int.Parse(el.Attribute("damage")!.Value),
                _ => 0
            };
            float rate = float.Parse(el.Attribute("fireRate")?.Value ?? "0.5", CultureInfo.InvariantCulture);
            Equipment[id] = new EquipmentDef(id, el.Attribute("name")!.Value, cat, int.Parse(el.Attribute("tier")!.Value), val, rate);
        }

        var recDoc = SafeLoad(Path.Combine(dataFolder, "Recipes.xml"));
        foreach (var el in recDoc.Root!.Elements("Recipe"))
        {
            var ings = el.Elements("Ingredient")
                .Select(i => new IngredientDef(i.Attribute("itemId")!.Value, int.Parse(i.Attribute("count")!.Value)))
                .ToList();
            Recipes.Add(new RecipeDef(
                el.Attribute("id")!.Value,
                el.Attribute("resultId")!.Value,
                el.Attribute("resultType")!.Value,
                el.Attribute("name")!.Value,
                ings
            ));
        }

        var mutDoc = SafeLoad(Path.Combine(dataFolder, "Mutants.xml"));
        foreach (var el in mutDoc.Root!.Elements("Mutant"))
        {
            Mutants.Add(new MutantDef(
                el.Attribute("id")!.Value,
                el.Attribute("name")!.Value,
                int.Parse(el.Attribute("hp")!.Value),
                int.Parse(el.Attribute("damage")!.Value),
                float.Parse(el.Attribute("speed")!.Value, CultureInfo.InvariantCulture),
                el.Attribute("lootTable")!.Value.Split(',')
            ));
        }
    }
}
