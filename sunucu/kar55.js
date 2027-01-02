// SON CEPHE – geçerli karakterler (telefondaki karakterler.js ile aynı). Kalkan karakteri seçmiş olan hesap askere geçer; kayıt silinmez.
'use strict';
// Yalnız sunucu bilir. Girişte doğrulanan hesap kimliği kullanılır.
// Yetki dosyası yoksa tüm kişisel karakter de seçime kapalıdır.
const path = require('node:path'), fs = require('node:fs');
const dosya = path.resolve(process.env.DATA_DIR || path.join(__dirname,'veri'),'karakter-sahipleri.json');
const genel = new Set(['Can','Elif']), sahipler = new Map();
if (fs.existsSync(dosya)) {
  const izin = JSON.parse(fs.readFileSync(dosya,'utf8'));
  for (const ad of ['Ali','Askim','Ahu','Aysun','Kumru']) {
    // Önceki sürümün dört kişilik dosyasında Kumru kilitli kalır.
    if (ad === 'Kumru' && !Object.hasOwn(izin, ad)) continue;
    const id = izin[ad];
    if (typeof id !== 'string' || !/^[1-9][0-9]{8}$/.test(id) || sahipler.has(id))
      throw Error('Eksik veya yinelenen karakter kimliği: '+ad);
    sahipler.set(id, ad);
  }
}
const ozelKar = gid => sahipler.get(String(gid)) || '';
function karTemiz(k, gid) {
  if (k === 'Erkek') k = 'Ali';
  if (k === 'Esma') k = 'Askim';
  return genel.has(k) || (k && k === ozelKar(gid)) ? k : 'Can';
}
// Sahibi kendi kişisel karakteriyle oynarken bütün giysileri giyebilir (sürüm 61; silah desenleri bu kuralın dışındadır).
const kisisel = (k, gid) => { const o = ozelKar(gid); return !!o && o !== 'Kumru' /* (159) yalnız Ali, Esma, Ahu, Aysun */ && karTemiz(k, gid) === o; };
const fotoTemiz = f => typeof f === 'string' ? f.replace(/foto_erkek\./, 'foto_ali.').replace(/foto_(mert|can)\./, 'foto_asker.') : '';
module.exports = { karTemiz, fotoTemiz, ozelKar, kisisel };
