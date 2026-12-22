import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(W+'kademe.js') as g:
    g.r("// ---------------------------------------------------------------- maç sonu puan kartı","""// fotoğrafı bilinmeyen oyuncu: baş harfli yuvarlak. harf: kaçışlı (esc) metin
const HRENK = ['#3f6f9e', '#8a5a2c', '#4d7a48', '#8b3f3a', '#5b5394', '#2f7f7a', '#96702a', '#6a6f78'];
export const harfAvatar = (gid, harf, c, tam = false) => `<span class="avK ${cerCoz(c) ? 'avC' : 'avB'}"><i class="avF avH" style="--h:${HRENK[[...String(gid)].reduce((t, x) => t * 31 + x.charCodeAt(0) >>> 0, 7) % 8]}">${harf}</i>${cerceve(c, tam)}</span>`;

// ---------------------------------------------------------------- maç sonu puan kartı""")
with F(W+'rutbe.js') as g:
    g.x("const HRENK =","// C: prof")
    g.x("const harf = (g, n, c, tam) =>","yuz = (g, n, c, tam)","const harf = (g, n, c, tam) => KD.harfAvatar(g, esc((n || '?').slice(0, 1).toLocaleUpperCase('tr')), c, tam), ")
    g.r("return { sayfa, kart,","return { yuz, sayfa, kart,")
with F(W+'desen.js') as g:
    g.r("import { kademeNo, grupNo, GRAD, CERCEVE, cerAcik } from './kademe.js';","import { GRAD, kilitAcik, cerGor } from './kademe.js';")
    g.r("CH = { t: 'tac', s: 'as', f: 'fatih' }, CK = { tac: 't', as: 's', fatih: 'f' }","CH = { b: 'bronz', g: 'gumus', a: 'altin', p: 'platin', e: 'elmas', t: 'tac', s: 'as', u: 'asusta', h: 'ashakim', f: 'fatih' }, CK = Object.fromEntries(Object.entries(CH).map(([k, a]) => [a, k]))")
    g.r("s.kd ? grupNo(kademeNo(Math.max(p.kp || 0, p.kpEn || 0))) >= s.kd","s.kd ? kilitAcik(s.kd, p)")
    g.r("(cerAcik(p.cr, p) ? CK[p.cr] : '-')","(CK[cerGor(p).split('.')[0]] || '-')")
with F(W+'game.js') as g:
    g.r("import { sayfalarKur } from './sayfalar.js';","import { sayfalarKur } from './sayfalar.js';\nimport { rutbeKur } from './rutbe.js';")
    g.r("if (a.prof) { prof.kp = +a.prof.kp || 0; prof.kpEn = Math.max(prof.kp, +a.prof.kpEn || 0);","if (a.prof) { prof.kp = +a.prof.kp || 0; prof.kpEn = Math.max(prof.kp, +a.prof.kpEn || 0); for (const k of ['kn', 'enk', 'cv', 'cr']) if (a.prof[k] != null) prof[k] = a.prof[k];")
    g.r("'history', 'kp', 'kpEn']) if (S.prof[k]","'history', 'kp', 'kpEn', 'kn', 'enk', 'cv']) if (S.prof[k]")
    g.r("KD.sonKart(S, foto(), KD.cerAcik(prof.cr, prof) ? prof.cr : '')","KD.sonKart(S, foto(), KD.cerGor(prof))")
    g.r("KD.kutla(S, $('end'), () => play('esya_al', null, 0.9))","RUTBE.kutla(S)")
    g.r("$('end').querySelector('.kutla')?.remove();","document.querySelector('.ruY')?.kapa();")
    g.r("c = KD.cerAcik(prof.cr, prof) ? prof.cr : '', a = c + foto();","c = KD.cerGor(prof), a = c + foto();")
    g.r("s.querySelectorAll('.cer,.cerP').forEach(e => e.remove()); s.insertAdjacentHTML('beforeend', KD.cerceve(c));","s.className = 'avK ' + (c ? 'avC' : 'avB'); s.querySelectorAll('.cerK').forEach(e => e.remove()); s.insertAdjacentHTML('beforeend', KD.cerceve(c, true));")
    g.r("const n = KD.kademeNo(prof.kp || 0); if (r.dataset.k","const n = KD.kno(prof); if (r.dataset.k")
    g.r("r.innerHTML = KD.rozet(n, 40) + `<small>","r.innerHTML = KD.rozet(n, 32) + `<small>")
    g.r("kd: clamp(o.kd | 0, 0, 25), cr: KD.CERCEVE[o.cr] ? o.cr : ''","kd: KD.knDuz(o.kd), cr: KD.cerCoz(o.cr) ? o.cr : ''")
    g.r("kd: KD.kademeNo(prof.kp || 0), cr: KD.cerAcik(prof.cr, prof) ? prof.cr : ''","kd: KD.kno(prof), cr: KD.cerGor(prof)")
    g.r("kd: KD.kademeNo(prof.kp || 0), pc:","kd: KD.kno(prof), pc:")
    g.r("kd: clamp(u.kd | 0, 0, 25), pc:","kd: KD.knDuz(u.kd), pc:")
    g.r("[{ gid: NET.gid, n: cleanName(prof.name), lv: prof.level, me: true }","[{ gid: NET.gid, n: cleanName(prof.name), lv: prof.level, kd: KD.kno(prof), cr: KD.cerGor(prof), me: true }")
    g.r("d.className = 'fn'; d.innerHTML = '<i></i><b></b><small></small>'; const v = m || f;","const v = m || f; d.className = 'fn rk'; d.innerHTML = `<i></i>${RUTBE.yuz(v.gid, v.n, m ? DS.cerDesen(m.ds) : v.cr)}${KD.rozet(v.kd, 24)}<b></b><small></small>`; if (window.SC_VPS) d.title = KD.kademeAd(v.kd);")
    g.r("d.querySelector('b').textContent = v.n;","d.querySelector(':scope>b').textContent = v.n;")
    g.r("d.querySelector('small').textContent = m ?","d.querySelector(':scope>small').textContent = m ?")
    g.r("const SAYFA = sayfalarKur({","""const RUTBE = rutbeKur({ prof, esc: t => esc(t), foto: () => foto(), toast: t => toast(t), gid: () => NET.gid, net: () => window.SC_VPS && window.SC_NET, az: () => gfxDuzey('lobi') < 2, ses: () => ({ ctx: SESLER.AC, cikis: SESLER.ana }), lobide: () => state === 'lobby', degisti() { store.set('profil', prof); refreshProfile(); benDs(); sqPres(); } }); window.SC_RK = m => RUTBE.mesaj(m); // rütbe, sezon, sıralama, çerçeve (rutbe.js)
// maç yükleme ekranında takım: çerçeveli resim, rütbe
function yukTakim(L) { let e = $('yukTk'); if (!e) { e = document.createElement('div'); e.id = 'yukTk'; $('loadTxt').after(e); } e.innerHTML = (L || []).slice(0, 8).map(u => `<div>${RUTBE.yuz(u.gid, u.n, u.gid === NET.gid ? KD.cerGor(prof) : u.cr || DS.cerDesen(u.ds))}<span class="yA">${esc(u.n)}</span><small>${KD.rozet(u.kd, 20)}${KD.kademeAd(KD.knDuz(u.kd))}</small></div>`).join(''); }
const SAYFA = sayfalarKur({ RUTBE,""")
    g.r("BEKCI.basladi(); state = 'loading'; showScr('load');","BEKCI.basladi(); state = 'loading'; showScr('load'); yukTakim(NET.sq ? sqMembers() : [{ gid: NET.gid, n: cleanName(prof.name), kd: KD.kno(prof) }]);")
    g.r("if (B) MC.basla(); AR.basla(B);","if (B) { MC.basla(); yukTakim(B.uye); } AR.basla(B);")
    g.r("  macBirak(); SESLER.muzik(true); buildLobby(); showScr('lobby'); refreshProfile(); applyQuality();","  macBirak(); SESLER.muzik(true); buildLobby(); showScr('lobby'); refreshProfile(); applyQuality(); yukTakim(); setTimeout(() => RUTBE.bekle(), 900);")
    g.r("function refreshProfile() {","function refreshProfile() { document.body.classList.toggle('rkAz', gfxDuzey('lobi') < 2); /* düşük grafikte çerçeve hareketleri kapalı */")
with F(W+'sosyal.js') as g:
    g.r("import { rozet, cerceve, kademeAd } from './kademe.js';","import { rozet, harfAvatar, kademeAd } from './kademe.js';\nimport { cerDesen } from './desen.js';")
    g.r("""av = (g, n, c) => `<div class="soAv${c ? ' cv' : ''}" style="background:${renk(g)}">${esc((n || '?').slice(0, 1).toLocaleUpperCase('tr'))}${cerceve(c)}</div>`""","""av = (g, n, c) => { const h = esc((n || '?').slice(0, 1).toLocaleUpperCase('tr')); return c ? `<div class="soAv cv">${harfAvatar(g, h, c)}</div>` : `<div class="soAv" style="background:${renk(g)}">${h}</div>`; }""")
    g.r("L.map(m => `<div>${av(m.gid, m.n)}<b>","L.map(m => `<div>${av(m.gid, m.n, m.cr || cerDesen(m.ds))}${kdR(m.kd)}<b>")
    g.r("""${ac ? `<div class="soX">${o.x}</div>`""","""${ac ? `<div class="soX">${N() ? `<button data-kart="${g}">KARTI</button>` : ''}${o.x}</div>`""")
    g.r("    if (d.md) { S.menu = false;","    if (d.kart) return C.oyuncuKarti(d.kart);\n    if (d.md) { S.menu = false;")
with F(W+'game.js') as g: g.r("var SOS = sosyalKur({","var SOS = sosyalKur({ oyuncuKarti: g => RUTBE.kart(g),")
with F(W+'sayfalar.js') as g:
    g.r(", ['cerceve', 'Çerçeveler', 'muhimmat']","")
    g.r("cer = () => KD.cerAcik(prof.cr, prof) ? prof.cr : ''","cer = () => KD.cerGor(prof)")
    g.r("k = KD.kademeNo(kp), [or, kal] = KD.ilerleme(kp), xp =","k = KD.kno(p), [or, kal] = KD.ilerleme(kp, k), xp =")
    g.r("KD.avatar(esc(C.foto()), cer(), `<i>${p.level}</i>`)","KD.avatar(esc(C.foto()), cer(), `<i>${p.level}</i>`, true)")
    g.x("<label>Çerçeve</label>","</div></div>`","<label>Çerçeve</label><div class=\"cerL\"><button data-cg>${KD.avatar(esc(C.foto()), cer())}<small>${KD.cerAdi(p.cr || '')}</small></button><button data-cg class=\"gold\" style=\"width:auto;height:44px;padding:0 16px;align-self:center;place-items:center;align-content:center\">ÇERÇEVE SEÇ</button>")
    g.r("k < 25 ? ` · sonraki ${kal}` : ''","kal ? ` · sonraki ${kal}` : ''")
    g.x("cer: () => { S.sec = S.des = null;"," kar: karakter, set: ayarlar, ark:","cer: () => C.RUTBE.sayfa({ kabuk, q, qa, S }, 'cer'),")
    g.x("for (const b of qa('[data-ce]')) b.onclick"," } }\n","for (const b of qa('[data-cg]')) b.onclick = () => { if (!adYaz(true)) return; S.duzen = false; GIT.cer(); };")
    g.x("  function kademeler() {","  // ---------------------------------------------------------------- ","  const kademeler = () => C.RUTBE.sayfa({ kabuk, q, qa, S }); // sezon, sıralama, rütbeler, çerçeveler: rutbe.js\n")
    g.r("const kn = Number.isFinite(h.kp) ? KD.kademeNo(h.kp) : -1;","const kn = Number.isFinite(h.kp) ? h.kn ?? KD.kademeNo(h.kp) : -1;") if "const kn = Number.isFinite(h.kp) ? KD.kademeNo(h.kp) : -1;" in g.t else g.r("kn = Number.isFinite(h.kp) ? KD.kademeNo(h.kp) : -1;","kn = Number.isFinite(h.kp) ? h.kn ?? KD.kademeNo(h.kp) : -1;")
with F(NV+'net-vps.js') as g:
    g.r("    ara: function (q) { return req({ t: 'ara', q: q }); },","    ara: function (q) { return req({ t: 'ara', q: q }); },\n    rk: function (o) { return req(Object.assign({ t: 'rk' }, o)); }, // rütbe, sezon, sıralama, çerçeve seçimi")
    g.r("      if (m.t === 'baska' ||","      if (m.t === 'rk') { if (window.SC_RK) window.SC_RK(m); return; }\n      if (m.t === 'baska' ||")
with F(W+'index.html') as g: g.r('<link rel="stylesheet" href="stil27arena.css">','<link rel="stylesheet" href="stil27arena.css"><link rel="stylesheet" href="stil29rank.css">')
