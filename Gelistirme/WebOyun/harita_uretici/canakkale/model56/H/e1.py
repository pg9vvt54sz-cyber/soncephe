exec(open('/tmp/claude-0/s/063057783081/scratchpad/v56/H/kanca56.py').read().split("y(W+'kale56.js'")[0])
y(W+'kale56.js',[
("export function kaleAc(k) {","""// gözcü kuleleri [x, z, çeyrek dönüş]: duvarın dört köşesi, kenar ortaları ve dört kapının yanı. Biçimi arazideki ahşap kuleyle aynıdır (siper52.js kuleKutu/kuleKat); canakkale.json KULE'nin ilk 12 satırı buradan yazılır. Merdiven avluya iner
export const KULE56 = [[-34.7, -34.7, 0], [34.7, 34.7, 2], [34.7, -34.7, 0], [-34.7, 34.7, 2], [8.8, -34.7, 0], [34.7, 8.8, 3], [8.8, 34.7, 2], [-34.7, 12.2, 1], [-20, -34.7, 0], [34.7, -22, 3], [-20, 34.7, 2], [-34.7, -21, 1]], KULEY = 5.2;
export function kaleAc(k) {"""),
("    c(xi, zA + 1.5 * q, zU, F[kt], F[kt] + 2.1);","    c(xi, zA, zA + 1.5 * q, F[kt], F[kt] + 1.45); /* ilk basamaklar: yandan girilip altına düşülmesin (istek 75) */ c(xi, zA + 1.5 * q, zU, F[kt], F[kt] + 2.1);"),
("[-33, 14, 0], [-33, -14, 0]]) tor(x, z, 3.8, e);","[-33, -14, 0]]) tor(x, z, 3.8, e);"),
("  // ------------------------------------------------ sunucudaki bot yolu için bina kaydı","""  // gözcü kulelerinin korkuluğu üstünde kum torbası: dışa bakan yüzlerde (köşede iki, kenarda bir); arada 0,8 m ateş boşluğu kalır
  const KULE = KULE56.map(([x, z, q]) => { const D = []; if (z < -30) D.push(0); if (x > 30) D.push(1); if (z > 30) D.push(2); if (x < -30) D.push(3); return { x: CX + x, z: CZ + z, q, y: Y + KULEY, D }; });
  for (const t of KULE) for (const e of t.D) { const a = 1.62, b = 2, h0 = t.y + 1.05, h1 = t.y + 1.3; if (e % 2) { const s = e === 1 ? 1 : -1; kutu(t.x + Math.min(s * a, s * b), t.x + Math.max(s * a, s * b), t.z - 1.6, t.z + 1.6, h0, h1, 'toprak', 'torba', { kule: 1 }); } else { const s = e === 2 ? 1 : -1; kutu(t.x - 1.6, t.x + 1.6, t.z + Math.min(s * a, s * b), t.z + Math.max(s * a, s * b), h0, h1, 'toprak', 'torba', { kule: 1 }); } }
  // ------------------------------------------------ sunucudaki bot yolu için bina kaydı"""),
("tür 0 pencere/mazgal, 1 çatı, 2 avlu duvarı mazgalı]","tür 0 pencere/mazgal, 1 çatı, 2 avlu duvarı mazgalı, 3 gözcü kulesi]"),
("  const binada = (x, z, pay = 0)","""  for (let i = SAV.length - 1; i >= 0; i--) if (SAV[i][4] === 2 && KULE.some(t => Math.abs(SAV[i][0] - t.x) < 2.2 && Math.abs(SAV[i][2] - t.z) < 2.2)) SAV.splice(i, 1); // kulenin dibinde nöbet tutulmaz
  for (const t of KULE) for (const e of t.D) for (const s of t.D.length > 1 ? [0] : [-.8, .8]) SAV.push([t.x + YN[e][0] * .95 + (e % 2 ? 0 : s), t.y, t.z + YN[e][1] * .95 + (e % 2 ? s : 0), YN[e][2], 3]);
  const binada = (x, z, pay = 0)"""),
("return { k, K, KT, MER,","return { k, K, KT, KULE, MER,"),
])
y(W+'siper52.js',[("axis: ex ? 'x' : 'z', y0: y + (ters ? y1 : y0), y1: y + (ters ? y0 : y1) });","axis: ex ? 'x' : 'z', y0: y + (ters ? y1 : y0), y1: y + (ters ? y0 : y1), mer: 1 /* kenarından düşülmez: merdiven56.js */ });")])
import shutil
shutil.copyfile(W+'kale56.js',V+'buyuk/kale56.mjs'); shutil.copyfile(W+'siper52.js',V+'buyuk/siper52.mjs')
import re,json
for f in (W+'harita/canakkale.json',V+'buyuk/canakkale.json',S+'v53/P/veri/canakkale.json',S+'v56/H/veri/canakkale.json'):
    s=open(f).read(); J=json.loads(s); KU=re.findall(r'\[(-?[\d.]+), (-?[\d.]+), (\d)\]',re.search(r'KULE56 = \[(.*?)\], KULEY',open(W+'kale56.js').read()).group(1)+']')
    assert len(KU)==12; yk=J['kale']['y']; yeni=[[float(a) if '.' in a else int(a),float(b) if '.' in b else int(b),int(c),yk] for a,b,c in KU]+[k for k in J['KULE'] if abs(k[0])>38 or abs(k[1])>38]
    d=lambda o:json.dumps(o,separators=(',',':'),ensure_ascii=False); a='"KULE":'+d(J['KULE']); assert s.count(a)==1,(f,s.count(a)); open(f,'w').write(s.replace(a,'"KULE":'+d(yeni))); print(f,len(yeni))
