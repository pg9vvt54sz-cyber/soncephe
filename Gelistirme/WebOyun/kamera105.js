// SON CEPHE – (105) Ali'nin üçüncü şahıs kamerası. Eski kameradan (updateCamera'nın 3. şahıs bölümü) bağımsızdır; three.js bilmez, yalnız sayı üretir, tek başına denenebilir.
// Yörünge açısı, omuz kaydırma, engelde yaklaşıp açılınca uzaklaşma hh-hang/three-player-controller 0.6.3 CameraSystem'den uyarlandı (MIT, © 2026 屈航; tam metin
// hareketMotoru.js sonunda). Farkı: kaynakta kare başına sabit oranlı yumuşatma ve tek ışın vardır; burada dönüş hiç yumuşatılmaz, uzaklaşma saniyeye bağlıdır,
// çarpışma kameranın kendi genişliğiyle ölçülür, omuz da ayrıca denetlenir.
export const KAMERA = Object.freeze({
  uzak: 3.6, omuz: .56, ust: .3,      // m: arkaya, yana, yukarı  (121) 2.85 idi: 1,80 m karakter ekranda PUBG Mobile'daki kadar yer kaplar
  goz: 1.66, gozComel: 1.18, gozSurun: .66, gozYat: .7, tabanY: 1.15, // m: dönülen noktanın yüksekliği (ayakta, çömelik, yerde sürünürken, yaralı/ölü), başın üstü boş mu diye bakılan başlangıç
  asagi: -1.15, yukari: 1,             // rad: dikey sınır (-66° / +57°)
  dikey: .85,                          // dikey hassasiyetin yataya oranı
  yakinAsagi: .25,                     // aşağı bakarken kamera bu oranda yaklaşır
  kure: .18,                           // m: kameranın çevresinde boş kalan küre (yakın düzlemin köşesi .15-.18 uzakta)
  pay: .2, enX: .17, enY: .13,         // m: yüzeye bırakılan boşluk, yakın düzlemin yarı eni ve boyu
  tavanEn: 3.4, tavanPay: .26, tavanOda: .3, tavanEgim: .32, tavanHiz: 12, // (158) kapalı yer: tavan bu kadar yukarıya kadar aranır (m), kamera tavandan en az bu kadar aşağıda (m), omuz noktasının üstünde bırakılan boşluk (m), yörüngenin yatıklaşma sınırı (rad), geçiş (1/sn)
  katHiz: 26,                          // 1/sn: döşemenin öbür yanına kayma
  acil: 9, yanAcil: 11,                // 1/sn: engel kalkınca uzaklaşma, omuza geri açılma
  omuzHiz: 12, gozHiz: 11, havaHiz: 5, // 1/sn: omuz değişimi, yatma/kalkma, paraşüte geçiş
  donus: 15, donusEn: 2.2,             // serbest bakış bırakılınca: 1/sn ve en az rad/sn
  gizle: .4, goster: .5,               // m: kamera gövdenin içine girince gövde çizilmez
});
const K = KAMERA, sar = a => Math.atan2(Math.sin(a), Math.cos(a)), sin = (v, a, b) => v < a ? a : v > b ? b : v, yum = (h, dt) => 1 - Math.exp(-h * dt);

// D: { isin(o, d, en) → ilk engelin uzaklığı, kat?(a, b) → a'dan b'ye giderken kesilen döşemeye kadar oran (0-1), katYer?(a, b, h) → yolu döşeme ya da kiriş kesiyorsa b'yi açığa çıkaran düşey kayma (h: şimdiki) ya da null, zemin(x, z, y) → altındaki yer, it?(p, r) → p'yi duvardan ve siper toprağından r kadar açığa iter }
export function kamera105(D) {
  const O = { x: 0, y: 0, z: 0 }, Y = { x: 0, y: 0, z: 0 }, A = { x: 0, y: 0, z: 0 }, B = { x: 0, y: 0, z: 0 }, C = { x: 0, y: 0, z: 0 };
  const S = { poz: { x: 0, y: 0, z: 0 }, bas: { x: 0, y: 0, z: 0 } /* dönülen nokta (baş) */, yaw: 0, pitch: 0, asil: { x: 0, y: 0, z: 0 }, gizli: false, d: K.uzak, serbest: false, gy: 0, gp: 0, tut: false };
  let om = null, goz = null, hava = 0; const s1 = { k: 1, y: 1, h: 0, a: -1, t: 0, e: 0 }, s0 = { k: 1, y: 1, h: 0, a: -1, t: 0, e: 0 }; // a: tavanın ağırlığı (-1: daha ölçülmedi), t: tavanın altındaki sınır yükseklik, e: yörüngenin yatıklaşması
  S.sifirla = () => { om = goz = null; hava = 0; s1.k = s1.y = s0.k = s0.y = 1; s1.h = s0.h = 0; s1.a = s0.a = -1; s1.e = s0.e = 0; S.tut = S.serbest = false; S.gy = S.gp = 0; S.gizli = false; };
  // ---- girdi: her dokunuş aynı anda ve tam uygulanır (piksel başına açı; kare hızıyla ilgisi yoktur)
  S.bak = (p, yaw, pitch) => { p.yaw += yaw; p.pitch = sin(p.pitch + pitch * K.dikey, K.asagi, K.yukari); };
  S.serbestBak = (yaw, pitch, egim) => { S.gy += yaw; S.gp = sin(egim + S.gp + pitch * K.dikey, K.asagi, K.yukari) - egim; };
  S.birak = () => { S.tut = false; S.gy = sar(S.gy); }; // kısa yoldan döner

  const isin = (o, dx, dy, dz, en) => { Y.x = dx; Y.y = dy; Y.z = dz; return D.isin(o, Y, en); };
  // açıya göre yer. s: engel durumunun hafızası (k: arkaya açıklık oranı, y: omuza açıklık oranı)
  function yerles(yaw, pitch, g, s, dt, c) {
    const sy = Math.sin(yaw), cy = Math.cos(yaw), sp = Math.sin(pitch), cp = Math.cos(pitch), rx = cy, rz = -sy, ux = sy * sp, uy = cp, uz = cy * sp; let fx = -sy * cp, fy = sp, fz = -cy * cp;
    // baş üstü: alçak tavanda dönülen nokta iner
    A.x = g.x; A.z = g.z; A.y = g.y + goz; const tb = g.taban || K.tabanY; /* (129) taban: pencerede pervazın üstünden ölçülür */ O.x = g.x; O.z = g.z; O.y = g.y + Math.min(tb, goz); let ye = Infinity, ilk = false; { const t = isin(O, 0, 1, 0, K.tavanEn); A.y = Math.min(A.y, O.y + Math.max(0, t - K.pay));
      // (158) kapalı yer (çadır, tünel, sığınak, kemer, kat, çatı arası): üstte tavan varsa kamera onun altında kalır; dışarıdan çatının üstünü ya da göğü göstermez
      const v = t < K.tavanEn && !hava; ilk = s.a < 0; if (s.a < 0) s.a = v ? 1 : 0; else s.a += ((v ? 1 : 0) - s.a) * yum(K.tavanHiz, dt); if (v) { s.t = Math.max(O.y + t - K.tavanPay, A.y); if (s.a > .98) s.a = 1; } else if (s.a < .02) s.a = 0; if (s.a) ye = s.t + (1 - s.a) * 2.2; }
    // omuz
    const gec = 1 - .6 * g.gec, yan = K.omuz * om * gec * (1 - hava), ust = (K.ust + .28 * sin((-pitch - .2) / .6, 0, 1) * (1 - g.gec)) * (1 - hava) + hava * 1.15, bx = rx * yan, by = Math.min(ust, Math.max(0, ye - A.y - K.tavanOda)), bz = rz * yan, bl = Math.hypot(bx, by, bz);
    let b = 1; if (bl > .01) { const t = isin(A, bx / bl, by / bl, bz / bl, bl + K.pay); b = Math.max(0, Math.min(1, (t - K.pay) / bl)); if (D.kat) { C.x = A.x + bx * b; C.y = A.y + by * b; C.z = A.z + bz * b; b *= D.kat(A, C); } } s.y = b < s.y ? b : s.y + (b - s.y) * yum(K.yanAcil, dt); if (b - s.y < .002) s.y = b;
    B.x = A.x + bx * s.y; B.y = A.y + by * s.y; B.z = A.z + bz * s.y; D.it?.(B, K.kure);
    // arka: ortadan ve yakın düzlemin dört köşesinden
    const uzak = (K.uzak * g.uzak * (1 - K.yakinAsagi * sin((-pitch - .2) / .6, 0, 1) * (1 - g.gec)) - g.geri) * (1 - .72 * Math.min(1, g.gec / .6)) * (1 - hava) + hava * g.havaUzak;
    // alçak tavanda yörünge yatıklaşır (bakış açısı değişmez): kamera karaktere yapışmadan tavanın altında kalır
    let sinr = Infinity; { const a = ye < Infinity && pitch < 0 ? sin(-pitch - Math.asin(sin((ye - B.y) / Math.max(.1, uzak), 0, 1)), 0, K.tavanEgim) : 0; s.e = ilk ? a : s.e + (a - s.e) * yum(K.tavanHiz, dt); if (s.e < .002) s.e = 0; if (ye < Infinity && pitch + a < 0) sinr = Math.max(0, ye - B.y) / Math.sin(-pitch - a); /* uzaklık sınırı varılacak yörüngeye göredir: geçerken kamera ileri geri atlamaz */ if (s.e) { const p = pitch + s.e, c1 = Math.cos(p); fx = -sy * c1; fy = Math.sin(p); fz = -cy * c1; } }
    let t = isin(B, -fx, -fy, -fz, uzak + K.pay); t = Math.min(t, sinr + K.pay);
    for (let i = 0; i < 4; i++) { const a = i & 1 ? K.enX : -K.enX, e = i & 2 ? K.enY : -K.enY; const kx = rx * a + ux * e, ky = uy * e, kz = rz * a + uz * e, kl = Math.hypot(kx, ky, kz), q = Math.max(0, Math.min(1, (isin(B, kx / kl, ky / kl, kz / kl, kl + .02) - .02) / kl)); /* köşe duvarın ya da kirişin içinden başlamaz: yoksa kamera karaktere yapışır */ O.x = B.x + kx * q; O.y = B.y + ky * q; O.z = B.z + kz * q; t = Math.min(t, isin(O, -fx, -fy, -fz, uzak + K.pay)); }
    let k = Math.max(0, Math.min(uzak, t - K.pay)) / uzak; let ek = 0; const kf = h => { C.x = B.x - fx * uzak * h; C.y = B.y - fy * uzak * h; C.z = B.z - fz * uzak * h; }; if (D.kat) { kf(k); const q = D.kat(B, C); let u = null; if (k * q < .999 && D.katYer) { kf(1); u = D.katYer(A, C, s.h); if (u !== null && C.y + u > ye) u = null; } if (u === null) k *= q; else { k = 1; ek = u; } }
    s.h += (ek - s.h) * yum(ek ? K.katHiz : K.yanAcil, dt); if (Math.abs(ek - s.h) < .002) s.h = ek; const ac = h => { kf(h); const x = C.x - A.x, y = C.y + s.h * (k > 0 ? h / k : 0) - A.y, z = C.z - A.z, l = Math.hypot(x, y, z); return l < .01 || isin(A, x / l, y / l, z / l, l + .05) >= l + .05; }; if (s.h !== ek && !ac(k)) s.h = ek; /* ara yer duvarın içindeyse beklemeden geçer */
    s.k = k < s.k ? k : s.k + (k - s.k) * yum(K.acil, dt); if (k - s.k < .002) s.k = k; const d = uzak * s.k; // engelde hemen yaklaşır, açılınca yumuşak uzaklaşır
    c.x = B.x - fx * d; c.y = B.y - fy * d; c.z = B.z - fz * d; if (s.h) c.y += s.h * Math.min(1, d / Math.max(.01, uzak * k)); D.it?.(c, K.kure); const z = D.zemin(c.x, c.z, c.y) + K.pay; if (c.y < z && z <= ye) c.y = z; if (c.y > ye) c.y = ye;
    if (s === s1) { S.bas.x = A.x; S.bas.y = A.y; S.bas.z = A.z; }
    // baş ile kamera arasında duvar köşesi, kiriş kalmaz: görüş kesiliyorsa kamera kesildiği yerin önüne gelir, açılınca yumuşak geri gider
    { const x = c.x - A.x, y = c.y - A.y, z = c.z - A.z, l = Math.hypot(x, y, z); if (l > .05) { const t = isin(A, x / l, y / l, z / l, l + .05); if (t < l + .05) { const q = Math.max(0, Math.min(1, (t - K.pay) / l)); c.x = A.x + x * q; c.y = A.y + y * q; c.z = A.z + z * q; s.k *= q; s.h *= q; D.it?.(c, K.kure); return d * q; } } } return d;
  }
  // g: { x, y, z: ayak, yaw, pitch, omuz: ±1, uzak: ayar oranı, gec: nişana geçiş 0-1, geri: tepme (m), comel: çömelme miktarı 0-1 (gövdeyle birlikte, sıçramasız), surun: yerdelik 0-1 (109), yat, hava: 0/1, havaUzak, acele: (129) pencereden geçerken omuzdan ortaya hızlı geçiş 0-1 }
  S.kare = (g, dt) => { const gw = g.yat ? K.gozYat : K.goz - (K.goz - K.gozComel) * (g.comel || 0) + (K.gozSurun - (K.goz - (K.goz - K.gozComel) * (g.comel || 0))) * (g.surun || 0); goz = goz === null ? gw : goz + (gw - goz) * yum(K.gozHiz, dt); om = om === null ? g.omuz : om + (g.omuz - om) * yum(K.omuzHiz * (1 + 2.5 * (g.acele || 0)), dt); if (Math.abs(g.omuz - om) < .001) om = g.omuz; hava += (g.hava - hava) * yum(K.havaHiz, dt); if (Math.abs(g.hava - hava) < .001) hava = g.hava;
    if (!S.tut && (S.gy || S.gp)) { const u = Math.hypot(S.gy, S.gp), a = Math.min(u, Math.max(u * yum(K.donus, dt), K.donusEn * dt)), o = u - a < .002 ? 0 : 1 - a / u; S.gy *= o; S.gp *= o; }
    const sb = !!(S.gy || S.gp); if (sb && !S.serbest) { s0.k = s1.k; s0.y = s1.y; s0.h = s1.h; s0.a = s1.a; s0.t = s1.t; s0.e = s1.e; } S.serbest = sb; S.yaw = g.yaw + S.gy; S.pitch = g.pitch + S.gp;
    S.d = yerles(S.yaw, S.pitch, g, s1, dt, S.poz); if (sb) yerles(g.yaw, g.pitch, g, s0, dt, S.asil); else { S.asil.x = S.poz.x; S.asil.y = S.poz.y; S.asil.z = S.poz.z; } // asil: nişan ve mermi hep buradan
    const e = Math.hypot(S.poz.x - g.x, S.poz.z - g.z), ic = S.poz.y > g.y - .1 && S.poz.y < g.y + goz + .35; S.gizli = ic && e < (S.gizli ? K.goster : K.gizle); return S; };
  return S;
}
