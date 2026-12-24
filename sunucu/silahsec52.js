// SON CEPHE – maç öncesi silah seçimi (Çanakkale). Bekleme alanında her oyuncuya rasgele 6 silah sunulur, ikisini kendisi seçer ve
// uçaktan onlarla atlar. Çekiliş ve denetim sunucudadır: sunulmayan silah istenemez, seçim yapmayana ilk ikisi verilir.
'use strict';
const TUFEK = ['M416', 'AKM', 'M16', 'AUG', 'Groza'], YAKIN = ['Uzi', 'UMP', 'R870'], UZAK = ['Kar98', 'M24', 'M249'], HEP = [...TUFEK, ...YAKIN, ...UZAK]; // AWM yalnız yardım sandığından çıkar
const KIT = { med: 1, bandaj: 3, enerji: 1, nade: 2, sis: 1 }, SAY = 6; // istemcideki silahsec52.js ile aynı
const al = L => L.splice(Math.random() * L.length | 0, 1)[0];
// 6 farklı silah: en az iki tüfek, bir yakın ve bir uzak menzil silahı bulunur; sıra karışıktır
function cek() { const t = [...TUFEK], L = [al(t), al(t), YAKIN[Math.random() * YAKIN.length | 0], UZAK[Math.random() * UZAK.length | 0]], k = HEP.filter(g => !L.includes(g)); while (L.length < SAY) L.push(al(k)); for (let i = L.length - 1; i > 0; i--) { const j = Math.random() * (i + 1) | 0; [L[i], L[j]] = [L[j], L[i]]; } return L; }
const acik = M => (!!M.H.secim || process.env.SECIM_HR === M.hr) && !M.AY, /* SECIM_HR: yalnız otomatik denemeler */ son = u => { const s = [...(u.sc?.s || [])]; for (const g of u.sc?.L || []) if (s.length < 2 && !s.includes(g)) s.push(g); return s; };
const yolla = (M, u, ek) => M.yolla(u, { k: 'sec', L: u.sc.L, s: u.sc.s, ...ek });
function basla(M, u) { if (!acik(M) || u.bot || u.seyir) return; u.sc ||= { L: cek(), s: [], n: 0 }; yolla(M, u, M.faz === 'bekle' ? null : { bit: 1 }); }
function mesaj(M, u, m) { if (!acik(M) || !u.sc || M.faz !== 'bekle' || !Array.isArray(m.e) || ++u.sc.n > 200) return; const s = [...new Set(m.e)].filter(g => typeof g === 'string' && u.sc.L.includes(g)).slice(0, 2); u.sc.s = s; yolla(M, u); }
// uçağa binerken: seçilen iki silah ve malzeme oyuncunundur
function ver(M) { if (!acik(M)) return; for (const u of M.gercek) { u.sc ||= { L: cek(), s: [], n: 0 }; u.sc.s = son(u); for (const g of u.sc.s) u.elde.set('w_' + g, 1); u.silahli = 1; Object.assign(u.esya, KIT); yolla(M, u, { bit: 1 }); } }
module.exports = { cek, basla, mesaj, ver, acik, HEP, KIT, SAY };
