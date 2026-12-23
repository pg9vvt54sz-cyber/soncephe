import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(V+'hesap.js') as g:
    i=g.t.index("  yenile(yt) {"); j=g.t.index("  cikis(b, yt)",i); p=g.t[i:j]
    if 'banYanit' not in p:
        a="    o.dt" if "    o.dt" in p else None
        import re
        # son 'return [200' satırının başına
        L=p.split('\n'); k=max(n for n,l in enumerate(L) if 'return [200' in l)
        L[k]="    const ban = this.banYanit(a, 401); if (ban) return ban; // 401: eski uygulamalar da giriş ekranını bu yazıyla açar. Oturum silinmez, süre bitince kaldığı yerden girilir\n"+L[k]
        g.t=g.t[:i]+'\n'.join(L)+g.t[j:]
