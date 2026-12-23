W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
def yama(f,L):
    s=open(W+f).read()
    for a,b in L:
        assert s.count(a)==1,(f,s.count(a),a[:90]); s=s.replace(a,b)
    open(W+f,'w').write(s)
s=open(W+'duzey.js').read().rstrip('\n')+"""
// Ekranın yenileme hızı, oyun sürerken sürekli ölçülür (yüklenirken bir kez ölçmek 90/120 Hz ekranı 60 sanıyordu). Kare isteği ekran adımlarına oturur; yavaş karelerde aralık iki, üç adım olur,
// bu yüzden pencerenin en kısa çeyreğine bakılır. Yükselme hemen, düşme ancak uzun süre (≈12 pencere) hep düşükse kabul edilir. En az 60 sayılır.
const HZLER = [60, 72, 75, 90, 100, 120, 144, 165, 180, 240, 360];
export class HzOlcer { constructor() { this.hz = 60; this.o = 0; this.d = []; this.son = []; }
  kare(now) { const f = now - this.o; this.o = now; if (!(f > .5 && f < 200)) return false; this.d.push(f); if (this.d.length < 60) return false; const L = this.d.sort((a, b) => a - b).slice(3, 18), ort = L.reduce((a, b) => a + b, 0) / L.length; this.d = [];
    const ham = 1000 / ort, yak = HZLER.reduce((a, b) => Math.abs(b - ham) < Math.abs(a - ham) ? b : a), h = ham < 66 ? 60 : Math.abs(yak - ham) < ham * .06 ? yak : Math.round(ham); this.son.push(h); if (this.son.length > 12) this.son.shift();
    const y = h > this.hz ? (this.son.length > 1 && this.son[this.son.length - 2] >= h * .94 ? h : this.hz) : this.son.length === 12 ? Math.max(...this.son) : this.hz; if (y === this.hz) return false; this.hz = y; return true; } }
"""
open(W+'duzey.js','w').write(s)
yama('game.js',[
 ("cihazBilgi, Otomatik, KareSinir }","cihazBilgi, Otomatik, KareSinir, HzOlcer }"),
 ("let lastFrame = 0; const KSINIR = new KareSinir();","let lastFrame = 0; const KSINIR = new KareSinir(), HZ = new HzOlcer();"),
 ("  requestAnimationFrame(frame);\n  const cap","  requestAnimationFrame(frame); if (HZ.kare(now)) displayHz = HZ.hz;\n  const cap"),
 ("""// en az 60 Hz kabul edilir (yükleme sırasında ölçüm düşük çıkabilir); 90/120 Hz ekranlar ölçülerek açılır
function measureHz() { let n = 0, t0 = 0; const f = t => { if (!t0) t0 = t; if (++n < 90) requestAnimationFrame(f); else { const hz = 1000 * 89 / (t - t0); displayHz = Math.max(displayHz, hz > 105 ? 120 : hz > 80 ? 90 : 60); } }; requestAnimationFrame(f); }
measureHz();
""","""// en az 60 Hz kabul edilir; gerçek değer oyun döngüsünde sürekli ölçülür (duzey.js HzOlcer)
"""),
 ("(yalnız ekranın desteklediği seçenekler açık · ekran ~${displayHz} Hz)","(${window.SC_VSYNC === false ? 'VSync kapalı: bütün seçenekler açık' : `yalnız ekranın desteklediği seçenekler açık · ekran ~${displayHz} Hz`})"),
 ("90 ve 120, ancak ekran bu hızda yenileniyorsa açılır.</small>`","90 ve 120, ancak ekran bu hızda yenileniyorsa açılır.${displayHz < 85 ? ' Ekranın 90/120 Hz ise telefonun ekran ayarlarından yüksek yenileme hızını aç; seçenek birkaç saniyede kendiliğinden açılır.' : ''}</small>`"),
 # ölü "Görüş açısı (FOV)" kaydırıcısı: hiçbir yerde okunmuyor, değeri NaN° görünüyordu (çalışanlar Grafik'te: 3. / 1. şahıs)
 ("${SLD('fov', 'Görüş açısı (FOV)', 60, 95, 1, v => Math.round(v) + '°')}",""),
 ("'mikDuzey', 'sesDuzey', 'btnScale', 'btnAlpha', 'joySize'].includes(k)","'mikDuzey', 'sesDuzey', 'btnScale', 'btnAlpha', 'joySize', 'fareHiz'].includes(k)"),
])
yama('pencere.js',[("  const al = q => { if (q) { S = q;","  const al = q => { if (q) { S = q; if (typeof S.vsyncSimdi === 'boolean') window.SC_VSYNC = S.vsyncSimdi;")])
