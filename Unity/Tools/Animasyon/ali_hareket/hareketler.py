"""SON CEPHE / Ali'nin hareketleri: kullanıcının sekiz çizimindeki duruşlar. Tırmanma ve pencere kliplerinde kalça yolu TirmanPlani.cs'teki planın aynısıdır (Pen, Tir): sayılar orada değişirse burada da değişir."""
import json, subprocess, tempfile
from poz import *
def kis(v, a, b): return max(a, min(b, v))
# ---- TirmanPlani.cs ----
def Pen(D0=.75, h=.9, w=.25, hiz=5, dus=.9, inis=.8):
    kos, yuru = hiz > 2.6, .6 < hiz <= 2.6; v = kis(hiz*.65, 2.6, 3.3) if kos else 2.4 if yuru else 2.1; yb = 1-h; yc = max(.36, yb+.05); db = -min(D0, .75); d2 = max(db*.8, -.30); y2 = max(yb+.04, yc-.34); y3 = max(.42, yc+.05); yer = dus <= 1.25; yg = 1-dus
    t1 = max(0 if kos else .05 if yuru else .12, (D0+db)/max(1.6, v)); t2 = t1 + max((d2-db)/(v*.85), (y2-yb)*(.3 if kos else .4), .1); t3 = t2 + max((w/2-d2)/v, (y3-y2)*(.34 if kos else .46), .12); t4 = t3 + (w/2+.27)/(v*1.1); d5 = w+inis-(.14 if yer else 0); t5 = t4 + max((d5-w-.27)/(v*1.1), .1)
    K_ = [(0, -D0, yb), (t1, db, yb-(.0 if kos else .04 if yuru else .1)), (t2, d2, y2), (t3, w/2, y3), (t4, w+.27, max(.3, yb)), (t5, d5, yg if yer else .26)]
    if yer: K_.append((t5+.14/(v*.8), w+inis, yg))
    return ayikla(K_), min(v*1.05, hiz) if kos else 1, 0 if yer else -.8
def Tir(D0=.6, h=1.8, hiz=0, w=9, d2=.6, tirman=True):
    kos = hiz > 2.6; yb = 1-h; asil = h > 1.5; ya = max(-.86 if asil else -.62, yb+.04); dA = -.42 if asil else -.4; hz = .8 if kos else 1
    t1 = kis((D0-.55)/3, .2 if asil else .15, .3); t2 = t1+max(.14, max(0, ya-yb)**.5*.36)*hz; t3 = t2+(.16 if asil else .05)*hz; t4 = t3+max(.13 if kos else .16, (.02-ya)*(.56 if asil else .46)*hz); t5 = t4+.26*hz
    K_ = [(0, -D0, yb), (t1, max(-D0+.001, -.55), yb-(.13 if asil else .08)), (t2, dA, ya), (t3+.001, dA+.005, ya+.01), (t4, -.31, .02), (t5, 0, .4)]
    if tirman: t6 = t5+.24*hz; K_ += [(t6, .22, .56), (t6+(.34 if kos else .44), d2, 1)]; e1 = 2 if kos else .2
    else: t6 = t5+(w/2+.1)/1.5; K_ += [(t6, w/2+.04, .5), (t6+(w/2+.42)/2.1, w+.42, .2)]; e1 = 1.8
    return ayikla(K_), e1, 0 if tirman else -.8
def ayikla(K_):
    r = [K_[0]]
    for k in K_[1:]:
        if k[0] > r[-1][0] + 1e-4: r.append(k)
    return r
def yol(P):
    K_, e1, v1 = P; T = [k[0] for k in K_]; return T, lambda t, e0=0: np.array([0, egri(T, [k[2] for k in K_], t, 0, v1), egri(T, [k[1] for k in K_], t, e0, e1)])
# ---- el tutuşları ----
def DUZ(s): return {'d'+s: [0, .08, 1], 'a'+s: [0, -1, .08], 'w'+s: 1, 'k'+s: .12} # avuç yüzeyde, parmaklar ileri
def SAL(s): return {'w'+s: 0, 'k'+s: .3}
KEN = .035 # bileğin yüzeyden yüksekliği
def pencere(hiz):
    P = Pen(hiz=hiz); T, y = yol(P); T = T if len(T) == 7 else [T[0], *T]; g = -.9+.136; t = T[1:]; kos = hiz > 2.6 # t: başlangıç, destek, geçiş, açılma, değme, iniş
    bas = dict(kal=[0, 0, 0], gov=[12, 0, 0], gog=[16, 8, 0], bas=[0, 0, 0], ayR=[-.10, g+.02, -.52], fR=[-8, 0, 0], ayL=[.10, -.52, -1.14], fL=[55, 0, 0], elL=[.34, .18, -.46], pL=[.5, -.6, -.8], elR=[-.24, .16, -.42], pR=[-.6, -.4, -.8], **SAL('L'), **SAL('R')) if kos else \
          dict(kal=[0, 0, 0], gov=[14, 0, 0], gog=[22, 0, 0], bas=[4, 0, 0], ayR=[-.12, g, -.72], fR=[0, 0, 0], ayL=[.14, g, -.78], fL=[0, 0, 0], elL=[.36, .02, -.66], pL=[.5, .2, -1], elR=[-.26, .10, -.34], pR=[-.6, -.4, -.8], **SAL('L'), **SAL('R'))
    a = []
    if not kos: a.append((0, dict(bas, gov=[3, 0, 0], gog=[5, 0, 0], elL=[.27, -.02, -.70], elR=[-.27, -.02, -.70])))
    a.append((t[0], bas))
    a.append((t[1], dict(gov=[22, -8, 6], gog=[40, -10, 8], bas=[6, 0, 0], ayR=[-.10, -.67, -.50], fR=[48, 0, 0], tR=38, ayL=[.12, -.04, -.20], fL=[12, 0, 0], tL=0, zL=[.25, .5, 1], elR=[-.34, KEN, .10], pR=[-.8, .1, -.9], elL=[.50, .44, -.50], pL=[.2, .6, -1], **DUZ('R'))))
    a.append((.55*t[1]+.45*t[2], dict(kal=[.02, 0, 0], gov=[8, -12, 26], gog=[34, -12, 34], bas=[8, 0, 10], ayR=[.02, -.22, -.26], fR=[35, 0, 0], tR=10, ayL=[.34, .24, .12], fL=[10, 20, 0], elL=[.44, .78, .02], pL=[.3, .4, -1])))
    a.append((t[2], dict(kal=[.06, -.02, 0], gov=[-6, 14, 40], gog=[26, 0, 50], bas=[10, 4, 16], ayR=[.34, .22, .42], fR=[14, 25, 0], zR=[.2, 1, .5], ayL=[.50, .40, .46], fL=[14, 30, 0], zL=[.4, 1, .5], elL=[.42, .92, .34], pL=[.2, .5, -.9], elR=[-.34, KEN, .12])))
    a.append((.5*t[2]+.5*t[3], dict(kal=[.04, 0, 0], gov=[-4, 8, 22], gog=[24, 0, 30], bas=[8, 0, 8], ayR=[.06, .06, .86], ayL=[.34, .14, .92], elL=[.48, .78, .52], elR=[-.40, .14, .20], kR=.2, wR=.4)))
    a.append((t[3], dict(kal=[0, 0, 0], gov=[4, 0, 6], gog=[22, 0, 8], bas=[6, 0, 0], ayR=[-.10, -.36, .74], fR=[14, 0, 0], zR=[-.15, .2, 1], ayL=[.16, -.34, 1.02], fL=[4, 0, 0], zL=[.15, .2, 1], elL=[.56, .48, .66], pL=[.2, .1, -1], elR=[-.50, .34, .30], pR=[-.2, .3, -1], **SAL('R'))))
    a.append((t[4], dict(kal=[0, -.12, 0], gov=[18, 0, 0], gog=[34, 0, 0], ayR=[-.15, g, .84], fR=[6, 0, 0], ayL=[.16, g, 1.16], fL=[0, 0, 0], elL=[.54, .06, 1.10], elR=[-.52, .06, .78])))
    a.append((t[5], dict(kal=[0, -.35, -.06], gov=[28, 0, 0], gog=[44, 0, 0], bas=[2, 0, 0], fR=[8, 0, 0], elL=[.50, -.16, 1.24], elR=[-.50, -.20, .92])))
    return klip(a, T[-1], int(round(T[-1]*60))+1, lambda t_: y(t_, hiz if kos else 0)) + (dict(kutu=[[-3, 3, 0, .25, 0, .9], [-3, 3, 0, .25, 2.2, 2.55]], kenar=.9, evre=[q/T[-1] for q in T]),)
def tirman(hiz, h, duvar=False):
    P = Tir(hiz=hiz, h=h, w=.25 if duvar else 9, tirman=not duvar); T, y = yol(P); g = -h+.136; asil = h > 1.5; t0, t1, t2, t3, t4, t5, t6, t7 = T; yb = 1-h; E = [0, .035, .07]
    d = dict(kal=[0, 0, 0], gov=[3, 0, 0], gog=[6, 0, 0], bas=[-12, 0, 0], ayL=[.14, g, -.60], ayR=[-.13, g, -.66], elL=[.26, yb-.02, -.50], elR=[-.26, yb-.02, -.50], pL=[.6, -.1, -1], pR=[-.6, -.1, -1], **SAL('L'), **SAL('R')); a = [(0, d)]
    a.append((t1, dict(gov=[16, 0, 0], gog=[16, 0, 0], bas=[-22, 0, 0], elL=[.26, min(-.08, yb+.50), -.24], elR=[-.26, min(-.08, yb+.50), -.24], pL=[.7, -.8, -.3], pR=[-.7, -.8, -.3], fL=[6, 0, 0], fR=[10, 0, 0])))
    T_ = {**DUZ('L'), **DUZ('R'), 'dL': [-.1, .25, 1], 'dR': [.1, .25, 1], 'aL': [0, -1, .25], 'aR': [0, -1, .25]}
    if asil:
        ya = T and dict((k[0], k[2]) for k in P[0])[t2]; f = ya-.70
        a.append((t2, dict(gov=[6, 0, 0], gog=[21, 0, 0], bas=[-22, 0, 0], elL=[.23, KEN, .045], elR=[-.23, KEN, .045], pL=[.5, -1, -.2], pR=[-.5, -1, -.2], ayL=[.11, f+.01, -.72], fL=[62, 0, 0], tL=-5, ayR=[-.10, f+.07, -.80], fR=[68, 0, 0], tR=-5, kuL=[6, 4], kuR=[6, 4], **T_)))
        a.append((t3, dict(gov=[8, 0, 0], gog=[20, 0, 0], ayL=[.11, f+.02, -.66], ayR=[-.10, f+.09, -.70])))
        a.append((.45*t3+.55*t4, dict(gov=[18, 0, 0], gog=[24, 0, 0], bas=[-8, 0, 0], kuL=[0, 0], kuR=[0, 0], pL=[.55, -.2, -1], pR=[-.55, -.2, -1], ayR=[-.13, -.66, -.27], fR=[18, 0, 0], zR=[-.35, .5, 1], ayL=[.10, -1.02, -.42], fL=[36, 0, 0], tL=10)))
    else:
        a.append((t2, dict(gov=[18, 0, 0], gog=[30, 0, 0], bas=[-8, 0, 0], elL=[.24, KEN, .06], elR=[-.24, KEN, .06], pL=[.5, .1, -1], pR=[-.5, .1, -1], ayL=[.11, max(g+.03, -.98), -.52], fL=[38, 0, 0], tL=30, ayR=[-.13, -.72, -.34], fR=[22, 0, 0], zR=[-.35, .5, 1], **T_)))
    a.append((t4, dict(gov=[30, 0, 0], gog=[46, 0, 0], bas=[0, 0, 0], ayR=[-.20, -.22, -.30], fR=[25, 0, 0], zR=[-.5, .8, .8], ayL=[.10, -.72, -.36], fL=[30, 0, 0], tL=5, pL=[.6, .3, -1], pR=[-.6, .3, -1])))
    if not duvar:
        a.append((.5*t4+.5*t5, dict(gov=[40, 0, 0], gog=[58, 0, 0], ayR=[-.20, .10, -.24], fR=[58, 0, 0], ayL=[.11, -.55, -.32], elL=[.24, .09, .24], elR=[-.25, KEN, .10])))
        a.append((t5, dict(kal=[0, -.05, -.03], gov=[42, 0, 0], gog=[62, 0, 0], bas=[4, 0, 0], ayR=[-.14, .115, -.20], fR=[84, 0, 0], tR=-10, zR=[-.25, -.2, 1], ayL=[.12, -.42, -.26], fL=[22, 0, 0], elL=[.25, KEN, .40], elR=[-.25, KEN, .38], **DUZ('L'), **DUZ('R'))))
        a.append((.5*t5+.5*t6, dict(kal=[0, -.04, 0], gov=[46, 0, 0], gog=[66, 0, 0], ayL=[.22, .20, -.02], fL=[20, 0, 0], zL=[.6, .6, .8], ayR=[-.14, .18, -.02], fR=[60, 0, 0], zR=[-.35, .3, 1], elL=[.28, .17, .44], elR=[-.28, .16, .41], wL=.5, wR=.5)))
        a.append((t6, dict(kal=[0, -.06, 0], gov=[38, 0, 0], gog=[50, 0, 0], bas=[4, 0, 0], ayL=[.15, .136, .46], fL=[0, 0, 0], zL=[.25, .2, 1], ayR=[-.14, .136, .24], fR=[6, 0, 0], tR=0, zR=[-.25, .2, 1], elL=[.44, .40, .58], elR=[-.44, .36, .36], pL=[.3, .2, -1], pR=[-.3, .2, -1], **SAL('L'), **SAL('R'))))
        a.append((.4*t6+.6*t7, dict(kal=[0, -.07, 0], gov=[20, 0, 0], gog=[28, 0, 0], ayR=[-.13, .17, .42], fR=[14, 0, 0], elL=[.36, .62, .60], elR=[-.36, .60, .46])))
        a.append((t7, dict(kal=[0, -.03, -.01], gov=[7, 0, 0], gog=[12, 0, 0], ayR=[-.13, .136, .54], fR=[0, 0, 0], elL=[.26, .92, .64], elR=[-.26, .92, .60], pL=[.5, -.1, -1], pR=[-.5, -.1, -1])))
    else:
        w = .25; a.append((t5, dict(kal=[0, -.03, -.02], gov=[34, 10, 14], gog=[56, 4, 10], bas=[6, 0, 0], ayR=[-.26, .22, .16], fR=[20, -10, 0], zR=[-.6, .8, .6], ayL=[.12, -.42, -.26], fL=[24, 0, 0], elL=[.25, KEN, .14], elR=[-.30, KEN, .08], **DUZ('L'), **DUZ('R'))))
        a.append((.5*t5+.5*t6, dict(kal=[0, -.04, 0], gov=[26, 0, 10], gog=[50, 0, 8], elL=[.34, .15, .24], elR=[-.38, .14, .20], wL=.5, wR=.5, ayR=[-.20, .02, .50], fR=[20, 0, 0], ayL=[.26, .12, -.06], fL=[30, 0, 0], zL=[.6, .7, .7])))
        a.append((t6, dict(kal=[0, -.02, 0], gov=[20, 0, 0], gog=[40, 0, 0], ayR=[-.13, -.28, .60], fR=[16, 0, 0], zR=[-.15, .2, 1], ayL=[.24, .16, .46], fL=[16, 0, 0], zL=[.4, .8, .7], elL=[.44, .26, .36], elR=[-.44, .22, .30], wL=0, wR=0, kL=.3, kR=.3)))
        a.append((t7, dict(kal=[0, 0, 0], gov=[8, 0, 0], gog=[20, 0, 0], bas=[10, 0, 0], ayR=[-.13, -.52, .60], fR=[12, 0, 0], ayL=[.15, -.50, .84], fL=[6, 0, 0], zL=[.15, .2, 1], elL=[.56, .46, .74], elR=[-.56, .44, .58], pL=[.2, .1, -1], pR=[-.2, .1, -1], **SAL('L'), **SAL('R'))))
    kut = [[-3, 3, 0, .25 if duvar else 3, 0, h]]
    return klip(a, T[-1], int(round(T[-1]*50))+1, lambda t_: y(t_, hiz if hiz > 2.6 else 0)) + (dict(kutu=kut, kenar=h, evre=[q/T[-1] for q in T]),)
# ---- yerdeki hareketler (kök uzayı: y yerden, z ileri) ----
Y = .136 # düz basan ayağın bilek yüksekliği
ESKI = {}; ASIL = '0c411fea'
def eski(dosya, ad): # uçların bağlandığı durağan duruşlar hep asıl dosyadan okunur
    if dosya not in ESKI: # bu araç dosyayı değiştirmeden önceki hâl (ikinci çalıştırma birincinin üstüne binmesin)
        with tempfile.NamedTemporaryFile(suffix='.glb') as t: t.write(subprocess.run(['git', '-C', UN, 'show', f'{ASIL}:./Assets/SonCephe/Art/Web/Klip/{dosya}.glb'], capture_output=True, check=True).stdout); t.flush(); ESKI[dosya] = oku(dosya, t.name)
    return ESKI[dosya][ad]
def bagla(x, H, Q, bas=None, son=None, pay=(.14, .2)):
    """Klibin başını ve sonunu komşu klibin duruşuna (kalça, dönüş) akıtır."""
    s = x / x[-1]
    for uc, w in ((bas, 1 - yum(0, pay[0], s)), (son, yum(1 - pay[1], 1, s))):
        if uc is not None: H, Q = karistir((H, Q), (np.tile(uc[0], (len(x), 1)), np.tile(uc[1], (len(x), 1, 1))), w)
    return H, Q
def yerde(KEY, sure, n, bas=None, son=None, pay=(.14, .2)):
    x, H, Q, E, KA = klip(KEY, sure, n); H, Q = bagla(x, H, Q, bas, son, pay); E = np.array([eklem(h, q) for h, q in zip(H, Q)]); return x, H, Q, E, KA, {}
def eklem(h, q):
    G = K.dunya(L, q); P = []
    for i, b in enumerate(L): P.append(np.asarray(h, float) if b['ust'] < 0 else P[b['ust']] + qR(G[b['ust']]) @ np.array(b['p'], float))
    return np.array(P)
def kare(k, i): return k[1][i], k[2][i]
AYAK = dict(ayL=[.14, Y, -.02], ayR=[-.12, Y, 0], fL=[0, 0, 0], fR=[0, 0, 0])
COM = dict(kal=[0, .41, -.15], gov=[20, 0, 0], gog=[24, 0, 0], bas=[-7, 0, 0], ayL=[.17, Y, .13], ayR=[-.17, Y, -.03], fL=[0, 3, 0], fR=[4, -3, 0], zL=[.32, .3, 1], zR=[-.32, .3, 1], elL=[.20, .50, .29], elR=[-.20, .50, .26], pL=[.8, -.2, -.6], pR=[-.8, -.2, -.6], kL=.35, kR=.35)
def combekle():
    nef = lambda g: dict(COM, kal=[0, .41 + .004*g, -.15], gog=[24 - 1.2*g, 0, .5*g], bas=[-7 + .8*g, 2.5*g, 0]); S = 3.8
    return yerde([(0, nef(0)), (S*.25, nef(1)), (S*.5, nef(0)), (S*.75, nef(-1)), (S, nef(0))], S, 58)
DIZ = dict(kal=[0, .53, -.10], gov=[4, 0, 0], gog=[12, 0, 0], bas=[0, 0, 0], ayL=[.15, Y, .24], fL=[0, 0, 0], zL=[.15, .3, 1], ayR=[-.15, .17, -.50], fR=[78, 0, 0], tR=42, zR=[-.18, -.3, 1], elL=[.20, .80, .32], elR=[-.22, .74, .26], pL=[.7, -.6, -.6], pR=[-.7, -.6, -.6])
DORT = dict(kal=[0, .455, -.20], gov=[64, 0, 0], gog=[79, 0, 0], bas=[18, 0, 0], ayL=[.17, .15, -.52], fL=[80, 0, 0], tL=40, zL=[.18, -.3, 1], ayR=[-.17, .15, -.52], fR=[80, 0, 0], tR=40, elL=[.25, .05, .52], elR=[-.25, .05, .46], pL=[.8, .1, -1], pR=[-.8, .1, -1], **DUZ('L'), **DUZ('R'))
INIS_ = dict(kal=[0, .29, .03], gov=[76, 0, 0], gog=[70, 0, 0], bas=[10, 0, 0], ayL=[.19, .15, -.69], ayR=[-.19, .15, -.69], fL=[84, 0, 0], fR=[84, 0, 0], elL=[.27, .05, .56], elR=[-.27, .05, .54], pL=[1, .5, -.8], pR=[-1, .5, -.8])
def yat(com):
    y = eski('yat', 'YatBek'); son = kare(y, 0); S = .75 if com else .92; b = com_kare() if com else kare(eski('yat', 'YatDik'), 0); k = [(0, dict(COM)) if com else (0, dict(AYAK, kal=[0, .975, .01], elL=[.24, .88, .02], elR=[-.24, .88, .02]))]
    if com: k += [(.20*S, dict(DIZ, kal=[0, .50, -.10], gog=[24, 0, 0])), (.48*S, DORT), (.74*S, INIS_), (S, dict(kal=[0, .215, .09]))]
    else: k += [(.15*S, dict(kal=[0, .84, -.06], gov=[14, 0, 0], gog=[20, 0, 0], ayR=[-.13, .24, -.24], fR=[48, 0, 0], tR=35, ayL=[.15, Y+.03, .12], elL=[.28, .82, .22], elR=[-.28, .74, .10])), (.36*S, DIZ), (.60*S, DORT), (.80*S, INIS_), (S, dict(kal=[0, .215, .09]))]
    return yerde(k, S, 24 if com else 34, b, son, (.12, .22))
def kalk(com):
    bas = kare(eski('yat', 'YatBek'), 0); S = .78 if com else .95; it = dict(kal=[0, .30, .04], gov=[76, 0, 0], gog=[66, 0, 0], bas=[10, 0, 0], ayL=[.17, .16, -.72], fL=[72, 0, 0], tL=40, ayR=[-.19, .16, -.60], fR=[80, 0, 0], tR=35, zR=[-.5, .1, 1], zL=[.15, -.2, 1], elL=[.25, .05, .50], elR=[-.25, .05, .47], pL=[.9, .3, -1], pR=[-.9, .3, -1], **DUZ('L'), **DUZ('R'))
    dayan = dict(kal=[0, .40, -.06], gov=[52, 0, 0], gog=[64, 0, 0], bas=[6, 0, 0], ayR=[-.15, Y, .05], fR=[2, 0, 0], tR=0, zR=[-.25, .5, 1], ayL=[.15, .17, -.74], fL=[66, 0, 0], tL=48)
    kop = dict(kal=[0, .56, -.12], gov=[30, 0, 0], gog=[40, 0, 0], bas=[2, 0, 0], ayL=[.15, .20, -.46], fL=[58, 0, 0], tL=45, zL=[.15, 0, 1], elL=[.28, .44, .34], elR=[-.28, .42, .34], pL=[.7, -.1, -1], pR=[-.7, -.1, -1], **SAL('L'), **SAL('R'))
    k = [(0, dict(it, kal=[0, .215, .09], gov=[84, 0, 0], gog=[60, 0, 0], ayL=[.2, .15, -.71], ayR=[-.2, .15, -.71])), (.26*S, it), (.50*S, dayan), (.70*S, kop)]
    k += [(S, dict(COM))] if com else [(.86*S, dict(kal=[0, .86, -.03], gov=[10, 0, 0], gog=[16, 0, 0], bas=[0, 0, 0], ayL=[.14, .19, -.16], fL=[24, 0, 0], tL=20, ayR=[-.13, Y, .02], fR=[0, 0, 0], elL=[.27, .80, .14], elR=[-.27, .78, .16])), (S, dict(AYAK, kal=[0, .975, .01], gov=[0, 0, 0], gog=[0, 0, 0], tL=0, elL=[.24, .88, .02], elR=[-.24, .88, .02]))]
    return yerde(k, S, 24 if com else 34, bas, com_kare() if com else kare(eski('yat', 'KalkDik'), -1), (.2, .12))
def com_kare(): x, H, Q, *_ = combekle(); return H[0], Q[0]
# ---- zıplama ----
HAZIR = dict(kal=[0, .76, -.04], gov=[26, 0, 0], gog=[36, 0, 0], bas=[0, 0, 0], ayL=[.14, Y, .16], ayR=[-.13, .20, -.26], fR=[34, 0, 0], tR=32, zL=[.15, .1, 1], elL=[.36, .72, .34], elR=[-.46, .84, -.40], pL=[.6, -.2, -1], pR=[-.3, .5, -1])
SICRA = dict(kal=[0, .99, .03], gov=[16, 0, 0], gog=[22, 0, 0], bas=[-4, 0, 0], ayL=[.13, .50, .22], fL=[10, 0, 0], zL=[.15, .6, 1], ayR=[-.12, .24, -.36], fR=[56, 0, 0], tR=20, elL=[.26, 1.30, .50], elR=[-.50, 1.06, -.34], pL=[.5, -.9, -.3], pR=[-.3, .4, -1])
HAVA = dict(kal=[0, .99, .01], gov=[10, 0, 0], gog=[16, 0, 0], bas=[0, 0, 0], ayL=[.14, .52, .36], fL=[4, 0, 0], ayR=[-.13, .52, -.44], fR=[62, 0, 0], tR=5, zR=[-.15, -.2, 1], elL=[.56, 1.24, .30], elR=[-.56, 1.22, -.24], pL=[.1, -.5, -1], pR=[-.1, .2, -1])
INECEK = dict(kal=[0, .95, -.02], gov=[14, 0, 0], gog=[20, 0, 0], ayL=[.15, .17, .20], fL=[-4, 0, 0], ayR=[-.14, .19, -.20], fR=[20, 0, 0], tR=10, zR=[-.2, .1, 1], elL=[.58, 1.10, .22], elR=[-.58, 1.10, -.10])
INDI = dict(kal=[0, .68, -.06], gov=[30, 0, 0], gog=[40, 0, 0], bas=[2, 0, 0], ayL=[.15, Y, .20], fL=[0, 0, 0], ayR=[-.14, .17, -.20], fR=[18, 0, 0], tR=16, zL=[.25, .2, 1], zR=[-.25, .2, 1], elL=[.52, .74, .30], elR=[-.52, .72, -.06])
DURUS = dict(AYAK, kal=[0, .98, .01], gov=[0, 0, 0], gog=[3, 0, 0], bas=[0, 0, 0], tR=0, zL=[.15, 0, 1], zR=[-.15, 0, 1], elL=[.24, .88, .03], elR=[-.24, .88, .02], pL=[.6, -.2, -1], pR=[-.6, -.2, -1])
def zip_k(): return yerde([(0, HAZIR), (.05, dict(HAZIR, kal=[0, .78, -.02])), (.1, dict(SICRA, kal=[0, .96, .03], ayL=[.14, .22, .16], ayR=[-.13, .20, -.26]))], .1, 6)
def zip_u(): S = .743; return yerde([(0, dict(SICRA, kal=[0, .96, .03], ayL=[.14, .22, .16], ayR=[-.13, .20, -.26])), (.16*S, SICRA), (.48*S, HAVA), (.70*S, dict(HAVA, ayL=[.14, .44, .34], ayR=[-.13, .44, -.36])), (S, INECEK)], S, 24)
def inis(ad, S, der): k = dict(INDI, kal=[0, der, -.06]); return yerde([(0, INECEK), (.16*S, k), (.34*S, dict(k, kal=[0, der+.02, -.05])), (.72*S, dict(DURUS, kal=[0, .95, -.01], ayR=[-.13, Y, -.06])), (S, DURUS)], S, 26, None, kare(eski('zip', ad), -1), (.1, .2))
def kosu_hava(ad):
    """Koşarak zıplama: kalkış ve iniş eski klibindir, havada çizimdeki duruşa geçer (ön diz yukarıda, arka baldır geride, kollar açık)."""
    t, h, q = eski('zip', ad); n = 30; x = np.linspace(0, t[-1], n); h, q = ornekle((t, h, q), x); sol = '_S_' in ad; p = HAVA if sol else ayna(HAVA); _, H, Q, *_ = klip([(0, p), (t[-1], p)], t[-1], 2); s = x / x[-1]; w = .9 * yum(.06, .34, s) * (1 - yum(.56, .9, s)); h, q = karistir((h, q), (np.tile(H[0], (n, 1)), np.tile(Q[0], (n, 1, 1))), w)
    return x, h, q, np.array([eklem(a, b) for a, b in zip(h, q)]), {}, {}
def ayna(k):
    r = {}
    for a, v in {**VAR, **k}.items():
        if a[-1] in 'LR': v = list(v) if isinstance(v, (list, tuple)) else v; r[a[:-1] + 'LR'['RL'.index(a[-1])]] = ([v[0], -v[1], -v[2]] if a[0] == 'f' else [-v[0], *v[1:]]) if isinstance(v, list) and len(v) == 3 else v
        else: r[a] = [v[0], -v[1], -v[2]] if a in ('gov', 'gog', 'bas') else [-v[0], *v[1:]]
    return r
KLIP = dict(Pencere_Kos=lambda: pencere(5), Pencere_Dur=lambda: pencere(0), Tir_Yuksek_Dur=lambda: tirman(0, 1.8), Tir_Yuksek_Kos=lambda: tirman(4.5, 1.8), Tir_Orta_Dur=lambda: tirman(0, 1.25), Tir_Orta_Kos=lambda: tirman(4.5, 1.25), Duvar_Dur=lambda: tirman(0, 1.6, True), Duvar_Kos=lambda: tirman(4.5, 1.6, True),
            ComBekle=combekle, YatDik=lambda: yat(False), YatCom=lambda: yat(True), KalkDik=lambda: kalk(False), KalkCom=lambda: kalk(True), Dur_K=zip_k, Dur_U=zip_u, Ileri_K=zip_k, Ileri_U=zip_u, In_Normal=lambda: inis('In_Normal', .85, .68), In_Hafif=lambda: inis('In_Hafif', .55, .80),
            **{f'{a}_{y}_U': (lambda ad: lambda: kosu_hava(ad))(f'{a}_{y}_U') for a in ('Yuru', 'Kos', 'Depar') for y in 'SL'})
DOSYA = dict(tir=[a for a in KLIP if a.split('_')[0] in ('Pencere', 'Tir', 'Duvar')], comel=['ComBekle'], yat=['YatDik', 'YatCom', 'KalkDik', 'KalkCom'], zip=[a for a in KLIP if a[-2:] in ('_U', '_K') or a[:3] == 'In_'])
