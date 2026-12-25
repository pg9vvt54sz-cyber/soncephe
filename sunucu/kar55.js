// SON CEPHE – tek karakter: Çanakkale askeri (telefondaki karakterler.js ile aynı). Kalkan karakteri seçmiş olan hesap kendiliğinden geçer; kayıt silinmez.
'use strict';
const karTemiz = () => 'Can';
const fotoTemiz = f => typeof f === 'string' ? f.replace(/foto_(erkek|mert|can|askim|elif)\./, 'foto_asker.') : '';
module.exports = { karTemiz, fotoTemiz };
