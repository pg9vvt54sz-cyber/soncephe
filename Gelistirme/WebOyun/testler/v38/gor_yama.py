W='web/site/'
def E(p,L):
    s=open(p).read()
    for a,b,*n in L:
        n=n[0] if n else 1; assert s.count(a)==n,(p,s.count(a),a[:100]); s=s.replace(a,b)
    open(p,'w').write(s)
E(W+'gorme.js',[
("Ayarlar › Genel'den ya da maçta iki parmakla art arda iki dokunuşla açılır/kapanır.","Maçta iki parmakla art arda iki dokunuş ortada küçük bir ayar kartı açar: görme ve uzaklığı, gövdeye otomatik nişan, alanı ve uzaklığı."),
("export const GOR_M = 75, YESIL","export const GOR_EN = 300, YESIL"),
("// yalnız bu kadar yakındaki kişiler (metre; sunucuda da aynı: mac.js › goruVer)","// en uzak ayar (metre; sunucuda da aynı sınır: mac.js › goruVer)"),
("let ciT = 0, no = 0, isT = 0;","const S = C.set, kis = (v, a, b, c) => typeof v === 'number' && Number.isFinite(v) ? Math.max(a, Math.min(b, v)) : c, gm = () => kis(S.gorM, 10, GOR_EN, 75); let ciT = 0, no = 0, isT = 0, isM = 0, hedef = null, hedT = 0;"),
("> GOR_M) continue;","> gm()) continue;",3),
("cv.classList.toggle('on', a);","cv.classList.toggle('on', a || !!S.nisOto);"),
("G.degis = () => { if (!C.izinli()) return; C.ayar(!C.ayar()); isT = 0; };","G.degis = v => { if (!C.izinli()) return; C.ayar(v ?? !C.ayar()); isT = 0; };"),
("G.guncelle = dt => { if (!C.izinli()) return G.durum(false);","G.guncelle = dt => { if (!C.izinli()) { if (kart) G.kart(false); return G.durum(false); } cv.classList.toggle('on', G.acik || !!S.nisOto);"),
("else C.iste(is ? 1 : 0); } }","else { isM = gm(); C.iste(is ? 1 : 0, isM); } } else if (G.acik && isM !== gm() && n > isT) { isT = n + 500; isM = gm(); if (!C.cevrimdisi()) C.iste(1, isM); } }"),
(" if (!G.acik) return; const W = C.EK.W,"," if (!G.acik && !S.nisOto) return; const W = C.EK.W,"),
("if (C.cevrimdisi()) C.yerel(G.L);","if (G.acik && C.cevrimdisi()) C.yerel(G.L);"),
("    // başın üstünde can çubuğu","    if (S.nisOto) { const r = Math.tan(kis(S.nisFov, 2, 45, 12) * Math.PI / 180) / Math.tan(C.camera.fov * Math.PI / 360) * H / 2; g.beginPath(); g.arc(W / 2, H / 2, r, 0, 7); g.lineWidth = 1.5; g.strokeStyle = hedef ? 'rgba(255,80,60,.85)' : 'rgba(255,255,255,.45)'; g.stroke(); } if (!G.acik) return;\n    // başın üstünde can çubuğu"),
("  G.kapat = () => { G.acik = false; isT = 0;","""  // otomatik nişan: ateş ederken ya da nişan alırken dairenin içindeki en yakın görünür düşmanın gövdesine döner; engelin arkasındakine kilitlenmez
  const on = new C.V3(), hv = new C.V3(), sar = a => Math.atan2(Math.sin(a), Math.cos(a)); G.hedef = () => hedef;
  const govde = u => hv.set(u.pos.x, u.pos.y + (u.stance === 2 ? .3 : u.stance === 1 ? .8 : 1.15), u.pos.z);
  const uygun = (u, fov, en) => { if (!u.alive || u.downed) return null; const L = govde(u).sub(C.camera.position).length(), a = Math.acos(Math.max(-1, Math.min(1, hv.dot(on) / (L || 1)))); return a <= fov && L <= en && L > 1 && C.los(goz.copy(C.camera.position), govde(u)) ? a : null; };
  G.nisan = (dt, isler) => { if (!S.nisOto || !isler || !C.izinli()) { hedef = null; return; } const p = C.player(), fov = kis(S.nisFov, 2, 45, 12) * Math.PI / 180, en = kis(S.nisM, 5, GOR_EN, 80); on.set(0, 0, -1).applyQuaternion(C.camera.quaternion);
    if ((hedT -= dt) <= 0 || (hedef && (!hedef.alive || hedef.downed))) { hedT = .1; if (!hedef || uygun(hedef, fov, en) === null) { hedef = null; let b = 9; for (const u of C.dusman()) { const a = uygun(u, fov, en); if (a !== null && a < b) { b = a; hedef = u; } } } }
    if (!hedef) return; govde(hedef).sub(C.camera.position).normalize(); const k = 1 - Math.exp(-dt * 16); p.yaw += sar(Math.atan2(-hv.x, -hv.z) - Math.atan2(-on.x, -on.z)) * k; p.pitch = Math.max(-1.45, Math.min(1.45, p.pitch + (Math.asin(hv.y) - Math.asin(on.y)) * k)); };
  // ortadaki ayar kartı
  let kart = null; const SR = (k, ad, a, b, v, bir) => `<label class="gkS"><span>${ad}</span><output>${v}${bir}</output><input type="range" data-k="${k}" data-b="${bir}" min="${a}" max="${b}" step="1" value="${v}" aria-label="${ad}"></label>`, AN = (k, ad, v) => `<button type="button" class="gkA" role="switch" data-a="${k}" aria-checked="${!!v}">${ad}<i></i></button>`;
  G.kart = (v = !kart) => { if (!v) { kart?.remove(); kart = null; return; } if (kart || !C.izinli()) return; kart = document.createElement('div'); kart.id = 'gorK'; kart.className = 'arayuzPen on'; kart.setAttribute('role', 'dialog'); kart.setAttribute('aria-label', 'Özel ayarlar');
    kart.innerHTML = `<header><b>ÖZEL AYARLAR</b><button type="button" class="gkX" aria-label="Kapat">✕</button></header><div class="gkG">${AN('gorme', 'ESP', C.ayar())}${SR('gorM', 'ESP uzaklığı', 10, GOR_EN, gm(), ' m')}</div><div class="gkG">${AN('nisOto', 'Aim bot (gövde)', S.nisOto)}${SR('nisFov', 'Alan (FOV)', 2, 45, kis(S.nisFov, 2, 45, 12), '°')}${SR('nisM', 'Aim bot uzaklığı', 5, GOR_EN, kis(S.nisM, 5, GOR_EN, 80), ' m')}</div>`;
    document.body.append(kart); for (const t of ['touchstart', 'pointerdown', 'mousedown']) kart.addEventListener(t, e => e.stopPropagation(), { passive: true });
    kart.addEventListener('click', e => { if (e.target.closest('.gkX')) return G.kart(false); const b = e.target.closest('[data-a]'); if (!b) return; const a = b.dataset.a, y = b.getAttribute('aria-checked') !== 'true'; if (a === 'gorme') G.degis(y); else { S[a] = y; C.kaydet(); } b.setAttribute('aria-checked', y); });
    kart.addEventListener('input', e => { const r = e.target.closest('[data-k]'); if (!r) return; S[r.dataset.k] = +r.value; r.parentNode.querySelector('output').textContent = r.value + r.dataset.b; }); kart.addEventListener('change', () => C.kaydet()); };
  G.kapat = () => { G.kart(false); hedef = null; isM = 0; G.acik = false; isT = 0;"""),
("if (n - sonT < 620) { sonT = 0; G.degis(); }","if (n - sonT < 620) { sonT = 0; G.kart(); }"),
])
E(W+'game.js',[
("ayar: v => { if (v === undefined) return !!settings.gorme;","set: settings, kaydet: () => saveSet(), dusman: () => allUnits().filter(u => u !== player && u.team !== 'oyuncu'), ayar: v => { if (v === undefined) return !!settings.gorme;"),
("iste: a => MC.m({ k: 'gor', a })","iste: (a, mt) => MC.m({ k: 'gor', a, mt })"),
("gorme: false,","gorme: false, gorM: 75, nisOto: false, nisFov: 12, nisM: 80,"),
("Maçta iki parmakla iki kez dokununca da açılıp kapanır","Uzaklık ve otomatik nişan ayarı: maçta iki parmakla iki kez dokun, ortada kart açılır"),
("  const trig = (mouseDown || btnHeld.fire) && !p.atesK","  GORME.nisan(dt, ((mouseDown || btnHeld.fire) || aimHeld) && !p.holstered && !p.bicakta && p.gun !== 'YOK' && !p.downed && !AR.don);\n  const trig = (mouseDown || btnHeld.fire) && !p.atesK"),
])
E('v38/sunucu/mac.js',[
("u.gor = !!m.a && this.S.C.gorYetki?.(u.gid) ? 1 : 0;","u.gor = !!m.a && this.S.C.gorYetki?.(u.gid) ? 1 : 0; u.gorM = Number.isFinite(m.mt) ? Math.max(10, Math.min(300, m.mt)) : 75;"),
("if (d <= 75) L.push([d, o]);","if (d <= u.gorM) L.push([d, o]);"),
])
