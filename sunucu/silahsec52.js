// SON CEPHE – maç öncesi silah seçimi (Çanakkale). Bekleme alanında her oyuncu haritanın altı silahından ikisini kendisi seçer ve
// uçaktan onlarla atlar. Denetim sunucudadır: sunulmayan silah istenemez, seçim yapmayana ilk ikisi verilir.
'use strict';
const HEP = ['Groza', 'AKM', 'M416', 'M16', 'Kar98', 'M24']; // Çanakkale'nin bütün silahları; AWM ve omuz füzesi yalnız yardım sandığından çıkar
const KIT = { med: 1, bandaj: 3, enerji: 1, nade: 2, sis: 1 }, SAY = 6; // istemcideki silahsec52.js ile aynı
const cek = () => [...HEP];
const acik = M => (!!M.H.secim || process.env.SECIM_HR === M.hr) && !M.AY, /* SECIM_HR: yalnız otomatik denemeler */ son = u => { const s = [...(u.sc?.s || [])]; for (const g of u.sc?.L || []) if (s.length < 2 && !s.includes(g)) s.push(g); return s; };
const yolla = (M, u, ek) => M.yolla(u, { k: 'sec', L: u.sc.L, s: u.sc.s, ...ek });
function basla(M, u) { if (!acik(M) || u.bot || u.seyir) return; u.sc ||= { L: cek(), s: [], n: 0 }; yolla(M, u, M.faz === 'bekle' ? null : { bit: 1 }); }
function mesaj(M, u, m) { if (!acik(M) || !u.sc || M.faz !== 'bekle' || !Array.isArray(m.e) || ++u.sc.n > 200) return; const s = [...new Set(m.e)].filter(g => typeof g === 'string' && u.sc.L.includes(g)).slice(0, 2); u.sc.s = s; yolla(M, u); }
// uçağa binerken: seçilen iki silah ve malzeme oyuncunundur
function ver(M) { if (!acik(M)) return; for (const u of M.gercek) { u.sc ||= { L: cek(), s: [], n: 0 }; u.sc.s = son(u); for (const g of u.sc.s) u.elde.set('w_' + g, 1); u.silahli = 1; Object.assign(u.esya, KIT); yolla(M, u, { bit: 1 }); } }
module.exports = { cek, basla, mesaj, ver, acik, HEP, KIT, SAY };
