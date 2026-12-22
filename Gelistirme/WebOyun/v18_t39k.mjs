import { Kalite, BASAMAK } from './kalite.js';
// cihaz modeli: kare süresi = max(ekran, işlemci, gpu*olcek^2)
function sim(ad, { cpu, gpu, hz = 60, sn = 120, hedef = 60, degis }) { let o = 1, gecis = 0; const k = new Kalite(b => { o = b.olcek; gecis++; }); let t = 0; const iz = []; let son = -1;
  while (t < sn) { const g = degis ? degis(t) : gpu; const ms = Math.max(1000 / hz, cpu, g * (0.15 + 0.85 * o * o)); k.kare(ms / 1000, hedef); t += ms / 1000; if (k.i !== son) { iz.push(Math.round(t) + 's:' + BASAMAK[k.i].olcek); son = k.i; } }
  console.log(ad.padEnd(34), 'son', BASAMAK[k.i].olcek, 'fps', k.fps.toFixed(0), 'geçiş', gecis, '|', iz.join(' ')); return [k, gecis]; }
sim('rahat cihaz', { cpu: 8, gpu: 10 }); sim('GPU sınırı 25 ms', { cpu: 8, gpu: 25 }); sim('GPU sınırı 45 ms', { cpu: 8, gpu: 45 }); sim('işlemci sınırı 30 ms', { cpu: 30, gpu: 12 });
sim('düşük güç modu 30 Hz', { cpu: 8, gpu: 10, hz: 30 }); sim('ağır bölgeden çıkış', { cpu: 8, degis: t => t > 10 && t < 40 ? 30 : 11, sn: 150 }); sim('10 dk sınırda titreme', { cpu: 8, gpu: 21, sn: 600 });
