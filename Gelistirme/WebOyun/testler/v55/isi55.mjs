import { pathToFileURL } from 'url'; const { Kalite, Isi, Tempo, lobiHizi } = await import(pathToFileURL('/tmp/claude-0/s/063057783081/scratchpad/web/site/kalite.js')); const { KareSinir } = await import(pathToFileURL('/tmp/claude-0/s/063057783081/scratchpad/web/site/duzey.js'));
let top = 0, gec = 0; const T = (a, k, e = '') => { top++; if (k) gec++; console.log(k ? 'GEÇTİ' : '**KALDI', a, k ? '' : e); };
let toh = 1; const rs = () => (toh = toh * 16807 % 2147483647) / 2147483647;
const ip = ms => { const a = rs(); return Math.floor(a + ms); }; // iPhone saati: 1 ms adımlı (gerçek süre yalnız ortalamada görünür)
const kos = (f, B, sn = 900) => { const iz = []; const I = new Isi(k => iz.push([k, 0]), B); for (let t = 0; t < sn; t += .75) { const [ms, fps, h = 60] = f(t); const n = iz.length; I.ornek(ip(ms), .75, fps, h); if (iz.length > n) iz.at(-1)[1] = Math.round(t); } return iz; };
const B = (v = 0) => ({ v, al() { return this.v; }, koy(x) { this.v = x; } });
// kullanıcının iPhone'undan gelen gerçek değerler (sürüm 53, 24 Aralık): hiz .73 → .65 → 1,0 → 1,2 ve kare hızı 57 → 54 → 41 → 27
const vadi = t => t < 46 ? [.73, 57] : t < 86 ? [.65, 54] : t < 126 ? [1.0, 41.5] : [1.2, 27.3];
let iz = kos(vadi, B(), 300); T('gerçek Yeşil Vadi verisi: ısınma bulunur (53te 0 kalıyordu)', iz.length >= 1 && iz[0][1] < 200, JSON.stringify(iz));
iz = kos(t => t < 47 ? [.88, 49] : [1.44, 22], B(.66), 300); T('gerçek Çanakkale verisi: telefon maça sıcak girse de bulunur', iz.length >= 1 && iz[0][1] < 90, JSON.stringify(iz)); console.log('   ', JSON.stringify(iz));
let y1 = 0, y2 = 0; for (let i = 0; i < 200; i++) { const z = kos(() => [.72, 40], B(.7)); if (z.length) y1++; if (z.some(a => a[0] === 2)) y2++; } T(`serin ama yavaş telefonda yanlış alarm: 200 × 15 dk maçta 1. kademe ${y1} (sınır 14), 2. kademe ${y2}`, y1 <= 14 && !y2);
T('kare hızı tamsa ısınma sayılmaz', kos(t => [t > 100 ? 1.6 : .7, 60], B()).length === 0); { const z = kos(t => t < 200 ? [.7, 58] : t < 500 ? [1.6, 40] : [.7, 60], B(), 1100).map(a => a[0]); T('soğuyunca geri alınır', z.includes(1) && z.at(-1) === 0, z.join()); }
{ const b = B(.7); for (let i = 0; i < 20; i++) kos(() => [1.0, 60], b, 60); T('yanlış düşük kayıt zamanla düzelir', b.v > .9, b.v); }
// Tempo
const tempo = (f, sn, isi = () => 0) => { const Q = new Tempo(), iz = []; let t = 0, b = 1; while (t < sn) { const [fps, is] = f(t, b); const dt = 1 / fps; t += dt; const y = Q.kare(dt, 60, is, isi(t)); if (y !== b) { iz.push([y, Math.round(t)]); b = y; } } return iz; };
iz = tempo((t, b) => b === 2 ? [30, 14] : t < 40 ? [57, 3] : [27, 19], 200); T('27 kareye düşen telefon 10 sn içinde eşit 30a geçer', iz[0]?.[0] === 2 && iz[0][1] <= 55, JSON.stringify(iz)); T('iş yükü hâlâ ağırken 60 denenmez', iz.length === 1, JSON.stringify(iz));
T('55-60 giden telefona dokunulmaz', tempo(() => [55, 9], 600).length === 0); T('kısa düşüş (6 sn) sayılmaz', tempo(t => t > 50 && t < 56 ? [25, 20] : [59, 7], 200).length === 0);
iz = tempo((t, b) => b === 2 ? [30, 5] : t < 60 ? [25, 25] : [58, 6], 300); T('rahatlayınca 60a döner ve kalır', iz.at(-1)[0] === 1 && iz.at(-1)[1] < 160, JSON.stringify(iz));
iz = tempo((t, b) => b === 2 ? [30, 5] : [25, 25], 900); const ar = iz.filter(a => a[0] === 1).map(a => a[1]).map((v, i, L) => i ? v - L[i - 1] : 0).slice(1); T('tutmayan deneme gitgide seyrekleşir', ar.length >= 1 && ar.every((v, i, L) => !i || v > L[i - 1]), JSON.stringify(iz)); T('ısınırken 60 denenmez', tempo((t, b) => b === 2 ? [30, 5] : [25, 25], 400, () => 1).length === 1);
{ const Q = new Tempo(); let b = 1; for (let i = 0; i < 4000; i++) b = Q.kare(1 / 20, 30, 30, 1); T('30/45 seçen oyuncunun hızı yarılanmaz', b === 1); }
// kare aralığı eşitliği: 60 Hz ekranda 30
{ const K = new KareSinir(), L = []; let s = 0; for (let i = 0; i < 1200; i++) { const now = i * 16.667 + (rs() - .5) * 2; if (K.gec(now, 30, 60)) { L.push(now - s); s = now; } } L.splice(0, 3); T('60 Hz ekranda 30 kare eşit aralıklı', L.every(d => d > 30 && d < 37), Math.min(...L) + '-' + Math.max(...L)); }
T('lobi: dokunurken 60, duran sahnede 30, örtülüyken 4', lobiHizi(60, .3, false) === 60 && lobiHizi(60, 5, false) === 30 && lobiHizi(60, 5, true) === 4 && lobiHizi(60, .1, true) === 30);
console.log(gec + '/' + top);
