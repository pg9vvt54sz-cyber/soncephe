"""Maç ekranı: düğmelerin adı, simgesi, yeri ve boyu doğrudan Oyun/Arayuz.cs'ten okunur."""
import re, os, math
from PIL import Image, ImageDraw, ImageFont
import numpy as np
B = os.path.dirname(os.path.abspath(__file__))
def ciz(im, J, VP, R):
    s = open(B + '/../../Assets/Rehine/Oyun/Arayuz.cs', encoding='utf-8').read(); W, H = im.size; F = lambda b, k=True: ImageFont.truetype(R + 'Yazi/Barlow.ttf', b); SARI = (255, 196, 69, 255); AK = (237, 240, 235, 255); SO = (178, 186, 189, 255); YE = (115, 224, 133, 255)
    def ikon(ad, w, h, renk=(255, 255, 255), a=.95, don=0):
        i = Image.open(R + f'Ikon/{ad}.png').convert('RGBA'); k = min(w / i.width, h / i.height); i = i.resize((max(1, round(i.width * k)), max(1, round(i.height * k))), Image.LANCZOS); x = np.asarray(i).astype(float); x[..., :3] *= np.array(renk[:3]) / 255; x[..., 3] *= a; i = Image.fromarray(x.astype('u1')); return i.rotate(don, Image.BICUBIC) if don else i
    def koy(i, x, y): k = Image.new('RGBA', im.size); k.paste(i, (round(x - i.width / 2), round(y - i.height / 2))); im.alpha_composite(k)
    def yaz(t, x, y, b, r=AK, a='mm'): k = Image.new('RGBA', im.size); d = ImageDraw.Draw(k); d.text((x + 1.5, y + 1.5), t, font=F(b), fill=(0, 0, 0, 190), anchor=a); d.text((x, y), t, font=F(b), fill=r, anchor=a, stroke_width=0); im.alpha_composite(k)
    def kutu(x, y, w, h, r, cz=None, yar=10): k = Image.new('RGBA', im.size); ImageDraw.Draw(k).rounded_rectangle((x - w / 2, y - h / 2, x + w / 2, y + h / 2), yar, r, cz); im.alpha_composite(k)
    hal = J['hal']; canli = hal == 0; hep = {'ifade', 'ayar', 'hoparlor', 'mikrofon', 'gece'}; gizli = {'oto', 'bin'}; gozluk = J.get('gozluk', 0)
    if canli and not J.get('kolYok'): koy(ikon('daire', 230, 230, a=.09), 262, 640); koy(ikon('halka', 230, 230, a=.5), 262, 640); koy(ikon('daire', 84, 84, (204, 219, 235), .75), 262 + J.get('kol', [0, .5])[0] * 80, 640 - J.get('kol', [0, .5])[1] * 80)
    for ad, ik, x, y, c, o in re.findall(r'Yap\("(\w+)", "(\w*)", ([\d.]+), ([\d.]+), ([\d.]+), ([\d.]+)', s):
        x, y, c, o = map(float, (x, y, c, o))
        if ad in gizli or (not canli and ad not in hep) or (ad == 'etkiles' and J['etki'] <= 0): continue
        sec = (ad == 'nisan' and J['nisan']) or (ad == 'gece' and gozluk) or (ad == 'egil' and J['durus'] == 1) or (ad == 'yat' and J['durus'] == 2); al = .95 if sec else .74; koy(ikon('daire', c, c, (10, 13, 15), .42 * al), x, y); koy(ikon('halka', c, c, a=.42 * al), x, y); dy = 13 if ad == 'durbun1' else 18 if ad == 'etkiles' else 0; kc = 48 if ad == 'durbun1' else 56 if ad == 'etkiles' else c * o; koy(ikon(ik, kc, kc, SARI if sec else (255, 255, 255), al), x, y - dy)
        if ad == 'durbun1': yaz('1x', x, y + 20, 22, SARI)
        if ad == 'ilkyardim': yaz('3', x + 30, y + 28, 22, AK, 'rm')
        if ad == 'etkiles': yaz('KURTAR', x, y + 30, 23, SARI); k = Image.new('RGBA', im.size); ImageDraw.Draw(k).arc((x - c / 2 - 7, y - c / 2 - 7, x + c / 2 + 7, y + c / 2 + 7), -90, -90 + 360 * J['etki'] / 3, SARI, 8); im.alpha_composite(k)
    if canli:
        for ad, x, y, w, h in ((a, *map(float, b)) for a, *b in re.findall(r'Panelcik\("(\w+)", ([\d.]+), ([\d.]+), ([\d.]+), ([\d.]+)\)', s)): kutu(x, y, w, h, (10, 13, 15, 140), (255, 255, 255, 64)); koy(ikon(ad, w * .82, h * .78, SARI if ad == 'tufek' else (255, 255, 255)), x, y - 12); yaz(str(J['mermi']) if ad == 'tufek' else '30', x + w / 2 - 10, y + h / 2 - 22, 30, AK, 'rm')
        kutu(726, 611, 128, 32, (10, 13, 15, 158)); yaz('Oto  •••', 726, 611, 22, SARI); bx = [float(q) for q in re.search(r'bx = \{ ([^}]*) \}', s)[1].split(',')]
        for i, x in enumerate(bx): kutu(x, 716, 78, 86, (10, 13, 15, 140), (255, 255, 255, 64)); koy(ikon(f'bomba{i}', 64, 64), x, 711); yaz(str(J['bomba'][i]), x + 32, 744, 24, AK, 'rm')
        if J['nisan'] and J.get('zum'):
            kutu(596, 146, 80, 84, (33, 38, 42, 242), (255, 255, 255, 76)); yaz('+', 596, 146, 44); kutu(596, 330, 16, 260, SARI, None, 8); kutu(596, 440, 58, 32, (230, 232, 237, 255), None, 8); kutu(596, 514, 80, 84, (33, 38, 42, 242), (255, 255, 255, 76)); yaz('–', 596, 514, 44)
    # üst bilgiler
    kutu(98, 28, 124, 38, (0, 0, 0, 128)); yaz('Kalan', 46, 28, 22, SO, 'lm'); yaz(str(J['dusman']), 150, 28, 25, AK, 'rm'); kutu(238, 28, 140, 38, (0, 0, 0, 128)); yaz('Öldürme', 178, 28, 22, SO, 'lm'); yaz(str(J['oldurme']), 298, 28, 25, AK, 'rm')
    for i, k in enumerate(J['takim']): y = 70 + i * 34; kutu(132, y, 196, 30, (0, 0, 0, 107), None, 0); yaz(str(i + 1), 40, y, 21, SARI, 'lm'); yaz(k['ad'], 60, y, 19, AK, 'lm'); yaz({0: 'Hayatta', 1: 'Yaralı', 2: 'Öldü', 5: 'İniyor', 6: 'Araçta'}.get(k['hal'], ''), 224, y, 16, YE if k['hal'] in (0, 5, 6) else (242, 84, 69, 255), 'rm'); kutu(34 + 98 * k['can'] / 100, y + 14, 196 * k['can'] / 100, 3, AK, None, 0)
    sn = lambda t: f'{max(0, math.ceil(t)) // 60}:{max(0, math.ceil(t)) % 60:02d}'; kal = 600 - J['sure']; yaz(sn(1200 - J['sure']), 896, 196, 25); yaz(f"Rehine {J['kurtulan']}/3" + (f'   •   Güne {sn(kal)}' if kal > 0 else ''), 896, 222, 21, SARI)
    if J.get('yazi'): yaz(J['yazi'], 896, 268, 31)
    if hal == 5: yaz('Halatla indiriliyorsun. Rehineleri bul, çöz, yeşil alana götür', 896, 412, 24, SO)
    kutu(826, 768, 278, 18, (0, 0, 0, 140), None, 0); w = 274 * J['can'] / 100; kutu(689 + w / 2, 768, w, 14, AK, None, 0); yaz(str(int(J['can'])), 826, 768, 16, (13, 13, 13, 255)); koy(ikon('kask', 28, 28), 992, 768); yaz(str(int(J['kask'])), 1014, 768, 21, AK, 'lm'); koy(ikon('yelek', 28, 28), 1072, 768); yaz(str(int(J['yelek'])), 1094, 768, 21, AK, 'lm')
    # küçük harita
    m = Image.open(R + 'Doku/Harita.jpg').convert('RGB'); O = 2.3; ben = J['takim'][0]; ky = J['kam']['yaw']; ol = 240 * O; m = m.resize((round(ol), round(ol)), Image.LANCZOS); px, pz = ben['p'][0] * O + ol / 2, ol / 2 - ben['p'][2] * O; t = Image.new('RGB', (360, 360), (20, 22, 24)); t.paste(m, (round(180 - px), round(180 - pz))); t = t.rotate(ky, Image.BICUBIC).crop((92, 92, 268, 268)); mk = Image.new('L', (704, 704)); ImageDraw.Draw(mk).ellipse((4, 4, 700, 700), fill=242); mk = mk.resize((176, 176), Image.LANCZOS); k = Image.new('RGBA', im.size); k.paste(t, (808, 4), mk); im.alpha_composite(k); koy(ikon('halka', 176, 176, a=.75), 896, 92); koy(ikon('ok', 24, 24, SARI), 896, 92)
    def hr(p): dx, dz = (p[0] - ben['p'][0]) * O, (p[2] - ben['p'][2]) * O; a = math.radians(ky); return 896 + dx * math.cos(a) - dz * math.sin(a), 92 - (dx * math.sin(a) + dz * math.cos(a))
    for q in J['takim'][1:]:
        x, y = hr(q['p'])
        if math.hypot(x - 896, y - 92) < 80: koy(ikon('ok', 20, 20, (89, 184, 255), don=ky - q['yaw']), x, y)
        w = VP @ np.array((q['p'][0], q['p'][1] + q['boy'] + .38, q['p'][2], 1))
        if w[3] > .5 and hal != 5: x, y = (w[0] / w[3] * .5 + .5) * W, (.5 - w[1] / w[3] * .5) * H; yaz(q['ad'] + (f'  {int(w[3])} m' if w[3] > 12 else ''), x, y, 19, (140, 209, 255, 255))
    # nişangâh
    if canli and not J.get('nisanYok'):
        a = 7 if J['nisan'] else 17; k = Image.new('RGBA', im.size); d = ImageDraw.Draw(k)
        if not (J['nisan'] and J['birinci']): [d.rectangle((896 + x - w / 2, 414 + y - h / 2, 896 + x + w / 2, 414 + y + h / 2), fill=(255, 255, 255, 235)) for x, y, w, h in ((a, 0, 13, 3), (-a, 0, 13, 3), (0, a, 3, 13), (0, -a, 3, 13))]
        if J['nisan']: d.ellipse((893, 411, 899, 417), fill=(255, 64, 46, 245))
        im.alpha_composite(k)
