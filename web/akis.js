// SON CEPHE – uzaktaki büyük yapıların doku akışı (yalnız KTX2 dokulu paketlerde: kendi sunucumuz, APK, IPA, Windows).
// Haritanın öbür ucundaki binanın 2048'lik dokusu ekran kartında durmaz: 512'lik alt düzeyleri kalır (o uzaklıkta zaten onlar çizilir).
// Yaklaşınca tam doku yerel depodan eşzamansız okunur, çözme işçide yapılır; aynı anda tek model, görüntü hiç boş kalmaz.
export const AZ = 512;
export class DokuAkis {
  // C: ASSETS, oku(ad) → taze model (belleğe eklenmez), uzak: bundan ötede küçülür, yakin: bundan yakında tam doku
  constructor(C) { this.C = C; this.is = null; this.D = new Map(); this.say = { kucul: 0, buyu: 0, hata: 0 }; this.acik = true; this.sik = 1; }
  dokular(A) { if (A._ak) return A._ak; const L = []; A.scene.traverse(o => { for (const m of o.isMesh ? [].concat(o.material) : []) for (const k in m) { const t = m[k]; if (t?.isCompressedTexture && t.userData.az && !L.some(e => e.t === t)) L.push({ t, k, ad: m.name }); } }); return A._ak = L; }
  sifirla() { this.D.clear(); this.no = (this.no || 0) + 1; }
  // yak: [[ad, uzaklık], …] · saniyede bir çağrılır
  guncelle(dt, yak, uzak) { if (!this.acik) { for (const [ad] of yak) if (this.D.get(ad)?.az) this.buyut(ad); return; }
    uzak *= this.sik; for (const [ad, d] of yak) { const A = this.C.ASSETS[ad]; if (!A) continue; let e = this.D.get(ad); if (!e) this.D.set(ad, e = { az: false, t: 0 });
      if (!e.az) { if (d > uzak + 45) { if ((e.t += dt) > 8 && this.is !== ad && this.dokular(A).length) { this.kucult(A, e); return; } } else e.t = 0; } // kare başına en çok bir model
      else if (d < uzak + 15) this.buyut(ad); } }
  yaz(t, mips) { t.mipmaps = mips; t.image = { width: mips[0].width, height: mips[0].height }; t.dispose(); t.needsUpdate = true; t.onUpdate = () => { t.onUpdate = null; t.mipmaps = []; }; this.C.renderer.initTexture(t); }
  kucult(A, e) { for (const { t } of this.dokular(A)) this.yaz(t, t.userData.az); e.az = true; e.t = 0; this.say.kucul++; }
  async buyut(ad) { if (this.is) return; const A = this.C.ASSETS[ad], e = this.D.get(ad), no = this.no; if (!A || !e || e.bekle > performance.now()) return; this.is = ad;
    try { const Y = await this.C.oku(ad), M = {}; Y.scene.traverse(o => { for (const m of o.isMesh ? [].concat(o.material) : []) M[m.name] ??= m; }); if (no === this.no && this.C.ASSETS[ad] === A) { for (const q of this.dokular(A)) { const y = M[q.ad]?.[q.k]; if (y?.mipmaps?.length) { this.yaz(q.t, this.C.kirp ? this.C.kirp(y, q.k, ad) : y.mipmaps); y.mipmaps = []; await new Promise(r => setTimeout(r, 30)); if (no !== this.no) break; } } e.az = false; e.t = 0; this.say.buyu++; } }
    catch { e.bekle = performance.now() + 15000; this.say.hata++; } finally { this.is = null; } }
}
