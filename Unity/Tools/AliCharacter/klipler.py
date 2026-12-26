# Ali'nin Unity klip listesi: gerçek kayıtlar + onlardan türetilenler. kur(I,V) → {kategori: {ad: Klip}}; her klibin 'kay' alanı kaynağı söyler.
import os
from iskelet import *
Yv = np.array([0, 1., 0]); v3 = lambda *a: np.array(a, float)
def hiz(kl): # ayak basarken gövdeye göre gerideki hız = klibin kaymadan gittiği hız (m/sn)
    W, P = kl.fk(); L = []
    for y in ('Left', 'Right'):
        p = P[y + '_Toes'] * OLC; d = (np.roll(p, -1, 0) - np.roll(p, 1, 0)) * FPS / 2; m = p[:, 1] <= np.quantile(p[:, 1], .3); L.append(np.linalg.norm(d[m][:, [0, 2]].mean(0)))
    return float(np.mean(L))
def evrele(kl): # döngü, sol ayağın orta basışında başlar: Blend Tree'de bütün yönler aynı adımda karışır
    W, P = kl.fk(); f = np.fft.fft(P['Left_Toes'][:, 1] - P['Right_Toes'][:, 1])[1]; o = (np.pi - np.angle(f)) / (2 * np.pi) * kl.K; r = evre(kl, np.arange(kl.K) + o); r.dongu = True; r.v = kl.v; return r
def boy(kl, K, dongu=None): d = kl.dongu if dongu is None else dongu; o = evre(kl, np.arange(K) * (kl.K / K if d else (kl.K - 1) / (K - 1))); o.dongu = d; return o
def alcalt(kl, y): # kalça y yüksekliğine iner, ayaklar yerinde kalır (dizler bükülür)
    W, P = kl.fk(); A = {s: P[s + '_Foot'].copy() for s in ('Left', 'Right')}; F = {s: W[s + '_Foot'] for s in A}; h = P['Hips'].copy(); h[:, 1] += y - h[:, 1].mean(); o = kl.kopya(); o.kalca_koy(h)
    for s in A: o = uzuv(o, s, A[s], F[s], ip=v3(.12 if s == 'Left' else -.12, 0, 1))
    return o
def ustkoy(kl, src, i=None): # gövdenin dünya dönüşü ve kolların yereli src'den: kalça ne yaparsa yapsın gövde yana yatmaz
    s = tekrar(src, i, kl.K) if i is not None else boy(src, kl.K); o = kl.kopya(); W, _ = kl.fk(); Ws, _ = s.fk()
    for k in GOVDE: o.dunya_koy(k, W, Ws[k])
    for k in UST(kl.I):
        if k not in GOVDE: o.Q[k] = s.Q[k]
    return o
TT = {e['silah']: e for e in json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/SonCephe/Data/Tutus/tutus_unity.json')))['eller'] if e['karakter'] == 'Erkek'}
def kavra(I, silah, y): # ölçülmüş tutuş (Unity uzayı) → bu uzay: bileğin silahtaki yeri (model birimi) ve elin dünya dönüşü (silah birimken)
    e = TT[silah][y]; W, P = Klip(I, {k: Ro.from_quat(I.dq[k].as_quat()[None]) for k in I.kem}, I.dp['Hips'][None], False).fk(); q = e['r']; return np.array(e['p']) * [-1, 1, 1] / OLC, Ro.from_quat([q[0], -q[1], -q[2], q[3]]) * W[('Right' if y == 'R' else 'Left') + '_Hand'][0]
def tut(kl, G, D=None, silah='M416', yat=None): # silahın kabzası G'de, dönüşü D: iki el ölçülmüş tutuş yerlerine oturur
    pr, qr = kavra(kl.I, silah, 'R'); pl, ql = kavra(kl.I, silah, 'L'); G = np.broadcast_to(G, (kl.K, 3)); D = Ro.identity(kl.K) if D is None else D
    return uzuv(uzuv(kl, 'Right', G + D.apply(pr), D * qr, False, v3(-1, -.1, -.1) if yat else v3(-.8, -1, -.25)), 'Left', G + D.apply(pl), D * ql, False, v3(1, -.35, .1) if yat else v3(.55, -1, .1))

def silah_yeri(kl, silah='M416'): pr, qr = kavra(kl.I, silah, 'R'); W, P = kl.fk(); D = W['Right_Hand'] * qr.inv(); return P['Right_Hand'] - D.apply(pr), D
def nefes(kl, K, g=1.2, tur=1): # duran pozdan nefes alan döngü
    o = tekrar(kl, 0, K); W, _ = o.fk(); f = np.sin(np.arange(K) / K * 2 * np.pi * tur); 
    for k, a in (('Chest', .5), ('UpperChest', 1.)): o.dunya_koy(k, W, Eul('x', -g * a * f, degrees=True) * W[k])
    o.dongu = True; return o
def yerinde_don(duz, der, K): # yerinde dönüş: kök oyunda döner, basan ayak yere göre sabit kalır, ayaklar sırayla adım atar
    o = tekrar(duz, 0, K); W, P = o.fk(); t = np.arange(K) / (K - 1); th = der * yum(t); n = 2 if abs(der) > 100 else 1; ilk = ('Left', 'Right') if der > 0 else ('Right', 'Left')
    for j, s in enumerate(ilk):
        fi, kal = np.zeros(K), np.zeros(K)
        for a in range(n): x = np.clip((t - (a + .04 + j * .44) / n) / (.46 / n), 0, 1); fi += der / n * yum(x); kal += np.sin(np.pi * x)
        R = Eul('y', fi - th, degrees=True); f = P[s + '_Foot']; p = R.apply(f); p[:, 1] = f[:, 1] + .055 * kal; o = uzuv(o, s, p, R * W[s + '_Foot'], ip=R.apply(np.tile(v3(0, 0, 1), (K, 1))))
    W, _ = o.fk(); [o.dunya_koy(k, W, Eul('y', np.sign(der) * a * np.sin(np.pi * t), degrees=True) * W[k]) for k, a in (('Spine', 4), ('Chest', 8), ('UpperChest', 12))]; return o
def gecis(a, b, K, ega=None): # pozdan poza (a son hâli, b ilk hâli), ayaklar kayarken hafif kalkar
    t = np.arange(K) / (K - 1); return karis(a if a.K == K else tekrar(a, a.K - 1, K), b if b.K == K else tekrar(b, 0, K), yum(t if ega is None else ega(t)))
def egim(kl, der, eksen): o = kl.kopya(); W, P = kl.fk(); m = P['Hips']; r = Eul(eksen, np.broadcast_to(der, (kl.K,)), degrees=True); o.dunya_koy('Hips', W, r * W['Hips']); return o
def kur(I, V):
    H = {}; al = lambda ad, d=True, s=None: oku(I, V, ad, d, s)
    def koy(kat, ad, kl, kay, yon=False):
        if yon: kl = evrele(kl); kl.v = kl.v or hiz(kl)
        kl.kay = kay; H.setdefault(kat, {})[ad] = kl; return kl
    LR, SAG = (('L', 90), ('R', -90)), 'türetildi: '
    def sekiz(kat, on, F, B, L, R, kay): # dört ana yön + kalçadan çevrilmiş dört çapraz
        F, B, L, R = (koy(kat, f'{on}_{y}', k, z, True) for y, k, z in (('F', F, kay[0]), ('B', B, kay[1]), ('L', L, kay[2]), ('R', R, kay[3])))
        for y, k, d in (('FL', F, 42), ('FR', F, -42), ('BL', B, -42), ('BR', B, 42)): koy(kat, f'{on}_{y}', don(k, d), SAG + f'{on}_{y[0]} + kalça {d}°', True)
    bek = al('Idle'); tut_, ates = al('Rifle_Hold'), al('Fire_Rifle'); rf = np.zeros(1)
    # --- silahsız
    koy('Unarmed', 'Ali_Idle', bek, 'Idle'); sekiz('Unarmed', 'Ali_Walk', al('B_Yuru'), ustkoy(al('Ali_Walk_B'), al('B_Yuru')), al('Ali_Sol_B'), al('Ali_Sag_B'), ('B_Yuru', 'Ali_Walk_B', 'Ali_Sol_B', 'Ali_Sag_B'))
    sekiz('Unarmed', 'Ali_Run', al('Ali_SKos'), al('Run_B'), al('Ali_SolK_B'), al('Ali_SagK_B'), ('Ali_SKos', 'Run_B', 'Ali_SolK_B', 'Ali_SagK_B')); koy('Unarmed', 'Ali_Sprint_F', al('Ali_SDepar'), 'Ali_SDepar', True)
    def basla_dur(kat, on, dur, kos):
        k = kos; K = 14; t = np.arange(K) / (K - 1); a = evre(k, np.arange(K) * 1. - (K - 1)); x = karis(tekrar(dur, 0, K), a, yum(t)); koy(kat, on + '_Run_Start', egim(x, 9 * np.sin(np.pi * t), 'x'), SAG + 'durma → koşu')
        K = 20; t = np.arange(K) / (K - 1); a = evre(k, np.arange(K) * .8); x = karis(a, tekrar(dur, 0, K), yum(t * 1.15)); koy(kat, on + '_Run_Stop', egim(x, -13 * np.sin(np.pi * t) ** 1.3, 'x'), SAG + 'koşu → durma')
        K = 22; t = np.arange(K) / (K - 1); a = evre(k, np.arange(K) * 1.); b = evre(k, np.arange(K) * 1. - (K - 1)); th = 180 * yum((t - .12) / .76); koy(kat, on + '_Run_Turn180', egim(karis(a, b, yum(t)), 0, 'x'), SAG + 'koşu dönüşü'); H[kat][on + '_Run_Turn180'] = alcalt_y(H[kat][on + '_Run_Turn180'], t); H[kat][on + '_Run_Turn180'].kay = SAG + 'koşarken dönüş'
    def alcalt_y(kl, t): W, P = kl.fk(); A = {s: P[s + '_Foot'].copy() for s in ('Left', 'Right')}; h = P['Hips'].copy(); h[:, 1] -= .05 * np.sin(np.pi * t); o = kl.kopya(); o.kalca_koy(h); [o := uzuv(o, s, A[s], ip=v3(0, 0, 1)) for s in A]; return o
    basla_dur('Unarmed', 'Ali', bek, H['Unarmed']['Ali_Run_F']); dons = lambda kat, on, poz: [koy(kat, f'{on}_Turn_{a}', yerinde_don(poz, d, K), SAG + 'yerinde dönüş, ayak IK') for a, d, K in (('L90', 90, 22), ('R90', -90, 22), ('L180', 180, 30), ('R180', -180, 30))]; dons('Unarmed', 'Ali', bek)
    # --- tüfek: bacaklar gerçek kayıt, gövde ve kollar tüfek tutuşunda
    def omuz(kl): W, P = kl.fk(); return np.stack([P['UpperChest'][:, 0] - .095 / OLC, P['Head'][:, 1] + (.078 - .2063) / OLC, P['UpperChest'][:, 2] + (.13 + .2807) / OLC], 1) # dipçik omuz çukurunda, gez göz hizasında (M416)
    aim = lambda kl, ek=(0, 0, 0), D=None: tut(kl, geri(kl, omuz(kl) + np.array(ek), D), D)
    def geri(kl, G, D): # sol kol gergin kalmayacak kadar silahı kendine çeker
        pl = kavra(I, 'M416', 'L')[0]; W, P = kl.fk(); d = np.tile(pl, (kl.K, 1)) if D is None else D.apply(np.tile(pl, (kl.K, 1))); L = .92 * (np.linalg.norm(I.dp['Left_LowerArm']) + np.linalg.norm(I.dp['Left_Hand'])) * I.As; z = 0
        while z < .25 and np.linalg.norm(G + d - v3(0, 0, z) - P['Left_UpperArm'], axis=1).max() > L: z += .005
        return G - v3(0, 0, z)
    al_ = lambda K, x, y=0, z=0: Eul('yxz', np.tile([y, x, z], (K, 1)), degrees=True)
    ready = lambda kl: aim(kl, (.02, -.115, -.05), al_(kl.K, 26, 27)); durus = tekrar(ates, 0, 1); rid = nefes(durus, 78); koy('Rifle', 'Ali_Rifle_Idle', ready(rid), SAG + 'Fire_Rifle duruşu + nefes'); koy('Rifle', 'Ali_Rifle_Aim', aim(rid), SAG + 'Fire_Rifle duruşu, omuzda'); 
    gov = nefes(tut_, 30, .6); R = lambda ad: ustkoy(al(ad), gov); r2 = lambda ad: ready(R(ad))
    sekiz('Rifle', 'Ali_Rifle_Walk', r2('Ali_SYuru'), r2('S_Geri'), r2('S_Sol'), r2('S_Sag'), ('Ali_SYuru', 'S_Geri', 'S_Sol', 'S_Sag')); sekiz('Rifle', 'Ali_Rifle_Run', ready(al('Ali_SIKos')), r2('Run_B'), r2('Ali_SolK'), r2('Ali_SagK'), ('Ali_SIKos', 'Run_B', 'Ali_SolK', 'Ali_SagK'))
    koy('Rifle', 'Ali_Rifle_Sprint_F', (lambda k: aim(k, (.03, -.155, -.06), al_(k.K, 40, 36)))(al('Ali_SIDepar')), 'Ali_SIDepar, silah aşağıda ve gövdeye yakın', True); basla_dur('Rifle', 'Ali_Rifle', H['Rifle']['Ali_Rifle_Idle'], H['Rifle']['Ali_Rifle_Run_F']); dons('Rifle', 'Ali_Rifle', H['Rifle']['Ali_Rifle_Idle'])
    a1 = tekrar(H['Rifle']['Ali_Rifle_Aim'], 0, 8); t = np.arange(8) / 7; tep = np.exp(-t * 4.5) * np.minimum(1, t * 14); fx = lambda kl, silah='M416', g=1., yat=None: (lambda y: tut(kl, y[0] + np.outer(tep, [0, .004 * g, -.02 * g]), Eul('x', -3. * g * tep) * y[1], silah, yat))(silah_yeri(kl, silah)); koy('Rifle', 'Ali_Rifle_Fire', fx(a1), SAG + 'geri tepme')
    def sarjor(poz, bos, silah='M416', taban=None): # sol el: tutamak → şarjör → aşağı çek → bel cebi → yeni şarjör → tak → tutamak (boşsa kurma kolu). Olay anları AliReloadTimeline ile aynı
        pl, ql = kavra(I, silah, 'L'); pm, qm = kavra(I, silah, 'M'); n = 90 if bos else 66; o = tekrar(poz, 0, n); G, D = silah_yeri(o, silah); W, P = o.fk(); u = np.arange(n) / 65; e = np.sin(np.pi * np.arange(n) / (n - 1)) ** .6; T_ = Eul('xz', np.outer(e, [-9, 13])); D = T_ * D; G = G + np.outer(e, [0, -.018, -.012])
        cep = P['Hips'] + v3(.115, .05, .07); alt = pm + v3(.01, -.085, .0); w = lambda p: G + D.apply(np.tile(p, (n, 1))); kl_ = v3(.02, .062, -.035); Y = [(0, w(pl)), (.16, w(pm)), (.22, w(pm)), (.34, w(alt)), (.5, cep), (.66, w(alt)), (.76, w(pm)), (.84, w(pm))] + ([(1.02, w(kl_)), (1.08, w(kl_)), (1.17, w(kl_ - v3(0, 0, .04))), (1.37, w(pl))] if bos else [(1, w(pl))])
        h = Y[0][1].copy(); 
        for (t0, a), (t1, b) in zip(Y, Y[1:]): m = u >= t0 - 1e-9; x = yum((u - t0) / (t1 - t0))[:, None]; h = np.where(m[:, None], a * (1 - x) + b * x, h)
        x = yum(u / .16) * (1 - yum((u - .84) / .16)); q = D * ara(Ro.from_quat(np.tile(ql.as_quat(), (n, 1))), Ro.from_quat(np.tile(qm.as_quat(), (n, 1))), x)
        if taban: h[:, 1] = np.maximum(h[:, 1], taban)
        o = tut(o, G, D, silah, taban); return uzuv(o, 'Left', h, q, False, v3(1, -.2, .1) if taban else v3(.7, -.8, 0))
    koy('Rifle', 'Ali_Rifle_Reload', sarjor(H['Rifle']['Ali_Rifle_Aim'], 0), SAG + 'ölçülmüş şarjör tutuşuyla el yolu'); koy('Rifle', 'Ali_Rifle_Reload_Empty', sarjor(H['Rifle']['Ali_Rifle_Aim'], 1), SAG + 'el yolu + kurma kolu')
    def kusan(kat, ad, son, arka, K, sol=True): # sırttan/belden çekme
        o = karis(tekrar(bek, 0, K), tekrar(son, 0, K), yum(np.arange(K) / (K - 1))); W, P = o.fk(); t = np.arange(K) / (K - 1); a = P['UpperChest'] + arka; Rb = tekrar(bek, 0, K).fk()[1]['Right_Hand']; Rs = tekrar(son, 0, K).fk()[1]['Right_Hand']; x, y = yum(t / .4)[:, None], yum((t - .46) / .5)[:, None]; hed = (Rb * (1 - x) + a * x) * (1 - y) + Rs * y; hed[:, 0] -= .10 * np.sin(np.pi * np.clip((t - .4) / .6, 0, 1)); o = uzuv(o, 'Right', hed, None, False, v3(-1, .3, -.2)); koy(kat, ad + '_Equip', o, SAG + 'sırt/bel → el'); koy(kat, ad + '_Holster', ters(o), SAG + 'el → sırt/bel')
    kusan('Rifle', 'Ali_Rifle', H['Rifle']['Ali_Rifle_Idle'], v3(-.09, .09, -.13), 24)
    # --- tabanca, bıçak, bomba, sağlık, eşya
    ph = al('Pistol_Hold'); G = ph.fk()[1]['Right_Hand'] - kavra(I, 'M1911', 'R')[0]; pa = koy('Pistol', 'Ali_Pistol_Aim', tut(ph, G, None, 'M1911'), 'Pistol_Hold, eller M1911 ölçüsünde'); koy('Pistol', 'Ali_Pistol_Fire', fx(tekrar(pa, 0, 8), 'M1911', 1.7), SAG + 'geri tepme'); koy('Pistol', 'Ali_Pistol_Reload', sarjor(pa, 0, 'M1911'), SAG + 'şarjör el yolu'); koy('Pistol', 'Ali_Pistol_Reload_Empty', sarjor(pa, 1, 'M1911'), SAG + 'şarjör + sürgü')
    pi = tekrar(pa, 0, 60); pi = tut(pi, silah_yeri(pi, 'M1911')[0] + v3(.03, -.11, -.12), al_(60, 32), 'M1911'); pi = nefes(pi, 60); koy('Pistol', 'Ali_Pistol_Idle', pi, SAG + 'Pistol_Hold, aşağıda'); kusan('Pistol', 'Ali_Pistol', pi, v3(-.10, -.30, .02), 18)
    for a, b in (('Slash', 'Knife_Slash_L'), ('Stab', 'Knife_Stab'), ('Attack', 'Knife_Attack')): koy('Melee', 'Ali_Knife_' + a, al(b, 0), b)
    koy('Melee', 'Ali_Throw', al('Grenade_Throw', 0), 'Grenade_Throw'); koy('Interact', 'Ali_Heal_Use', al('Heal_Use', 0), 'Heal_Use'); koy('Interact', 'Ali_Pickup', al('Pickup', 0), 'Pickup'); koy('Interact', 'Ali_Open', al('Loot_Open', 0), 'Loot_Open'); koy('Interact', 'Ali_Interact', al('Interact', 0), 'Interact'); koy('Interact', 'Ali_Inspect', al('Silah_Incele', 0), 'Silah_Incele')
    # --- çömelme: ayakta alınmış gerçek yan/geri adımlar, kalça çömelik yükseklikte; gövde hep E_Bekle'nin dik hâlinde
    eb = al('E_Bekle'); ey = al('E_Yuru'); ky = ey.fk()[1]['Hips'][:, 1].mean(); koy('Crouch', 'Ali_Crouch_Idle', eb, 'E_Bekle'); G = lambda k: ustkoy(alcalt(k, ky), eb, 0)
    sekiz('Crouch', 'Ali_Crouch_Walk', ustkoy(ey, eb, 0), G(al('S_Geri')), G(al('S_Sol')), G(al('S_Sag')), ('E_Yuru', SAG + 'S_Geri alçaltıldı', SAG + 'S_Sol alçaltıldı', SAG + 'S_Sag alçaltıldı')); cy = lambda k: aim(k, (0, -.01, .0)); ca = nefes(cy(eb), 60, .8); koy('Crouch', 'Ali_Crouch_Aim', ca, SAG + 'E_Bekle + omuzda tüfek'); koy('Crouch', 'Ali_Crouch_Fire', fx(tekrar(ca, 0, 8)), SAG + 'geri tepme'); koy('Crouch', 'Ali_Crouch_Reload', sarjor(ca, 0), SAG + 'şarjör el yolu')
    def uzan(kl, K, yer): t = np.arange(K) / (K - 1); w = yum(np.minimum(t / .42, (1 - t) / .5))[:, None]; o = tekrar(kl, 0, K); W, P = o.fk(); [o.dunya_koy(k, W, Eul('x', a * w[:, 0], degrees=True) * W[k]) for k, a in (('Spine', 14), ('Chest', 26), ('UpperChest', 34))]; W, P = o.fk(); return uzuv(o, 'Right', P['Right_Hand'] * (1 - w) + np.array(yer) * w, None, False, v3(-1, .1, -.3))
    koy('Crouch', 'Ali_Crouch_Pickup', uzan(eb, 24, (-.10, .05, .24)), SAG + 'E_Bekle + el IK'); dons('Crouch', 'Ali_Crouch', eb); koy('Crouch', 'Ali_Stand_To_Crouch', al('Egil_Gecis', 0), 'Egil_Gecis'); koy('Crouch', 'Ali_Crouch_To_Stand', al('Kalk_Gecis', 0), 'Kalk_Gecis')
    # --- yatma
    yb = al('Y_Bekle'); koy('Prone', 'Ali_Prone_Idle', yb, 'Y_Bekle'); yl = lambda k, d: don(k, d, geri=.35)
    si, sg = koy('Prone', 'Ali_Prone_Crawl_F', al('Surun_Ileri'), 'Surun_Ileri', True), koy('Prone', 'Ali_Prone_Crawl_B', al('Surun_Geri'), 'Surun_Geri', True)
    for y, k, d in (('L', si, 58), ('R', si, -58), ('FL', si, 32), ('FR', si, -32), ('BL', sg, -32), ('BR', sg, 32)): koy('Prone', 'Ali_Prone_Crawl_' + y, yl(k, d), SAG + f'sürünme {d}°', True)
    koy('Prone', 'Ali_Prone_Crawl_Fast', al('Ali_Prone_Crawl_F', True, 1.4), 'Ali_Prone_Crawl_F', True); W, P = yb.fk(); ps = P['Head'].mean(0) + v3(-.03, (.075 - .2063) / OLC, .19); ps[1] = max(ps[1], .135 / OLC); pa_ = lambda kl: tut(kl, geri(kl, np.tile(ps, (kl.K, 1)), None), yat=1); pm = nefes(pa_(yb), 60, .3); koy('Prone', 'Ali_Prone_Aim', pm, SAG + 'Y_Bekle + tüfek'); koy('Prone', 'Ali_Prone_Fire', fx(tekrar(pm, 0, 8), yat=1), SAG + 'geri tepme')
    koy('Prone', 'Ali_Prone_Reload', sarjor(pm, 0, taban=.03), SAG + 'şarjör el yolu, dirsek yerde'); K = 24; t = np.arange(K) / (K - 1); w = yum(np.minimum(t / .42, (1 - t) / .5))[:, None]; o = tekrar(yb, 0, K); koy('Prone', 'Ali_Prone_Pickup', uzuv(o, 'Right', o.fk()[1]['Right_Hand'] * (1 - w) + (P['Head'].mean(0) * [1, 0, 1] + v3(-.10, .035, .27)) * w, None, False, v3(-1, .3, 0)), SAG + 'Y_Bekle + el IK')
    yg = al('Yat_Gecis', 0); koy('Prone', 'Ali_Stand_To_Prone', yg, 'Yat_Gecis'); koy('Prone', 'Ali_Prone_To_Stand', ters(yg), SAG + 'Yat_Gecis tersten'); f = 4; a = evre(yg, np.arange(f, yg.K)); K = a.K; t = np.arange(K) / (K - 1); c = karis(tekrar(eb, 0, K), a, yum(t / .3)); koy('Prone', 'Ali_Crouch_To_Prone', c, SAG + 'E_Bekle → Yat_Gecis'); koy('Prone', 'Ali_Prone_To_Crouch', ters(c), SAG + 'tersten')
    # --- zıplama, düşme, iniş
    z = al('Ali_Zipla', 0); koy('Jump', 'Ali_Jump_Start', evre(z, np.linspace(0, 8, 9)), 'Ali_Zipla başı'); hav = nefes(evre(z, [z.K * .62]), 24, 2.); koy('Jump', 'Ali_Jump_Air', hav, 'Ali_Zipla havası'); 
    for y, d, e in (('L', -12, 'z'), ('R', 12, 'z'), ('B', -12, 'x')): koy('Jump', 'Ali_Jump_Air_' + y, (lambda k: setattr(k, 'dongu', True) or k)(egim(hav, d, e)), SAG + 'hava duruşu eğik')
    kz = al('B_KosZipla', 0); koy('Jump', 'Ali_Jump_Run', kz, 'B_KosZipla'); koy('Jump', 'Ali_Fall', (lambda k: setattr(k, 'dongu', True) or k)(nefes(al('S_Zipla', 0), 30, 3)), SAG + 'S_Zipla'); koy('Jump', 'Ali_Land_Light', al('Ali_Inis', 0), 'Ali_Inis'); koy('Jump', 'Ali_Land_Hard', al('Jump_Land', 0), 'Jump_Land'); koy('Jump', 'Ali_Land_Roll', al('Roll', 0), 'Roll')
    ra = tekrar(ustkoy(alcalt(al('Ali_SIKos'), .47), gov), 5, 24); ra = aim(ra, (.02, -.09, -.02), al_(24, 22, 30)); koy('Jump', 'Ali_Rifle_Jump_Air', nefes(ra, 24, 1.), SAG + 'dizler bükük, tüfek gövdede'); rs = tekrar(H['Rifle']['Ali_Rifle_Idle'], 0, 1); K = 9; t = np.arange(K) / (K - 1); cmk = alcalt(tekrar(rs, 0, K), .40); koy('Jump', 'Ali_Rifle_Jump_Start', karis(karis(tekrar(rs, 0, K), cmk, np.sin(np.pi * np.clip(t * 1.3, 0, 1))), tekrar(ra, 0, K), yum((t - .55) / .45)), SAG + 'çöküp sıçrama'); K = 14; t = np.arange(K) / (K - 1); cmk = alcalt(tekrar(rs, 0, K), .36); koy('Jump', 'Ali_Rifle_Land', karis(karis(tekrar(ra, 0, K), cmk, yum(t / .3)), tekrar(rs, 0, K), yum((t - .3) / .7)), SAG + 'iniş')
    # --- engel ve tırmanma
    for kat, ad, b in (('Vault', 'Ali_Vault', 'Ali_Atla'), ('Vault', 'Ali_Window', 'Pencere_Gec'), ('Climb', 'Ali_Climb_Onto', 'Ali_Cik'), ('Climb', 'Ali_Climb_Wall', 'Ali_Tirman'), ('Climb', 'Ali_Ledge_Up', 'Kenar_Cik'), ('Climb', 'Ali_Climb_Low', 'Climb_1m')): koy(kat, ad, al(b, 0), b)
    koy('Climb', 'Ali_Ladder', al('Merdiven_Tirman'), 'Merdiven_Tirman'); as_ = evre(al('Kenar_Cik', 0), [10.]); W, P = as_.fk(); sg_ = P['Right_Hand'].copy(); sg_[:, 0] = min(sg_[0, 0], -.17); slh = sg_ * [-1, 1, 1]; as_ = uzuv(uzuv(as_, 'Right', sg_, None, False, v3(-1, -.2, -.4)), 'Left', slh, None, False, v3(1, -.2, -.4)); koy('Climb', 'Ali_Hang_Idle', nefes(as_, 45, 1.5), SAG + 'Kenar_Cik asılı kare, iki el kenarda'); tk = al('Takla', 0); koy('Jump', 'Ali_Roll', tk, 'Takla')
    # --- yüzme: yüzükoyun yönler kalçadan, eğim dalışta gövdeyle verilir
    sf, sd = koy('Swimming', 'Ali_Swim_F', al('Swim_F'), 'Swim_F'), koy('Swimming', 'Ali_Swim_Idle', al('Swim_Idle'), 'Swim_Idle'); koy('Swimming', 'Ali_Swim_Fast', boy(al('Swim_F'), 27), SAG + 'Swim_F hızlı'); t_ = ters(al('Swim_F')); koy('Swimming', 'Ali_Swim_B', boy(egim(t_, -38, 'x'), 54, True), SAG + 'Swim_F tersten, gövde dik'); dn = lambda k, *a: (lambda o: setattr(o, 'dongu', True) or o)(egim(k, *a))
    for y, d in LR: koy('Swimming', 'Ali_Swim_' + y, (lambda o: setattr(o, 'dongu', True) or o)(don(sf, d * .55, geri=.3)), SAG + f'Swim_F {d*.55:.0f}°')
    koy('Swimming', 'Ali_Dive_Down', dn(sf, 42, 'x'), SAG + 'Swim_F aşağı 42°'); koy('Swimming', 'Ali_Dive_Up', dn(sf, -42, 'x'), SAG + 'Swim_F yukarı 42°'); koy('Swimming', 'Ali_Dive_Idle', dn(al('Swim_Idle'), 28, 'x'), SAG + 'Swim_Idle öne'); koy('Swimming', 'Ali_Dive_Start', gecis(sd, sf, 18), SAG + 'suda dönüş'); koy('Swimming', 'Ali_Water_Jump', evre(al('One_Atil', 0), np.arange(0, 20)), 'One_Atil başı'); koy('Swimming', 'Ali_Water_Exit', al('Kenar_Cik', 0, 1.3), 'Kenar_Cik')
    # --- uçak, serbest düşüş, paraşüt
    ff = koy('Parachute', 'Ali_Freefall', al('Freefall'), 'Freefall'); dv = koy('Parachute', 'Ali_Freefall_Dive', dn(al('Dive'), 48, 'x'), SAG + 'Dive 48° aşağı'); koy('Parachute', 'Ali_Freefall_Glide', al('Dive'), 'Dive')
    for y, d in LR: koy('Parachute', 'Ali_Freefall_' + y, dn(ff, -d / 90 * 26, 'z'), SAG + 'Freefall yana yatık')
    ps_ = koy('Parachute', 'Ali_Para_Idle', al('Parachute'), 'Parachute'); koy('Parachute', 'Ali_Para_Open', gecis(ff, ps_, 16), SAG + 'Freefall → Parachute')
    def ipcek(sol, sag): o = ps_.kopya(); W, P = o.fk(); o = uzuv(o, 'Left', P['Left_Hand'] - v3(-.03, sol, -.03), None, False, v3(1, -.4, -.2)); return uzuv(o, 'Right', P['Right_Hand'] - v3(.03, sag, -.03), None, False, v3(-1, -.4, -.2))
    koy('Parachute', 'Ali_Para_L', dn(ipcek(.17, .0), -9, 'z'), SAG + 'sol ip çekik'); koy('Parachute', 'Ali_Para_R', dn(ipcek(.0, .17), 9, 'z'), SAG + 'sağ ip çekik'); koy('Parachute', 'Ali_Para_Brake', dn(ipcek(.26, .26), -8, 'x'), SAG + 'iki ip çekik'); koy('Parachute', 'Ali_Para_F', dn(ps_, 12, 'x'), SAG + 'öne süzülme'); eg = tekrar(eb, 0, 1); koy('Parachute', 'Ali_Plane_Jump', (lambda a, b: karis(a, b, yum((np.arange(20) / 19 - .4) / .6)))(gecis(bek, eg, 20, lambda t: t / .45), tekrar(ff, 0, 20)), SAG + 'çöküp atlama'); koy('Parachute', 'Ali_Plane_Sit', al('Lobby_FoldArms'), 'Lobby_FoldArms (ayakta bekleme)'); koy('Parachute', 'Ali_Para_Land', al('Jump_Land', 0), 'Jump_Land')
    # --- araç
    vd = koy('Vehicles', 'Ali_Drive', al('Vehicle_Driver'), 'Vehicle_Driver'); se = koy('Vehicles', 'Ali_Seat_Enter', al('Seat_Enter', 0), 'Seat_Enter'); koy('Vehicles', 'Ali_Seat_Exit', al('Seat_Exit', 0), 'Seat_Exit'); pas = nefes(evre(se, [se.K - 1.]), 60, .8); koy('Vehicles', 'Ali_Passenger', pas, SAG + 'Seat_Enter sonu + nefes'); koy('Vehicles', 'Ali_Passenger_Aim', nefes(aim(ustkoy(pas, nefes(tut_, 60, .4), 0)), 60, .4), SAG + 'oturuş + tüfek'); koy('Vehicles', 'Ali_Seat_Switch', karis(pas, tekrar(alcalt_y(pas, np.full(60, .5)), 0, 60), np.sin(np.pi * np.arange(60) / 59)), SAG + 'koltuk değiştirme')
    # --- yaralanma, ölüm
    dc = koy('Injured', 'Ali_Knocked_Crawl_F', al('Downed_Crawl'), 'Downed_Crawl', True); koy('Injured', 'Ali_Knocked_Crawl_B', (lambda o: setattr(o, 'dongu', True) or o)(ters(dc)), SAG + 'Downed_Crawl tersten', True); [koy('Injured', 'Ali_Knocked_Crawl_' + y, (lambda o: setattr(o, 'dongu', True) or o)(don(dc, d * .6, geri=.3)), SAG + 'Downed_Crawl yan', True) for y, d in LR]
    ki = koy('Injured', 'Ali_Knocked_Idle', nefes(dc, 66, 3.2), SAG + 'Downed_Crawl duruşu + nefes'); od = al('Olum_Diz', 0); K = 16; a = evre(od, np.arange(0, K)); b = gecis(evre(od, [K - 1.]), ki, 16); n = Klip(I, {k: Ro.concatenate([a.Q[k], b.Q[k][1:]]) for k in a.Q}, np.concatenate([a.h, b.h[1:]]), False); koy('Injured', 'Ali_Knock_Down', n, 'Olum_Diz (dizler üstüne) → yaralı duruş')
    koy('Injured', 'Ali_Knocked_GetUp', (lambda a, b: Klip(I, {k: Ro.concatenate([a.Q[k], b.Q[k][1:]]) for k in a.Q}, np.concatenate([a.h, b.h[1:]]), False))(gecis(ki, eg, 20), gecis(eg, bek, 14)), SAG + 'yaralı → çömelik → ayakta'); koy('Injured', 'Ali_Revive', al('Revive_Kneel', 0), 'Revive_Kneel'); koy('Injured', 'Ali_Wounded_Walk', al('Yarali_Yuru'), 'Yarali_Yuru', True)
    for a, b in (('F', 'Hit_Front'), ('B', 'Hit_Back'), ('L', 'Hit_Left'), ('R', 'Hit_Right'), ('Head', 'Hit_Head'), ('Heavy', 'Hit_Knockback')): koy('Injured', 'Ali_Hit_' + a, al(b, 0), b)
    for a, b in (('Forward', 'Death_Forward'), ('Back', 'Death_Back'), ('Left', 'Olum_Sol'), ('Right', 'Olum_Sag'), ('Knees', 'Olum_Diz')): koy('Death', 'Ali_Death_' + a, al(b, 0), b)
    # --- eğilme (peek) ve nişan ek pozları: katmanda toplamalı kullanılır; ilk kare başvuru
    def poz(der, eksen, pay): o = tekrar(H['Rifle']['Ali_Rifle_Aim'], 0, 2); W, _ = o.fk(); [o.dunya_koy(k, W, Eul(eksen, [0, der * p], degrees=True) * W[k]) for k, p in zip(GOVDE, pay)]; return o
    for a, d, e, p in (('Lean_L', -20, 'z', (.4, .8, 1)), ('Lean_R', 20, 'z', (.4, .8, 1)), ('Aim_Up', -55, 'x', (.25, .6, 1)), ('Aim_Down', 50, 'x', (.25, .6, 1)), ('Aim_Left', 50, 'y', (.3, .65, 1)), ('Aim_Right', -50, 'y', (.3, .65, 1))): koy('Aim', 'Ali_' + a, poz(d, e, p), SAG + f'gövde {d}°')
    return H
