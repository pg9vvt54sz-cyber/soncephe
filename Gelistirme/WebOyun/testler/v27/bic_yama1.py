import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(W+'desen.js') as g:
    g.r("// Kilitleri sunucu da denetler (sunucu/kademe.js ile aynı tablo). Kısa kod: 8 silah + sandık + çerçeve = 10 harf, '-' = standart.",
        "// Kilitleri sunucu da denetler (sunucu/kademe.js ile aynı tablo). Kısa kod: 8 silah + sandık + çerçeve + bıçak modeli + bıçak deseni + eldiven = 13 harf, '-' = standart.")
    g.x("// silah + desen önizleme resmi.","export const SIRA","""import { DESEN2, EF0, ciz2 } from './desen2.js';
import { BICAK, bicakTur, bicakModel } from './bicak.js';
import { eldivenGiy } from './eldiven.js';
// önizleme resimleri: eşya başına tek sayfa resmi (img/desen/t_<ad>.webp), her desen bir göz. Az dosya, az istek; tarayıcı önizlemesindeki dosya sınırına takılmaz.
const SUT = 6, goz = (dosya, i, n, cls = '') => { const st = Math.ceil(n / SUT); return `<i class="dsR ${cls}" style="background-image:url(img/desen/${dosya}.webp);background-size:${SUT * 100}% ${st * 100}%;background-position:${(i % SUT) / (SUT - 1) * 100}% ${st > 1 ? (i / SUT | 0) / (st - 1) * 100 : 0}%"></i>`; };
export const desenResim = (ad, id) => { const i = id ? DSIRA.indexOf(id) + 1 : 0; return goz('t_' + ad, i, DSIRA.length + 1); };
export const kasaResim = id => goz('t_kasa', id ? KSIRA.indexOf(id) + 1 : 0, KSIRA.length + 1, 'kasaR'), eldivenResim = id => goz('t_eldiven', id ? ESIRA.indexOf(id) + 1 : 0, ESIRA.length + 1, 'eldR');
export const seritZemin = id => { const i = DSIRA.indexOf(id), n = DSIRA.length; return i < 0 ? 'none' : `url(img/desen/t_serit.webp) 0 ${i / (n - 1) * 100}%/100% ${n * 100}%`; };
""")
    g.r("  ejder: { k: 'e', ad: 'Altın Ejder', sart: { oz: 1 }, c: ['#ffc93d', '#1a0d02'], m: .72, r: .27, e: .55, t: [1, .25, 0] }\n};",
        "  ejder: { k: 'e', ad: 'Altın Ejder', sart: { oz: 1 }, c: ['#ffc93d', '#1a0d02'], m: .72, r: .27, e: .55, t: [1, .25, 0] },\n  ...DESEN2\n};")
    g.r("ejder: { k: 'e', ad: 'Ejder Sandığı', sart: { oz: 1 }, d: 'ejder' }\n};","""ejder: { k: 'e', ad: 'Ejder Sandığı', sart: { oz: 1 }, d: 'ejder' }
};
for (const [id, d] of Object.entries(DESEN)) KASA[id] ||= { k: d.k, ad: { orman: 'Orman Sandığı', bayrak: 'Al Bayrak Sandığı', col: 'Çöl Sandığı', yildirim: 'Yıldırım Sandığı', damask: 'Çelik Sandık', pembe: 'Şeker Sandık', safak: 'Şafak Sandığı', kaplan: 'Kaplan Sandığı', gumus: 'Telkâri Sandık', zumrut: 'Zümrüt Sandık', okyanus: 'Okyanus Sandığı', zehir: 'Zehir Sandığı', cini: 'Çini Sandık', kiraz: 'Kiraz Sandığı', yakut: 'Yakut Sandık', kuzey: 'Kuzey Sandığı', mermer: 'Altın Damar Sandığı', galaksi: 'Galaksi Sandığı', lav: 'Lav Sandığı', anka: 'Anka Sandığı' }[id], sart: d.sart, d: id };
export const ELDIVEN = { karbon: ['Karbon', {}], pembe: ['Şeker', {}], bayrak: ['Al Bayrak', { sv: 3 }], kaplan: ['Kaplan', { sv: 4 }], safak: ['Şafak', { sv: 6 }], okyanus: ['Okyanus', { sv: 9 }], cini: ['Çini', { kd: 1 }], gece: ['Gece', { kd: 1 }], neon: ['Neon', { kd: 2 }], yakut: ['Yakut', { kd: 2 }], kuzey: ['Kuzey', { kd: 3 }], fatih: ['Fatih', { kd: 5 }], buz: ['Buz', { oz: 1 }], ejder: ['Ejder', { oz: 1 }], anka: ['Anka', { oz: 1 }] };
for (const id in ELDIVEN) ELDIVEN[id] = { k: DESEN[id].k, ad: ELDIVEN[id][0] + ' Eldiven', sart: ELDIVEN[id][1], d: id };
export { BICAK, bicakTur }; const DSIRA = Object.keys(DESEN), KSIRA = Object.keys(KASA), ESIRA = Object.keys(ELDIVEN);""")
    g.r("bilgi = id => DESEN[id] || YALNIZ_KASA[id];","bilgi = id => DESEN[id] || YALNIZ_KASA[id];\nexport const efTur = id => DESEN[id]?.ef ?? EF0[id] ?? 0;")
    g.r("KH = HARF(KASA), CH","KH = HARF(KASA), EH = HARF(ELDIVEN), CH")
    g.r("+ (cerAcik(p.cr, p) ? CK[p.cr] : '-'); }","+ (cerAcik(p.cr, p) ? CK[p.cr] : '-') + bicakKod(p, oz); }\nfunction bicakKod(p, oz) { const b = BICAK[p.bm], d = DESEN[p.sd?.Bicak], e = ELDIVEN[p.ed]; return (b && p.bm !== 'komando' && acikMi(b.sart, p, oz) ? b.k : '-') + (d && acikMi(d.sart, p, oz) ? d.k : '-') + (e && acikMi(e.sart, p, oz) ? e.k : '-'); }")
    g.r("/^[a-z-]{10}$/.test(s) ? s : ''","/^[a-zA-Z-]{10}([a-zA-Z-]{3})?$/.test(s) ? s : ''")
    g.r("harfDesen = h => DH[h] || '';","harfDesen = h => DH[h] || '', bicakDesen = ds => DH[ds?.[11]] || '', eldivenId = ds => EH[ds?.[12]] || '', oldurenDesen = (ds, silah, tur) => tur === 'bicak' ? bicakDesen(ds) : silahDesen(ds, silah);")
    g.r("function altinZemin(X, R, K)","Object.assign(CIZ, ciz2({ W, H, TAU, yol, gecisli, bulut, iki, yildizD, simsek }));\nfunction altinZemin(X, R, K)")
    # doku: kendi desenin tam, ötekilerinki yarım boy; işlemci kopyası yüklenince bırakılır
    g.r("const DOKU = new Map(); let BOY = 1;","const DOKU = new Map(), BENIM = new Set(); let BOY = 1;")
    g.r("if (t) return t; const w = W * BOY, h = H * BOY,","if (t) return t; const BY = BENIM.has(id) || typeof N?.benim !== 'function' ? BOY : Math.min(BOY, .5), w = W * BY, h = H * BY,")
    g.r("x.scale(BOY, BOY);","x.scale(BY, BY);")
    g.r("t.needsUpdate = true; DOKU.set(id, t); return t; }","t.needsUpdate = true; t.onUpdate = () => { t.onUpdate = null; t.image = { data: null, width: w, height: h }; }; /* işlemci kopyası ekran kartına geçince bırakılır */ DOKU.set(id, t); return t; }")
    g.r("export function malzeme(asil, id, sinir) { const k = asil.uuid + id;","export function malzeme(asil, id, sinir, ek = '') { const k = asil.uuid + id + ek;")
    g.r("export function rigUygula(rig) { const T = rig?.T; if (!T) return; for (const a in T.sil) uygula(T.sil[a].w, a, silahDesen(rig.ds, a)); }",
"""export function rigUygula(rig) { const T = rig?.T; if (!T) return; for (const a in T.sil) uygula(T.sil[a].w, a, silahDesen(rig.ds, a)); const b = T.esya?.Bicak; if (b) { if (b.userData.tur !== bicakTur(rig.ds?.[10])) { b.parent?.remove(b); delete T.esya.Bicak; } else bicakUygula(b, b.userData.tur, bicakDesen(rig.ds)); } eldivenGiy(rig, eldivenId(rig.ds)); }
// ---- bıçak: yalnız madeni parçalar desenlenir (kelebekte kollar da); her modelin kendi ölçüsü vardır
export function bicakUygula(w, tur, id = '') { if (!w || (w.userData._ds || '') === id || (id && !DESEN[id])) return w; w.userData._ds = id; const S = id ? pisir('_b' + tur, bicakModel(tur, N.normalized), false) : null;
  w.traverse(o => { if (!o.isMesh || o.name === 'Bicak_sap') return; if (!id) { if (o.userData.dsM) o.material = o.userData.dsM; return; } const a = PIS.get(o.geometry.attributes.position); if (!a) return; if (!o.geometry.attributes.dsp) o.geometry.setAttribute('dsp', a); o.userData.dsM ||= o.material; o.material = malzeme(o.userData.dsM, id, S, tur); }); return w; }
export const bicakKur = ds => { const t = bicakTur(ds?.[10]); return bicakUygula(bicakModel(t, N.normalized), t, bicakDesen(ds)); };
export function benimKur(ds) { for (let i = 0; i < 13; i++) { const id = i < 8 || i === 11 ? DH[ds?.[i]] : i === 8 ? KASA[KH[ds?.[8]]]?.d : i === 12 ? EH[ds?.[12]] : ''; if (id && !BENIM.has(id)) BENIM.add(id); } }""")
    g.r("for (let i = 0; i < 9; i++) { const id = i < 8 ? DH[ds?.[i]] : KASA[KH[ds?.[8]]]?.d;","for (let i = 0; i < 13; i++) { const id = i < 8 || i === 11 ? DH[ds?.[i]] : i === 8 ? KASA[KH[ds?.[8]]]?.d : i === 12 ? EH[ds?.[12]] : '';")
