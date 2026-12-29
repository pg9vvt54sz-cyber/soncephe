// SON CEPHE – RP profil süsleri ve emojiler: avatar, profil arka planı, ünvan ve baş üstü emoji. Kimlikler ve haklar sunucudakiyle aynıdır (sunucu/kademe.js: AVATAR, ARKA, UNVAN, EMOJI); seçimi sunucu da denetler.
// Resimler img/rp/ içindedir (Unity/Tools/RP1/gorsel.mjs): av_<ad>, ar_<ad>, em_<ad>.
import * as THREE from './lib/three.module.js';
export const AVATAR = { kelebek: 'Kristal Kelebek', tac: 'Rose Gold Taç', ayi: 'Pembe Ayı', kanat: 'Melek Kanadı', gul: 'Kristal Gül', kalkan: 'Kristal Kalkan', kralice: 'Pembe Kraliçe', tomurcuk: 'Pembe Tomurcuk', inci: 'İnci' };
export const ARKA = { gul: 'Gül Kristali', inci: 'İnci Beyazı', lavanta: 'Lavanta Gecesi', saray: 'Kristal Saray', kralice: 'Pembe Kraliçe', tomurcuk: 'Pembe Tomurcuk' };
export const UNVAN = { kristal: 'Kristal Kalp', kelebek: 'Kelebek Avcısı', muhafiz: 'Kraliçenin Muhafızı', kralice: 'Pembe Kraliçe', sezon1: 'Sezon 1 Savaşçısı' };
export const EMOJI = [['kalp', 'Kalp'], ['kelebek', 'Kelebek'], ['tac', 'Taç'], ['opucuk', 'Öpücük'], ['gulen', 'Gülen yüz'], ['yildiz', 'Yıldız'], ['zafer', 'Zafer'], ['ates', 'Pembe ateş'], ['selam', 'Selam'], ['tesekkur', 'Teşekkür'], ['uzgun', 'Üzgün'], ['kupa', 'Kupa']]; // sıra ağdaki numaradır
export const avResim = a => `img/rp/av_${a}.webp`, arResim = a => `img/rp/ar_${a}.webp`, emResim = i => `img/rp/em_${EMOJI[i][0]}.webp`;
const var_ = (T, a) => typeof a === 'string' && Object.hasOwn(T, a) ? a : '';
// profildeki seçim, yalnız hak varsa (başkasının profilinde sunucu zaten denetlemiştir: hk verilmez)
export const arkaGor = (p, hk) => { const a = var_(ARKA, p?.pa); return a && (!hk || hk.includes('g.' + a)) ? a : ''; }, unvanGor = (p, hk) => { const a = var_(UNVAN, p?.un); return a && (!hk || hk.includes('u.' + a)) ? a : ''; };
export const sahip = (T, on, hk) => Object.keys(T).filter(a => hk?.includes(on + '.' + a));

// ---- emoji: başın üstünde beliren küçük resim. En çok EN tane; levhalar ve dokular yeniden kullanılır, emoji yokken hiç çizilmez
const EN = 8, SURE = 2.6, _p = new THREE.Vector3(), _y = new THREE.Vector3(); // yan: lobide baş ekranın tepesindedir, resim yanında durur
export function emojiKur(scene, camera) { const T = {}, bos = [], L = []; let kendi = null, kT = 0;
  const doku = i => { if (!T[i]) { T[i] = new THREE.TextureLoader().load(emResim(i)); T[i].colorSpace = THREE.SRGBColorSpace; } return T[i]; };
  const birak = e => { e.s.removeFromParent(); e.s.visible = false; bos.push(e.s); };
  return { get say() { return L.length; },
    // r: karakterin iskeleti (Rig) · n: emoji numarası
    goster(r, n, yan = false) { const kok = r?.root, bas = r?.bones?.Head || kok; if (!kok || !EMOJI[n]) return false; const v = L.findIndex(e => e.kok === kok); if (v >= 0) birak(L.splice(v, 1)[0]); else if (L.length >= EN) birak(L.shift()); const s = bos.pop() || new THREE.Sprite(new THREE.SpriteMaterial({ transparent: true, depthWrite: false, toneMapped: false })); s.material.map = doku(n); s.material.needsUpdate = true; s.renderOrder = 9; s.name = 'Emoji'; s.scale.setScalar(.001); s.visible = true; scene.add(s); L.push({ kok, bas, s, t: 0, yan }); return true; },
    // birinci şahısta kendi başın görünmez: aynı resim ekranın altında kısa süre belirir
    ekranda(n) { if (!EMOJI[n]) return; if (!kendi) { kendi = document.createElement('img'); kendi.id = 'emBen'; kendi.alt = ''; document.body.append(kendi); } kendi.src = emResim(n); kendi.classList.remove('on'); void kendi.offsetWidth; kendi.classList.add('on'); clearTimeout(kT); kT = setTimeout(() => kendi.classList.remove('on'), SURE * 1000); },
    guncelle(dt) { for (let i = L.length - 1; i >= 0; i--) { const e = L[i]; e.t += dt; let k = e.kok; while (k.parent) k = k.parent; if (e.t >= SURE || k !== scene) { birak(e); L.splice(i, 1); continue; } e.bas.getWorldPosition(_p); const u = e.t < .28 ? 1 + 2.7 * (e.t / .28 - 1) ** 3 + 1.7 * (e.t / .28 - 1) ** 2 : e.t > SURE - .3 ? (SURE - e.t) / .3 : 1 + .05 * Math.sin(e.t * 7); const d = _p.distanceTo(camera.position), b = .52 * Math.max(1, Math.min(2.2, d / 9)); e.s.scale.setScalar(Math.max(.001, b * u)); e.s.material.opacity = Math.min(1, (SURE - e.t) / .3); if (e.yan) { _y.setFromMatrixColumn(camera.matrixWorld, 0); _p.addScaledVector(_y, .40); _p.y -= .30; } e.s.position.set(_p.x, _p.y + .36 + b * .5 + .05 * Math.sin(e.t * 3.2), _p.z); } },
    temizle() { while (L.length) birak(L.pop()); kendi?.classList.remove('on'); } }; }
