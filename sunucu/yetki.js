// SON CEPHE – "görme" yetkisi. Yalnız sunucunun sahibi, sunucuda çalıştırır:
//   node yetki.js ver Ali      yetki verir (kullanıcı adı ya da 9 haneli oyuncu ID)
//   node yetki.js al Ali       yetkiyi geri alır
//   node yetki.js liste        yetkilileri gösterir
//   node yetki.js ilk Ali      kurulum betiği içindir: yetki dosyası hiç yoksa ve hesap varsa bir kez verir
'use strict';
const fs = require('fs'), path = require('path');
const VERI = process.env.DATA_DIR || path.join(__dirname, 'veri'), F = path.join(VERI, 'yetki.json'), [is, kim] = process.argv.slice(2);
const oku = () => { try { return JSON.parse(fs.readFileSync(F, 'utf8')); } catch (e) { if (e.code === 'ENOENT') return null; throw e; } };
const yaz = v => { let s = null; try { s = fs.statSync(VERI); } catch {} fs.writeFileSync(F, JSON.stringify(v), { mode: 0o640 }); if (s && process.getuid?.() === 0) fs.chownSync(F, s.uid, s.gid); };
const bul = k => { const d = path.join(VERI, 'hesap'); if (!fs.existsSync(d)) return null; for (const f of fs.readdirSync(d)) if (/^\d{9}\.json$/.test(f)) { try { const a = JSON.parse(fs.readFileSync(path.join(d, f), 'utf8')); if (a.gid === k || String(a.ad).toLowerCase() === String(k).toLowerCase()) return a; } catch {} } return null; };
const v = oku() || { gor: [] }; v.gor ||= [];
if (is === 'liste') { console.log(v.gor.length ? v.gor.map(g => `${bul(g)?.ad || '?'} (${g})`).join('\n') : 'Yetkili hesap yok'); process.exit(0); }
if (!['ver', 'al', 'ilk'].includes(is) || !kim) { console.log('Kullanım: node yetki.js ver|al|liste <kullanıcı adı ya da ID>'); process.exit(1); }
if (is === 'ilk' && fs.existsSync(F)) process.exit(0);
const a = bul(kim); if (!a) { console.log(`"${kim}" adlı hesap bulunamadı. Önce oyunda bu adla kayıt ol, sonra çalıştır: node ${path.join(__dirname, 'yetki.js')} ver ${kim}`); process.exit(is === 'ilk' ? 0 : 1); }
v.gor = v.gor.filter(g => g !== a.gid); if (is !== 'al') v.gor.push(a.gid); yaz(v); console.log(is === 'al' ? `${a.ad} hesabının görme yetkisi kaldırıldı` : `${a.ad} (${a.gid}) hesabına görme yetkisi verildi`);
