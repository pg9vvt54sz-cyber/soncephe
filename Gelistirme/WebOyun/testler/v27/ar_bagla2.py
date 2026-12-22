import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
def R(g,a,b):
    try: g.r(a,b)
    except Exception as e: print('OLMADI', a[:90], '|', str(e)[:120])
with F(W+'game.js') as g:
    R(g,"const GOS = gostergeKur({ gorHarita:","const GOS = gostergeKur({ arena: () => AR, gorHarita:")
    R(g,"ak = ch + (sivilMi(ch) ? prof.eq.ust : '');","ak = ch + (AR.acik ? 'ar' + AR.tk : sivilMi(ch) ? prof.eq.ust : '');")
    R(g,"if (sivilMi(ch)) giydir(VM.arms, prof.eq, null);","if (AR.acik) giydir(VM.arms, AR.forma(prof.eq, AR.tk), null); else if (sivilMi(ch)) giydir(VM.arms, prof.eq, null);")
    R(g,"haritaUi(); try { sqPres(); } catch {} play('ui_tik', null, .5);","haritaUi(); slotsUi(); try { sqPres(); } catch {} play('ui_tik', null, .5);")
    R(g,"<span>${B.acik}</span>","<span>${B.acik}${k === 'arena' && !MC.cevrim ? ' · yalnız çevrim içi' : ''}</span>")
    R(g,"$('modeCard').onclick = () => { if (!MC.cevrim) {","$('modeCard').onclick = () => { if (gosterHr() === 'arena') { panel(`<h2>OYUN MODU <button class=\"x\">KAPAT</button></h2><div class=\"grid\"><div class=\"tile sel\"><b>Arena 8v8</b>Mavi Takım ve Kızıl Takım, sekizer kişi. Boş yerleri botlar doldurur, oyuncu geldikçe bot çıkar.</div><div class=\"tile\"><b>Turlar</b>8 sn satın alma, 1:45 tur. Elenen, tur bitene kadar takımını izler. 7 tur kazanan maçı alır, 6. turdan sonra taraflar değişir.</div></div><p class=\"mut\">Lobideki arkadaşların seninle aynı takımda oynar. Tekli, ikili ve manga için Yıkık Şehir ya da Yeşil Vadi haritasını seç.${MC.cevrim ? '' : ' Arena yalnız çevrim içi oynanır.'}</p>`); return; } if (!MC.cevrim) {")
    R(g,"if (MC.cevrim) { $('modeName').textContent = MODLAR[macModu()][0]","if (gosterHr() === 'arena') { $('modeName').textContent = 'Arena 8v8' + (NET.sq ? ` (${sqMembers().length}/4)` : ''); $('startBtn').firstChild.textContent = !NET.sq || isLeader() ? 'BAŞLAT ' : 'HAZIR '; } else if (MC.cevrim) { $('modeName').textContent = MODLAR[macModu()][0]")
