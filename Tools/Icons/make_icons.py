# Draws the "Junior Detective" app icon and splash logo in plain colours (no pictures or textures), like the game:
# a dark navy background and a gold magnifying glass with a white "?" in its lens.
#
#   python make_icons.py
#
# Writes into Assets/Common/Icons:
#   icon.png            1024 x 1024  the full icon (navy rounded square, gold ring, magnifier) - older phones, the store
#   icon_back.png        432 x 432   Android "adaptive" icon: the back layer (plain navy)
#   icon_front.png       432 x 432   Android "adaptive" icon: the front layer (the magnifier, inside the safe middle)
#   splash_logo.png      512 x 512   the magnifier alone, see-through around it (the start-up screen)
#
# Everything is drawn 4 times bigger and then shrunk, so the edges are smooth.
import math
import os
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
PROJECT = os.path.normpath(os.path.join(HERE, "..", ".."))
OUT = os.path.join(PROJECT, "Assets", "Common", "Icons")
FONT = os.path.join(PROJECT, "Assets", "Common", "Resources", "Fonts", "Fredoka-Medium.ttf")

NAVY = (26, 31, 51, 255)        # the game's panel colour
GOLD = (255, 217, 102, 255)     # the game's gold edge / magnifier colour
WHITE = (255, 255, 255, 255)
GLASS = (62, 67, 88, 255)       # the lens: navy with a little light in it (solid, so it looks the same on every layer)
SMOOTH = 4                      # draw this many times bigger, then shrink


def draw_magnifier(draw, size, centre, scale):
    """A tilted gold magnifier with a white '?' in the lens. scale = lens radius as a part of size."""
    cx, cy = centre
    outer = size * scale
    ring = outer * 0.24                      # how thick the gold frame is
    inner = outer - ring

    # The handle: from the frame towards the bottom-right
    angle = math.radians(45)
    start = (cx + math.cos(angle) * (outer - ring * 0.3), cy + math.sin(angle) * (outer - ring * 0.3))
    end = (cx + math.cos(angle) * outer * 2.05, cy + math.sin(angle) * outer * 2.05)
    width = int(ring * 1.25)
    draw.line([start, end], fill=GOLD, width=width)
    r = width / 2                            # round ends on the handle
    draw.ellipse([end[0] - r, end[1] - r, end[0] + r, end[1] + r], fill=GOLD)

    # The frame and the glass
    draw.ellipse([cx - outer, cy - outer, cx + outer, cy + outer], fill=GOLD)
    draw.ellipse([cx - inner, cy - inner, cx + inner, cy + inner], fill=GLASS)

    # The "?" in the middle of the lens
    font = ImageFont.truetype(FONT, int(inner * 1.45))
    box = draw.textbbox((0, 0), "?", font=font)
    tw, th = box[2] - box[0], box[3] - box[1]
    draw.text((cx - tw / 2 - box[0], cy - th / 2 - box[1]), "?", font=font, fill=WHITE)


def make(size, background, ring, lens_scale, centre_shift=(-0.07, -0.07)):
    big = size * SMOOTH
    image = Image.new("RGBA", (big, big), (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    if background == "rounded":
        draw.rounded_rectangle([0, 0, big - 1, big - 1], radius=int(big * 0.22), fill=NAVY)
    elif background == "full":
        draw.rectangle([0, 0, big, big], fill=NAVY)
    if ring:
        edge = big * 0.045
        draw.rounded_rectangle([edge, edge, big - edge, big - edge], radius=int(big * 0.19),
                               outline=GOLD, width=int(big * 0.018))
    centre = (big * (0.5 + centre_shift[0]), big * (0.5 + centre_shift[1]))
    if lens_scale > 0:
        draw_magnifier(draw, big, centre, lens_scale)
    return image.resize((size, size), Image.LANCZOS)


def main():
    os.makedirs(OUT, exist_ok=True)
    # The full icon (the lens and handle fill the middle)
    make(1024, "rounded", True, 0.22).save(os.path.join(OUT, "icon.png"))
    # Adaptive icon: the phone cuts it into its own shape and may zoom it, so the magnifier stays in the middle 2/3
    make(432, "full", False, 0).save(os.path.join(OUT, "icon_back.png"))
    make(432, None, False, 0.18, (-0.06, -0.06)).save(os.path.join(OUT, "icon_front.png"))
    # The start-up logo: the magnifier alone
    make(512, None, False, 0.24).save(os.path.join(OUT, "splash_logo.png"))
    print("Icons written to", OUT)


if __name__ == "__main__":
    main()
