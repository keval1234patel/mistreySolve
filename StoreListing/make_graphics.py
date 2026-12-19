"""Make the Google Play graphics for Junior Detective.

    python make_graphics.py

Makes, next to this script:
  graphics/icon-512.png                   512 x 512 app icon (full square: Play rounds the corners itself)
  graphics/feature-graphic-1024x500.png   the banner at the top of the store page
  screenshots/<name>.png                  every phone capture in screenshots/raw/, made 2:1 (2400 x 1200)

Play's screenshot rule: the long side may be at most twice the short side. The phone's 2400 x 1080 captures are
wider than that, so each gets a thin navy bar above and below (nothing is cut off).
Needs Pillow (pip install pillow).
"""
import glob
import os

from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
PROJECT = os.path.dirname(HERE)
ICONS = os.path.join(PROJECT, "Assets", "Common", "Icons")
FONT = os.path.join(PROJECT, "Assets", "Common", "Resources", "Fonts", "Fredoka-Medium.ttf")

NAVY = (26, 31, 51)          # the icon's background, also the game's panel colour
GOLD = (255, 214, 92)        # the magnifier's gold
WHITE = (255, 255, 255)
SOFT = (200, 208, 230)


def magnifier(size):
    """The magnifier from the icon's front layer, scaled so its longest side is `size` pixels."""
    front = Image.open(os.path.join(ICONS, "icon_front.png")).convert("RGBA")
    art = front.crop(front.getbbox())
    scale = size / max(art.size)
    return art.resize((round(art.width * scale), round(art.height * scale)), Image.LANCZOS)


def make_icon(path):
    icon = Image.new("RGBA", (512, 512), NAVY + (255,))
    art = magnifier(330)
    icon.alpha_composite(art, ((512 - art.width) // 2, (512 - art.height) // 2))
    icon.save(path)


def make_feature_graphic(path):
    w, h = 1024, 500
    banner = Image.new("RGBA", (w, h), NAVY + (255,))
    draw = ImageDraw.Draw(banner)

    # A soft glow of gold dots, like the game's sparkles
    for x, y, r in [(80, 70, 5), (930, 60, 4), (980, 420, 6), (60, 430, 4), (520, 40, 3), (700, 460, 4), (880, 250, 3)]:
        draw.ellipse((x - r, y - r, x + r, y + r), fill=GOLD + (255,))

    # The magnifier on the left (Play may cover the middle bottom with a play button only if there is a video)
    art = magnifier(300)
    banner.alpha_composite(art, (90, (h - art.height) // 2))

    # The name and a short line on the right
    title_font = ImageFont.truetype(FONT, 84)
    line_font = ImageFont.truetype(FONT, 38)
    x = 430
    draw.text((x, 120), "Junior", font=title_font, fill=WHITE)
    draw.text((x, 205), "Detective", font=title_font, fill=GOLD)
    draw.text((x, 320), "Find clues. Solve mysteries!", font=line_font, fill=SOFT)
    banner.convert("RGB").save(path)


def fit_screenshots(raw_folder, out_folder):
    """Fit each capture into a 2:1 picture without cutting anything off: a capture that is too wide gets thin
    navy bars above and below (cropping would cut the game's side panels)."""
    for raw in sorted(glob.glob(os.path.join(raw_folder, "*.png"))):
        shot = Image.open(raw).convert("RGB")
        w, h = shot.size
        if w > 2 * h:  # too wide for Play: make a 2:1 picture as wide as the capture
            out_w, out_h = w, w // 2
            canvas = Image.new("RGB", (out_w, out_h), NAVY)
            canvas.paste(shot, (0, (out_h - h) // 2))
            shot = canvas
        # Play allows at most 3840 px on a side
        if max(shot.size) > 3840:
            s = 3840 / max(shot.size)
            shot = shot.resize((round(shot.width * s), round(shot.height * s)), Image.LANCZOS)
        shot.save(os.path.join(out_folder, os.path.basename(raw)))
        print("screenshot:", os.path.basename(raw), shot.size)


if __name__ == "__main__":
    os.makedirs(os.path.join(HERE, "graphics"), exist_ok=True)
    os.makedirs(os.path.join(HERE, "screenshots", "raw"), exist_ok=True)
    make_icon(os.path.join(HERE, "graphics", "icon-512.png"))
    make_feature_graphic(os.path.join(HERE, "graphics", "feature-graphic-1024x500.png"))
    fit_screenshots(os.path.join(HERE, "screenshots", "raw"), os.path.join(HERE, "screenshots"))
    print("done")
