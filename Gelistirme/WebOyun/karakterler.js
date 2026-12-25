// SON CEPHE – seçilebilir karakterler. Ortak iskelet ve klipler (Erkek dosyası yalnız iskelet + klip kaynağıdır, karakter değildir).
export const KARLAR = {
  Can: { ad: 'Kasırga', acik: 'Tişört, şort', boy: 1.8, im: 'can', sivil: 1 },
  Elif: { ad: 'Kobra', acik: 'Tişört, etek', boy: 1.7, im: 'elif', sivil: 1 } };
const ESKI = { Erkek: 'Can', Mert: 'Can', Askim: 'Elif' }; // kimlikler (Can, Elif) hesaplarda kayıtlıdır, değişmez; görünen ad KARLAR.ad'dır. Kalkan karakterleri seçmiş olan hesap kendiliğinden geçer
export const karTemiz = k => Object.hasOwn(KARLAR, k) ? k : Object.hasOwn(ESKI, k) ? ESKI[k] : 'Can';
export const fotoTemiz = f => typeof f === 'string' ? f.replace(/foto_(erkek|mert)\./, 'foto_can.').replace('foto_askim.', 'foto_elif.') : f;
export const sivilMi = k => !!KARLAR[k]?.sivil;
