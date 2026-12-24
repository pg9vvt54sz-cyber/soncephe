// SON CEPHE – ikinci sunucu: maç hesabını başka makineye taşır. Oyuncular yine ana sunucuya bağlanır; ana sunucu maçları boş olan işçiye verir (yonetici.js).
// Ana sunucuda:   MAC_UZAK="10.0.0.2:9100*4"  MAC_ANAHTAR=<uzun gizli anahtar>     (adres:kapı*işçi sayısı; birden çok makine virgülle)
// İkinci makinede: MAC_ANAHTAR=<aynı anahtar> node uzak.js 9100                       (oyun dosyası, hesap ve veri gerekmez)
// Bağlantı TLS (ortak anahtarlı) ile şifrelidir; anahtarı bilmeyen bağlanamaz. Kapanan makinedeki maçlar biter, ötekiler ve lobi etkilenmez; bağlantı kendiliğinden yeniden kurulur.
'use strict';
const fs = require('fs'), tls = require('tls'), v8 = require('v8'), path = require('path'), crypto = require('crypto'), { EventEmitter } = require('events'), { Worker } = require('worker_threads');
const EN_BOY = 32 << 20, SIFRE = 'PSK-AES256-GCM-SHA384:PSK-AES128-GCM-SHA256', anahtar = () => { const a = process.env.MAC_ANAHTAR || ''; if (a.length < 24) throw new Error('MAC_ANAHTAR en az 24 karakter olmalı'); return crypto.createHash('sha256').update('soncephe-mac:' + a).digest(); };
// maç kuralları ana sunucudan gelir; iki makinedeki oyun kodu aynı değilse bağlantı kurulmaz
const AYAR = ['BEKLE_SN', 'KOPUK_SN', 'BOS_SN', 'SILAHLI'], KOD = (() => { const h = crypto.createHash('sha256'); for (const f of fs.readdirSync(__dirname).filter(f => /^(isci|mac|bot|arena|ambarmac|harita|kademe|ganimet|bolge)\.m?js$|\.json\.gz$/.test(f)).sort()) h.update(fs.readFileSync(path.join(__dirname, f))); return h.digest('hex').slice(0, 16); })();
const TLS = { ciphers: SIFRE, minVersion: 'TLSv1.2', maxVersion: 'TLSv1.2' };

// çerçeve: 4 bayt boy + v8 ile paketlenmiş ileti
function kanal(s, al) { let B = [], n = 0, bek = -1; s.setNoDelay(true); s.on('data', d => { B.push(d); n += d.length; for (;;) { if (bek < 0) { if (n < 4) return; const b = B.length > 1 ? Buffer.concat(B) : B[0]; bek = b.readUInt32LE(0); if (bek > EN_BOY) return s.destroy(); B = [b.subarray(4)]; n -= 4; } if (n < bek) return; const b = B.length > 1 ? Buffer.concat(B) : B[0], v = v8.deserialize(b.subarray(0, bek)); B = [b.subarray(bek)]; n -= bek; bek = -1; al(v); } });
  return v => { if (s.destroyed) return; const g = v8.serialize(v), h = Buffer.allocUnsafe(4); h.writeUInt32LE(g.length, 0); s.cork(); s.write(h); s.write(g); s.uncork(); }; }

// ana sunucudaki karşılığı: Worker ile aynı biçimde kullanılır (postMessage, 'message', 'exit', terminate). N: nabız sayacı
class UzakIsci extends EventEmitter {
  constructor(adres, N) { super(); const [host, port] = adres.split(':'); this.threadId = 0; let bitti = false; const psk = anahtar(), son = e => { if (bitti) return; bitti = true; clearInterval(z); s.destroy(); this.emit('exit', e || 1); };
    const s = tls.connect({ host, port: +port, ...TLS, pskCallback: () => ({ psk, identity: 'soncephe' }), checkServerIdentity: () => undefined }), yaz = kanal(s, m => { if (m === 0) { Atomics.add(N, 0, 1); return; } if (m?.hata) { this.hata = m.hata; return son(4); } this.emit('message', m); }); s.setTimeout(8000, () => son(2));
    s.on('error', e => { this.hata = e.message; son(3); }); s.on('close', () => son(1)); yaz({ kod: KOD, ayar: Object.fromEntries(AYAR.filter(k => process.env[k]).map(k => [k, process.env[k]])) }); this.postMessage = yaz; this.terminate = () => son(1); const z = setInterval(() => yaz(0), 2000); z.unref(); }
}

// ikinci makine: her bağlantıya bir maç işçisi
function dinle(port, host = '0.0.0.0') { const psk = anahtar(); let no = 0; const sv = tls.createServer({ ...TLS, pskCallback: (s, kim) => kim === 'soncephe' ? psk : null }, s => { const k = ++no; let w = null, z = null; const bit = () => { clearInterval(z); s.destroy(); w?.terminate(); }, gun = t => console.log(new Date().toISOString().slice(0, 19), `işçi ${k} ${t}`);
    const yaz = kanal(s, m => { if (w) { if (m !== 0) w.postMessage(m); return; } if (m?.kod !== KOD) { yaz({ hata: 'iki sunucudaki oyun sürümü farklı' }); gun('reddedildi: sürüm farklı'); return s.end(); }
      const sb = new SharedArrayBuffer(8), N = new Int32Array(sb); let son = -1; w = new Worker(path.join(__dirname, 'isci.js'), { workerData: { nabiz: sb }, env: { ...process.env, ...Object.fromEntries(AYAR.filter(a => typeof m.ayar?.[a] === 'string').map(a => [a, m.ayar[a]])) }, resourceLimits: { maxOldGenerationSizeMb: 768 } }); gun('bağlandı');
      w.on('message', yaz); w.on('error', e => console.error('maç işçisi', k, e?.message)); w.on('exit', bit); z = setInterval(() => { const v = Atomics.load(N, 0); if (v !== son) { son = v; yaz(0); } }, 400); });
    s.setTimeout(15000, bit); s.on('error', () => {}); s.on('close', () => { gun('ayrıldı'); bit(); }); });
  sv.on('tlsClientError', () => {}); sv.on('error', e => { console.error(e.message); process.exit(1); }); sv.listen(port, host, () => console.log(`maç sunucusu ${host}:${port} · ${require('os').cpus().length} çekirdek`)); return sv; }
// "a:9100*4,b:9100" → ['a:9100' ×4, 'b:9100']
const adresler = t => String(t || '').split(',').map(q => q.trim()).filter(Boolean).flatMap(q => { const [, a, n] = /^([\w.-]+:\d+)(?:\*(\d+))?$/.exec(q) || []; if (!a) { console.error('MAC_UZAK anlaşılmadı:', q); return []; } return Array(Math.min(32, +n || 1)).fill(a); });
module.exports = { UzakIsci, dinle, adresler, kanal };
if (require.main === module) dinle(+process.argv[2] || 9100, process.env.HOST);
