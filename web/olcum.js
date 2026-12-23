// SON CEPHE – telefondaki gerçek akıcılık ölçümü: maçta kare hızı ve kare işi toplanır, oyunun kendi sunucusuna gönderilir (/saglik → telefon). Ad, kimlik ya da konum gönderilmez.
export function olcumKur(C) { // C: yolla(o), bilgi() → { d, oto, cizim, ucgen, olcek, hedef }, kasti(o): elle seçilmiş ağır düzeyde uzun kasma
  const N = 4000, ara = new Float32Array(N), is = new Float32Array(N); let n = 0, t0 = 0, son = 0, ilk = 0, kotu = 0, dedi = false; const D = { son: null }; let eT = 0, eN = 0; const mc = typeof MessageChannel === 'function' ? new MessageChannel() : null; if (mc) mc.port1.onmessage = e => { eT += performance.now() - e.data; eN++; }; // ekr: kare işi bittikten sonra tarayıcının ekranı hazırlaması için geçen süre (her 8 karede bir ölçülür)
  const yuzde = (a, k, o) => { const L = a.slice(0, k).sort(); return L[Math.min(k - 1, Math.floor(k * o))]; };
  function kapat() { const k = n, sn = (son - t0) / 1000; n = 0; t0 = 0; if (k < 120 || sn < 8) return; let ta = 0, ti = 0, uz = 0; for (let i = 0; i < k; i++) { ta += ara[i]; ti += is[i]; if (ara[i] > 100) uz++; }
    const y = v => +v.toFixed(1), B = C.bilgi(), o = { fps: y(1000 * k / ta), dus: y(1000 / yuzde(ara, k, .99)), p95: y(yuzde(ara, k, .95)), is: y(ti / k), is95: y(yuzde(is, k, .95)), takilma: uz, sn: Math.round(sn), ekr: eN ? y(eT / eN) : undefined, ...B }; eT = eN = 0; D.son = o; C.yolla(o);
    if (!B.oto && B.d >= 3 && o.fps < B.hedef * .7) kotu += sn; else kotu = Math.max(0, kotu - sn); if (kotu > 50 && !dedi) { dedi = true; C.kasti(o); } }
  return { ...D, get son() { return D.son; },
    // now: karenin başladığı an, isMs: karenin işlemci süresi; oyunda: maç ekranı açık ve yüklenmiş
    kare(now, isMs, oyunda) { if (!oyunda || document.hidden) { if (n) kapat(); ilk = 0; return; } if (!ilk) { ilk = now; son = now; return; } const f = now - son; son = now; if (now - ilk < 6000 || f > 1500) return; if (!n) t0 = now; ara[n] = f; is[n] = isMs; if (mc && n % 8 === 0) mc.port2.postMessage(performance.now()); if (++n === N || now - t0 > 40000) kapat(); },
    bitir: kapat };
}
