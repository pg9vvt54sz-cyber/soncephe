import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(W+'arenaui.js') as g:
    g.r("savunma: 'Süre bitti · savunan taraf kazandı' };","savunma: 'Süre bitti · savunan taraf kazandı', sure: 'Maç süresi doldu · daha çok tur alan kazandı', sureSag: 'Maç süresi doldu · turlar eşit, ayakta kalanı çok olan kazandı', berabere: 'Maç süresi doldu · turlar eşit' };\nconst BER = '#f4d27a', dk = s => `${Math.floor(s / 60)}:${String(s % 60).padStart(2, '0')}`;")
    g.r("D = { f: '', bit: 0,","D = { f: '', bit: 0, mbit: 0, ms: 300,")
    g.r("""<div id="arU"><div class="arP a">""","""<div id="arU" class="tc" role="button" aria-label="Oyuncu listesi" aria-expanded="false"><div class="arP a">""")
    g.r("<em>1:45</em><small></small></div>","<em>5:00</em><small></small></div>")
    g.r("""<button id="arTb" class="p tc" aria-label="Skor tablosu"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round"><path d="M4 6h16M4 12h16M4 18h16M9 3v18"/></svg></button>""","")
    g.r("bas('arTb', () => tabloAc(!tablo));","""bas('arU', () => tabloAc(!tablo)); // liste: skor şeridine basınca açılır, boş yere basınca kapanır
    addEventListener('pointerdown', e => { if (!tablo || !e.target.closest || (document.pointerLockElement && e.pointerType === 'mouse') || e.target.closest('#arU,#joy,#hud button,#hud .tb')) return; tabloAc(false); }, true); // yürürken ya da ateş ederken liste açık kalır; dokunuş yutulmaz""")
    g.r("$('arTb').classList.toggle('on', v); }","{ const u = $('arU'); u.classList.toggle('acik', v); u.setAttribute('aria-expanded', v); } }")
    g.r("""U.className = 'biz' + D.tk; U.querySelector('small').textContent = D.f === 'bekle' ? 'OYUNCULAR BEKLENİYOR' : `TUR ${D.tur} · ${D.sav === D.tk ? 'SAVUNUYORSUN' : 'SALDIRIYORSUN'}`; }""","""U.className = 'tc biz' + D.tk + (tablo ? ' acik' : ''); saat(true); }
  // büyük sayı: maçın kalan süresi (5 dakikadan geri sayar); altında tur, turun kalan süresi ve görev
  function saat(zorla) { const now = performance.now(), m = D.f === 'bekle' ? D.ms : Math.max(0, Math.ceil((D.mbit - now) / 1000)), s = Math.min(m, Math.ceil(kalan())), k = m + '|' + s; if (k === sonSn && !zorla) return; const yeni = k !== sonSn; sonSn = k; const U = $('arU'), e = U.querySelector('em'), son = D.f === 'son' || D.bitti; e.textContent = son ? '0:00' : dk(m); e.className = !son && D.f !== 'bekle' && m <= 30 ? 'az' : '';
    U.querySelector('small').innerHTML = D.f === 'bekle' ? 'OYUNCULAR BEKLENİYOR' : son ? 'MAÇ BİTTİ' : `TUR ${D.tur}${D.f === 'ara' ? '' : ` · <i class="${D.f === 'don' ? 'don' : s <= 10 ? 'az' : ''}">${dk(s)}</i>`} · ${D.sav === D.tk ? 'SAVUNUYORSUN' : 'SALDIRIYORSUN'}`;
    if (yeni && !son && ((D.f === 'don' && s <= 3 && s > 0) || (D.f === 'oyna' && s <= 5 && s > 0))) C.play('bos_tetik', null, .6, 1.5); }""")
    g.r("b.style.setProperty('--t', TAKIM[t].r);","b.style.setProperty('--t', TAKIM[t]?.r || BER);")
    g.r("D.bit = performance.now() + m.kal * 1000;","D.bit = performance.now() + m.kal * 1000; D.ms = m.ms || 300; D.mbit = performance.now() + (m.mk ?? m.kal) * 1000;")
    g.r("sonSn = -1; if (m.f === 'oyna')","if (m.f === 'oyna')")
    g.r("ars(m) { D.sk = m.sk; ust(); const T = TAKIM[m.kz], biz = m.kz === D.tk;","ars(m) { D.sk = m.sk; D.bitti = !!m.bit; ust(); const T = TAKIM[m.kz], biz = m.kz === D.tk;")
    g.r("serit(`<h2>${m.bit ? T.ad + ' maçı kazandı' : T.ad + ' turu kazandı'}</h2>","serit(`<h2>${!T ? 'Berabere' : m.bit ? T.ad + ' maçı kazandı' : T.ad + ' turu kazandı'}</h2>")
    g.r("DEVRE BİTTİ · taraflar değişiyor, para sıfırlanıyor","MAÇIN YARISI · sıradaki turda taraflar değişiyor")
    g.r("tab: [[], []], para: 0, uz: null, tk: B.tk, alT: 0 });","tab: [[], []], para: 0, uz: null, tk: B.tk, alT: 0, bitti: false, mbit: 0 });")
    g.x("const k = kalan(), s = Math.ceil(k), e = $('arU').querySelector('em');","\n      if (D.f === 'don' &&","const k = kalan(), s = Math.ceil(k); saat();")
    g.r("S.won ? 'ZAFER' : S.terk ?","S.won ? 'ZAFER' : S.ber ? 'BERABERE' : S.terk ?")
with F(W+'stil27arena.css') as g:
    g.r("""gap:7px;font-family:"Barlow Condensed",Oswald,sans-serif;pointer-events:none;z-index:4;white-space:nowrap}""","""gap:7px;font-family:"Barlow Condensed",Oswald,sans-serif;pointer-events:auto;cursor:pointer;touch-action:none;-webkit-tap-highlight-color:transparent;z-index:8;white-space:nowrap}
#arU::before{content:"";position:absolute;inset:-7px -8px -6px}#arU .arO{position:relative}#arU .arO::after{content:"";position:absolute;left:50%;bottom:-6px;margin-left:-6px;border:6px solid transparent;border-bottom-width:0;border-top:5px solid rgba(9,12,15,.66)}#arU.acik .arO{background:rgba(74,57,18,.88)}#arU.acik .arO::after{border-top-width:0;border-bottom:5px solid #f4d27a;bottom:-7px}""")
    g.r("#arU em.don{color:#f4d27a}","#arU small i{font-style:normal;font-variant-numeric:tabular-nums}#arU small i.don{color:#f4d27a}#arU small i.az{color:#ff6b57}")
    g.r("#arSb,#arTb{","#arSb{")
    g.x("#arTb{right:","body.kf:not(.pcB) #arTb,","")
    g.r("body.kf:not(.pcB) #arTb,body.kf:not(.pcB) #arSb{pointer-events:none}body.kf:not(.pcB) #arTb{display:none}","body.kf:not(.pcB) #arSb{pointer-events:none}")
