// SON CEPHE – Çanakkale'de maça başlarken yanında olanlar. Silah yoktur: oyuncu da botlar da silahını yerden alır (istemcideki malzeme52.js ile aynı).
'use strict';
const KIT = { med: 1, bandaj: 3, enerji: 1, nade: 2, sis: 1 };
function ver(M) { if (!M.H.hucum || M.AY) return; verKisi(M, M.gercek); }
const verKisi = (M, L) => { for (const u of L) Object.assign(u.esya, KIT); };
module.exports = { KIT, ver, verKisi };
