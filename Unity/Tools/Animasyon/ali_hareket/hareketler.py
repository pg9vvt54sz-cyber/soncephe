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
def ayna(k, tam=True):
    r = {}
    for a, v in ({**VAR, **k} if tam else k).items():
        if a[-1] in 'LR': v = list(v) if isinstance(v, (list, tuple)) else v; r[a[:-1] + 'LR'['RL'.index(a[-1])]] = ([v[0], -v[1], -v[2]] if a[0] == 'f' else [-v[0], *v[1:]]) if isinstance(v, list) and len(v) == 3 else v
        else: r[a] = [v[0], -v[1], -v[2]] if a in ('gov', 'gog', 'bas') else [-v[0], *v[1:]]
    return r
def ters(R): return np.degrees([np.arcsin(np.clip(-R[1, 2], -1, 1)), np.arctan2(R[0, 2], R[2, 2]), np.arctan2(R[1, 0], R[1, 1])]) # eul'un tersi
def depar(ad):
    """Depar (çizim 09-10): basan ayağın yolu eskisidir (hız ölçüsü değişmez); gövde öne yatar, öndeki diz kalçaya çıkar, arkadaki bacak tam açılır, kollar karşılıklı savrulur."""
    t, h, q = eski('ali', ad); n = len(t); H, Q, E = [], [], []
    for i in range(n):
        u = i / (n-1); P = eklem(h[i], q[i]); G = K.dunya(L, q[i]); R = {a: ters(qR(G[NO[a]]) @ G0[NO[a]].T) for a in ('Hips', 'UpperChest', 'Head', 'Left_Foot', 'Right_Foot')}
        k = {a: np.asarray(v, float) for a, v in VAR.items()}; k.update(kal=h[i] + [0, .02 + .025*np.cos(4*np.pi*(u - .30)), -.03], gov=R['Hips']*[0, 1, 1] + [37, 0, 0], gog=R['UpperChest']*[0, 1.5, 1] + [47, 0, 0], bas=R['Head']*[0, 1, 1] + [4, 0, 0])
        for s, o, y in (('L', .86, 1), ('R', .36, -1)):
            d = (u - o + .5) % 1 - .5; a = P[NO[('Left_' if y > 0 else 'Right_') + 'Foot']].copy(); f = R[('Left_' if y > 0 else 'Right_') + 'Foot'].copy(); w = np.exp(-((d + .06) / .095)**2) # ön diz: ayağın öne çıkışından hemen önce
            a += [0, .17*w, .01*w]; k['ay'+s] = a; k['f'+s] = f; k['z'+s] = np.array([.12*y, .25, 1]); k['t'+s] = np.array([26 * yum(.16, .30, a[1]) * (a[2] < -.1)])
            c = .5 - .5*np.cos(2*np.pi*(u - o)); c = c - .12*np.sin(2*np.pi*c)/2 # 1: bu yandaki kol önde (öteki ayakla birlikte)
            S = np.array([.27, .93, -.16]); M = np.array([.34, .78, .28]); F = np.array([.15, 1.17, .70]); e = (1-c)**2*S + 2*c*(1-c)*M + c*c*F; k['el'+s] = e*[y, 1, 1] + [h[i][0], h[i][1]-.81, 0]
            pb, pf = np.array([.75, .75, -.55]), np.array([.35, -1, -.25]); k['p'+s] = (pb + (pf - pb)*yum(.25, .8, c))*[y, 1, 1]; k['w'+s] = np.array([.6]); k['k'+s] = np.array([.14]); k['d'+s] = (1-c)*np.array([.05*y, -.9, -.1]) + c*np.array([-.05*y, .85, .55]); k['a'+s] = np.array([-.9*y, -.15, .1]) # açık el, avuç içe
        q_, p, _ = coz(k); Q.append(q_); E.append(p); H.append(k['kal'])
    Q = np.array(Q); Q[-1], H[-1], E[-1] = Q[0], H[0], E[0]
    for i in range(1, n): Q[i] *= np.where((Q[i]*Q[i-1]).sum(1, keepdims=True) < 0, -1, 1)
    return t, np.array(H), Q, np.array(E), {}, {}
# ---- tam gövdeyle oynayan eylemler (çizim 11-15, 18): dururken bacaklar da oynar, yürürken yalnız belden yukarısı
DUR = dict(DURUS, elL=[.25, .90, .05], elR=[-.25, .90, .04])
def NOKTA(s, yon=-1): return {'d'+s: [0, yon, .25], 'a'+s: [-.2 if s == 'L' else .2, -.1, -1], 'w'+s: .7, 'k'+s: .35} # parmaklar aşağı, avuç geriye
COMEL = dict(kal=[0, .46, -.17], gov=[34, 0, 0], gog=[64, 0, 0], bas=[30, 0, 0], ayL=[.22, Y, .10], ayR=[-.20, Y+.02, -.10], fL=[0, 14, 0], fR=[10, -14, 0], tR=10, zL=[.45, .3, 1], zR=[-.45, .3, 1]) # geniş, derin çömelme
KESE = dict(kal=[0, .95, -.01], gov=[3, 0, 0], gog=[14, 0, 0], bas=[36, 0, 0], ayL=[.20, Y, .06], ayR=[-.19, Y, -.04], fL=[0, 10, 0], fR=[0, -12, 0], tR=0, zL=[.3, 0, 1], zR=[-.3, 0, 1], elL=[.10, 1.00, .27], elR=[-.10, 1.02, .25], pL=[.9, -.5, -.4], pR=[-.9, -.5, -.4], dL=[-.75, -.35, .35], dR=[.75, -.5, .2], aL=[0, -.2, -1], aR=[0, -.2, -1], wL=.8, wR=.8, kL=.5, kR=.55) # iki el beldeki kesede
def al(sol=False):
    S = .9
    k = [(0, DUR), (.12*S, dict(DUR, bas=[30, 0, 0], gog=[10, 0, 0], kal=[0, .94, -.02])),
         (.26*S, dict(COMEL, kal=[0, .72, -.14], gov=[22, 0, 0], gog=[58, -6, 0], bas=[40, 0, 0], ayR=[-.17, Y+.04, -.16], fR=[20, -8, 0], tR=18, elL=[.18, .38, .40], elR=[-.27, .66, .14], pL=[.6, .2, -1], pR=[-.8, .2, -.8], **NOKTA('L'))),
         (.42*S, dict(COMEL, elR=[-.08, .13, .36], elL=[.28, .54, .24], pR=[-.7, .3, -.9], pL=[.9, .2, -.5], dL=[-.3, -.5, .9], aL=[0, -1, -.3], wL=.6, kL=.35, **NOKTA('R'))),
         (.52*S, dict(kal=[0, .49, -.17], elR=[-.08, .17, .35], kR=.75)),
         (.74*S, dict(KESE, kal=[0, .84, -.06], gov=[12, 0, 0], gog=[26, 0, 0], elL=[.11, .86, .30], elR=[-.10, .88, .28], ayR=[-.19, Y+.02, -.06])),
         (.88*S, KESE), (S, DUR)]
    if sol: k = [(t, ayna(v, False)) for t, v in k] # sağ elde silah varken sol el alır
    return yerde(k, S, 46)
def al_silah():
    S = 1.
    alcak = dict(kal=[0, .70, -.16], gov=[22, 0, 0], gog=[42, 0, 0], bas=[20, 0, 0], ayL=[.20, Y, .22], ayR=[-.19, Y, -.20], fL=[0, 10, 0], fR=[6, -16, 0], tR=4, elR=[-.16, .55, .26], elL=[.06, .44, .58], pR=[-.7, .1, -1], pL=[.7, -.3, -.6], dR=[.1, -.5, 1], aR=[1, -.1, .1], dL=[-.3, -.3, 1], aL=[0, .9, .3], wR=.8, wL=.8, kR=.8, kL=.6)
    k = [(0, DUR), (.10*S, dict(DUR, bas=[26, 0, 0], gog=[10, 0, 0], kal=[0, .94, -.02])),
         (.34*S, dict(COMEL, kal=[0, .46, -.17], elR=[-.10, .15, .44], elL=[.28, .58, .26], pR=[-.7, .3, -.9], pL=[.9, .2, -.5], dL=[-.3, -.5, .9], aL=[0, -1, -.3], wL=.6, kL=.35, dR=[.1, -.4, 1], aR=[.4, -1, .1], wR=.9, kR=.25)),
         (.44*S, dict(elR=[-.10, .17, .42], elL=[.10, .26, .56], kR=.85, dL=[-.2, -.5, 1], aL=[0, -1, .2], wL=.8, kL=.5)),
         (.66*S, alcak),
         (.86*S, dict(alcak, kal=[0, .92, -.03], gov=[6, 0, 0], gog=[16, 0, 0], bas=[8, 0, 0], ayR=[-.17, Y, -.12], elR=[-.17, .96, .20], elL=[.10, .84, .42])),
         (S, dict(DUR, elR=[-.15, 1.02, .22], elL=[.14, .88, .36], dR=[.3, -.5, .8], aR=[1, 0, .1], dL=[-.3, -.1, 1], aL=[0, .9, .3], wR=.8, wL=.8, kR=.8, kL=.6))]
    return yerde(k, S, 50)
TEK = dict(kal=[0, .50, -.14], gov=[10, 0, 0], gog=[26, 0, 0], bas=[20, 0, 0], ayL=[.17, Y, .20], fL=[0, 6, 0], zL=[.25, .3, 1], ayR=[-.15, .17, -.54], fR=[80, 0, 0], tR=42, zR=[-.22, -.3, 1]) # sağ diz yerde
RIM = .42 # sandığın ağzı
def sandik_ac():
    S = 1.; k = [(0, DUR), (.22*S, dict(DUR, kal=[0, .78, -.10], gov=[16, 0, 0], gog=[30, 0, 0], bas=[26, 0, 0], ayR=[-.14, .20, -.30], fR=[44, 0, 0], tR=34, ayL=[.16, Y+.02, .14], elL=[.26, .74, .34], elR=[-.26, .72, .30])),
        (.46*S, dict(TEK, elL=[.24, RIM, .50], elR=[-.24, RIM, .50], pL=[.9, -.1, -.6], pR=[-.9, -.1, -.6], dL=[-.1, .1, 1], dR=[.1, .1, 1], aL=[0, .9, .4], aR=[0, .9, .4], wL=.8, wR=.8, kL=.55, kR=.55)),
        (.78*S, dict(gog=[20, 0, 0], bas=[16, 0, 0], elL=[.26, .74, .56], elR=[-.26, .74, .56], dL=[-.1, .8, .6], dR=[.1, .8, .6], aL=[0, .5, 1], aR=[0, .5, 1])), (S, SEC(0))]
    return yerde(k, S, 50)
def SEC(u): a = 2*np.pi*u; return dict(TEK, gog=[52 + 3*np.sin(a), 4*np.sin(2*a), 0], bas=[38, 4*np.sin(2*a), 0], kal=[0, .50, -.10], elL=[.28, RIM+.05, .42], pL=[.9, .1, -.6], dL=[-.5, -.1, 1], aL=[0, -1, .1], wL=.9, kL=.5, elR=[-.06 + .09*np.sin(2*a), .33 + .07*np.cos(a), .52 + .05*np.sin(a)], pR=[-.8, .3, -.8], dR=[.1, -1, .5], aR=[.3, -.2, -1], wR=.7, kR=.4 + .25*np.sin(a))
def sandik_sec(): S = 2.4; return yerde([(S*u/8, SEC(u/8)) for u in range(9)], S, 49)
def sandik_koy():
    S = .8; yari = dict(KESE, kal=[0, .74, -.12], gov=[18, 0, 0], gog=[34, 0, 0], bas=[40, 0, 0], ayL=[.20, Y, .16], ayR=[-.19, Y, -.22], fR=[6, -12, 0], tR=4, elL=[.11, .78, .30], elR=[-.10, .80, .28])
    return yerde([(0, SEC(0)), (.34*S, dict(yari, kal=[0, .60, -.14], ayR=[-.17, .17, -.36], fR=[40, -8, 0], tR=30)), (.56*S, yari), (.84*S, KESE), (S, DUR)], S, 40)
# bomba: 01 hazırlık, 02 geri açılma, 03 bırakma, 04 toparlanma (sol ayak önde, sağ el atar)
BT = dict(kal=[0, .955, 0], gov=[2, 0, 0], gog=[8, 0, 0], bas=[22, 0, 0], ayL=[.19, Y, .05], ayR=[-.18, Y, -.05], fL=[0, 12, 0], fR=[0, -14, 0], tR=0, tL=0, zL=[.3, 0, 1], zR=[-.3, 0, 1], elR=[-.07, 1.16, .27], elL=[.06, 1.18, .30], pR=[-.9, -.6, -.3], pL=[.9, -.6, -.3], dR=[.6, .6, .5], dL=[-.6, .6, .4], aR=[.5, 0, -1], aL=[-.5, 0, -1], wR=.8, wL=.8, kR=.75, kL=.55)
BG = dict(kal=[0, .76, -.08], gov=[6, -38, 0], gog=[-2, -62, 0], bas=[2, -6, 0], ayL=[.13, Y, .42], ayR=[-.15, .19, -.60], fL=[0, 4, 0], fR=[28, -42, 0], tR=26, zL=[.15, .2, 1], zR=[-.6, .1, .8], elR=[-.34, 1.50, -.44], pR=[-.5, -.7, -.5], dR=[.1, 1, .1], aR=[.3, .1, 1], wR=.7, kR=.75, elL=[.16, 1.38, .62], pL=[.8, -.5, .1], dL=[-.1, .25, 1], aL=[-.1, -1, .1], wL=.8, kL=.2)
BB = dict(kal=[0, .80, .14], gov=[14, 6, 0], gog=[24, 24, -4], bas=[-4, 0, 0], ayL=[.13, Y, .42], fL=[0, 4, 0], ayR=[-.14, .30, -.52], fR=[62, -14, 0], tR=30, zR=[-.25, 0, 1], elR=[-.16, 1.66, .66], pR=[-.7, -.4, .1], dR=[0, .6, 1], aR=[0, -.8, .6], wR=.8, kR=.15, elL=[.40, .98, -.16], pL=[.8, .1, -1], dL=[.2, -1, -.2], aL=[-1, 0, 0], wL=.5, kL=.3)
BS = dict(BB, kal=[0, .74, .12], gov=[28, 12, 0], gog=[48, 30, 0], bas=[4, 0, 0], ayR=[-.13, .22, -.40], fR=[46, -10, 0], elR=[.04, .62, .62], pR=[-.8, .2, -.6], dR=[.2, -.9, .5], aR=[.9, -.1, -.3], wR=.5, elL=[.40, .86, -.24])
def bomba_tut():
    S = 3.8; n = lambda g: dict(BT, kal=[0, .955 + .003*g, 0], gog=[8 - g, 0, 0], bas=[22 - g, 3*g, 0]); return yerde([(S*u/4, n([0, 1, 0, -1, 0][u])) for u in range(5)], S, 77)
def bomba_ger(): # ilk .23 sn adım ve açılma, sonra bekleme (kod evreyi böyle sürer)
    S = 1.9; n = lambda g: dict(BG, kal=[0, .76 + .004*g, -.08], gog=[-2 - g, -62, 0]); return yerde([(S*u/4, n([0, 1, 0, -1, 0][u])) for u in range(5)], S, 39)
def bomba_ac(): # hazırlıktan geri açılmaya: sol ayak öne adım atar
    S = .26; ara = dict(BG, kal=[0, .87, -.06], gov=[4, -22, 0], gog=[2, -40, 0], ayL=[.16, .22, .26], ayR=[-.17, .15, -.30], fR=[10, -30, 0], tR=8, elR=[-.34, 1.24, -.16], elL=[.16, 1.28, .48]); return yerde([(0, BT), (.5*S, ara), (S, BG)], S, 20)
def bomba_at():
    S = .74; itis = dict(BG, kal=[0, .78, .05], gov=[10, -8, 0], gog=[8, -14, 0], bas=[-2, 0, 0], ayR=[-.15, .24, -.58], fR=[44, -26, 0], elR=[-.38, 1.70, .02], pR=[-.9, -.2, .3], elL=[.34, 1.20, .30])
    return yerde([(0, BG), (.15*S, itis), (.28*S, BB), (.52*S, BS), (.68*S, dict(BS, kal=[0, .80, .08], gog=[36, 20, 0], gov=[20, 8, 0])), (.86*S, dict(DUR, kal=[0, .92, .02], gog=[10, 4, 0], ayL=[.15, Y, .20], ayR=[-.13, .20, -.16], fR=[24, 0, 0], tR=20)), (S, DUR)], S, 46)
# ---- bayılma, yaralı sürünme (çizim 11) ve kaldırma (çizim 15)
DIRSEK = lambda s: {'d'+s: [0, .02, 1], 'a'+s: [0, -1, 0], 'w'+s: .9, 'k'+s: .15, 'p'+s: [.55 if s == 'L' else -.55, -1, -.9]} # ön kol yerde
def SUR(u): # evre 0: sol diz öne basar
    R = .45; k = dict(kal=[0, .40 + .012*np.cos(4*np.pi*u), -.16], gov=[72, 0, 0], gog=[95, 7*np.sin(2*np.pi*u), 0], bas=[8, 0, 0])
    for s, y, o in (('L', 1, 0), ('R', -1, .5)):
        for uz, o2 in (('ay', o), ('el', o + .5)):
            f = (u - o2) % 1; ile = 1 - f/.56 if f < .56 else yum(.56, 1, f); kalk = 0 if f < .56 else np.sin(np.pi*(f-.56)/.44)
            if uz == 'ay': k['ay'+s] = [y*(.15 + .05*ile), .158 + .05*kalk, -.84 + R*ile]; k['f'+s] = [80, -6*y, 0]; k['t'+s] = 42; k['z'+s] = [.25*y, -.45 + .5*ile, 1]
            else: k['el'+s] = [y*(.23 + .03*kalk), .055 + .10*kalk, .22 + R*ile]; w = yum(.35, .8, ile); k['p'+s] = [y*(.9 - .35*w), .3 - 1.3*w, -1]; k['d'+s] = [-.1*y, .02, 1]; k['a'+s] = [0, -1, 0]; k['w'+s] = .9 - .5*kalk; k['k'+s] = .15 + .5*w
    return k
def yarali_surun(): S = 1.; return yerde([(S*u/24, SUR(u/24)) for u in range(25)], S, 41)
def yarali_bekle(): S = 3.; return yerde([(S*u/4, (lambda g: dict(SUR(.14), kal=[0, .40 + .006*g, -.16], gog=[95 - 1.5*g, 5, 0], bas=[6 + 2*g, 5*g, 0]))([0, 1, 0, -1, 0][u])) for u in range(5)], S, 46)
DIZLER = dict(kal=[0, .50, -.16], gov=[30, 0, 0], gog=[50, 0, 0], bas=[36, 0, 0], ayL=[.16, .15, -.52], fL=[80, 0, 0], tL=40, zL=[.2, -.3, 1], ayR=[-.16, .15, -.54], fR=[80, 0, 0], tR=40, zR=[-.2, -.3, 1], elL=[.24, .24, .44], elR=[-.26, .22, .34], pL=[.8, .1, -1], pR=[-.8, .1, -1], dL=[.1, -.9, .6], dR=[-.1, -.9, .6], aL=[0, -.4, -1], aR=[0, -.4, -1], wL=.7, wR=.7, kL=.25, kR=.25)
KAPAN = dict(DIZLER, kal=[0, .50, -.30], gov=[76, 0, 0], gog=[110, 0, 0], bas=[62, 0, 0], ayL=[.17, .15, -.60], ayR=[-.17, .15, -.62], elL=[.22, .06, .42], elR=[-.22, .06, .36], **DIRSEK('L'), **DIRSEK('R'))
def bayil():
    S = 1.25; denge = dict(DUR, kal=[0, .76, -.10], gov=[30, 0, 0], gog=[54, -8, 4], bas=[34, 0, 0], ayL=[.15, Y, .14], ayR=[-.14, .20, -.34], fR=[42, 0, 0], tR=34, zL=[.15, .2, 1], elL=[.26, .58, .56], pL=[.6, -.3, -1], elR=[-.42, .82, -.34], pR=[-.5, .5, -.6], dL=[0, -.9, .5], aL=[-.2, -.3, -1], wL=.6, kL=.2, kR=.2)
    return yerde([(0, DUR), (.24*S, denge), (.48*S, DIZLER), (.72*S, KAPAN), (.84*S, dict(KAPAN, kal=[0, .46, -.26], bas=[40, 0, 0], gog=[100, 0, 0])), (S, SUR(.14))], S, 64)
DESTEK = dict(kal=[0, .50, -.14], gov=[6, 0, 0], gog=[22, -6, 0], bas=[4, 0, 0], ayR=[-.16, Y, .22], fR=[0, -6, 0], tR=0, zR=[-.22, .3, 1], ayL=[.15, .17, -.52], fL=[80, 0, 0], tL=42, zL=[.2, -.3, 1], elL=[.14, .98, .62], pL=[.7, -.8, -.2], dL=[-.1, .05, 1], aL=[0, -1, .2], wL=.8, kL=.3, elR=[-.16, .60, .36], pR=[-.9, .1, -.4], wR=.3, kR=.35)
def kaldir():
    S = 4.; yak = dict(DUR, kal=[0, .80, -.02], gov=[22, 0, 0], gog=[42, 0, 0], bas=[8, 0, 0], ayR=[-.14, Y, .18], ayL=[.15, .26, -.38], fL=[52, 0, 0], tL=36, zR=[-.15, .2, 1], elL=[.22, .78, .62], elR=[-.22, .70, .48], pL=[.7, -.5, -.6], pR=[-.7, -.5, -.6], kL=.15, kR=.15)
    cek = dict(kal=[0, .76, -.18], gov=[14, 0, 0], gog=[32, 0, 0], bas=[10, 0, 0], ayR=[-.24, Y, .10], fR=[0, -20, 0], ayL=[.26, Y, -.06], fL=[0, 20, 0], tL=0, zL=[.45, .2, 1], zR=[-.45, .2, 1], elL=[.16, 1.12, .58], pL=[.9, -.4, -.3], elR=[-.06, .98, .46], pR=[-.9, -.5, -.2], dR=[.3, .5, 1], aR=[1, 0, -.2], wR=.8, kR=.75, dL=[-.2, 0, 1], aL=[0, -1, .1], wL=.8, kL=.35)
    yan = dict(DUR, kal=[0, .95, 0], gog=[9, 8, 0], bas=[6, 20, 0], ayL=[.15, Y, -.08], ayR=[-.15, Y, .10], elL=[.44, 1.02, .22], pL=[.9, -.5, -.6], wL=.4, elR=[-.30, .90, .06])
    return yerde([(0, DUR), (.35, yak), (.85, DESTEK), (1.5, dict(DESTEK, gog=[24, -6, 0], bas=[8, 4, 0])), (2.15, DESTEK), (2.65, dict(cek, kal=[0, .66, -.18], elL=[.16, .96, .60], elR=[-.06, .78, .50])), (3.15, cek), (3.6, yan), (4., yan)], S, 101)
def yarali_kalk(): # kaldırılan kişi
    S = 4.; dik = dict(DIZLER, kal=[0, .46, -.28], gov=[2, 0, 0], gog=[8, 0, 0], bas=[6, 20, 0], elL=[.20, .48, .06], elR=[-.20, .48, .06], pL=[.9, .1, -.5], pR=[-.9, .1, -.5], dL=[-.2, -.5, 1], dR=[.2, -.5, 1], aL=[0, -1, -.3], aR=[0, -1, -.3])
    tek = dict(kal=[0, .52, -.16], gov=[8, 0, 0], gog=[26, 0, 0], bas=[-4, 8, 0], ayR=[-.16, Y, .22], fR=[0, -6, 0], tR=0, zR=[-.25, .3, 1], ayL=[.15, .17, -.54], fL=[80, 0, 0], tL=42, elR=[-.06, .92, .44], pR=[-.9, -.4, -.3], dR=[.2, .7, .8], aR=[1, 0, -.2], wR=.8, kR=.75, elL=[.28, .46, .16], pL=[.9, 0, -.6], wL=.2, kL=.3)
    son = dict(DUR, kal=[0, .93, 0], gog=[14, 0, -4], bas=[12, -14, 0], ayL=[.15, Y, .08], ayR=[-.15, Y, -.06], elR=[-.46, 1.34, .16], pR=[-.4, -.6, -.8], wR=.3, elL=[.30, .88, .08])
    dort = dict(DORT, kal=[0, .47, -.24], bas=[66, 0, 0])
    return yerde([(0, SUR(.14)), (.55, dort), (.9, dort), (1.45, dik), (2.2, dik), (2.75, tek), (3.1, dict(tek, kal=[0, .66, -.10], ayL=[.15, .19, -.46], fL=[66, 0, 0], elR=[-.06, 1.02, .42])), (3.6, son), (4., dict(DUR, kal=[0, .965, 0], gog=[6, 0, 0], elR=[-.27, .96, .08]))], S, 101)
KLIP = dict(Bayil=bayil, Yarali_Surun=yarali_surun, Yarali_Bekle=yarali_bekle, Yarali_Kalk=yarali_kalk, Kaldir=kaldir, Al=al, Al_Sol=lambda: al(True), Al_Silah=al_silah, Sandik_Ac=sandik_ac, Sandik_Sec=sandik_sec, Sandik_Koy=sandik_koy, Bomba_Tut=bomba_tut, Bomba_Ac=bomba_ac, Bomba_Ger=bomba_ger, Bomba_At=bomba_at, **{a: (lambda ad: lambda: depar(ad))(a) for a in ('Depar_I', 'Depar_IS', 'Depar_IL')}, Pencere_Kos=lambda: pencere(5), Pencere_Dur=lambda: pencere(0), Tir_Yuksek_Dur=lambda: tirman(0, 1.8), Tir_Yuksek_Kos=lambda: tirman(4.5, 1.8), Tir_Orta_Dur=lambda: tirman(0, 1.25), Tir_Orta_Kos=lambda: tirman(4.5, 1.25), Duvar_Dur=lambda: tirman(0, 1.6, True), Duvar_Kos=lambda: tirman(4.5, 1.6, True),
            ComBekle=combekle, YatDik=lambda: yat(False), YatCom=lambda: yat(True), KalkDik=lambda: kalk(False), KalkCom=lambda: kalk(True), Dur_K=zip_k, Dur_U=zip_u, Ileri_K=zip_k, Ileri_U=zip_u, In_Normal=lambda: inis('In_Normal', .85, .68), In_Hafif=lambda: inis('In_Hafif', .55, .80),
            **{f'{a}_{y}_U': (lambda ad: lambda: kosu_hava(ad))(f'{a}_{y}_U') for a in ('Yuru', 'Kos', 'Depar') for y in 'SL'})
DOSYA = dict(el=['Al', 'Al_Sol', 'Al_Silah', 'Sandik_Ac', 'Sandik_Sec', 'Sandik_Koy', 'Bomba_Tut', 'Bomba_Ac', 'Bomba_Ger', 'Bomba_At', 'Bayil', 'Yarali_Surun', 'Yarali_Bekle', 'Yarali_Kalk', 'Kaldir'], ali=['Depar_I', 'Depar_IS', 'Depar_IL'], tir=[a for a in KLIP if a.split('_')[0] in ('Pencere', 'Tir', 'Duvar')], comel=['ComBekle'], yat=['YatDik', 'YatCom', 'KalkDik', 'KalkCom'], zip=[a for a in KLIP if a[-2:] in ('_U', '_K') or a[:3] == 'In_'])

DONGU = ('Sandik_Sec', 'Bomba_Tut', 'Bomba_Ger', 'Yarali_Surun', 'Yarali_Bekle') # kendi üstüne dönen klipler
