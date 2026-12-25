W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
s=open('profilsalon.js').read()
def R(a,b,n=1):
    global s
    assert s.count(a)==n,(s.count(a),a[:90]); s=s.replace(a,b)
R("function haleGeo() { const p = [], a = [], id = [], N = 26, ek = (x, y, z, w) => { p.push(x, y, 0); a.push(z, w, 0, 0); }; void ek;\n  const P = []","function haleGeo() { const N = 26;\n  const P = []")
R(".15 + rs() * 0 + f * .3",".15 + f * .3")
R("if (ciz) { A.kirli--; if (A.yt && !(A.tek = !A.tek && A.kirli > 1)) A.yn = true; } if (A.yn) { A.yn = false; yansit(); } }","if (ciz && (--A.kirli === 0 || (A.n = (A.n | 0) + 1) & 1) && A.yt) yansit(); }")
open('profilsalon.js','w').write(s)
# ---------------- profil50.js
s=open(W+'profil50.js').read()
def L(bas,yeni=None): # tek satırı değiştir/kaldır
    global s
    a=s.split('\n'); k=[i for i,x in enumerate(a) if x.startswith(bas)]; assert len(k)==1,(bas,len(k))
    if yeni is None: a.pop(k[0])
    else: a[k[0]]=yeni
    s='\n'.join(a)
def ara(b,e,yeni): # b'den e'ye kadar (e hariç)
    global s
    i=s.index(b); j=s.index(e,i); s=s[:i]+yeni+s[j:]
ara("// SON CEPHE – profil","import * as KD","""// SON CEPHE – profil sayfası (v55): denize bakan garaj. 3B sahne profilsalon.js'tedir; buradaki her şey onun üstüne binen arayüzdür.
// Ölçü birimi --u: tasarım görselindeki (1815x866) bir pikselin ekrandaki karşılığı. Üst orta bilerek boştur. Silaha ya da araca dokununca altta seçim şeridi açılır.
// Beğeni, itibar, vitrin ve görünürlük sunucudadır (sunucu/salon.js). Vitrin: dört silah (sol üst, sol alt, sağ alt, sağ üst) + üç araç (ön, alt rampa, üst rampa). Sunucu yoksa sayılar yerine çizgi görünür, uydurma sayı yazılmaz.
""")
L("// kupa kaidesi ve"); L("const KUPA ="); L("const STAND =","""// rütbe rozetinin altın çerçevesi
const CER66 = '<svg viewBox="0 0 100 104" aria-hidden="true"><defs><linearGradient id="g66" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#fff0b4"/><stop offset=".32" stop-color="#d9a43a"/><stop offset=".6" stop-color="#8a5a16"/><stop offset="1" stop-color="#f3cf72"/></linearGradient><linearGradient id="k66" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#262b36"/><stop offset="1" stop-color="#0c0e14"/></linearGradient></defs><path d="M16 13h68v78H16z" fill="url(#k66)"/><path d="M50 1l9 8h14l4-5 5 7 13-3-4 13 6 6-5 6v38l5 6-6 6 4 13-13-3-5 7-4-5H59l-9 8-9-8H27l-4 5-5-7-13 3 4-13-6-6 5-6V33l-5-6 6-6L5 8l13 3 5-7 4 5h14zM24 19l-6 6v54l6 6h52l6-6V25l-6-6z" fill="url(#g66)" stroke="#3b2407" stroke-width="1.200" fill-rule="evenodd"/><path d="M26 22.500h48l4.500 4.500v50L74 81.500H26L21.500 77V27z" fill="none" stroke="#ffe9a6" stroke-width="1.100" opacity=".75"/><path d="M50 5l5 6-5 6-5-6zM50 87l5 6-5 6-5-6zM12 52l5-7v14zM88 52l-5-7v14z" fill="#ffedb0" stroke="#6b430d" stroke-width=".8"/></svg>';""")
L("  const olc = () =>","  const olc = () => { const u = sal()?.olcul() || EK.H / 866; el.style.setProperty('--u', u.toFixed(4) + 'px'); return u; };")
ara("  // vitrin seçilmediyse kuşanılan","  const enRut =","""  // vitrin seçilmediyse kuşanılan silahlar ve takılı desenler dizilir; seçilen eksik kalırsa geri kalanı onlarla dolar
  const vit = () => { const v = sv()?.vit; return v || (!S.baska && !N() ? C.store.get('profVit', null) : null); }, gecer = r => { const [a, k] = String(r).split('|'); return (a === 'Bicak' || alet(a)) && (!k || DS.DESEN[k]); };
  function raflar() { const p = kisi(); if (S.baska && D.bas?.vg) return []; const L = (vit()?.r || []).filter(gecer).slice(0, 4), tk = a => S.baska ? DS.DESEN[p.sd?.[a]] ? p.sd[a] : '' : X.takD(a);
    for (const a of [...new Set([p.weapon, p.weapon2, ...DS.SIRA.filter(a => tk(a)), 'M416', 'M24', 'AKM', 'M16', ...DS.SIRA])]) { if (L.length >= 4) break; if (a && alet(a) && !L.some(r => r.startsWith(a + '|'))) L.push(a + '|' + tk(a)); } return L; }
  const acikA = a => !ARACLAR[a].ozel || C.ozel() || !!prof.hk?.includes('a.' + a) || !window.SC_VPS;
  function araclar() { const p = kisi(); if (S.baska && D.bas?.vg) return []; const L = [0, 1, 2].map(i => { const a = vit()?.a?.[i]; return a && ARACLAR[a] ? a : ''; }), al = s => { const a = SECILI(p.eq, s); return a && ARACLAR[a] && !L.includes(a) ? a : SINIFLAR[s].find(a => !L.includes(a) && (S.baska ? !ARACLAR[a].ozel : acikA(a))) || ''; };
    for (const [i, s] of [[0, 'spor'], [1, 'sedan'], [2, 'zirh']]) if (!L[i]) L[i] = al(s) || al('sedan') || al('taksi'); return L; }
  const dizi = () => ({ r: raflar(), a: araclar(), bm: bicak(kisi()) }), diz = () => sal()?.diz(dizi())?.catch?.(() => {});
""")
L("  const enRut =","  const cerN = () => Object.keys(KD.CERCEVE).filter(x => KD.cerAcik(x, prof)).length + (prof.cv || []).filter(KD.cerCoz).length;")
L("  // haber balonu"); L("  function haber()")
ara("  // ---- sayfanın iskeleti","  // sunucudan gelen her şey","""  // ---- sayfanın iskeleti
  const dip = (k, ad, i, ek = '') => `<button data-b="${k}" aria-label="${ad}" title="${ad}">${i}${ek}</button>`;
  function ciz() { const B = S.baska, p = kisi(), k = KD.kno(p), ul = ulDuz(B ? B.ul : C.ulke()), ili = B ? C.iliski(B.id) : '', yet = !!(window.SC_ACCT?.yon || window.SC_ACCT?.yet); if (!B || D.basId !== B.id) D.bas = null; D.basId = B?.id; D.pn = ''; sal()?.sec('');
    X.kabuk('prof', '', '', `<div class="ps ${B ? 'bk' : ''}">
<div class="gKim"><button class="gRz" data-b="${B ? 'kad' : 'duzen'}" aria-label="${B ? 'Oyuncu kartı' : 'Ad, fotoğraf ve çerçeve'}">${CER66}<span>${KD.rozet(k, 60)}</span></button><button class="gAd" data-b="${B ? 'kad' : 'duzen'}" aria-label="${esc(p.name)}, seviye ${p.level || 1}${B ? '' : ' · profili düzenle'}">${bayrak(ul)}<b>${esc(p.name)}</b><i></i><em>Sv. ${p.level || 1}</em></button><button class="gId" data-kopya="${esc(p.id)}" aria-label="Oyuncu numarasını kopyala"><small>ID</small> ${esc(p.id)}${B ? `<s class="d${B.on}">${['Çevrim dışı', 'Lobide', 'Maçta'][B.on] || ''}</s>` : ''}</button></div>
<button class="psLo" data-b="geri" aria-label="Lobiye dön">${IK.ev}</button>
<button class="gKart" data-b="istat" aria-label="İstatistikler ve maç geçmişi"><span class="gAm">${KD.rozet(k, 80)}</span><span class="psIs"></span></button>
${B ? `<nav class="psDp">${[['begen', 'Beğen', IK.beg, '<u data-v="bg"></u>'], ['yaz', 'Mesaj', IK.msj], ili === 'ark' ? ['arkadas', 'Arkadaşın', IK.ark] : ili === 'gid' ? ['arkadas', 'İstek gitti', IK.bek] : ['ekle', ili === 'gel' ? 'İsteği kabul et' : 'Arkadaş ekle', IK.ekle], ['dav', 'Takıma davet et', IK.dav], ['bildir', 'Bildir ve engelle', IK.bil], ...(yet ? [['yonet', 'Yönetim', IK.yon]] : [])].map(a => dip(...a)).join('')}<span class="gGz" hidden>${IK.kilit}Vitrin gizli</span></nav>` : ''}
<div class="gSec" role="dialog" hidden></div>
<div class="psO" hidden></div></div>`, 'onz'); el.classList.replace('sf-prof', 'sf-ps');
    for (const b of qa('.ps [data-b]')) b.onclick = () => bas(b.dataset.b); X.bak({ cx: .475, ust: .13, alt: .86 }); yaz(); sal()?.ac(dizi())?.catch?.(() => {}); olc(); cek(); }

""")
s=s.replace("yaz(); sal()?.araclar(araclar()); }","yaz(); diz(); }"); assert s.count("yaz(); diz(); }")==2
ara("  const nk = (s, v, say)","  const altigen =","""  const set = (k, v) => { const e = q(`[data-v="${k}"]`); if (e && e.textContent !== v) e.textContent = v; };
  function yaz() { if (!dn() || !q('.ps')) return; const B = S.baska, p = kisi(), v = sv(), giz = B && p.gz, s = x => giz ? IK.kilit : x;
    set('bg', v?.bg ? sayi(v.bg) : ''); if (B) { q('[data-b="begen"]')?.classList.toggle('on', !!v?.bn); q('.gGz').hidden = !v?.vg; }
    q('.psIs').innerHTML = `<small>Maç</small><b>${s(n0(p.matches))}</b><small>Galibiyet</small><b>${s(n0(p.wins))}</b><small>K/D</small><b>${s(iki((p.kills || 0) / Math.max(1, p.deaths || 0)))}</b>`; }
""")
L("  function rozetler()"); L("  function rafCiz()","""  // ---- seçim şeridi: dokunulan yerdeki silah (ve deseni) ya da araç değişir; hemen yerleşir ve sunucuya yazılır. Başka yerde duran seçilirse ikisi yer değiştirir
  const ALETLER = () => [...DS.SIRA.filter(alet), 'Bicak'], sahip = a => [['', { ad: 'Standart', sart: {} }], ...DS.desenListe(a)].filter(([, x]) => DS.acikMi(x.sart, prof, C.ozel())), Y_AD = { s: ['Sol üst', 'Sol alt', 'Sağ alt', 'Sağ üst'], a: ['Ön', 'Alt rampa', 'Üst rampa'] };
  function secAc(t, i) { if (S.baska) return t === 's' ? ac('incele', raflar()[i]) : ac('arac', araclar()[i]); D.pn = 'sec'; D.sc = { t, i, a: t === 's' ? raflar()[i]?.split('|')[0] || 'M416' : '' }; sal()?.sec(t, i); secCiz(1); }
  function secCiz(yeni) { const { t, i, a } = D.sc, e = q('.gSec'), k0 = [q('.gSl')?.scrollLeft || 0, q('.gDs')?.scrollLeft || 0]; if (!e) return; const R = raflar(), A = araclar(), yer = n => n >= 0 && n !== i ? `<em>${Y_AD[t][n]}</em>` : '';
    const kutular = t === 's' ? sahip(a).map(([id, x]) => { const r = a + '|' + id, n = R.indexOf(r); return `<button data-sr="${esc(r)}" class="${n === i ? 'on' : ''}" aria-pressed="${n === i}">${rafResim(r, prof)}<small>${esc(x.ad)}</small>${yer(n)}</button>`; }) : Object.values(SINIFLAR).flat().filter(x => ARAC_VAR.has(x) && acikA(x)).map(x => { const n = A.indexOf(x); return `<button data-sa="${x}" class="${n === i ? 'on' : ''}" aria-pressed="${n === i}"><img src="img/esya/arac_${x}.webp" alt=""><small>${esc(ARACLAR[x].ad)}</small>${yer(n)}</button>`; });
    e.hidden = false; e.classList.toggle('ar', t === 'a'); e.setAttribute('aria-label', t === 's' ? 'Silah seç' : 'Araç seç'); e.innerHTML = `${t === 's' ? `<nav class="gSl kay">${ALETLER().map(x => `<button data-sg="${x}" class="${x === a ? 'on' : ''}" aria-pressed="${x === a}">${esc(aletAd(x))}</button>`).join('')}</nav>` : ''}<div class="gDs kay">${kutular.join('')}</div><button class="gKa" aria-label="Kapat">${IK.kapa}</button>`;
    const sl = q('.gSl'), ds = q('.gDs'); if (yeni) for (const y of [sl, ds]) { const o = y?.querySelector('.on'); if (o) y.scrollLeft = o.offsetLeft - y.clientWidth / 2 + o.offsetWidth / 2; } else { if (sl) sl.scrollLeft = k0[0]; ds.scrollLeft = yeni === 0 ? 0 : k0[1]; }
    e.querySelector('.gKa').onclick = () => kapa(); tik(e, 'sg', x => { D.sc.a = x; const k = X.takD(x), r = x + '|' + (k || ''); sec(r); secCiz(0); }); tik(e, 'sr', r => { sec(r); secCiz(); }); tik(e, 'sa', x => { sec(x); secCiz(); }); }
  function sec(x) { const { t, i } = D.sc, V = { r: raflar(), a: araclar() }, L = t === 's' ? V.r : V.a, n = L.indexOf(x); if (n === i) return; if (n >= 0) L[n] = L[i]; L[i] = x; C.store.set('profVit', V); if (D.ben) D.ben.vit = V; diz(); if (N()) kayit(V); }
  // art arda seçimde yalnız son durum yollanır; sunucu reddederse onun bildiği vitrin geri gelir
  let kyt = null, kyB = null; async function kayit(V) { kyB = V; if (kyt) return; kyt = 1; try { while (kyB) { const v = kyB; kyB = null; const r = await N()?.sl({ is: 'vitrin', r: v.r, a: v.a }); if (!kyB && r && D.ben) D.ben.vit = r.vit; } } catch (e) { kyB = null; C.toast(e?.message || 'Vitrin kaydedilemedi'); cek(); } finally { kyt = null; } }""")
s=s.replace(" gec: () => { if (!S.baska) gorYaz({ mac: macK() }); S.gAc = -1; X.gecmis(); }, son: () => { if (!S.baska) gorYaz({ mac: macK() }); S.gAc = 0; X.gecmis(); },"," gec: () => { S.gAc = -1; X.gecmis(); },")
s=s.replace("inv: () => { S.sec = S.des = null; X.envanter(); },","inv: () => { S.sec = S.des = null; X.envanter(); }, kar: () => X.karakter(), set: () => X.ayarlar(),")
s=s.replace("if (!D.pn) return false;","if (!D.pn) return false; if (D.pn === 'sec') { D.pn = ''; D.sc = null; sal()?.sec(''); const g = q('.gSec'); if (g) { g.hidden = true; g.innerHTML = ''; } return true; }")
s=s.replace("if (dz && q('.psAd b')) q('.psAd b').textContent = prof.name;","if (dz && q('.gAd b')) q('.gAd b').textContent = prof.name;")
ara("    menu() {","    duzen() {","")
s=s.replace("""<button data-cg class="gold">ÇERÇEVE SEÇ</button></div>`));""","""<button data-cg class="gold">ÇERÇEVE SEÇ</button></div><div class="gLk">${[['kar', 'Karakter', IK.ark], ['inv', 'Envanter', IK.canta], ['kad', 'Sezon ve rütbe', IK.puan], ['seviye', 'Seviye', IK.pop], ['gorunur', 'Görünürlük', IK.gor], ['kam', 'Fotoğraf çek', IK.kam], ['ark', 'Bağlantılar', IK.bag], ['set', 'Ayarlar', IK.duz]].map(([k, a, i]) => `<button data-lk="${k}">${i}${a}</button>`).join('')}</div>`)); tik(o, 'lk', k => { if (!X.adYaz(true)) return; kapa(); bas(k); });""")
s=s.replace(" Dolaptaki sayılar da seçtiğin moda göre değişir.","").replace("kutu('Rütbe puanı', n0(R?.kp)) +","kutu('Sezon puanı', n0(R?.kp)) +")
s=s.replace("""}</div>`}<p class="psB">${m === 'genel' ?""","""}</div>`}<div class="psKg">${kutu('Rütbe puanı', n0(p.kp))}${kutu('Beğeni', sayi(sv()?.bg))}${kutu('İtibar', sv() ? on1(sv().it) + ' / 5,0' : '–')}</div><p class="psB">${m === 'genel' ?""")
s=s.replace("""'SEZON VE RÜTBE'}</button></div>`), 1);""","""'SEZON VE RÜTBE'}</button><button data-c="seviye">BAŞARIMLAR</button></div>`), 1);""")
ara("  // ---- vitrini düzenle","  // ---- kamera: arayüz","")
s=s.replace("    },\n    vitrin: () => vitrin(1)\n  };","    }\n  };").replace("},\n    vitrin: () => vitrin(1)\n","}\n")
L("  let bn = null; C.canvas","  let bn = null; C.canvas.addEventListener('pointerdown', e => { if (dn() && (!D.pn || D.pn === 'sec')) bn = { ...nok(e), t: e.timeStamp, i: e.pointerId }; }); C.canvas.addEventListener('pointerup', e => { const b = bn; bn = null; if (!b || !dn() || b.i !== e.pointerId || e.timeStamp - b.t > 500) return; const n = nok(e); if (Math.hypot(n.x - b.x, n.y - b.y) > 9) return; const h = sal()?.dokun(n.x, n.y); if (!h) { if (D.pn === 'sec') kapa(); return; } if (h.yok && !S.baska) C.toast('Bu görünüm telefonunda yok. Lobideki indirme simgesinden paketini indir.'); secAc(h.t, h.i); });")
s=s.replace("oT = setTimeout(() => dn() && sal()?.olcekle(olc()), 60);","oT = setTimeout(() => dn() && olc(), 60);")
s=s.replace("  // ---- sahneye dokunma: araçlar","  // ---- sahneye dokunma: silahlar ve araçlar")
s=s.replace("const MOD = [[","const ARAC_VAR = new Set(Object.entries(SINIFLAR).filter(([k]) => ['sedan', 'spor', 'taksi', 'motor', 'zirh'].includes(k)).flatMap(x => x[1])); // sergilenebilen araçlar (sunucu/salon.js ARAC)\nconst MOD = [[",1)
s=s.replace("""IK = {\n""","""IK = {\n  dav: d('<circle cx="9" cy="8" r="4.300"/><path d="M1 21c.3-5 3.200-7.300 8-7.300s7.700 2.300 8 7.300z"/><path d="M15.500 6.500L20 2v3h3v3h-3v3z"/>'),\n""",1)
s=s.replace(", 'Salon henüz açılıyor'",", 'Garaj henüz açılıyor'").replace("'Salon henüz açılıyor'","'Garaj henüz açılıyor'").replace("Profil salonu fotoğrafı","Profil fotoğrafı").replace("raf: 0, no: 0","no: 0").replace("pn: '', roz: 0,","pn: '',")
open('profil50.js','w').write(s)
import re
for k in ('macK','nk(','haber','rafCiz','rozetler','KUPA','STAND','D.raf','D.roz','enRut','sira()','gor()','gorYaz','vitrin(','IK.','once(','altigen','kis(','ist('): print(k,s.count(k),end=' | ')
