import sys, os, glob
from PIL import Image, ImageDraw
d = sys.argv[1]; out = sys.argv[2]
names = sorted({os.path.basename(p).rsplit('_', 1)[0] for p in glob.glob(d + '/*_0.png')})
W, H = 200, 240
img = Image.new('RGB', (W * 4, H * len(names)), 'white')
dr = ImageDraw.Draw(img)
for r, n in enumerate(names):
    for k in range(4):
        p = f'{d}/{n}_{k}.png'
        if os.path.exists(p): img.paste(Image.open(p).convert('RGB'), (k * W, r * H))
    dr.text((4, r * H + 4), n, fill='red')
img.save(out)
print(len(names))
