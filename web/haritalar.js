// SON CEPHE – harita kaydı ve seçimi. Oyunun kalanı yalnız SEHIR adını kullanır; bu ad seçili haritanın modülüne yönlenir.
// Yeni harita eklemek: sehir.js ile aynı dışa açılan adları veren bir modül + buraya bir satır + sunucuya <ad>.json.gz.
import { SEHIR_OZEL } from './paketler.js';
import * as M0 from './sehir.js';
import { buyukHarita } from './buyuk.js';
import * as M2 from './arena.js';
import * as M3 from './ambar.js';
const B0 = buyukHarita('sehir', M0), B1 = buyukHarita('vadi', null);
B0.INIS = [[0,-30,0],[-200,180,1.6],[220,-400,3.1],[20,660,0],[-2350,-2350,0.79],[-420,3180,3.01],[2480,-2720,-0.74],[780,-2380,-0.32],[2450,2250,-2.31],[-2620,300,1.68],[1480,-760,-1.1],[-1500,1500,2.36],[2820,-520,-1.39],[-900,-2820,0.31],[1330,1250,-2.33],[-2900,-950,1.25],[-2350,2420,2.37],[1180,2780,-2.74],[-1330,-1230,0.82]]; B1.INIS = [[60,60,-2.36],[-120,-520,0.23],[-560,120,1.78],[-640,720,2.41],[330,690,-2.7],[470,-590,-0.67],[-640,-480,0.93],[690,80,-1.69],[-200,440,2.71],[700,520,-2.21]]; // sunucudaki listeyle aynı
export const HARITALAR = {
  sehir: { m: B0, ad: 'Yıkık Şehir', boy: '8 × 8 km', kisa: '100 oyuncu · yaklaşık 30 dakika · 16 bölge, yıkık şehir merkezi', acik: '8 × 8 km · 100 oyuncu · yaklaşık 30 dakika · 16 bölge', img: 'img/harita.jpg', WORLD: 8000, HALFZ: 4000, sis: 1.25, bolge: 1, dis: 0, ucak: 110, dropSon: 1560, yukle: 'Şehir', haric: ['Traktor'] },
  vadi: { m: B1, ad: 'Yeşil Vadi', boy: '2 × 2 km', kisa: '52 oyuncu · yaklaşık 15 dakika · 10 bölge, orman ve köyler', acik: '2 × 2 km · 52 oyuncu · yaklaşık 15 dakika · 10 bölge', img: 'img/harita_vadi.jpg', WORLD: 2000, HALFZ: 1000, sis: 1.25, gunduz: 1, bolge: 1, temiz: 1, dis: 0, ucak: 58, yukle: 'Yeşil Vadi',
    haric: [...new Set([...SEHIR_OZEL, 'Traktor', 'Uzak', 'Kum_Torbasi_Siper_1', ...['Agac', 'Askeri', 'Bitki', 'Esya', 'Mobilya', 'Sokak', 'Yikinti'].map(k => 'Kit_' + k)])] },
  arena: { m: M2, ad: 'Kum Kale', boy: '8’e 8', kisa: '8 el, 4. elden sonra takımlar yer değiştirir · bütün silahlar ücretsiz', acik: '8’e 8 · 8 el · bütün silahlar ücretsiz · 4. elden sonra takımlar yer değiştirir', img: 'img/harita_arena.jpg', WORLD: M2.WORLD, HALFZ: M2.HALFZ, sis: 1.2, gunduz: 1, bolge: 0, temiz: 1, dis: 0, arena: 1, yukle: 'Kum Kale',
    haric: ['Kopek', 'Harabe_Apt_1', 'Harabe_Apt_2', 'Harabe_Apt_3', 'Harabe_Ev_1', 'Tugla_Bina_1', 'Depo_Tripo_1', 'Su_Kulesi_1', 'Ucak_Enkaz_1', 'Tank_Enkaz_1', 'PatlamisAraba', 'Kamyon_Enkaz_1', 'Otobus_Enkaz_1', 'Helikopter_Enkaz_1', 'Ucak_Parca_1', 'Kum_Torbasi_Siper_1', 'ZirhliArac', 'Toros', 'HiperAraba', 'Motosiklet', 'NakliyeUcagi', 'Helikopter', 'KucukUcak', 'Traktor', 'Uzak', 'Ganimet_Sandigi', ...['Agac', 'Askeri', 'Bitki', 'Doga', 'Esya', 'Mobilya', 'Sokak', 'Yikinti'].map(k => 'Kit_' + k)] } };
HARITALAR.ambar = { ...HARITALAR.arena, m: M3, ad: 'Ambar', boy: '4’e 4', kisa: 'Silahlar masalarda, AWM ortada · ölen yeniden doğar · 30 öldürmeye ulaşan kazanır', acik: '4’e 4 · küçük kapalı ambar · ölünce yeniden doğulur · 30 öldürmeye ulaşan takım kazanır', img: 'img/harita_ambar.jpg', WORLD: M3.WORLD, HALFZ: M3.HALFZ, sis: 1.6, zemin: '#23282b', yukle: 'Ambar' };
let A = 'sehir';
export const haritaTemiz = a => typeof a === 'string' && Object.hasOwn(HARITALAR, a) ? a : 'sehir';
export const haritaAc = a => { A = haritaTemiz(a); return HARITALAR[A]; };
export const haritaAdi = () => A, haritaBilgi = () => HARITALAR[A];
export const SEHIR = new Proxy({}, { get: (_, k) => HARITALAR[A].m[k], has: (_, k) => k in HARITALAR[A].m });
// bellek: seçili haritada kullanılmayan büyük modeller ekran kartından ve listeden silinir (sonra gerekirse yeniden iner; tarayıcı önbelleğinden gelir)
export function modelBirak(ASSETS, PEND, adlar) { M0.birak(adlar); for (const n of adlar) { const s = ASSETS[n]?.scene; if (!s) continue; s.traverse(o => { if (!o.isMesh) return; o.geometry.dispose(); for (const m of [].concat(o.material)) { for (const k in m) if (m[k]?.isTexture) { m[k].dispose(); m[k].source?.data?.close?.(); } m.dispose(); } }); delete ASSETS[n]; delete PEND[n]; } }
