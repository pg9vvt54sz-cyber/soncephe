// SON CEPHE – hizmetin ana işlemi. Oyunu ac.js ile açar, kapanırsa yeniden açar.
// SIGHUP (systemctl reload soncephe): yeni sürüm açılır, oyuncular kopmadan ona geçer; eski süreç içindeki maçlar bitince kendiliğinden kapanır.
// Bu dosya bilerek kısadır: değişirse hizmetin tam yeniden başlatılması gerekir.
'use strict';
const { spawn } = require('child_process'), path = require('path'), yaz = t => console.log(new Date().toISOString().slice(0, 19), t);
const HEP = new Set(), VERI = path.resolve(process.env.DATA_DIR || path.join(__dirname, 'veri')); let asil = null, yeni = null, bekle = false, kapan = false;
function ac(devral) { const p = spawn(process.execPath, [path.join(__dirname, 'ac.js')], { stdio: ['ignore', 'inherit', 'inherit', 'ipc'], env: { ...process.env, KOK: '1', DEVRAL: devral || '' } }); HEP.add(p); if (devral) yeni = p; else asil = p;
  p.on('message', m => { if (m !== 'acildi') return; if (yeni === p) { yeni = null; asil = p; } if (bekle) { bekle = false; yenile(); } }); p.on('error', e => console.error('süreç açılamadı', e.message));
  p.on('exit', (k, s) => { HEP.delete(p); if (kapan) { if (!HEP.size) process.exit(0); return; } if (p === yeni) { yeni = null; yaz(`yeni sürüm devralamadı (${k ?? s}); çalışan sürüm sürüyor`); } else if (p === asil) { asil = null; if (k === 98) { yaz('kapı dolu: oyun zaten çalışıyor'); process.exit(1); } yaz(`oyun süreci kapandı (${k ?? s}); yeniden açılıyor`); if (yeni) { yeni.kill('SIGKILL'); yeni = null; } setTimeout(() => { if (!kapan && !asil) ac(); }, 1500); } }); }
function yenile() { if (kapan) return; if (!asil || yeni) { bekle = true; return; } yaz('güncelleme: yeni sürüm açılıyor, oyuncular bağlı kalıyor'); ac(path.join(VERI, `devir-${asil.pid}.sock`)); }
function son() { if (kapan) return; kapan = true; if (!HEP.size) process.exit(0); for (const p of HEP) p.kill('SIGTERM'); setTimeout(() => { for (const p of HEP) p.kill('SIGKILL'); process.exit(0); }, 8000); }
process.on('SIGHUP', yenile); process.on('SIGTERM', son); process.on('SIGINT', son);
ac();
