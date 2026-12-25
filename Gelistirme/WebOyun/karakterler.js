// SON CEPHE – seçilebilen karakterler. Çanakkale Askeri (Can) varsayılandır ve bütün botların gövdesidir (gövde Microsoft Rocketbox, MIT; üniforma ve miğfer kendi yapımımız).
// Sürüm 59: kız karakteri (Elif), Ali ve Esma (Askim) geri geldi. İskelet ve klipler hepsinde ortaktır (Erkek dosyası yalnız iskelet + klip kaynağıdır).
export const KARLAR = { // kimlikler hesaplarda ve ağ iletilerinde kayıtlıdır, değişmez
  Can: { ad: 'Çanakkale Askeri', acik: 'Haki üniforma, çelik miğfer', boy: 1.8, im: 'asker' },
  Elif: { ad: 'Kobra', acik: 'Kız · tişört, kısa etek', boy: 1.7, im: 'elif' },
  Ali: { ad: 'Ali', acik: 'Erkek asker · piyade', boy: 1.8, im: 'ali', ozel: true },
  Askim: { ad: 'Esma', acik: 'Kadın asker · keşif', boy: 1.7, im: 'askim', ozel: true },
  Ahu: { ad: 'Ahu', acik: 'Asker · kişisel karakter', boy: 1.7, im: 'ahu', ozel: true },
  Aysun: { ad: 'Aysun', acik: 'Asker · kişisel karakter', boy: 1.7, im: 'aysun', ozel: true },
  Kumru: { ad: 'Kumru', acik: 'Asker · kişisel karakter', boy: 1.7, im: 'kumru', ozel: true } };
export const karTemiz = k => k === 'Erkek' ? 'Ali' : k === 'Esma' ? 'Askim' : typeof k === 'string' && Object.hasOwn(KARLAR, k) ? k : 'Can'; // Erkek: Ali'nin eski kimliği. Kalkan karakterler (Mert, Tererist) askere geçer
export const fotoTemiz = f => typeof f === 'string' ? f.replace(/foto_erkek\./, 'foto_ali.').replace(/foto_(mert|can)\./, 'foto_asker.') : f;
export const sivilMi = k => k === 'Elif'; // sivil giysi giyen karakter (revirdeki doktor da bu gövdedir)
export const kendiMi = k => k === 'Can' || k === 'Elif' || yeniAsker(k); // iskeleti kendi ölçüsünde: klipler yalnız dönüş taşır
export const inceMi = k => k !== 'Can' && !yeniAsker(k) && Object.hasOwn(KARLAR, k); // yeni asker zaten doğal ölçüde; ötekilerin kolu, bacağı ve kafası ince.js ile inceltilir

// Gelen takım arkadaşları herkesin ekranında görünür. Seçim kontrolü yalnız kendi hesabına uygulanır.
export const yeniAsker = k => k === 'Ahu' || k === 'Aysun' || k === 'Kumru';
export function secilebilir(k) {
  if (!Object.hasOwn(KARLAR,k)) return false;
  const hesap = globalThis.SC_ACCT ?? globalThis.SC_HS?.hesap;
  return !KARLAR[k].ozel || (hesap?.ozelKar === k && !!hesap.id);
}
export function benimKar(k) { const ad = karTemiz(k); return secilebilir(ad) ? ad : 'Can'; }
