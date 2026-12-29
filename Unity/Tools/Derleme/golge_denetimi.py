#!/usr/bin/env python3
"""Unity Editor açmadan gölgelendirici (.shader) denetimi: her geçişin HLSL'i, projenin kullandığı URP kaynaklarıyla Microsoft DXC'de derlenir.

  SC_UNITY=/yol/Editor  SC_DXC=/yol/dxc/bin/dxc  python3 golge_denetimi.py [dosya.shader ...]

Yazım, tür ve eksik include hatalarını bulur. Vulkan/Metal'e çeviri, malzeme eşleşmesi ve görüntü DENETLENMEZ; onlar gerçek Unity derlemesinde ve telefonda görülür.
Anahtar sözcükler: hiçbiri, her satırın her seçeneği tek tek, instancing ve hepsi birden denenir."""
import concurrent.futures as cf, glob, os, re, shutil, subprocess, sys, tempfile
BU = os.path.dirname(os.path.abspath(__file__)); PROJE = os.path.abspath(os.path.join(BU, '..', '..'))
PK = os.path.join(os.environ['SC_UNITY'], 'Data/Resources/PackageManager/BuiltInPackages'); DXC = os.environ.get('SC_DXC', 'dxc')
L = sys.argv[1:] or sorted(glob.glob(PROJE + '/Assets/SonCephe/**/*.shader', recursive=True))
IS = tempfile.mkdtemp(); os.mkdir(IS + '/Packages')
for a in os.listdir(PK):
    if a != 'com.unity.render-pipelines.core': os.symlink(PK + '/' + a, IS + '/Packages/' + a)
shutil.copytree(PK + '/com.unity.render-pipelines.core/ShaderLibrary', IS + '/Packages/com.unity.render-pipelines.core/ShaderLibrary')
for a in os.listdir(PK + '/com.unity.render-pipelines.core'):
    if a != 'ShaderLibrary': os.symlink(f'{PK}/com.unity.render-pipelines.core/{a}', f'{IS}/Packages/com.unity.render-pipelines.core/{a}')
# Unity'nin ön işlemcisi makroyu birleştirmeden önce açar, DXC açmaz: yalnız bu geçici kopyada elle açılır
_i = IS + '/Packages/com.unity.render-pipelines.core/ShaderLibrary/UnityInstancing.hlsl'; _s = open(_i).read(); open(_i, 'w').write(_s.replace('INSTANCED_PROP(UNITY_BUILTINS_WITH_WORLDTOOBJECTARRAY,', 'INSTANCED_PROP(unity_Builtins0,'))
os.symlink(PROJE + '/Assets', IS + '/Assets')
TEMEL = ['SHADER_API_D3D11=1', 'UNITY_VERSION=60000331', 'SHADER_TARGET=45', 'UNITY_COMPILER_DXC=1', 'UNITY_COMPILER_HLSL=1', 'UNITY_REVERSED_Z=1', 'UNITY_UV_STARTS_AT_TOP=1', 'UNITY_NEAR_CLIP_VALUE=1.0', 'UNITY_RAW_FAR_CLIP_VALUE=0.0', 'UNITY_ENABLE_REFLECTION_BUFFERS=1', 'UNITY_PASS_FORWARDBASE=1']


def isler(f):
    s = open(f, encoding='utf-8').read(); s = re.sub(r'//[^\n]*', '', s)
    ortak = '\n'.join(re.findall(r'HLSLINCLUDE(.*?)ENDHLSL', s, re.S))
    if s.count('{') != s.count('}'): yield f, '?', '', '', [], 'süslü ayraçlar eşleşmiyor'
    if 'CGPROGRAM' in s: yield f, '?', '', '', [], 'CGPROGRAM: URP dışı gölgelendirici'
    P = re.split(r'\bHLSLPROGRAM\b', s)
    for i, p in enumerate(P[1:]):
        g = p.split('ENDHLSL')[0]; ad = (re.findall(r'Name\s+"([^"]+)"', P[i]) or [str(i)])[-1]
        v, r = re.search(r'#pragma\s+vertex\s+(\w+)', g), re.search(r'#pragma\s+fragment\s+(\w+)', g)
        if not v or not r: yield f, ad, '', '', [], 'vertex ya da fragment işlevi yok'; continue
        K = []
        for m in re.finditer(r'#pragma\s+(multi_compile|shader_feature)(\w*)\s+([^\n]*)', ortak + '\n' + g): # ortak bölümde yazılan çeşitler de geçerlidir
            if '_instancing' in m[2]: K.append(['INSTANCING_ON']); continue
            if '_fog' in m[2]: K.append(['FOG_LINEAR', 'FOG_EXP2']); continue
            if '_fwd' in m[2]: continue
            K.append([x for x in m[3].split() if x.strip('_')])
        S = [[]] + [[x] for k in K for x in k] + [[k[-1] for k in K if k]] + ([['INSTANCING_ON'] + [k[0] for k in K if k]] if ['INSTANCING_ON'] in K else [])
        gor = set()
        for k in S:
            t = tuple(sorted(set(k)))
            if t in gor: continue
            gor.add(t); yield f, ad, ortak + '\n' + g, (v[1], r[1]), list(t), ''


def dene(x):
    f, ad, kod, giris, k, hata = x
    if hata: return f, ad, k, [hata]
    h = tempfile.NamedTemporaryFile('w', suffix='.hlsl', dir=IS, delete=False); h.write(re.sub(r'#pragma\s+(?!once)[^\n]*', '', kod.replace('#include_with_pragmas', '#include'))); h.close(); o = []
    for e, p, a in ((giris[0], 'vs_6_2', 'VERTEX'), (giris[1], 'ps_6_2', 'FRAGMENT')):
        c = [DXC, '-T', p, '-E', e, h.name, '-I', IS, '-I', os.path.dirname(os.path.abspath(f)), '-HV', '2018', '-Zpc', '-Wno-conversion', '-Wno-parentheses-equality', '-no-warnings', '-Fo', os.devnull] + [y for d in TEMEL + [f'SHADER_STAGE_{a}=1'] + [q + '=1' for q in k] for y in ('-D', d)]
        r = subprocess.run(c, capture_output=True, text=True)
        if r.returncode: o += [l for l in r.stderr.replace(IS + '/', '').splitlines() if 'error' in l][:4]
    return f, ad, k, o


T = [x for f in L for x in isler(f)]; kotu = 0
with cf.ThreadPoolExecutor(4) as ex:
    for f, ad, k, o in ex.map(dene, T):
        if o:
            kotu += 1
            if kotu < 30: print(f'{os.path.relpath(f, PROJE)} [{ad}] {" ".join(k)}\n    ' + '\n    '.join(o))
print(f'GÖLGELENDİRİCİ: {len(L)} dosya, {len(T)} çeşit, {kotu} hatalı'); sys.exit(1 if kotu else 0)
