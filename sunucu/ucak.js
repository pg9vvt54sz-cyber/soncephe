// SON CEPHE – uçak: maçın boyası (UCAK çeşit, istemcideki ucakui.js UCAK_DESEN ile aynı sıra) ve uçağın kuyruğundaki rütbe kartı.
// Kart, maçtaki gerçek oyunculardan rütbesi en yüksek olanındır (eşitse puanı yüksek olan). Elmas'ın altında kart yoktur; bot hiç seçilmez.
'use strict';
const { grup } = require('./kademe.js');
const UCAK = 5, EN_AZ = 4; // 4: Elmas
function ucakKart(gercek) { let e = null; for (const u of gercek) { if (u.bot || u.terk || !Number.isInteger(u.kd) || grup(u.kd) < EN_AZ) continue; const kp = Math.max(0, Math.round(u.conn?.kisi?.kp ?? u.kp ?? 0)) || 0; if (!e || u.kd > e.kd || (u.kd === e.kd && kp > e.kp)) e = { n: u.ad, ul: u.ul || '', kd: u.kd, kp }; } return e; }
module.exports = { UCAK, ucakKart };
