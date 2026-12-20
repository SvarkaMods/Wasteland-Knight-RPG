import os
import zlib
import struct

ROOT_DIR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SPRITES_DIR = os.path.join(ROOT_DIR, "Assets", "Sprites")
os.makedirs(SPRITES_DIR, exist_ok=True)

def save_png(filename, width, height, pixels):
    filepath = os.path.join(SPRITES_DIR, filename)
    if os.path.exists(filepath):
        print(f"Пропущен: {filename}")
        return

    raw_data = bytearray()
    for y in range(height):
        raw_data.append(0)
        for x in range(width):
            r, g, b, a = pixels[y * width + x]
            raw_data.extend((r, g, b, a))

    def chunk(tag, data):
        return struct.pack("!I", len(data)) + tag + data + struct.pack("!I", zlib.crc32(tag + data) & 0xffffffff)

    ihdr = struct.pack("!IIBBBBB", width, height, 8, 6, 0, 0, 0)
    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", ihdr) + chunk(b"IDAT", zlib.compress(bytes(raw_data), 9)) + chunk(b"IEND", b"")
    with open(filepath, "wb") as f:
        f.write(png)
    print(f"Создан спрайт: {filename}")

class PixelCanvas:
    def __init__(self, w, h, bg=(0, 0, 0, 0)):
        self.w = w
        self.h = h
        self.px = [bg] * (w * h)

    def set(self, x, y, col):
        if 0 <= x < self.w and 0 <= y < self.h:
            self.px[y * self.w + x] = col

    def rect(self, x0, y0, w, h, col):
        for y in range(y0, y0 + h):
            for x in range(x0, x0 + w):
                self.set(x, y, col)

    def box(self, x0, y0, w, h, fill, outline):
        self.rect(x0, y0, w, h, fill)
        for x in range(x0, x0 + w):
            self.set(x, y0, outline)
            self.set(x, y0 + h - 1, outline)
        for y in range(y0, y0 + h):
            self.set(x0, y, outline)
            self.set(x0 + w - 1, y, outline)

# 1. Здание Больницы выживших (320x180)
def build_hospital():
    c = PixelCanvas(320, 180)
    out = (26, 24, 26, 255)
    wall = (168, 166, 162, 255)
    shade = (128, 126, 124, 255)
    red_cross = (188, 44, 44, 255)
    win_warm = (238, 198, 108, 255) # Тёплый свет в окнах!

    c.box(14, 34, 292, 146, wall, out)
    c.box(8, 22, 304, 14, (74, 76, 80, 255), out)
    # Красный крест на фасаде
    c.rect(152, 44, 16, 44, red_cross)
    c.rect(138, 58, 44, 16, red_cross)

    # Тёплые освещённые окна убежища
    for wx in:
        c.box(wx, 54, 28, 32, win_warm, out)
        c.box(wx, 104, 28, 32, win_warm, out)

    # Вход и навес
    c.box(134, 108, 52, 72, (64, 52, 44, 255), out)
    c.box(124, 98, 72, 10, (56, 82, 96, 255), out)
    save_png("hospital.png", 320, 180, c.px)

# 2. NPC Доктор Марта (64x64)
def build_npc_doctor():
    c = PixelCanvas(64, 64)
    out = (28, 22, 24, 255)
    hair = (92, 78, 74, 255)
    skin = (238, 198, 172, 255)
    coat = (212, 214, 216, 255)
    cross = (185, 45, 45, 255)
    c.box(22, 10, 20, 16, hair, out)
    c.box(24, 14, 15, 11, skin, out)
    c.rect(28, 18, 2, 3, out); c.rect(34, 18, 2, 3, out)
    c.box(21, 26, 22, 26, coat, out)
    c.rect(35, 32, 5, 2, cross); c.rect(37, 30, 2, 5, cross)
    c.box(24, 52, 6, 10, (48, 46, 48, 255), out)
    c.box(33, 52, 6, 10, (48, 46, 48, 255), out)
    save_png("npc_doctor.png", 64, 64, c.px)

# 3. NPC Торговец-оружейник Кайл (64x64)
def build_npc_trader():
    c = PixelCanvas(64, 64)
    out = (26, 22, 20, 255)
    hat = (88, 62, 44, 255)
    skin = (224, 182, 152, 255)
    vest = (118, 86, 54, 255)
    shirt = (74, 82, 72, 255)
    c.box(18, 10, 28, 5, hat, out)
    c.box(23, 6, 18, 5, hat, out)
    c.box(24, 15, 15, 11, skin, out)
    c.rect(28, 18, 2, 3, out); c.rect(34, 18, 2, 3, out)
    c.box(21, 26, 22, 24, shirt, out)
    c.box(23, 26, 18, 20, vest, out)
    c.box(24, 50, 6, 12, (48, 44, 42, 255), out)
    c.box(33, 50, 6, 12, (48, 44, 42, 255), out)
    save_png("npc_trader.png", 64, 64, c.px)

# 4. Луна для ночного неба (72x72)
def build_moon():
    c = PixelCanvas(72, 72)
    cx, cy = 36, 36
    for y in range(72):
        for x in range(72):
            d = ((x - cx)**2 + (y - cy)**2)**0.5
            if d < 22:
                c.set(x, y, (226, 232, 244, 255))
            elif d < 32:
                c.set(x, y, (140, 160, 195, 80))
    save_png("wasteland_moon.png", 72, 72, c.px)

if __name__ == "__main__":
    build_hospital()
    build_npc_doctor()
    build_npc_trader()
    build_moon()
