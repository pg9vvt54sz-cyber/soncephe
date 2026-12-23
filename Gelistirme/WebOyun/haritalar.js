// SON CEPHE – harita kaydı ve seçimi. Oyunun kalanı yalnız SEHIR adını kullanır; bu ad seçili haritanın modülüne yönlenir.
// Yeni harita eklemek: sehir.js / vadi.js ile aynı dışa açılan adları veren bir modül + buraya bir satır + sunucuya <ad>.json.gz.
import * as M0 from './sehir.js';
import * as M1 from './vadi.js';
import * as M2 from './arena.js';
export const HARITALAR = {
  sehir: { m: M0, ad: 'Yıkık Şehir', acik: '824 m × 1,8 km · 16 bölge · gündüz ve gece · daralan bölge, 25 dk', img: 'img/harita.jpg', WORLD: 824, HALFZ: M0.HALFZ, sis: 1, bolge: 1, yukle: 'Şehir', haric: ['Traktor'] },
  vadi: { m: M1, ad: 'Yeşil Vadi', acik: '900 m × 900 m · 14 bölge · hep gündüz · daralan bölge, 15 dk', img: 'img/harita_vadi.jpg', WORLD: M1.WORLD, HALFZ: M1.HALFZ, sis: 1.2, gunduz: 1, bolge: 1, temiz: 1, dis: 0, yukle: 'Yeşil Vadi',
    haric: ['Harabe_Apt_1', 'Harabe_Apt_2', 'Harabe_Apt_3', 'Harabe_Ev_1', 'Tugla_Bina_1', 'Depo_Tripo_1', 'Su_Kulesi_1', 'Ucak_Enkaz_1', 'Tank_Enkaz_1', 'PatlamisAraba', 'Kamyon_Enkaz_1', 'Otobus_Enkaz_1', 'Helikopter_Enkaz_1', 'Ucak_Parca_1', 'Kit_Yikinti'] },
  arena: { m: M2, ad: 'Kum Kale', acik: '8’e 8 · 5 dakikalık turlu arena · para ve satın alma · çok tur alan kazanır', img: 'img/harita_arena.jpg', WORLD: M2.WORLD, HALFZ: M2.HALFZ, sis: 1.2, gunduz: 1, bolge: 0, temiz: 1, dis: 0, arena: 1, yukle: 'Kum Kale',
    haric: ['Kopek', 'Harabe_Apt_1', 'Harabe_Apt_2', 'Harabe_Apt_3', 'Harabe_Ev_1', 'Tugla_Bina_1', 'Depo_Tripo_1', 'Su_Kulesi_1', 'Ucak_Enkaz_1', 'Tank_Enkaz_1', 'PatlamisAraba', 'Kamyon_Enkaz_1', 'Otobus_Enkaz_1', 'Helikopter_Enkaz_1', 'Ucak_Parca_1', 'Kum_Torbasi_Siper_1', 'ZirhliArac', 'AskeriKamyon', 'Toros', 'Motosiklet', 'NakliyeUcagi', 'Helikopter', 'Traktor', 'Uzak', 'Ganimet_Sandigi', ...['Agac', 'Askeri', 'Bitki', 'Doga', 'Esya', 'Mobilya', 'Sokak', 'Yikinti'].map(k => 'Kit_' + k)] } };
let A = 'sehir';
export const haritaTemiz = a => HARITALAR[a] ? a : 'sehir';
export const haritaAc = a => { A = haritaTemiz(a); return HARITALAR[A]; };
export const haritaAdi = () => A, haritaBilgi = () => HARITALAR[A];
export const SEHIR = new Proxy({}, { get: (_, k) => HARITALAR[A].m[k], has: (_, k) => k in HARITALAR[A].m });
// bellek: seçili haritada kullanılmayan büyük modeller ekran kartından ve listeden silinir (sonra gerekirse yeniden iner; tarayıcı önbelleğinden gelir)
export function modelBirak(ASSETS, PEND, adlar) { M0.birak(adlar); for (const n of adlar) { const s = ASSETS[n]?.scene; if (!s) continue; s.traverse(o => { if (!o.isMesh) return; o.geometry.dispose(); for (const m of [].concat(o.material)) { for (const k in m) if (m[k]?.isTexture) { m[k].dispose(); m[k].source?.data?.close?.(); } m.dispose(); } }); delete ASSETS[n]; delete PEND[n]; } }
