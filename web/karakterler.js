// SON CEPHE – seçilebilen karakterler. Çanakkale Askeri (Can) varsayılandır ve bütün botların gövdesidir (gövde Microsoft Rocketbox, MIT; üniforma ve miğfer kendi yapımımız).
// Sürüm 59: kız karakteri (Elif), Ali ve Esma (Askim) geri geldi. İskelet ve klipler hepsinde ortaktır (Erkek dosyası yalnız iskelet + klip kaynağıdır).
export const KARLAR = { // kimlikler hesaplarda ve ağ iletilerinde kayıtlıdır, değişmez
  Can: { ad: 'Çanakkale Askeri', acik: 'Haki üniforma, çelik miğfer', boy: 1.8, im: 'asker' },
  Elif: { ad: 'Kobra', acik: 'Kız · tişört, kısa etek', boy: 1.7, im: 'elif' },
  Ali: { ad: 'Ali', acik: 'Erkek asker · piyade', boy: 1.8, im: 'ali' },
  Askim: { ad: 'Esma', acik: 'Kadın asker · keşif', boy: 1.7, im: 'askim' } };
export const karTemiz = k => k === 'Erkek' ? 'Ali' : typeof k === 'string' && Object.hasOwn(KARLAR, k) ? k : 'Can'; // Erkek: Ali'nin eski kimliği. Kalkan karakterler (Mert, Tererist) askere geçer
export const fotoTemiz = f => typeof f === 'string' ? f.replace(/foto_erkek\./, 'foto_ali.').replace(/foto_(mert|can)\./, 'foto_asker.') : f;
export const sivilMi = k => k === 'Elif'; // sivil giysi giyen karakter (revirdeki doktor da bu gövdedir)
export const kendiMi = k => k === 'Can' || k === 'Elif'; // iskeleti kendi ölçüsünde: klipler yalnız dönüş taşır
export const inceMi = k => k !== 'Can' && Object.hasOwn(KARLAR, k); // yeni asker zaten doğal ölçüde; ötekilerin kolu, bacağı ve kafası ince.js ile inceltilir
