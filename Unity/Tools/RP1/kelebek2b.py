"""RP Sezon 01: ekran üstü kristal kelebek (öldürme bildirimi, RP ekranı). Tasarım görselindeki sandığın kelebeği elle çizilmiş dış çizgiyle kesilir.
Kullanım: python kelebek2b.py <sandik.png> <çıktı klasörü> → kelebek.webp (solda sol kanat 180x264, sağda gövde 60x264), kelebek_tam.webp"""
import sys, numpy as np
from PIL import Image, ImageDraw, ImageFilter
a = Image.open(sys.argv[1]).convert('RGB'); X0, Y0, K = 308, 538, 8
U = [(12,24),(13,14),(22,6),(34,4),(60,9),(90,22),(110,35),(128,50),(145,68),(158,87),(169,102),(176,112),(176,150),(150,155),(100,156),(85,154),(70,146),(52,134),(42,120),(37,106),(28,80),(20,55),(14,38)]
D = [(45,4),(60,1),(122,0),(122,20),(117,32),(108,50),(98,66),(88,80),(70,92),(55,98),(38,102),(25,108),(17,109),(11,104),(9,98),(13,82),(13,66),(11,50),(12,36),(18,24),(30,12)]
G = [(171,100),(166,92),(168,80),(174,74),(181,72),(188,74),(193,82),(193,92),(187,101),(201,138),(192,168),(187,190),(193,217),(180,238),(168,217),(170,190),(164,168),(154,138)]
def egri(P, n=6):
    P = np.array(P, float); o = []
    for i in range(len(P)):
        p0, p1, p2, p3 = P[i-1], P[i], P[(i+1) % len(P)], P[(i+2) % len(P)]
        for t in np.arange(n)/n: o.append(.5*((2*p1)+(-p0+p2)*t+(2*p0-5*p1+4*p2-p3)*t*t+(-p0+3*p1-3*p2+p3)*t**3))
    return o
def maske(L, w, h):
    m = Image.new('L', (w*K, h*K)); d = ImageDraw.Draw(m)
    for P, (ox, oy), yum in L: d.polygon([((x+ox-X0)*K, (y+oy-Y0)*K) for x, y in (egri(P) if yum else P)], fill=255)
    return m.resize((w, h), Image.LANCZOS).filter(ImageFilter.GaussianBlur(.5))
W, H = 180, 264; k = a.crop((X0, Y0, X0+W, Y0+H)); kanat = k.copy(); kanat.putalpha(maske([(U, (310, 540), 1), (D, (360, 690), 1)], W, H))
g = a.crop((458, Y0, 518, Y0+H)); X0 = 458; g.putalpha(maske([(G, (310, 540), 0)], 60, H))
s = Image.new('RGBA', (240, H)); s.paste(kanat, (0, 0)); s.paste(g, (180, 0)); s.save(sys.argv[2]+'/kelebek.webp', quality=90, method=6)
t = Image.new('RGBA', (360, H)); t.alpha_composite(kanat, (0, 0)); t.alpha_composite(kanat.transpose(Image.FLIP_LEFT_RIGHT), (180, 0)); t.alpha_composite(g, (150, 0)); t.resize((256, 188), Image.LANCZOS).save(sys.argv[2]+'/kelebek_tam.webp', quality=88, method=6)
