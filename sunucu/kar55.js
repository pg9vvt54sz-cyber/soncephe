// SON CEPHE – seçilebilir karakterler (telefondaki karakterler.js ile aynı liste). Kalkan karakteri seçmiş olan hesap kendiliğinden geçer; kayıt silinmez.
'use strict';
const KAR = new Set(['Can', 'Mert', 'Elif']), ESKI = { Erkek: 'Mert', Askim: 'Elif' };
const karTemiz = k => KAR.has(k) ? k : typeof k === 'string' && Object.hasOwn(ESKI, k) ? ESKI[k] : 'Can';
const fotoTemiz = f => typeof f === 'string' ? f.replace('foto_erkek.', 'foto_mert.').replace('foto_askim.', 'foto_elif.') : '';
module.exports = { karTemiz, fotoTemiz };
