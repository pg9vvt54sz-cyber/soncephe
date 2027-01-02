// SON CEPHE – harita kaydı ve seçimi. Oyunun kalanı yalnız SEHIR adını kullanır; bu ad seçili haritanın modülüne yönlenir.
// Yeni harita eklemek: canakkale gibi bir kayıt ya da arena.js ile aynı dışa açılan adları veren bir modül + buraya bir satır + sunucuya <ad>.json.gz.
import { SEHIR_OZEL, ADA_MODEL } from './paketler.js';
import * as M0 from './sehir.js';
import { buyukHarita } from './buyuk.js';
import * as M2 from './arena.js';
import * as M3 from './ambar.js';
import * as M4 from './egitim.js';
const B2 = buyukHarita('canakkale', null); B2.INIS = [[493,-293,2.13],[355,-401,-2.88],[513,-209,1.34],[323,-124,-0.6],[-622,238,-2.43],[-458,153,2.56],[-593,444,-0.24],[-432,329,1.42],[-431,-375,2.32],[-344,-325,1.67],[-480,-441,2.99],[-364,-174,0.79],[505,-91,-2.06],[555,-18,-1.39],[64,2,1.87],[2,-48,2.53],[13,132,0.67],[-121,72,-1.09],[595,617,-0.37],[665,551,0.45],[595,412,-2.67],[547,545,-1.12],[137,-468,0.47],[-6,-594,-1.91],[316,-621,1.84],[-138,-633,-1.88],[-763,669,6.14],[-730,-640,2.69],[-308,536,2.31],[159,730,1.02],[-67,711,6.1],[201,-830,4.19],[-812,-117,4.7],[-486,662,2.41]]; // sunucuda aynı liste canakkale.json'dan okunur
// Yıkık Şehir ve Yeşil Vadi sürüm 55'te uygulamadan çıktı; eski maç kayıtlarındaki adları sayfalar.js › HAD'de
export const HARITALAR = {
  canakkale: { m: B2, ad: 'Çanakkale', ek: ['Fuzeatar'], boy: '2 × 2 km', kisa: '100 oyuncu · yaklaşık 33 dakika · 1915: siperler, tüneller, kale, köy, iskele, hava meydanı', acik: '2 × 2 km · 100 oyuncu · yaklaşık 33 dakika', img: 'img/harita_canakkale.jpg', WORLD: 2000, HALFZ: 1000, sis: 1.25, gunduz: 1, bolge: 'canakkale' /* kendi 33 dakikalık takvimi */, hucum: 1, dropSon: 1720, temiz: 1, dis: 0, ucak: 58, yukle: 'Çanakkale',
    haric: [...new Set([...SEHIR_OZEL, 'KucukUcak', 'Traktor', 'Uzak', 'SiperKit', 'TankEnkaz', 'KayaKit', 'Cadir55', 'SiperTanki', 'SavasJeti', 'AskeriKamyon', 'ZirhliPaletli', 'Kum_Torbasi_Siper_1', ...['Agac', 'Askeri', 'Bitki', 'Esya', 'Mobilya', 'Sokak', 'Yikinti'].map(k => 'Kit_' + k)])] },
  ada: { m: buyukHarita('ada', null), ad: 'Karayel Adası', ek: [...ADA_MODEL], boy: '4 × 4 km', kisa: '100 oyuncu · yaklaşık 29 dakika · 19 bölge, liman, askerî üs, içine girilen evler', acik: '4 × 4 km · 100 oyuncu · yaklaşık 29 dakika', img: 'img/harita_ada.jpg', WORLD: 4000, HALFZ: 2000, sis: 1.75, gorus: 640 /* yerde en uzak görüş (m) */, gunduz: 1, bolge: 'ada' /* kendi 29 dakikalık takvimi */, dropSon: 1400, temiz: 1, dis: 0, ucak: 92, yukle: 'Karayel Adası',
    haric: [...new Set([...SEHIR_OZEL.filter(n => !ADA_MODEL.includes(n)), 'KucukUcak', 'SiperTanki'])] },
  arena: { m: M2, ad: 'Kum Kale', boy: '8’e 8', kisa: '8 el, 4. elden sonra takımlar yer değiştirir · bütün silahlar ücretsiz', acik: '8’e 8 · 8 el · bütün silahlar ücretsiz · 4. elden sonra takımlar yer değiştirir', img: 'img/harita_arena.jpg', WORLD: M2.WORLD, HALFZ: M2.HALFZ, sis: 1.2, gunduz: 1, bolge: 0, temiz: 1, dis: 0, arena: 1, yukle: 'Kum Kale',
    haric: ['Kopek', 'Harabe_Apt_1', 'Harabe_Apt_2', 'Harabe_Apt_3', 'Harabe_Ev_1', 'Tugla_Bina_1', 'Depo_Tripo_1', 'Su_Kulesi_1', 'Ucak_Enkaz_1', 'Tank_Enkaz_1', 'PatlamisAraba', 'Kamyon_Enkaz_1', 'Otobus_Enkaz_1', 'Helikopter_Enkaz_1', 'Ucak_Parca_1', 'Kum_Torbasi_Siper_1', 'ZirhliArac', 'Toros', 'Uaz', 'HiperAraba', 'Motosiklet', 'NakliyeUcagi', 'Helikopter', 'KucukUcak', 'Traktor', 'SiperTanki', 'Uzak', 'Ganimet_Sandigi', ...['Agac', 'Askeri', 'Bitki', 'Doga', 'Esya', 'Mobilya', 'Sokak', 'Yikinti'].map(k => 'Kit_' + k)] } };
HARITALAR.ambar = { ...HARITALAR.arena, m: M3, ad: 'Ambar', boy: '4’e 4', kisa: 'Silahlar masalarda, AWM ortada · ölen yeniden doğar · 30 öldürmeye ulaşan kazanır', acik: '4’e 4 · küçük kapalı ambar · ölünce yeniden doğulur · 30 öldürmeye ulaşan takım kazanır', img: 'img/harita_ambar.jpg', WORLD: M3.WORLD, HALFZ: M3.HALFZ, sis: 1.6, zemin: '#23282b', yukle: 'Ambar' };
// (88) Eğitim Alanı: yerel = sunucusuz ve tek kişilik; bütün araçlar, silahlar, malzemeler ve hedefler
HARITALAR.egitim = { m: M4, ad: 'Eğitim Alanı', yerel: 1, ek: M4.ek, boy: 'Tek kişilik', kisa: 'Bütün silahlar, malzemeler ve araçlar · atış poligonu, sürüş yolu, uçak pisti', acik: 'Tek kişilik · bütün silahlar ve araçlar · atış poligonu', img: 'img/harita_egitim.jpg', WORLD: M4.WORLD, HALFZ: M4.HALFZ, sis: 2.2, gunduz: 1, bolge: 0, temiz: 1, dis: 0, zemin: '#5f7446', yukle: 'Eğitim Alanı', haric: [...new Set([...HARITALAR.canakkale.haric, 'NakliyeUcagi', 'Kit_Doga'])] };
let A = 'canakkale';
export const haritaTemiz = a => typeof a === 'string' && Object.hasOwn(HARITALAR, a) ? a : 'canakkale';
export const haritaSecili = a => { const h = haritaTemiz(a); return HARITALAR[h].gizli ? 'canakkale' : h; }; // ayarda kalan eski harita yenisine döner
export const haritaAc = a => { A = haritaTemiz(a); return HARITALAR[A]; };
export const haritaAdi = () => A, haritaBilgi = () => HARITALAR[A];
export const SEHIR = new Proxy({}, { get: (_, k) => HARITALAR[A].m[k], has: (_, k) => k in HARITALAR[A].m });
// bellek: seçili haritada kullanılmayan büyük modeller ekran kartından ve listeden silinir (sonra gerekirse yeniden iner; tarayıcı önbelleğinden gelir)
export function modelBirak(ASSETS, PEND, adlar) { M0.birak(adlar); for (const n of adlar) { const s = ASSETS[n]?.scene; if (!s) continue; s.traverse(o => { if (!o.isMesh) return; o.geometry.dispose(); for (const m of [].concat(o.material)) { for (const k in m) if (m[k]?.isTexture) { m[k].dispose(); m[k].source?.data?.close?.(); } m.dispose(); } }); delete ASSETS[n]; delete PEND[n]; } }
