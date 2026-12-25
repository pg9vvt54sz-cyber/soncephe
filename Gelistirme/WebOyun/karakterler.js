// SON CEPHE – tek oyuncu karakteri: Çanakkale askeri (sürüm 56). Oyuncular, botlar ve bütün haritalar aynı askeri kullanır.
// Gövde ve yüz: Microsoft Rocketbox (MIT); üniforma, teçhizat ve miğfer kendi yapımımız. İskelet, klipler ve silah tutuşu eskisiyle aynıdır (Erkek dosyası yalnız iskelet + klip kaynağıdır).
export const KARLAR = { Can: { ad: 'Çanakkale Askeri', acik: 'Haki üniforma, çelik miğfer', boy: 1.8, im: 'asker' } }; // kimlik (Can) hesaplarda ve ağ iletilerinde kayıtlıdır, değişmez
export const karTemiz = () => 'Can'; // kalkan karakterleri (Erkek, Askim, Mert, Elif, Tererist) seçmiş olan hesap kendiliğinden askere geçer
export const fotoTemiz = f => typeof f === 'string' ? f.replace(/foto_(erkek|mert|can|askim|elif)\./, 'foto_asker.') : f;
export const sivilMi = k => k === 'Elif'; // yalnız revirdeki doktor (oyuncu karakteri değildir)
export const kendiMi = k => k === 'Can' || k === 'Elif'; // iskeleti kendi ölçüsünde: klipler yalnız dönüş taşır
