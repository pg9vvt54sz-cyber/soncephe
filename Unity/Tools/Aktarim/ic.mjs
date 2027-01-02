// SON CEPHE – aktarım: büyük harita modüllerinin iç işlevlerini döküm için açan ekler (oyunAc'ın degistir'i). Diskteki web dosyaları DEĞİŞMEZ; eklenen satırlar yalnız tarayıcıya giden kopyadadır.
const tek = (s, a, b) => { if (s.split(a).length !== 2) throw Error('web kaynağı değişmiş, ek yeri bulunamadı: ' + a.slice(0, 60)); return s.replace(a, () => b); };
const AL = 'parcaKur araziDilim araziBol MT T Nn HMs hucre kabukKur ayrintiKur kayaGeo agacKare panoBlok cimKare AG KIT KR_ ADA G kalan OZ ozel sil matris renk SCZ KLC YSL HRC Z GK TNL A J D rAl yolD evMal adaTur haritaRes K15 C15 H15'.split(' ');
export const ACIK = {
  // toprak: telefonun yolu (hazır üç harita, piksel başına 5 okuma) kullanılır; Unity de aynı haritaları okur
  'buyuk.js': s => { s = tek(s, 'for (const a of Object.values(g.attributes)) a.onUpload(function () { this.array = null; });', ''); /* köşe dizileri dökülecek */ const i = s.lastIndexOf('return M; }'); s = s.slice(0, i) + `(window.__BH ??= {})[ad] = { M, ${AL.map(a => `get ${a}() { return ${a}; }`).join(', ')} }; ` + s.slice(i); return tek(s, 'hafif: D.TOUCH && uzakK < .9 ? 1 : 0, mob: D.TOUCH ? uzakK < .9 ? 1 : 2 : 0', 'hafif: 0, mob: 2'); },
  'zemin52.js': s => tek(s, 'return { U, uKes, mac, mob,', 'return { BH, pisir, halka, U, uKes, mac, mob,'),
  // 1915 yapı takımı: yerleştirilmiş kopyalar, yangın listesi, çimen karesi ve su/kaldırım ağları. Çimen kaydına aday sırası eklenir (C# aynı zarı atar, yalnız kalanları bilir)
  'cnk1915.js': s => { s = tek(s, '.78 + b * .4]); } return L; };', '.78 + b * .4, q]); } return L; };'); return tek(s, 'X.FEN = FEN;', 'X.FEN = FEN; X.ic = { C, E, otKare, sg, ADL, G, FEN };'); },
  'kaleciz56.js': s => tek(s, 'return { G, mal, plan,', 'return { TL, torbaG, mT, mTi, malI, mC, mF, G, mal, plan,'),
  'hucum52.js': s => s + '\nexport { fuzeGeo as __fuze, bombaGeo as __bomba };',
  'ada89.js': s => tek(s, 'X.TUR = TUR;', 'X.TUR = TUR; Object.assign(X, { DK, MK, kitM, otM, esM, otKare });'),
  'harabeciz126.js': s => tek(s, 'return { G, YR, say, MT, plan(', 'return { turKur, MD: M, KU, AT, TS, DZ, L, G, YR, say, MT, plan('),
  // siper: şerit ve sert yerleşim yazıcıları kaydedilebilir (parça + konum); Unity aynı ağı parçalardan kurar
  'siperciz52.js': s => { s = tek(s, 'function serit(W, q, o, ton, kes) {', 'function serit(W, q, o, ton, kes) { const a = W.nv, b = W.ni; serit0(W, q, o, ton, kes); if (q) window.__KY?.(W, 0, q, [o, ton, kes], a, b); }\n  function serit0(W, q, o, ton, kes) {');
    s = tek(s, 'function sert(W, q, x, y, z, yaw, s = 1, ton = 1, cx = 0, cy = 0, cz = 0, isik = null) {', 'function sert(W, q, x, y, z, yaw, s = 1, ton = 1, cx = 0, cy = 0, cz = 0, isik = null) { const a = W.nv, b = W.ni; sert0(W, q, x, y, z, yaw, s, ton, cx, cy, cz, isik); if (q) window.__KY?.(W, 1, q, [x, y, z, yaw, s, ton, cx, cy, cz, isik], a, b); }\n  function sert0(W, q, x, y, z, yaw, s = 1, ton = 1, cx = 0, cy = 0, cz = 0, isik = null) {');
    return tek(s, 'return { say, grup: g0,', 'return window.__SCZ = { SEC, SER, M, X, SP, TU, SEK, GOK, GUN, AGZ, planU: plan, koy, uzakKur, tunelKur, lambalar, TNL, yazAl, cogKur, EKM, KB, get KT() { return KT; }, get K() { return K; }, get AGIZ() { return AGIZ; }, get HL() { return HL; }, get BY() { return BY; }, get UF() { return UF; }, get DU() { return DU; }, say, grup: g0,'); },
};
