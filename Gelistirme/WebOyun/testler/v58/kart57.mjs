// Ekran kartı beklemesi 'işlemci süresi' görünen telefon: node kart57.mjs [site]
import { pathToFileURL } from 'url'; const D = process.argv[2] || '/tmp/claude-0/s/063057783081/scratchpad/web/site', { Kalite, Tempo, oranSiniri } = await import(pathToFileURL(D + '/kalite.js')); let ok = 0, n = 0; const K = (a, v, e) => { n++; ok += !!v; console.log(v ? 'GEÇTİ' : '**KALDI', a, JSON.stringify(e)); };
// gpu(pr): kartın süresi, cpu: gerçek işlemci süresi; bekle: kart beklemesi işlemci süresine yazılıyor mu
function sim({ lv = 1, pr = 1.3, hedef = 30, gpu, cpu, bekle = true, sn = 120, hz = 60 }) { let o = pr, B = { olcek: 1 }; const T = new Tempo(), uyg = () => { o = Math.max(pr * B.olcek, Math.min(pr, oranSiniri(lv, true, T.hal === 2, !!B.derin))); }, k = new Kalite(b => { B = b; uyg(); }, () => {}); let t = 0, L = [], son = 0, enAlt = 9, blur = 0, ust = 0, net = 0, o0 = 9;
  while (t < sn) { const g = gpu(o, t), h0 = T.hal, h = hedef / T.b, f = Math.max(g, cpu), a = 1000 / hz, dt = Math.max(1000 / h, Math.ceil(f / a - .01) * a) / 1000, is = bekle && g > cpu ? Math.max(cpu, g * .55 + cpu * .4) : cpu; T.kare(dt, hedef, is, 0, k.sonda); if (T.hal !== h0) { k.yari(); uyg(); } if (T.b === 1) k.kare(dt, hedef, is); t += dt; if (t > sn - 30) L.push(dt); enAlt = Math.min(enAlt, o); if (o < pr * .8) blur += dt; if (t > 60) { if (o > o0) ust++; if (o >= 1) net += dt; } o0 = o; }
  return { fps: +(L.length / L.reduce((a, b) => a + b, 0)).toFixed(1), oran: +o.toFixed(2), enAlt: +enAlt.toFixed(2), bulanikSn: +blur.toFixed(0), kartli: k.kartli, ust, netSn: +net.toFixed(0) }; }
const kart = (ms, sabit = .25) => pr => ms * (sabit + (1 - sabit) * pr * pr);
let r = sim({ gpu: kart(72), cpu: 20 }); K('PowerVR gibi (oran 1de 72 ms): sınırın kart olduğunu bulur, en alta iner', r.kartli && r.oran === .75 && r.fps >= 19, r);
r = sim({ gpu: kart(40), cpu: 18 }); K('biraz yetişemeyen: 30 karede oturur', r.fps >= 28.5, r);
r = sim({ gpu: kart(8), cpu: 62, bekle: false }); K('gerçek işlemci sınırı: dener, geri döner, tam netlik', !r.kartli && r.oran === 1.3 && r.bulanikSn < 9, r);
r = sim({ gpu: kart(8), cpu: 62, bekle: false, sn: 900 }); K('  15 dakikada en çok üç kısa deneme', r.oran === 1.3 && r.bulanikSn < 14, r);
r = sim({ gpu: kart(12), cpu: 9, bekle: false }); K('rahat telefon hiç kısılmaz', r.enAlt === 1.3 && r.fps > 29, r);
r = sim({ gpu: kart(17.7), cpu: 6, bekle: false, hedef: 60, sn: 200 }); K('iPhone Akıcı 60 (oran 1de 17,7 ms): 60a çıkar', r.fps >= 50, r);
r = sim({ gpu: kart(33), cpu: 9, bekle: false, hedef: 60, sn: 200 }); K('60a hiç yetişemeyen: eşit 30 ve net', r.fps >= 28 && r.fps <= 31 && r.oran >= 1, r);
// maçın ilk 40 saniyesi ağır (herkes bir arada, kaynaklar yükleniyor) → en alt basamağa iner; sonrası gerçek iPhone gibi 50-57 kare
const bas = f => (p, t) => t < 40 ? 27 * (.6 + .4 * p * p) : f(p), hz = 1000, ip = { cpu: 6, bekle: false, hedef: 60, hz, sn: 420 };
r = sim({ ...ip, gpu: bas(p => 17.6 + .6 * p * p) }); K('iPhone: çözünürlük bedava → net görüntüye döner, hız aynı', r.oran >= 1 && r.fps >= 52, r);
r = sim({ ...ip, gpu: bas(p => 11 + 12.5 * p * p) }); K('iPhone: çözünürlük bedava değil → hızlı görüntüde kalır', r.oran === .75 && r.fps >= 52, r);
r = sim({ ...ip, sn: 1200, gpu: bas(p => 11 + 12.5 * p * p) }); K('  20 dakikada denemeler kısa ve seyrek', r.ust > 0 && r.ust <= 6 && r.netSn <= 45, r);
r = sim({ lv: 3, pr: 1.9, gpu: kart(40), cpu: 20 }); K('HD: sınır 1,3ün altına inmez', r.enAlt >= 1.3 - 1e-9, r); console.log(ok + '/' + n); process.exit(ok < n ? 1 : 0);
