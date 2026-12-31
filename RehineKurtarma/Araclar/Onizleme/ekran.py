#!/usr/bin/env python3
"""Oyunun gerçek modelleri, haritası, duruşları ve gölgelendirici hesabıyla ekran görüntüsü. Unity değildir: gölgelendiriciler GLSL'e elle aktarılmıştır,
duman ve alev yaklaşıktır, arayüz yerleri Arayuz.cs'ten okunur.   ekran.py kare.json cikti.png gorus(0/1) [hud 0/1]"""
import sys, json, struct, math, os, re, random
import numpy as np, moderngl
from PIL import Image, ImageDraw, ImageFont, ImageFilter
B = os.path.dirname(os.path.abspath(__file__)); R = os.path.join(B, '../../Assets/Rehine/Resources/'); W, H = 1792, 828
J = json.load(open(sys.argv[1])); CIK = sys.argv[2]; GORUS = float(sys.argv[3]); HUD = len(sys.argv) < 5 or sys.argv[4] == '1'; random.seed(3)
c = moderngl.create_context(standalone=True, backend='egl'); c.front_face = 'cw'; c.enable(c.DEPTH_TEST | c.CULL_FACE)
v3 = lambda *a: np.array(a, float); yon = lambda y, p: v3(math.sin(math.radians(y)) * math.cos(math.radians(p)), math.sin(math.radians(p)), math.cos(math.radians(y)) * math.cos(math.radians(p))); lerp = lambda a, b, t: np.asarray(a, float) * (1 - t) + np.asarray(b, float) * t
def bak(p, f, r=None):
    f = f / np.linalg.norm(f); r = np.cross((0, 1, 0), f) if r is None else r; r = r / np.linalg.norm(r); u = np.cross(f, r); M = np.eye(4); M[0, :3], M[1, :3], M[2, :3] = r, u, f; M[:3, 3] = -M[:3, :3] @ p; return M
e = GORUS; K = J['kam']; kp = v3(*K['p']); kf = yon(K['yaw'], K['pitch']); V = bak(kp, kf); f = 1 / math.tan(math.radians(K['fov']) / 2); n_, u_ = (.08 if J['nisan'] else .035), 420.; P = np.zeros((4, 4)); P[0, 0] = f * H / W; P[1, 1] = f; P[2, 2] = (u_ + n_) / (u_ - n_); P[2, 3] = -2 * u_ * n_ / (u_ - n_); P[3, 2] = 1; VP = P @ V
g0 = min(1, max(0, (J['sure'] - 600) / 40)); s = g0 * g0 * (3 - 2 * g0); saf = min(1, g0 * 2) * min(1, (1 - g0) * 2); AY = v3(-.42, .62, .38); AY /= np.linalg.norm(AY); gun = v3(-.55, .12 + .5 * s, -.45); gun /= np.linalg.norm(gun); gece = g0 < .15; L = AY if gece else gun; gec = 1 - g0 / .15 if gece else (g0 - .15) / .85
LC = v3(.48, .60, .86) ** 2.2 * .20 * gec if gece else lerp((1, .58, .32), (1, .90, .76), gec) ** 2.2 * 1.35 * gec; GO = lerp((.030, .039, .062), (.52, .53, .56), s) + v3(.10, .05, .03) * saf + .075 * e * (1 - s); ZE = lerp((.017, .019, .026), (.42, .38, .33), s) + .05 * e * (1 - s); SI = lerp((.012, .016, .026), (.60, .55, .47), s) + v3(.10, .05, .02) * saf; SA = (.0075 * (1 - s) + .0036 * s, .6)
# ışıklar
isik = [(v3(*y) + (0, .7, 0), 9, v3(1.5, .62, .20) * random.uniform(.8, 1)) for y in J['yangin']] + [(v3(*a) + .3 * (v3(*b) - v3(*a)) / max(1, np.linalg.norm(v3(*b) - v3(*a))), 7, v3(2.4, 1.6, .8) * .7 * (1 - .72 * e)) for a, b in J['ates']]; isik = sorted((x for x in isik if np.linalg.norm(x[0] - kp) < 80), key=lambda x: ((x[0] - kp) ** 2).sum() / max(.2, x[2].max() * x[1]))[:8]; isik += [(v3(0, -999, 0), 1, v3(0, 0, 0))] * (8 - len(isik))
ORTAK = '''#version 330
uniform vec4 IP[8]; uniform vec3 IC[8]; uniform vec4 FP,FD; uniform vec3 GO,ZE,SI,KP,LD,LC; uniform vec2 SA; uniform sampler2DShadow GH; uniform mat4 LVP; uniform vec4 GP;
float sat(float x){return clamp(x,0.,1.);}
vec3 REk(vec3 p,vec3 n){vec3 c=vec3(0);for(int i=0;i<8;i++){vec3 d=IP[i].xyz-p;float k=dot(d,d);float a=sat(1-k*IP[i].w);c+=IC[i]*(a*a*(.25+.75*sat(dot(n,d*inversesqrt(max(k,1e-4))))));}
 if(FP.w>0){vec3 d=FP.xyz-p;float l=length(d);vec3 u=d/max(l,1e-3);float k=smoothstep(FD.w,FD.w+.25,dot(-u,FD.xyz));c+=FP.w*k*(.35+.65*sat(dot(n,u)))*(l*l/(l*l+14.))/(1+l*l*.008);}return c;}
vec3 RN(vec3 n,vec3 p,vec2 uv,vec3 t){vec3 dx=dFdx(p),dy=dFdy(p);vec2 ux=dFdx(uv),uy=dFdy(uv);float YS=-1.;dy*=YS;uy*=YS;vec3 a=cross(dy,n),b=cross(n,dx);vec3 T=a*ux.x+b*uy.x,B=a*ux.y+b*uy.y;float m=inversesqrt(max(max(dot(T,T),dot(B,B)),1e-12));return normalize(T*(m*t.x)+B*(m*t.y)+n*t.z);}
vec3 SIS(vec3 c,vec3 p){float l=length(p-KP);float y=max(0.,(p.y+KP.y)*.5);return mix(c,SI,1-exp(-l*SA.x*(1+SA.y*exp(-y*.12))));}
vec3 ORT(vec3 n,float ao){return mix(ZE,GO,n.y*.5+.5)*ao;}
float GOL(vec3 p,vec3 n){vec4 q=LVP*vec4(p+n*.03,1);vec3 s=q.xyz*.5+.5;if(any(greaterThan(abs(q.xyz),vec3(.999))))return 1.;float r=0;for(int i=-1;i<2;i++)for(int j=-1;j<2;j++)r+=texture(GH,vec3(s.xy+vec2(i,j)/4096.,s.z-.0006));return r/9;}
'''
VS = '''#version 330
in vec3 in_p;in vec3 in_n;in vec4 in_c;in vec2 in_t;uniform mat4 VP,M;out vec3 w;out vec3 n;out vec4 c;out vec2 t;void main(){vec4 q=M*vec4(in_p,1);w=q.xyz;n=mat3(M)*in_n;c=vec4(in_c.rgb*2,in_c.a);t=in_t;gl_Position=VP*q;}'''
FY = ORTAK + '''in vec3 w,n;in vec4 c;in vec2 t;uniform sampler2D D,N;uniform float PAR;out vec4 o;void main(){vec3 al=texture(D,t).rgb*c.rgb;vec3 tn=texture(N,t).xyz*2-1;vec3 n0=normalize(n),nn=RN(n0,w,t,tn);float nl=sat(dot(nn,LD))*step(0,dot(n0,LD));vec3 v=normalize(KP-w);float sp=pow(sat(dot(nn,normalize(LD+v))),24)*PAR;float ao=.52+.48*c.a;float g=GOL(w,n0);o=vec4(SIS(al*(ORT(nn,ao)+LC*nl*g+REk(w,nn)*(.5+.5*c.a))+LC*sp*nl*g,w),1);}'''
FK = ORTAK + '''in vec3 w,n;in vec4 c;in vec2 t;uniform sampler2D D,N,MP;uniform float MV,ISI;out vec4 o;void main(){vec3 al=texture(D,t).rgb;vec3 nn=RN(normalize(n),w,t,texture(N,t).xyz*2-1);vec2 mp=mix(vec2(0,.78),texture(MP,t).rg,MV);float nl=sat(dot(nn,LD));vec3 v=normalize(KP-w);float g=1-mp.y,us=exp2(1+g*8);vec3 f0=mix(vec3(.04),al,mp.x),dif=al*(1-mp.x*.75);vec3 s=f0*(pow(sat(dot(nn,normalize(LD+v))),us)*(us*.08+.2));float gg=GOL(w,normalize(n));
vec3 yan=ORT(reflect(-v,nn),1)*(f0+pow(1-sat(dot(nn,v)),4)*.18*g);vec3 r=dif*(ORT(nn,1)+LC*nl*gg+REk(w,nn))+s*LC*nl*gg+yan*(.6+g);r+=ISI*(.10+.22*pow(1-sat(dot(nn,v)),2));o=vec4(SIS(r,w),1);}'''
FG = ORTAK + '''in vec2 q;uniform sampler2D D;uniform mat4 IV;uniform float G;uniform vec3 AY;out vec4 o;float R(vec3 p){p=fract(p*.3183099+.1);p*=17;return fract(p.x*p.y*p.z*(p.x+p.y+p.z));}void main(){vec4 e=IV*vec4(q,1,1);vec3 d=normalize(e.xyz/e.w-KP);vec2 uv=vec2(atan(d.x,d.z)*.15915494+.5,asin(clamp(d.y,-1.,1.))*.31830989+.5);vec3 t=textureLod(D,uv,0).rgb;float g=dot(t,vec3(.3,.6,.1));vec3 gun=t*vec3(1,.95,.86),ge=vec3(.006,.01,.02)+vec3(.03,.04,.062)*g*g;vec3 h=d*190,cc=floor(h);float y=R(cc);float yil=step(.9972,y)*sat(1-length(fract(h)-.5)*2.2)*sat(d.y*4)*(1-smoothstep(.35,.7,g));ge+=yil*vec3(.8,.85,1)*(.4+.6*R(cc+7));float m=dot(d,AY);ge+=smoothstep(.99955,.99972,m)*vec3(.75,.8,.85)+pow(sat(m),180)*vec3(.05,.06,.08);vec3 r=mix(ge,gun,G);float u=sat(1-abs(d.y)*5);o=vec4(mix(r,SI,u*u*.85+step(d.y,0)*.15),1);}'''
VT = '#version 330\nin vec2 in_p;out vec2 q;void main(){q=in_p;gl_Position=vec4(in_p,.99999,1);}'
FP_ = ORTAK + '''in vec3 w,n;in vec4 c;in vec2 t;uniform sampler2D D;uniform float IS,EK;out vec4 o;void main(){vec4 x=texture(D,t)*vec4(c.rgb*.5,c.a);vec3 k=GO*.8+LC*.35+REk(w,vec3(0,1,0))*.8;x.rgb*=mix(vec3(1),k,IS);if(EK<.5)x.rgb=SIS(x.rgb,w);o=vec4(x.rgb*x.a,EK>.5?0.:x.a);}'''
FS = '#version 330\nvoid main(){}'
pr = {k: c.program(vertex_shader=v, fragment_shader=x) for k, v, x in (('y', VS, FY), ('k', VS, FK), ('g', VT, FG), ('p', VS, FP_), ('s', VS, FS))}
def U(p, **k):
    for a, x in k.items():
        if a in p: p[a].write(np.asarray(x, 'f4').tobytes()) if not isinstance(x, int) else p[a].__setattr__('value', x)
mat = lambda m: np.asarray(m, 'f4').T
# gölge haritası
rad = 46; mer = kp + kf * 24; LV = bak(mer + L * 90, -L); LP = np.diag((1 / rad, 1 / rad, 1 / 90., 1.)); LP[2, 3] = -1; LVP = LP @ LV; gt = c.depth_texture((4096, 4096)); gt.compare_func = '<='; gt.filter = (moderngl.LINEAR, moderngl.LINEAR); gf = c.framebuffer(depth_attachment=gt)
for p in pr.values(): U(p, IP=[[*x[0], 1 / x[1] ** 2] for x in isik], IC=[x[2] for x in isik], FP=[*kp, .34 * e], FD=[*kf, .55], GO=GO, ZE=ZE, SI=SI, KP=kp, LD=L, LC=LC, SA=SA, LVP=mat(LVP), GH=5, D=0, N=1, MP=2, AY=AY)
_t = {}
def doku(y, srgb=True, tek=True):
    if y in _t: return _t[y]
    i = Image.open(R + y).convert('RGBA'); 
    if tek and max(i.size) > 1024: i = i.resize((i.width // 2, i.height // 2), Image.LANCZOS)
    i = i.transpose(Image.FLIP_TOP_BOTTOM); t = c.texture(i.size, 4, i.tobytes(), internal_format=0x8C43 if srgb else None); t.build_mipmaps(); t.anisotropy = 8; _t[y] = t; return t
cizim = []  # (tur, vao, golgeVao, model, dokular, ek)
def vao(p, vb, ib=None, eb=4, bic='3f 4i1 4f1 2f', ad=('in_p', 'in_n', 'in_c', 'in_t')):
    return None
def ekle(tur, Vd, F, M, d, **k):
    vb = c.buffer(Vd.tobytes()); ib = c.buffer(F.astype('u4').tobytes()); q = lambda p: c.vertex_array(p, [(vb, '3f 3f 4f 2f', *[a if a in p else None for a in ()])] if 0 else [bagla(p, vb)], ib); cizim.append((tur, q(pr[tur]), q(pr['s']), M, d, k))
def bagla(p, vb):
    b = []; ad = []
    for a, f_, n in (('in_p', '3f', 12), ('in_n', '3f', 12), ('in_c', '4f', 16), ('in_t', '2f', 8)):
        if a in p: b.append(f_); ad.append(a)
        else: b.append(f'{n}x')
    return (vb, ' '.join(b), *ad)
dt = np.dtype([('p', '<f4', 3), ('n', '<f4', 3), ('c', '<f4', 4), ('t', '<f4', 2)]); hd = np.dtype([('p', '<f4', 3), ('n', 'i1', 4), ('c', 'u1', 4), ('t', '<f4', 2)])
def harita(y, yer):
    b = open(R + y, 'rb').read(); p = 4; m, = struct.unpack_from('<i', b, p); p += 4; ad = []
    for _ in range(m): l = b[p]; ad.append(b[p + 1:p + 1 + l].decode()); p += 1 + l
    n, = struct.unpack_from('<i', b, p); p += 4; top = {}
    for _ in range(n):
        l = b[p]; o = b[p + 1:p + 1 + l].decode(); p += 1 + l; nv, ns = struct.unpack_from('<2i', b, p); p += 8; a = np.frombuffer(b, hd, nv, p); p += 28 * nv; X = np.empty(nv, dt); X['p'] = a['p']; X['n'] = a['n'][:, :3] / 127.; X['c'] = a['c'] / 255.; X['t'] = a['t']; mt = yer(o)
        for _ in range(ns):
            mi, ni = struct.unpack_from('<2i', b, p); p += 8; F = np.frombuffer(b, '<u2' if nv < 65536 else '<i4', ni, p); p += ni * (2 if nv < 65536 else 4)
            if mt is None: continue
            for M in mt:
                k, F2 = np.unique(F, return_inverse=True); a = 'H_' + ad[mi]; par = .5 if ad[mi] == 'Boya' else .35 if ad[mi] in ('Oluklu', 'Pas') else .22 if ad[mi].startswith('Asfalt') or ad[mi] == 'Karo' else .07; ekle('y', X[k], F2, M, (doku(f'Doku/{a}_Renk.jpg'), doku(f'Doku/{a}_Normal.jpg', False)), PAR=par)
harita('Model/Sehir.bytes', lambda o: [np.eye(4)])
def Rq(q): x, y, z, w = q; return np.array(((1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)), (2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)), (2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y))))
def Ry(a): a = math.radians(a); return np.array(((math.cos(a), 0, math.sin(a)), (0, 1, 0), (-math.sin(a), 0, math.cos(a))))
def Rx(a): a = math.radians(a); return np.array(((1, 0, 0), (0, math.cos(a), -math.sin(a)), (0, math.sin(a), math.cos(a))))
def TM(p, r=np.eye(3)): M = np.eye(4); M[:3, :3] = r; M[:3, 3] = p; return M
hm = {'Govde': [], 'Pervane': [], 'KuyrukP': []}
for x in J['heli']: b = TM(x['p'], Ry(x['yaw']) @ Rx(x['egim'])); hm['Govde'].append(b); hm['Pervane'].append(b @ TM((0, 2.6, .05), Ry(20))); hm['KuyrukP'].append(b @ TM((.16, 2.75, -9.35), Rx(30)))
harita('Model/Esya.bytes', lambda o: hm.get(o) or None)
_m = {}
def model(ad, lod, sk):
    if (ad, lod) in _m: return _m[ad, lod]
    d = open(R + f'Model/{ad}.bytes', 'rb').read(); L_, = struct.unpack_from('<i', d, 4); p = 8
    for l in range(L_):
        n, m = struct.unpack_from('<2i', d, p); p += 8; al = lambda t, k, b, q: np.frombuffer(d, t, n * k, q).reshape(n, k); a = al('<f4', 3, 0, p); b = al('<f4', 3, 0, p + 12 * n); t = al('<f4', 2, 0, p + 24 * n); p += 32 * n; bi = bw = None
        if sk: bi = al('u1', 4, 0, p); bw = al('u1', 4, 0, p + 4 * n) / 255.; p += 8 * n
        F = np.frombuffer(d, '<i4', m, p); p += 4 * m
        if l == lod: _m[ad, lod] = (a, b, t, bi, bw, F); return _m[ad, lod]
def isk():
    d = open(R + 'Model/Iskelet.bytes', 'rb').read(); n, = struct.unpack_from('<i', d, 4); p = 8
    for _ in range(n): p += 3 + d[p]
    return np.frombuffer(d, '<f4', n * 14, p).reshape(2, n, 7)
IS = isk(); NOR = {'Terorist1': 'Ali', 'Terorist2': 'Ali'}; ISI = e * (1 - s) * .32
for k in J['kisi']:
    if np.hypot(*(v3(*k['p']) - kp)[[0, 2]]) < .55 and k is not J['kisi'][0]: continue
    u = np.linalg.norm(v3(*k['p']) - kp); l = 0 if u < 14 else 1 if u < 38 else 2; a, b, t, bi, bw, F = model(k['model'], l, True); R0 = IS[k['govde']]; n = len(R0); Mk = np.array([Rq(k['kq'][i]) @ Rq(R0[i, 3:]).T for i in range(n)]); T = np.array([np.array(k['kp'][i]) - Mk[i] @ R0[i, :3] for i in range(n)]); A = np.zeros((len(a), 3)); N = np.zeros((len(a), 3))
    for j in range(4): w = bw[:, j:j + 1]; q = bi[:, j]; A += w * (np.einsum('nij,nj->ni', Mk[q], a) + T[q]); N += w * np.einsum('nij,nj->ni', Mk[q], b)
    X = np.zeros(len(a), dt); X['p'] = A; X['n'] = N; X['t'] = t; M = TM(k['p'], Ry(k['yaw'])); nr = NOR.get(k['doku'], k['model']); dk = k['doku']; ekle('k', X, F, M, (doku(f'Doku/K_{dk}_Renk.jpg'), doku(f'Doku/K_{nr}_Normal.jpg', False), doku('Doku/K_Tufek_MP.jpg', False)), MV=0., ISI=ISI)
    if k['silah']: a, b, t, _, _, F = model(k['silah'], 0 if u < 10 else 1, False); X = np.zeros(len(a), dt); X['p'] = a; X['n'] = b; X['t'] = t; g = k['silah']; ekle('k', X, F, M @ TM(k['sp'], Rq(k['sq'])), (doku(f'Doku/K_{g}_Renk.jpg'), doku(f'Doku/K_{g}_Normal.jpg', False), doku(f'Doku/K_{g}_MP.jpg', False)), MV=1., ISI=0.)
a, b, t, _, _, F = model('Zirhli', 0, False); X = np.zeros(len(a), dt); X['p'] = a; X['n'] = b; X['t'] = t; ekle('k', X, F, TM(J['arac']['p'], Ry(J['arac']['yaw'])), tuple(doku(f'Doku/K_Zirhli_{q}.jpg', q == 'Renk') for q in ('Renk', 'Normal', 'MP')), MV=1., ISI=ISI)
gf.use(); gf.clear(); c.disable(c.CULL_FACE); U(pr['s'], VP=mat(LVP))
for tur, va, gv, M, d, k in cizim: U(pr['s'], M=mat(M)); gv.render()
c.enable(c.CULL_FACE); OR = 4; ms = c.framebuffer([c.renderbuffer((W, H), 4, samples=OR, dtype='f2')], c.depth_renderbuffer((W, H), samples=OR)); ms.use(); ms.clear(); gt.use(5)
c.disable(c.CULL_FACE); c.depth_mask = False if hasattr(c, 'depth_mask') else None; tam = c.buffer(np.array((-1, -1, 3, -1, -1, 3), 'f4').tobytes()); doku('Doku/Gok.jpg', True, False).use(0); U(pr['g'], IV=mat(np.linalg.inv(VP)), G=s); c.disable(c.DEPTH_TEST); c.vertex_array(pr['g'], [(tam, '2f', 'in_p')]).render(); c.enable(c.DEPTH_TEST | c.CULL_FACE)
for tur, va, gv, M, d, k in cizim:
    for i, x in enumerate(d): x.use(i)
    U(pr[tur], VP=mat(VP), M=mat(M), **k); va.render()
# parçacıklar (yaklaşık): duman, alev, mermi izi, halat
kr = np.cross((0, 1, 0), kf); kr /= np.linalg.norm(kr); ku = np.cross(kf, kr); pl = []
def kare(p, boy, d, renk, a, isikli=0., ek=0., don=None):
    d_ = math.radians(random.uniform(0, 360) if don is None else don); x = (kr * math.cos(d_) + ku * math.sin(d_)) * boy / 2; y = (-kr * math.sin(d_) + ku * math.cos(d_)) * boy / 2; pl.append((((p - kp) ** 2).sum(), [p - x - y, p + x - y, p + x + y, p - x + y], d, renk, a, isikli, ek))
def cizgi(a, b, en, renk, al, ek=0.): y = np.cross(b - a, (a + b) / 2 - kp); y = y / max(1e-6, np.linalg.norm(y)) * en / 2; pl.append((((((a + b) / 2) - kp) ** 2).sum(), [a - y, b - y, b + y, a + y], None, renk, al, 0., ek))
rs = random.uniform
for y in J['yangin']:
    y = v3(*y)
    if np.linalg.norm(y - kp) > 60: continue
    for _ in range(9): t_ = rs(0, 1); kare(y + (rs(-.5, .5), t_ * .8, rs(-.5, .5)), rs(.5, 1.05), 'alev', (1, .56, .2), .85 * (1 - t_) * .8, 0, 1, rs(-20, 20))
    for i in range(5): t_ = rs(.1, .9); kare(y + (.4 * t_ * 3.4, 1.1 + 4.2 * t_, .1), rs(1.2, 2.2) * (.7 + .6 * t_), 'duman', (.08, .075, .07), .5 * (1 - t_), 1.)
for a_, b_ in J['ates']:
    a_, b_ = v3(*a_), v3(*b_); y = b_ - a_; l = np.linalg.norm(y); y /= l; sil = min(J['kisi'], key=lambda k: np.linalg.norm(v3(*k['p']) + (0, 1.5, 0) - a_)); nm = Ry(sil['yaw']) @ (np.array(sil['sp']) + Rq(sil['sq']) @ v3(-.005, .105, .54)) + v3(*sil['p']); kare(nm + y * .06, .12 if sil is J['kisi'][0] else .32, 'namlu', (1, .82, .45), 1, 0, 1); cizgi(nm + (b_ - nm) * .25, nm + (b_ - nm) * min(.95, .25 + 7 / l), .028, (1, .85, .5), .8, 1)
for x in J['heli']:
    if not x['ip']: continue
    for q in (1.25, -1.25): z = v3(*x['nokta']) + Ry(x['yaw']) @ v3(q, 0, 0); cizgi(v3(z[0], x['p'][1] + 1.1, z[2]), v3(z[0], x['zemin'], z[2]), .045, (.08, .075, .06), 1)
kz = v3(*J['kurtarma'])
for i in range(48): a1, a2 = i / 48 * math.tau, (i + 1) / 48 * math.tau; q = lambda a: kz + (math.sin(a) * 9, .08, math.cos(a) * 9); cizgi(q(a1), q(a2), .22, (.25, 1, .45), .55, 1)
c.disable(c.CULL_FACE); c.enable(c.BLEND); c.blend_func = c.ONE, c.ONE_MINUS_SRC_ALPHA; bey = c.texture((1, 1), 4, b'\xff' * 4); 
try: ms.depth_mask = False
except Exception: pass
for _, q, d, renk, al, il, ek in sorted(pl, key=lambda x: -x[0]):
    X = np.zeros(6, dt); X['p'] = [q[i] for i in (0, 1, 2, 0, 2, 3)]; X['t'] = [((0, 0), (1, 0), (1, 1), (0, 1))[i] for i in (0, 1, 2, 0, 2, 3)]; X['c'] = (*(np.array(renk) ** 1.), al); (doku(f'Ikon/{d}.png') if d else bey).use(0); vb = c.buffer(X.tobytes()); U(pr['p'], VP=mat(VP), M=mat(np.eye(4)), IS=il, EK=ek); c.vertex_array(pr['p'], [bagla(pr['p'], vb)]).render()
c.disable(c.BLEND); cz = c.framebuffer([c.texture((W, H), 4, dtype='f2')]); c.copy_framebuffer(cz, ms); h = np.frombuffer(cz.read(components=3, dtype='f2'), 'f2').reshape(H, W, 3)[::-1].astype(float)
# ---- URP son işlem (LDR sıralama): parlama, kenar kararması, pozlama, Neutral ton, kontrast, kanal karışımı, gren
def bulan(x, r): return np.stack([np.asarray(Image.fromarray(x[..., i].astype('f4')).filter(ImageFilter.GaussianBlur(r)) if 0 else gauss(x[..., i], r)) for i in range(3)], -1)
def gauss(x, r): k = np.exp(-np.arange(-3 * r, 3 * r + 1) ** 2 / (2. * r * r)); k /= k.sum(); y = np.apply_along_axis(lambda m: np.convolve(m, k, 'same'), 0, x); return np.apply_along_axis(lambda m: np.convolve(m, k, 'same'), 1, y)
kck = h[:H // 4 * 4, :].reshape(H // 4, 4, W // 4, 4, 3).mean((1, 3)); par = kck.max(-1, keepdims=True); kck = kck * np.maximum(0, par - 1.1) / np.maximum(par, 1e-4); bl = sum(bulan(kck, r) for r in (2, 6, 16)); bl = np.repeat(np.repeat(bl, 4, 0), 4, 1); h += np.pad(bl, ((0, H - bl.shape[0]), (0, 0), (0, 0)), 'edge') * (.35 + .45 * e) * .6
yy, xx = np.mgrid[0:H, 0:W]; dx = np.abs(xx / W - .5) * (.18 + .24 * e) * 3; dy = np.abs(yy / H - .5) * (.18 + .24 * e) * 3; h *= (np.clip(1 - dx * dx - dy * dy, 0, 1) ** 2.5)[..., None]
poz = lerp(.55 * (1 - s) + .32 * s, 2.3 - 1.9 * s, e); h *= 2 ** float(poz); nc = lambda x: ((x * (.2 * x + .24 * .29) + .272 * .02) / (x * (.2 * x + .29) + .272 * .3)) - .02 / .3; ws = 1 / nc(5.3); h = np.clip(nc(h * ws) * ws, 0, 1)
kon = 1 + (8 + 6 * e) / 100; lc = lambda x: .244161 * np.log10(np.maximum(5.555556 * x + .047996, 1e-9)) + .386036; il_ = lambda x: (10 ** ((x - .386036) / .244161) - .047996) / 5.555556; h = np.clip(il_((lc(h) - .4135884) * kon + .4135884), 0, 1)
if e > 0: KM = np.array(((lerp(100, 6, e), 10 * e, 3 * e), (38 * e, lerp(100, 62, e), 20 * e), (9 * e, 16 * e, lerp(100, 5, e))), float) / 100; h = np.clip(h @ KM.T, 0, 1)
sr = np.where(h <= .0031308, h * 12.92, 1.055 * np.maximum(h, 1e-9) ** (1 / 2.4) - .055)
if e > 0: gr = np.random.default_rng(1).normal(0, 1, (H, W)); gr = gauss(gr, 1); gr /= gr.std(); lu = np.sqrt(np.clip(sr.mean(-1), 0, 1)); sr = sr + sr * gr[..., None] * .11 * e * (1 - .8 * lu)[..., None]
im = Image.fromarray((np.clip(sr, 0, 1) * 255).astype('u1')).convert('RGBA')
print(CIK, 'ortalama parlaklık %.3f' % sr.mean())
J['gozluk'] = GORUS > 0
if HUD: import hud; hud.ciz(im, J, VP, R)
im.convert('RGB').save(CIK)
