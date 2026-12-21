import sys, glob, os
from PIL import Image, ImageDraw
names = sys.argv[1].split(','); out = sys.argv[2]
W, H = 180, 210
sheet = Image.new('RGB', (5 * W, len(names) * (H + 14)), (30, 30, 30)); d = ImageDraw.Draw(sheet)
for r, n in enumerate(names):
    for k in range(5):
        p = f'anim_v/{n}_{k}.png'
        if os.path.exists(p):
            sheet.paste(Image.open(p).convert('RGB'), (k * W, r * (H + 14) + 14))
    d.text((4, r * (H + 14) + 1), n, fill=(255, 220, 0))
sheet.save(out, quality=85)
