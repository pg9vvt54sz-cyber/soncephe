// SON CEPHE – seçilebilir karakterler. Ortak iskelet ve klipler (Erkek dosyası yalnız iskelet + klip kaynağıdır, karakter değildir).
export const KARLAR = {
  Can: { ad: 'Can', acik: 'Tişört, şort', boy: 1.8, im: 'can', sivil: 1 },
  Mert: { ad: 'Mert', acik: 'Bermuda', boy: 1.8, im: 'mert', sivil: 1 },
  Elif: { ad: 'Elif', acik: 'Tişört, etek', boy: 1.7, im: 'elif', sivil: 1 } };
const ESKI = { Erkek: 'Mert', Askim: 'Elif' }; // sürüm 54'te kalkan iki karakteri seçmiş olan hesap kendiliğinden geçer
export const karTemiz = k => Object.hasOwn(KARLAR, k) ? k : Object.hasOwn(ESKI, k) ? ESKI[k] : 'Can';
export const fotoTemiz = f => typeof f === 'string' ? f.replace('foto_erkek.', 'foto_mert.').replace('foto_askim.', 'foto_elif.') : f;
export const sivilMi = k => !!KARLAR[k]?.sivil;
