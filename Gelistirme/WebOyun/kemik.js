// SON CEPHE – ölü kemik temizliği: dışa aktarımdan kalan ve hiç oynamayan "neutral_bone" kemiğine bağlı kalmış noktalar,
// karakter yatınca geride kalıp sırttan diken gibi çıkıyordu. Payları aynı noktanın öteki kemiklerine dağıtılır; model dosyası değişmez.
const OLU = /^neutral_bone/;
export function oluKemik(sahne) { let top = 0; const bit = new Set();
  sahne?.traverse?.(o => { if (!o.isSkinnedMesh || bit.has(o.geometry)) return; bit.add(o.geometry);
    const olu = o.skeleton.bones.map(b => OLU.test(b.name)); if (!olu.includes(true)) return;
    const si = o.geometry.attributes.skinIndex, sw = o.geometry.attributes.skinWeight; let n = 0;
    for (let i = 0; i < si.count; i++) { const w = [0, 1, 2, 3].map(k => sw.getComponent(i, k)), d = w.map((a, k) => a > 0 && olu[si.getComponent(i, k)]); if (!d.includes(true)) continue;
      const kalan = w.reduce((a, b, k) => a + (d[k] ? 0 : b), 0); if (kalan < .01) continue; // yalnız ölü kemiğe bağlı nokta: dağıtacak yer yok, olduğu gibi kalır
      for (let k = 0; k < 4; k++) sw.setComponent(i, k, d[k] ? 0 : w[k] / kalan); n++; }
    if (n) { sw.needsUpdate = true; top += n; } });
  return top; }
