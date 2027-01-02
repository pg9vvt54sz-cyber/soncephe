// SON CEPHE – koruma sayacı (Çanakkale): uçaktan inen ya da ikinci canıyla doğan oyuncu ilk saniyelerde yaralanmaz ve yaralayamaz. Süreyi sunucu bildirir (sunucu/yerde145.js); burası yalnız gösterir.
// Yazı, bekleme alanının geri sayım kutusunda (#geri) durur: o kutunun ekrandaki yeri ve öteki yazılarla düzeni hazırdır.
export function ateskesKur(C) { // C: el(id), msg, sahada() → maçta ve sağ mı
  const K = { son: 0, g: 0 }; let z = 0, sn = -1, uyT = -9e9;
  const gizle = () => { clearInterval(z); z = 0; sn = -1; C.el('geri').classList.remove('on'); };
  const kare = () => { const k = (K.son - performance.now()) / 1000, e = C.el('geri'); if (!C.acik()) { K.son = 0; return gizle(); } if (k <= 0) { const g = K.g; K.son = 0; gizle(); return C.msg(g ? 'Ateşkes bitti · savaş başladı!' : 'Koruman bitti', 2.4); } if (!C.sahada()) { e.classList.remove('on'); sn = -1; return; }
    const s = Math.ceil(k); if (s !== sn) { sn = s; e.innerHTML = `<b>${s}</b><span>${K.g ? 'ATEŞKES' : 'KORUMA'}</span><small>${K.g ? 'Kimse kimseyi vuramaz · silahını topla' : 'Kimse seni vuramaz, sen de vuramazsın · silahını topla'}</small>`; e.classList.add('on'); } };
  // sunucudan: s kalan saniye, g herkes için ateşkes mi (yoksa yalnız sen korunuyorsun)
  K.ver = m => { if (!(m.s > 0)) { K.son = 0; return gizle(); } K.son = performance.now() + m.s * 1000; K.g = m.g ? 1 : 0; clearInterval(z); z = setInterval(kare, 200); sn = -1; kare(); };
  // ateş ettin ama sayılmadı: r 1 karşıdaki korunuyor, 0 sen ya da herkes
  K.vur = m => { const n = performance.now(); if (n - uyT < 3000) return; uyT = n; C.msg(m.r ? 'Bu oyuncu yeni indi, birkaç saniye korunuyor' : 'Koruman sürüyor · henüz kimseyi vuramazsın', 1.8); };
  K.sifirla = () => { K.son = 0; if (z) gizle(); };
  return K; }
