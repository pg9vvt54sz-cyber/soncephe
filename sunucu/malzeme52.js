// SON CEPHE – Çanakkale'de uçaktan atlarken yanında olanlar. Silah yoktur: oyuncu da botlar da silahını yerden alır (istemcideki malzeme52.js ile aynı).
'use strict';
const KIT = { med: 1, bandaj: 3, enerji: 1, nade: 2, sis: 1 };
function ver(M) { if (!M.H.hucum || M.AY) return; for (const u of M.gercek) Object.assign(u.esya, KIT); }
module.exports = { KIT, ver };
