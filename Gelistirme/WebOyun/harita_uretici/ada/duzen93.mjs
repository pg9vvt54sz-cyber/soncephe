// Pişen haritaya uygula. Aynı konumlar çizim, fizik ve sunucuda kullanılır.
export function duzen93(J, A) {
  J.CIT = [];
  for (const a of J.ARAC) if (a[0] === 'ZirhliArac') a[0] = 'Uaz';
  J.PROP = J.PROP.filter(([, x, z]) => A.kopruY(x, z) < -90);
  for (const p of J.PROP) {
    const ad = J.PROPAD[p[0]];
    // İstiflenmiş yükler ve su yapıları kendi desteklerinde kalır.
    if (['Gemi', 'Konteyner', 'Iskele', 'Kayik'].includes(ad)) continue;
    const y = A.al(p[1], p[2]);
    if (p[4] > y + .04) p[4] = Math.floor(y * 100) / 100;
  }
  for (const k of A.KOP) {
    // Bariyerleri yolun iki kenarına şaşırtmalı yerleştir, orta şerit açık kalsın.
    for (const yan of [-1, 1]) {
      const t = k.L * (.5 + yan * .17), s = yan * 3.15;
      const x = k.ax + k.ux * t - k.uz * s, z = k.az + k.uz * t + k.ux * s;
      J.PROP.push([J.PROPAD.indexOf('Bariyer'), x, z, Math.atan2(-k.uz, k.ux) + Math.PI / 2, A.kopruY(x, z)]);
    }
  }
}
