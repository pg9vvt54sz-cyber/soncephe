// node testler/kare-hizi.mjs
import assert from 'node:assert/strict';

for (const yol of ['web', 'Gelistirme/WebOyun']) {
  const { KareSinir, FPS } = await import('../' + yol + '/duzey.js');
  assert.deepEqual(FPS, [30, 45, 60, 90, 120]);
  for (const hz of [60, 90, 120, 144]) {
    const sinir = new KareSinir();
    let t = 5000;
    for (const cap of FPS.filter(f => f <= hz)) {
      let n = 0, son = -1;
      for (let i = 0; i < hz * 10; i++) {
        const now = t + i * 1000 / hz;
        if (!sinir.gec(now, cap, hz)) continue;
        if (son >= 0) {
          assert(i - son >= Math.floor(hz / cap) && i - son <= Math.ceil(hz / cap), [cap,hz,i,son].join('/'));
        }
        n++; son = i;
      }
      assert.equal(n, cap * 10);
      t += 10000;
      // Askıdan dönüşte iki kare üst üste çizilmemeli.
      t += 1750;
      assert(sinir.gec(t, cap, hz));
      if (cap * 2 <= hz) assert(!sinir.gec(t + 1000 / hz, cap, hz));
      t += 100;
    }
  }
  console.log(yol, '30/45/60/90/120 FPS zamanlama testi geçti');
}
