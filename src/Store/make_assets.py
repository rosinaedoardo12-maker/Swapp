"""Disegna il logo di Swapp (quadrato blu, due frecce opposte) nelle misure richieste da Microsoft Store e per Swapp.ico.

Uso: python src/Store/make_assets.py
"""
from pathlib import Path
from PIL import Image, ImageDraw

OUT = Path(__file__).resolve().parent / "Assets"
ICO = Path(__file__).resolve().parents[1] / "Swapp" / "Swapp.ico"
BLUE = (27, 85, 131, 255)          # Blu Swapp #1B5583
LIGHT = (143, 190, 232, 255)       # freccia inferiore, azzurro chiaro
WHITE = (255, 255, 255, 255)


def arrow(draw, k, y, x0, x1, pointing_right, color, width=36, head=68):
    """Freccia con asta e punta a V, terminali arrotondati (disegno 512 x 512)."""
    tip, tail = (x1, x0) if pointing_right else (x0, x1)
    back = tip - head if pointing_right else tip + head
    segments = [((tail, y), (tip, y)), ((back, y - head), (tip, y)), ((back, y + head), (tip, y))]
    r = width / 2
    for (ax, ay), (bx, by) in segments:
        draw.line([(ax * k, ay * k), (bx * k, by * k)], fill=color, width=round(width * k))
        for x, yy in ((ax, ay), (bx, by)):
            draw.ellipse(((x - r) * k, (yy - r) * k, (x + r) * k, (yy + r) * k), fill=color)


def mark(size):
    scale = 8 if size < 512 else 4
    big = size * scale
    k = big / 512
    image = Image.new("RGBA", (big, big), BLUE[:3] + (0,))
    draw = ImageDraw.Draw(image)
    draw.rounded_rectangle((0, 0, big - 1, big - 1), radius=112 * k, fill=BLUE)
    arrow(draw, k, 190, 118, 394, True, WHITE)
    arrow(draw, k, 322, 118, 394, False, LIGHT)
    return image.resize((size, size), Image.LANCZOS)


def canvas(width, height, share):
    image = Image.new("RGBA", (width, height), (0, 0, 0, 0))
    logo = mark(round(min(width, height) * share))
    image.paste(logo, ((width - logo.width) // 2, (height - logo.height) // 2))
    return image


def main():
    OUT.mkdir(exist_ok=True)
    for old in OUT.glob("*.png"):
        old.unlink()
    for scale in (100, 125, 150, 200, 400):
        for name, width, height, share in (
            ("Square44x44Logo", 44, 44, 1.0),
            ("Square71x71Logo", 71, 71, 0.6),
            ("Square150x150Logo", 150, 150, 0.5),
            ("Square310x310Logo", 310, 310, 0.5),
            ("Wide310x150Logo", 310, 150, 0.6),
            ("StoreLogo", 50, 50, 1.0),
        ):
            w, h = round(width * scale / 100 + 1e-6), round(height * scale / 100 + 1e-6)
            canvas(w, h, share).save(OUT / f"{name}.scale-{scale}.png", optimize=True)
    for size in (16, 20, 24, 30, 32, 36, 40, 48, 60, 64, 72, 80, 96, 256):
        for suffix in ("", "_altform-unplated", "_altform-lightunplated"):
            mark(size).save(OUT / f"Square44x44Logo.targetsize-{size}{suffix}.png", optimize=True)
    mark(256).save(ICO, sizes=[(s, s) for s in (16, 24, 32, 48, 64, 128, 256)])


if __name__ == "__main__":
    main()
