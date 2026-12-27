// SON CEPHE – silah tepmesi (sürüm 55). Her atış nişanı yukarı ve yana iter; oyuncu ekranı aşağı çekerek karşı koyar, ateş kesilince
// karşılanmayan kısım yumuşakça geri iner. Mermi her zaman nişangâhın gösterdiği yere gider: tepme yalnız bakışı oynatır, gizli sapma yoktur.
// Sıra: [dikey °/atış, yatay °/atış, silahın elde geri itmesi (1 = M416), sürüklenme yönü (+ sağ), ilk atış çarpanı]
export const TEPME = {
  M416: [.60, .20, 1, .10, 1.0], M16: [.66, .24, 1.05, -.08, 1.05], AUG: [.54, .17, .95, .06, 1.0], M249: [.50, .30, 1.1, -.12, 1.25],
  AKM: [.95, .36, 1.4, .22, 1.15], Groza: [.84, .31, 1.3, -.18, 1.1],
  Uzi: [.38, .20, .75, .08, .9], UMP: [.52, .15, .85, .05, 1.0], M1911: [1.25, .35, 1.1, 0, 1.0],
  Kar98: [3.0, .55, 2.2, .1, 1], M24: [2.8, .50, 2.1, -.1, 1], AWM: [3.6, .60, 2.5, .1, 1], R870: [3.2, .70, 2.3, 0, 1], Fuzeatar: [2.4, .3, 2, 0, 1] };
const BOS = [.6, .2, 1, 0, 1], RAD = Math.PI / 180, sin = Math.sin;
export const itme = ad => (TEPME[ad] || BOS)[2];
// durum: bp/by uygulanmayı bekleyen itme, n serideki atış, t son atıştan beri, son en son yazılan dikey bakış, roll ekran yatması, geri 3. şahıs kamerasının itilmesi
export function tepmeKur() {
  const s = { bp: 0, by: 0, yk: 0, n: 0, t: 9, son: null, roll: 0, rv: 0, geri: 0, faz: 0 };
  // ek: kabza/kompansatör/dipçik çarpanı · nisan: nişan alınmış · zoom: dürbün büyütmesi · durus: 0 ayakta 1 çömelik 2 yatar
  s.atis = (ad, { ek = 1, nisan = false, zoom = 1, durus = 0, arac = false } = {}) => {
    const T = TEPME[ad] || BOS; if (s.t > .4) { s.n = 0; s.faz = Math.random() * 6.28; }
    const n = s.n++, dik = n === 0 ? T[4] : n < 6 ? .92 + n * .05 : n < 12 ? 1.12 : 1.04, yan = n < 4 ? .45 : n < 10 ? 1 : 1.35; // seri uzadıkça yukarı itme azalır, sağa sola savrulma artar
    const c = ek * (nisan ? 1.20 / (1 + Math.max(0, zoom - 1) * .055) : 1.24) * (durus === 2 ? .55 : durus === 1 ? .78 : 1) * (arac ? 1.25 : 1) * RAD;
    s.bp += T[0] * dik * c * (.93 + Math.random() * .14); s.by -= (T[1] * yan * (sin(n * .62 + s.faz) * .75 + (Math.random() - .5) * .9) + T[3] * yan * .5) * c;
    s.rv += (Math.random() < .5 ? -1 : 1) * Math.min(.34, .13 * T[2]) * (nisan ? .55 : 1); s.geri = Math.min(.16, s.geri + .035 * T[2]); s.t = 0; };
  s.sifirla = () => { s.bp = s.by = s.yk = s.roll = s.rv = s.geri = 0; s.n = 0; s.t = 9; s.son = null; };
  // her karede, bakış girdisinden sonra. p.pitch yukarı artar; p.kick geri inecek tepme
  s.kare = (dt, p, basili) => {
    s.t += dt; if (s.son != null && p.kick > 0) { const d = p.pitch - s.son; if (d < 0) p.kick = Math.max(0, p.kick + d); } // aşağı çekerek karşılanan kısım sonra bir daha inmez
    if (s.bp || s.by) { const k = 1 - Math.exp(-dt * 24), a = s.bp * k, b = s.by * k, e = p.pitch; p.pitch = Math.min(1, e + a); p.kick += p.pitch - e; p.yaw += b; s.yk += b; s.bp -= a; s.by -= b; if (s.bp < 1e-5) s.bp = 0; if (Math.abs(s.by) < 1e-5) s.by = 0; }
    if (!basili && s.t > .07) { const k = 1 - Math.exp(-dt * 6); if (p.kick > 0) { const r = Math.min(p.kick, p.kick * k + dt * .01); p.pitch -= r; p.kick -= r; } if (s.yk) { const r = s.yk * k; p.yaw -= r * .5; s.yk -= r; if (Math.abs(s.yk) < 1e-5) s.yk = 0; } }
    s.son = p.pitch;
    if (s.roll || s.rv) { const n = Math.min(4, Math.ceil(dt / .012)), d = dt / Math.max(1, n); for (let i = 0; i < n; i++) { s.rv += (-s.roll * 460 - s.rv * 27) * d; s.roll += s.rv * d; } if (Math.abs(s.roll) < 1e-5 && Math.abs(s.rv) < 1e-3) s.roll = s.rv = 0; }
    s.geri *= Math.exp(-dt * 14); if (s.geri < .001) s.geri = 0; };
  return s; }
