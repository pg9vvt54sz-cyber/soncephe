import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(V+'kademe.js') as g:
    g.r("const cerGecer = (c, p) => { if (typeof c !== 'string') return false;","// Seçim: '' = otomatik (güncel rütbenin çerçevesi), 'yok' = çerçevesiz\nconst cerGecer = (c, p) => { if (typeof c !== 'string') return false; if (c === '' || c === 'yok') return true;")
    g.r("const kodAd = T =>","const cerGor = p => p ? p.cr === 'yok' ? '' : p.cr && cerGecer(p.cr, p) ? p.cr : CER_AD[grup(rutbe(p))] : ''; // başkalarının gördüğü çerçeve\nconst kodAd = T =>")
    g.r("p.sd = s; if (!gecer(KASA","p.sd = s; if (!cerGecer(p.cr, p)) p.cr = ''; if (!gecer(KASA")
    g.r(" if (!cerGecer(p.cr, p)) p.cr = ''; if (!gecer(BICAK"," if (!gecer(BICAK")
    g.r("cerGecer, basari","cerGecer, cerGor, basari")
with F(V+'rank.js') as g:
    g.r("cr: p.cr || ''","cr: KDM.cerGor(p)",2)
    g.r("cr: o?.prof?.cr || ''","cr: KDM.cerGor(o?.prof)")
    g.r("if (v == null || (v && !KDM.cerGecer(v, a.prof)))","if (v == null || !KDM.cerGecer(v, a.prof))")
with F(V+'hesap.js') as g: g.r("cr: a.prof?.cr || ''","cr: KDM.cerGor(a.prof)")
with F(V+'sosyal.js') as g: g.r("cr: a.prof?.cr || ''","cr: KDM.cerGor(a.prof)")
with F(V+'server.js') as g:
    g.r("cr: p?.cr || ''","cr: KDM.cerGor(p)")
    g.r("KDM.CERCEVE[c.hesap.prof.cr.split('.')[0]]?.[0] || '-'","KDM.CERCEVE[KDM.cerGor(c.hesap.prof).split('.')[0]]?.[0] || '-'")
