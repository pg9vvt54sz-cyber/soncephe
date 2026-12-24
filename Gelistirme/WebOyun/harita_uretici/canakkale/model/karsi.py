# referans görselin aynı bölümü | oyundaki three.js çizimi → g/O_*_karsi.jpg
import sys; from PIL import Image, ImageDraw
S = '/tmp/claude-0/s/063057783081/scratchpad/v53/'; J = dict(kule=[('3_kule', (380, 40, 1240, 941), 'kule')], siper=[('2_tunel', (0, 120, 620, 860), 'siperic'), ('3_kule', (820, 480, 1672, 941), 'siper')], tunel=[('2_tunel', (330, 60, 1330, 860), 'tunel')], engel=[('4_tank', (0, 60, 1672, 941), 'engel')], genel=[('1_genel', (0, 0, 1672, 941), 'kiyi')])
for ad, L in J.items():
    if sys.argv[1:] and ad not in sys.argv[1:]: continue
    R = []
    for r, k, b in L:
        a = Image.open(f'{S}ref/{r}.png').convert('RGB').crop(k); c = Image.open(f'{S}g/O_k_{b}.jpg'); H = 620; a = a.resize((a.width * H // a.height, H), Image.LANCZOS); c = c.resize((c.width * H // c.height, H), Image.LANCZOS); im = Image.new('RGB', (a.width + c.width + 8, H), 'white'); im.paste(a, (0, 0)); im.paste(c, (a.width + 8, 0)); R.append(im)
    im = Image.new('RGB', (max(r.width for r in R), sum(r.height for r in R) + 8 * (len(R) - 1)), 'white'); y = 0
    for r in R: im.paste(r, (0, y)); y += r.height + 8
    im.save(f'{S}g/O_{ad}_karsi.jpg', quality=88); print(ad, im.size)
