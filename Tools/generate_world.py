import os
import random
import xml.etree.ElementTree as ET

ROOT_DIR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DATA_DIR = os.path.join(ROOT_DIR, "Data")
os.makedirs(DATA_DIR, exist_ok=True)
WORLD_XML = os.path.join(DATA_DIR, "WorldMap.xml")

def generate_wasteland_map():
    length = 12000
    root = ET.Element("WastelandMap", length=str(length), groundY="520")

    # Горы на дальнем горизонте (редко и величественно)
    for x in range(0, length, 850):
        ET.SubElement(root, "Mountain", x=str(x + random.randint(-80, 80)))

    # Высокие ориентиры (небоскрёбы, башни, радиовышки) — редко, каждые ~1100px
    for x in range(450, length - 400, 1150):
        tag = random.choice(["Skyscraper", "WaterTower", "RadioTower"])
        ET.SubElement(root, tag, x=str(x + random.randint(-90, 90)))

    # Здания вдоль дороги (редко, каждые ~850px) + особые локации Супермаркет
    for x in range(600, length - 600, 880):
        r = random.random()
        if r < 0.28:
            ET.SubElement(root, "Supermarket", x=str(x))
        elif r < 0.50:
            ET.SubElement(root, "GasStation", x=str(x))
        elif r < 0.75:
            ET.SubElement(root, "House", x=str(x))
        else:
            ET.SubElement(root, "Ruin", x=str(x))

    ET.SubElement(root, "Bunker", x=str(length - 320))

    # Деревья, машины и знаки
    for x in range(300, length - 300, 480):
        tag = random.choice(["DeadTree", "WreckedCar", "RadSign", "RoadSign"])
        ET.SubElement(root, tag, x=str(x + random.randint(-60, 60)))

    # Мелкие детали дороги
    for x in range(80, length - 100, 150):
        ET.SubElement(root, "DryGrass", x=str(x + random.randint(-25, 25)))
        ET.SubElement(root, "Pebble", x=str(x + random.randint(-30, 30)))
        if random.random() < 0.22:
            ET.SubElement(root, "ScrapPile", x=str(x + random.randint(-20, 20)))

    # Костры выживших
    for fx in (700, 2600, 4800, 7100, 9400, 11300):
        ET.SubElement(root, "Campfire", x=str(fx))

    # Ящики с лутом
    loot_pool = ["scrap_metal", "worn_cloth", "gun_parts", "pistol_ammo", "shotgun_ammo", "rifle_ammo", "bandage"]
    for _ in range(42):
        x = random.randint(450, length - 350)
        crate = ET.SubElement(root, "Crate", x=str(x))
        ET.SubElement(crate, "Drop", id=random.choice(loot_pool), count=str(random.randint(2, 5)))
        ET.SubElement(crate, "Drop", id=random.choice(loot_pool), count=str(random.randint(2, 5)))

    # Мутанты
    for _ in range(32):
        x = random.randint(750, length - 350)
        m_type = "brute" if x > 3200 and random.random() < 0.45 else "ghoul"
        ET.SubElement(root, "MutantSpawn", id="wasteland_ghoul", spriteType=m_type, x=str(x))

    tree = ET.ElementTree(root)
    ET.indent(tree, space="  ")
    tree.write(WORLD_XML, encoding="utf-8", xml_declaration=True)
    print(f"Просторная карта пустоши ({length}px) с горами и супермаркетами готова!")

if __name__ == "__main__":
    generate_wasteland_map()
