import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(V+'arena.js') as g:
    g.r("if (this.yari) { this.yari = false; this.sav = 1; this.seri = [0, 0]; for (const T of this.takim) for (const u of T.uye) this.sifirla(u); }","if (this.yari) { this.yari = false; this.sav = 1; } /* taraf değişir; para ve silahlar kalır */")
with F(V+'kademe.js') as g:
    g.r("if (g >= 3) d /= 2; } else d = -(1 + g * 1.6","if (g >= 3) d /= 2; } else if (s.ber) d = Math.min(1, (s.kills || 0) / 12) + Math.min(1, gk * .2); /* berabere: kayıp yok, küçük kazanç */ else d = -(1 + g * 1.6")
with F(V+'hesap.js') as g:
    g.r("if (s.won) p.wins++; else p.deaths++;","if (s.won) p.wins++; else if (!s.ber) p.deaths++;")
    g.r("won: s.won, boy: s.boy,","won: s.won, ber: s.ber, boy: s.boy,")
with F(W+'sayfalar.js') as g:
    g.r("h.won ? 'Zafer' : 'Elendin'","h.won ? 'Zafer' : h.ber ? 'Berabere' : 'Elendin'")
