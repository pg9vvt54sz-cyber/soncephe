// SON CEPHE – ayrı geliştirme sunucusu (Unity istemcisi ve yeni sunucu işleri için). Canlı sunucudan bağımsızdır: kendi veri klasörü, kendi kapısı, yalnız bu makineden erişim.
//   node sunucu/gelistirme.js            http://127.0.0.1:8790, veri: <geçici klasör>/soncephe-gelistirme
// Ayar: PORT, HOST (telefondan denemek için 0.0.0.0), GELISTIRME_VERI (veri klasörü), RP=0 (RP sezonu başlatılmaz).
// RP sezonu yoksa ya da bitmişse hemen başlatılır. Güvenlik: canlı kurulumun içinden, canlı veriyle ya da RP sezon dosyası başka yerden gelen bir klasörle çalışmaz.
'use strict';
const fs = require('fs'), os = require('os'), path = require('path');
const VERI = path.resolve(process.env.GELISTIRME_VERI || path.join(os.tmpdir(), 'soncephe-gelistirme')), ISARET = path.join(VERI, 'GELISTIRME');
const dur = m => { console.error('Geliştirme sunucusu açılmadı: ' + m); process.exit(1); }, gercek = p => { try { return fs.realpathSync(p); } catch { return p; } };
const canli = p => { const g = gercek(p); return g === '/opt/soncephe' || g.startsWith('/opt/soncephe/'); };
if (canli(__dirname) || canli(VERI)) dur('burası canlı kurulum (/opt/soncephe). Depoyu başka bir klasöre indirip orada çalıştır.');
if (fs.existsSync(VERI) && fs.readdirSync(VERI).length && !fs.existsSync(ISARET)) dur(`${VERI} boş değil ve geliştirme klasörü değil; gerçek oyuncu kaydı olabilir.`);
fs.mkdirSync(VERI, { recursive: true }); fs.writeFileSync(ISARET, 'Bu klasör yalnız geliştirme sunucusunundur; silinebilir.\n');
for (const k of ['KOK', 'YEDEK_DIR', 'DATA_DIR']) delete process.env[k]; // canlı sunucunun üst süreç, yedek ve veri ayarları buraya taşınmaz
Object.assign(process.env, { DATA_DIR: VERI, PORT: process.env.PORT || '8790', HOST: process.env.HOST || '127.0.0.1' });
if (process.env.RP !== '0') { const r = require('./rp.js').baslat(VERI, { hemen: true, no: 1 }); console.log(r.s ? `RP ${r.s.no}. sezon başladı, bitiş ${new Date(r.s.bit).toISOString()}` : r.hata); }
require('./server.js');
