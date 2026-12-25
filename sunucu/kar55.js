// SON CEPHE – seçilebilir karakterler (telefondaki karakterler.js ile aynı liste). Kalkan karakteri seçmiş olan hesap kendiliğinden geçer; kayıt silinmez.
'use strict';
const KAR = new Set(['Can', 'Elif']), ESKI = { Erkek: 'Can', Mert: 'Can', Askim: 'Elif' };
const karTemiz = k => KAR.has(k) ? k : typeof k === 'string' && Object.hasOwn(ESKI, k) ? ESKI[k] : 'Can';
const fotoTemiz = f => typeof f === 'string' ? f.replace(/foto_(erkek|mert)\./, 'foto_can.').replace('foto_askim.', 'foto_elif.') : '';
module.exports = { karTemiz, fotoTemiz };
