import re
W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
def d(f,L):
    s=open(W+f).read()
    for a,b in L:
        assert s.count(a)==1,(f,s.count(a),a[:90]); s=s.replace(a,b)
    open(W+f,'w').write(s)
open(W+'karakterler.js','w').write('''// SON CEPHE – tek oyuncu karakteri: Çanakkale askeri (sürüm 56). Oyuncular, botlar ve bütün haritalar aynı askeri kullanır.
// Gövde ve yüz: Microsoft Rocketbox (MIT); üniforma, teçhizat ve miğfer kendi yapımımız. İskelet, klipler ve silah tutuşu eskisiyle aynıdır (Erkek dosyası yalnız iskelet + klip kaynağıdır).
export const KARLAR = { Can: { ad: 'Çanakkale Askeri', acik: 'Haki üniforma, çelik miğfer', boy: 1.8, im: 'asker' } }; // kimlik (Can) hesaplarda ve ağ iletilerinde kayıtlıdır, değişmez
export const karTemiz = () => 'Can'; // kalkan karakterleri (Erkek, Askim, Mert, Elif, Tererist) seçmiş olan hesap kendiliğinden askere geçer
export const fotoTemiz = f => typeof f === 'string' ? f.replace(/foto_(erkek|mert|can|askim|elif)\\./, 'foto_asker.') : f;
export const sivilMi = k => k === 'Elif'; // yalnız revirdeki doktor (oyuncu karakteri değildir)
export const kendiMi = k => k === 'Can' || k === 'Elif'; // iskeleti kendi ölçüsünde: klipler yalnız dönüş taşır
''')
d('game.js',[
 ("import { KARLAR, karTemiz, sivilMi, fotoTemiz } from","import { KARLAR, karTemiz, sivilMi, kendiMi, fotoTemiz } from"),
 ("if (n === 'Tererist' || sivilMi(n)) return ASSETS.Can;","if (sivilMi(n)) return ASSETS.Can;"),
 ("if (n === 'Tererist' || sivilMi(n)) await loadSet","if (sivilMi(n)) await loadSet"),
 ("['Tererist', 'Erkek', 'Kopek'].includes(name) || sivilMi(name);","['Erkek', 'Kopek'].includes(name) || kendiMi(name);"),
 ("this.clips = sivilMi(name) ? kendiBoyu(clipSet)","this.clips = kendiMi(name) ? kendiBoyu(clipSet)"),
 ("kaskYok ||= this.carry === 'lobi' && sivilMi(this.kar) && (eq.kask || 'std') === 'std'; /* sivil karakterin yüzü lobide görünür */ ",""),
 ("new Rig(ASSETS.Tererist ? 'Tererist' : 'Can', clipsFrom('Erkek'))","new Rig('Can', clipsFrom('Erkek'))"),
 ("function karModel(ch, inince, lobide = true) { ch = karTemiz(ch);","function karModel(ch, inince, lobide = true) { ch = ch === 'Doktor' ? 'Elif' : karTemiz(ch);"),
])
s=open(W+'game.js').read(); s=s.replace("'PatlamisAraba', 'Tererist', 'M1911'","'PatlamisAraba', 'M1911'"); s=s.replace("const dsm = name === 'Tererist', col = dsm ? 0xffe2c4 : 0xfff1dc, st = dsm ? 0.24 : 0.14, us = dsm ? 2.8 : 3.0; /* v30: düşmandaki turuncu, pikselli parlama kalktı; doğal ince kenar ışığı */","const col = 0xfff1dc, st = 0.14, us = 3.0;"); s=s.replace("if (KV.KAR[name]) incelt(A.scene); /* ince kol, bacak ve kafa */","if (sivilMi(name)) incelt(A.scene); /* yeni asker zaten doğal ölçüde */"); open(W+'game.js','w').write(s)
d('doktor55.js',[("C.karModel('Elif', () =>","C.karModel('Doktor', () =>")])
d('arenaui.js',[("r = yeni(k.i % 2 ? 'Elif' : 'Can')","r = yeni('Can')")])
d('kiyafet.js',[
 ("float t = smoothstep(0.02, 0.2, lm), g = clamp(0.42 + lm * 3.6, 0.35, 1.5);","float t = smoothstep(0.10, 0.30, lm), g = clamp(0.30 + lm * 3.5, 0.35, 1.5);"),
 ("  if (rig.helmetMesh) { rig.kaskVar = !!eq.kask && !ops.kaskYok; rig.helmetMesh.visible","  { const M = migfer(rig), std = (eq.kask || 'std') === 'std' && !kos; if (std && M) ops = { ...ops, kaskYok: true }; if (M) { rig.migVar = std || ops.kaskYok; M.visible = !kos && !rig.kosM && rig.migVar && !ops.kaskGizli; } } // askerin kendi çelik miğferi; başka renk kask seçilince o takılır\n  if (rig.helmetMesh) { rig.kaskVar = !!eq.kask && !ops.kaskYok; rig.helmetMesh.visible"),
 ("export function giydir(rig, eq, kit, ops = {}) {","export const migfer = rig => { if (rig.migM === undefined) { rig.migM = null; rig.model.traverse(o => { if (o.isSkinnedMesh && /^Migfer/.test(o.name)) rig.migM = o; }); } return rig.migM; };\nexport function giydir(rig, eq, kit, ops = {}) {"),
])
s=open(W+'uniforma55.js').read()
s=s.replace("const KARS = ['Can', 'Elif'], BAZ","const KARS = ['Can'], BAZ").replace("fetch(`img/kostum/asker55_${kar}.bin`)","fetch('img/kostum/asker56.bin')")
a=s.index("  const c = new Float32Array(h.n * 3);"); b=s.index("  h.at = {"); s=s[:a]+s[b:]
s=s.replace(", color: new THREE.BufferAttribute(c, 3) }; return h; }"," }; return h; }")
a=s.index("async function dokuAl()"); b=s.index("function malzeme(i)"); s=s[:a]+"const dokuAl = async () => asil(); // doku askerin kendisiyle ortaktır: ikinci kez inmez, bellekte tek durur\n"+s[b:]
s=s.replace("let doku = null, MAT = [],","let doku = null, asil = () => null, MAT = [],").replace("RIMK = C.rimk; kucuk = C.kucuk;","RIMK = C.rimk; kucuk = C.kucuk; asil = C.asil;")
s=s.replace("new THREE.MeshStandardMaterial({ map: doku, color: TON[i], vertexColors: true, roughness: .94,","new THREE.MeshStandardMaterial({ map: doku.map, normalMap: kucuk() ? null : doku.normalMap, color: TON[i], roughness: .88,")
s=s.replace("const TON = [0xffffff, 0xf1e9d6, 0xe3e6d4, 0xf4dfc6, 0xb4ab98","const TON = [0xffffff, 0xfaf4e8, 0xf4f6ec, 0xfcf0e2, 0xd2cbbd")
s=s.replace("doku?.dispose(); doku?.source?.data?.close?.(); doku = null;","doku = null;")
s=s.replace("new Rig(KARS[(no * 7 + 1) % 5 % 2], klip)","new Rig('Can', klip)")
s=s.replace("// Gövde + kıyafet + baş tek ağ, tek malzeme, tek 1024 doku; karakterin kendi iskeletine takılır (eski gövde çizilmez), bütün klipler ve tutuşlar aynı kemiklerden gelir.\n// Dosyalar: img/kostum/asker55_<Karakter>.bin (köşe + 4 ayrıntı düzeyi, parçalara ayrılmış dizinler) · asker55.webp. Üretim: v55/K/asker.py (gövde kalıbı MakeHuman CC0, başlar oyunun kendi karakterleri).","// Sürüm 56: karakterin kendisi (mj/Can) aynı askerdir; burada parçalı hâli takılır (sırt çantası, rol işaretleri, miğfer ayrı açılır kapanır). Doku ortaktır.\n// Dosya: img/kostum/asker56.bin (köşe + 4 ayrıntı düzeyi, parçalara ayrılmış dizinler). Üretim: v57/kar/*.py (gövde Microsoft Rocketbox, MIT).")
open(W+'uniforma55.js','w').write(s)
