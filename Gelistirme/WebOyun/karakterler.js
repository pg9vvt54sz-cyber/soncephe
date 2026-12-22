// SON CEPHE – seçilebilir karakterler. Ortak iskelet ve klipler; Can, Mert ve Elif sivildir (tişört, şort, pantolon, etek).
export const KARLAR = {
  Erkek: { ad: 'Ali', acik: 'Erkek asker · piyade', boy: 1.8, im: 'erkek' },
  Askim: { ad: 'Esma', acik: 'Kadın asker · keşif', boy: 1.7, im: 'askim' },
  Can: { ad: 'Can', acik: 'Sivil · tişört, şort', boy: 1.8, im: 'can', sivil: 1 },
  Mert: { ad: 'Mert', acik: 'Sivil · bermuda', boy: 1.8, im: 'mert', sivil: 1 },
  Elif: { ad: 'Elif', acik: 'Sivil · tişört, etek', boy: 1.7, im: 'elif', sivil: 1 } };
export const karTemiz = k => Object.hasOwn(KARLAR, k) ? k : 'Erkek';
export const sivilMi = k => !!KARLAR[k]?.sivil;
