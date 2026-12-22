// Deneme aracı: oyun sunucusunun önüne konan TCP aktarıcı. İstenen dosyaları ve inen baytı yazar; istenirse bağlantıyı yarıda keser.
import net from 'node:net';
export function vekil(hedef, port = 0) { const V = { istek: [], bayt: 0, kes: 0, kesildi: 0, kapali: false, temizle() { V.istek.length = 0; V.bayt = 0; } }, acik = new Set();
  const s = net.createServer(a => { if (V.kapali) return a.destroy(); const b = net.connect(hedef, '127.0.0.1'); acik.add(a); const bit = () => { a.destroy(); b.destroy(); acik.delete(a); };
    a.on('data', d => { const t = d.toString('latin1'); for (const m of t.matchAll(/(?:^|\n)(GET|POST|HEAD|OPTIONS) (\S+) HTTP\/1\.1/g)) { const r = /\r\nrange: ([^\r]+)/i.exec(t); V.istek.push(m[1] + ' ' + m[2] + (r ? ' [' + r[1] + ']' : '')); } b.write(d); });
    b.on('data', d => { V.bayt += d.length; if (V.kes && (V.kes -= d.length) <= 0) { V.kes = 0; V.kesildi++; return bit(); } a.write(d) || (b.pause(), a.once('drain', () => b.resume())); }); for (const q of [a, b]) q.on('error', bit).on('close', bit); });
  V.kesHepsi = () => { for (const a of acik) a.destroy(); }; V.kapat = () => { V.kesHepsi(); s.close(); }; return new Promise(r => s.listen(port, '127.0.0.1', () => { V.port = s.address().port; r(V); })); }
