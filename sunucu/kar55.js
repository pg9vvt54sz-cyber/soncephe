// SON CEPHE – geçerli karakterler (telefondaki karakterler.js ile aynı). Kalkan karakteri seçmiş olan hesap askere geçer; kayıt silinmez.
'use strict';
const KARLAR = new Set(['Can', 'Elif', 'Ali', 'Askim']);
const karTemiz = k => k === 'Erkek' ? 'Ali' : KARLAR.has(k) ? k : 'Can';
const fotoTemiz = f => typeof f === 'string' ? f.replace(/foto_erkek\./, 'foto_ali.').replace(/foto_(mert|can)\./, 'foto_asker.') : '';
module.exports = { karTemiz, fotoTemiz };
