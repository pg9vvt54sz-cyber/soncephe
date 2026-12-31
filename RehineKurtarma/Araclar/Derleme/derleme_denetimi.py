#!/usr/bin/env python3
"""Unity Editor AÇMADAN C# derleme denetimi (lisans gerekmez).

Unity'nin kendi Roslyn derleyicisi, kendi dll'leri ve Packages/manifest.json'daki paketlerin gerçek kaynaklarıyla derler.
Sahne, prefab, gölgelendirici ya da IL2CPP DENETLEMEZ: bunlar yalnız gerçek Unity derlemesinde görülür.

  SC_UNITY=/yol/Editor   (içinde Data/ olan klasör)   SC_IS=/yol/gecici
  SC_IOS=/yol   (isteğe bağlı: açılmış iOS modülü; iPhone denetimi gerçek oyuncu kütüphaneleriyle yapılır)
  SC_EK_PAKET=/yol  (isteğe bağlı: manifest'te olmayan bir paketin klasörü, ör. LiveKit SDK; projeye eklenmeden onunla derlenir)
  python3 derleme_denetimi.py            → editor, android ve ios
  python3 derleme_denetimi.py editor     → yalnız biri
"""
import sys, os, json, glob, hashlib, re, subprocess, tarfile, concurrent.futures as cf

BU = os.path.dirname(os.path.abspath(__file__))
PROJE = os.path.abspath(os.path.join(BU, '..', '..'))
D = os.path.join(os.environ['SC_UNITY'], 'Data') + '/'
IS = os.environ.get('SC_IS', '/tmp/sc_derle')
PM = D + 'Resources/PackageManager/'
SURUM = re.search(r'm_EditorVersion: (\S+)', open(PROJE + '/ProjectSettings/ProjectVersion.txt').read())[1]
ANA, ARA, YAMA = re.match(r'(\d+)\.(\d+)\.(\d+)', SURUM).groups()
os.makedirs(IS + '/pk', exist_ok=True)


def oku(f): return json.load(open(f, encoding='utf-8-sig'))


# ---- paketler: manifest'ten başlayıp bağımlılıkları izler
KATALOG = oku(PM + 'Editor/manifest.json')['packages']


EK = os.environ.get('SC_EK_PAKET')
EK_AD = oku(EK + '/package.json')['name'] if EK else None


def paket_yolu(ad, istenen):
    if ad == EK_AD: return EK
    if os.path.isfile(PROJE + '/Packages/' + ad + '/package.json'): return PROJE + '/Packages/' + ad
    b = PM + 'BuiltInPackages/' + ad
    if os.path.isfile(b + '/package.json'): return b
    s = KATALOG.get(ad, {}).get('version') or istenen
    t = f'{PM}Editor/{ad}-{s}.tgz'
    if not os.path.isfile(t): return None
    h = f'{IS}/pk/{ad}-{s}'
    if not os.path.isdir(h):
        with tarfile.open(t) as z: z.extractall(h, filter='data')
    return h + '/package'


manifest = oku(PROJE + '/Packages/manifest.json')['dependencies']
if EK: manifest[EK_AD] = oku(EK + '/package.json')['version']
for f in glob.glob(PROJE + '/Packages/*/package.json'): manifest[oku(f)['name']] = oku(f)['version']
paketler, surumler, sorun = {}, {}, []
yigin = [(a, s, 'manifest') for a, s in manifest.items()]
while yigin:
    ad, s, kim = yigin.pop()
    if ad in paketler: continue
    y = paket_yolu(ad, s)
    if y is None: sorun.append(f'{ad} {s} ({kim}) bu Editor ile gelmiyor'); continue
    j = oku(y + '/package.json'); paketler[ad] = y; surumler[ad] = j['version']
    if kim == 'manifest' and j['version'] != s: sorun.append(f'{ad}: manifest {s}, Editor {SURUM} {j["version"]} kullanır')
    yigin += [(a, b, ad) for a, b in j.get('dependencies', {}).items()]
print(f'Unity {SURUM}: {len(paketler)} paket çözüldü (' + ', '.join(f'{a[10:]} {surumler[a]}' for a in manifest if '.modules.' not in a) + ')')
for x in sorun: print('PAKET SORUNU:', x)

# ---- asmdef'ler
A, G = {}, {}
for r in paketler.values():
    for f in glob.glob(r + '/**/*.asmdef', recursive=True):
        if '~' in f[len(r):] or '/Tests/' in f[len(r):]: continue
        j = oku(f); A[j['name']] = (f, j)
        if os.path.exists(f + '.meta'): G[re.search(r'guid: (\w+)', open(f + '.meta').read())[1]] = j['name']
BIZIM = []
for f in glob.glob(PROJE + '/Assets/**/*.asmdef', recursive=True): j = oku(f); A[j['name']] = (f, j); BIZIM.append(j['name'])
KLASOR = {os.path.dirname(f): n for n, (f, j) in A.items()}
for n in BIZIM:   # yazım hatalı ya da kurulu olmayan başvuru; koşulu sağlanmayan derlemeler (LiveKit) Unity'de hiç derlenmez
    if any(c.startswith('SC_') for c in A[n][1].get('defineConstraints', [])) and not EK: continue
    for x in A[n][1].get('references', []):
        if (G.get(x[5:]) if x.startswith('GUID:') else x) not in A: sorun.append(f'{n}: "{x}" başvurusu projede ve paketlerde yok'); print('BAŞVURU SORUNU:', sorun[-1])
REF = {}
for r in paketler.values():
    for f in glob.glob(r + '/**/*.asmref', recursive=True):
        x = oku(f)['reference']; x = G.get(x[5:], x) if x.startswith('GUID:') else x
        REF.setdefault(x, []).append(os.path.dirname(f))
ASMREF = {d for l in REF.values() for d in l}


def kaynaklar(n):
    o = []
    for kok in [os.path.dirname(A[n][0])] + REF.get(n, []):
        for d, alt, fs in os.walk(kok):
            if d != kok and (d in KLASOR or d in ASMREF): alt[:] = []; continue
            alt[:] = [s for s in alt if not s.endswith('~') and not s.startswith('.')]
            o += [os.path.join(d, x) for x in fs if x.endswith('.cs')]
    return sorted(set(o))


def uyar(j, plat):
    adlar = {'editor': 'Editor', 'android': 'Android', 'ios': 'iOS'}[plat]
    inc, exc = j.get('includePlatforms') or [], j.get('excludePlatforms') or []
    return (adlar in inc) if inc else (adlar not in exc)


def bag(n, plat):
    r = []
    for x in A[n][1].get('references', []):
        x = G.get(x[5:], x) if x.startswith('GUID:') else x
        if x in A and uyar(A[x][1], plat): r.append(x)
    # yalnız paketler için kolaylık; bizim asmdef'lerimiz UI'yi de kendisi yazmalıdır
    if n not in BIZIM and n.startswith(('Unity.InputSystem', 'Unity.RenderPipelines')):
        r += [x for x in ('UnityEngine.UI', 'UnityEditor.UI') if x in A and uyar(A[x][1], plat)]
    return sorted(set(r))


nv = lambda v: tuple(int(x) for x in (re.findall(r'\d+', v) + ['0', '0', '0'])[:3])


def surum_tanimlari(j):
    o = []
    for d in j.get('versionDefines', []):
        v = SURUM if d['name'] == 'Unity' else surumler.get(d['name'])
        if v is None: continue
        m = re.findall(r'\d[\w.\-]*', d['expression'])
        if not m or (nv(v) >= nv(m[0]) and (len(m) < 2 or nv(v) < nv(m[1]))): o.append(d['define'])
    return o


TEMEL = [f'UNITY_{ANA}', f'UNITY_{ANA}_{ARA}', f'UNITY_{ANA}_{ARA}_{YAMA}'] + [f'UNITY_{ANA}_{k}_OR_NEWER' for k in range(int(ARA) + 1)] + \
    [f'UNITY_{y}_{k}_OR_NEWER' for y in range(2017, 2024) for k in range(1, 5)] + \
    ['UNITY_5_3_OR_NEWER', 'CSHARP_7_3_OR_NEWER', 'NET_STANDARD', 'NET_STANDARD_2_0', 'NET_STANDARD_2_1', 'NETSTANDARD', 'NETSTANDARD2_1', 'TRACE',
     'ENABLE_LEGACY_INPUT_MANAGER', 'UNITY_64', 'ENABLE_PROFILER', 'UNITY_INCLUDE_TESTS', 'ENABLE_UNITYWEBREQUEST', 'ENABLE_AUDIO', 'ENABLE_PHYSICS', 'ENABLE_TERRAIN',
     'ENABLE_VIDEO', 'ENABLE_MICROPHONE', 'ENABLE_JOB_SYSTEM', 'ENABLE_BURST_AOT', 'ENABLE_AR']
PLAT = {'editor': ['UNITY_EDITOR', 'UNITY_EDITOR_64', 'UNITY_EDITOR_LINUX', 'UNITY_STANDALONE', 'UNITY_STANDALONE_LINUX', 'ENABLE_MONO', 'DEBUG', 'UNITY_ASSERTIONS', 'ENABLE_UNITY_COLLECTIONS_CHECKS'],
        'android': ['UNITY_ANDROID', 'ENABLE_IL2CPP', 'UNITY_ANDROID_API'], 'ios': ['UNITY_IOS', 'UNITY_IPHONE', 'ENABLE_IL2CPP']}
MOTOR = sorted(glob.glob(D + 'Managed/UnityEngine/*.dll'))
# Telefon hedefleri: modül verilmişse onun oyuncu dll'leri; yoksa Editor dll'leri (bunlar güvenlik denetimli derlenmiştir, tanım eklenir)
OYUNCU = {'ios': sorted(f for f in glob.glob(os.environ.get('SC_IOS', '/yok') + '/**/il2cpp/Managed/*.dll', recursive=True) if os.path.basename(f).startswith('UnityEngine'))}
for _p in ('android', 'ios'):
    if not OYUNCU.get(_p): PLAT[_p].append('ENABLE_UNITY_COLLECTIONS_CHECKS')
# manifest'te (ve paketlerin bağımlılıklarında) olmayan motor modülü Unity'de kapalıdır; türleri bizim kodumuza görünmez
_mod = lambda f: re.fullmatch(r'UnityEngine\.(\w+)Module\.dll', os.path.basename(f))
ACIK = {a[18:].replace('.', '') for a in paketler if a.startswith('com.unity.modules.')}
_KAT = {a[18:].replace('.', '') for a in KATALOG if a.startswith('com.unity.modules.')} | {os.path.basename(d)[18:].replace('.', '') for d in glob.glob(PM + 'BuiltInPackages/com.unity.modules.*')}
KAPALI = _KAT - ACIK
print('Kapalı motor modülleri: ' + (', '.join(sorted(KAPALI)) or 'yok'))
acik_mi = lambda f: not (_mod(f) and _mod(f)[1].lower() in KAPALI)
NS = glob.glob(D + 'NetStandard/ref/2.1.0/*.dll') + glob.glob(D + 'NetStandard/compat/2.1.0/shims/*/*.dll')
NS_ED = glob.glob(D + 'NetStandard/EditorExtensions/*.dll') + glob.glob(D + 'NetStandard/Extensions/**/*.dll', recursive=True)
EKLENTI = [f for r in paketler.values() for f in glob.glob(r + '/**/*.dll', recursive=True) if '~' not in f[len(r):] and re.search(r'nunit\.framework|Unity\.Burst\.Unsafe|LowLevel\.ILSupport|Mono\.Cecil', f)]
EK = EK or paketler.get('io.livekit.livekit-sdk')
if EK: EKLENTI += [f for r in (EK, paketler.get('com.unity.nuget.newtonsoft-json', EK)) for f in glob.glob(r + '/Runtime/**/*.dll', recursive=True) if re.search(r'Google\.Protobuf|CompilerServices\.Unsafe|Newtonsoft\.Json\.dll', f) and 'AOT' not in f]
sonuc = {}


def derle(n, plat):
    j = A[n][1]; cik = f'{IS}/{plat}/{n}.dll'; os.makedirs(os.path.dirname(cik), exist_ok=True)
    # Unity derleyiciye yalnız asmdef'te YAZILI başvuruları verir; dolaylı olanlar eklenirse eksik başvuru burada görünmez (iOS #1: Unity.Mathematics)
    seen = set(bag(n, plat))
    refs = NS + [f for f in (OYUNCU.get(plat) or [f for f in MOTOR if plat == 'editor' or 'UnityEditor' not in os.path.basename(f)]) if n not in BIZIM or acik_mi(f)] + EKLENTI + [f'{IS}/{plat}/{x}.dll' for x in seen]
    if plat == 'editor': refs += NS_ED + [D + 'Managed/UnityEditor.Graphs.dll'] + glob.glob(D + 'Managed/Unity.Cecil*.dll')
    src = kaynaklar(n)
    L = ['-target:library', '-nologo', '-nostdlib+', '-langversion:9.0', '-deterministic', '-unsafe+', '-out:' + cik,
         '-nowarn:0649,0414,1591,0169,0612,0108,0219,0067,1701,1702,8632' + ('' if n in BIZIM else ',0618,0436,0672')]
    L += ['-define:' + ';'.join(TEMEL + PLAT[plat] + surum_tanimlari(j))] + [f'-r:"{f}"' for f in refs if os.path.exists(f)] + [f'"{s}"' for s in src]
    rsp = cik[:-4] + '.rsp'; damga = cik[:-4] + '.damga'
    # Unity paketleri kaynakları, tanımları ve bağımlılıkları değişmedikçe yeniden derlenmez; bizim kodumuz her seferinde derlenir
    if n not in BIZIM:
        dz = lambda f: f'{f}|{os.stat(f).st_size}|{os.stat(f).st_mtime_ns}'
        oz = hashlib.sha256('\n'.join(L + [dz(f) for f in src] + [open(f'{IS}/{plat}/{x}.damga').read() if os.path.exists(f'{IS}/{plat}/{x}.damga') else 'yok' for x in sorted(seen)]).encode()).hexdigest()
        if os.path.exists(cik) and os.path.exists(damga) and open(damga).read() == oz: sonuc[(plat, n)] = (0, 0); return
        if os.path.exists(damga): os.remove(damga)
    open(rsp, 'w').write('\n'.join(L))
    r = subprocess.run([D + 'NetCoreRuntime/dotnet', D + 'DotNetSdkRoslyn/csc.dll', '-noconfig', '@' + rsp], capture_output=True, text=True)
    s = (r.stdout + r.stderr).splitlines()
    er = sorted({l for l in s if re.search(r'\berror\b', l)}); wr = sorted({l for l in s if ' warning ' in l})
    sonuc[(plat, n)] = (r.returncode, len(er))
    if n not in BIZIM and r.returncode == 0: open(damga, 'w').write(oz)
    if n in BIZIM or r.returncode:
        cikti = [f'{plat:8s}{n:44s} {"TAMAM" if r.returncode == 0 else "HATA "} hata {len(er)}, uyarı {len(wr)}, dosya {len(src)}']
        cikti += ['    ' + l.replace(PROJE + '/', '')[:330] for l in er[:40 if n in BIZIM else 6]]
        if n in BIZIM: cikti += ['    uyarı: ' + l.replace(PROJE + '/', '')[:260] for l in wr[:40]]
        print('\n'.join(cikti), flush=True)


def calistir(plat):
    hedef = [n for n in BIZIM if uyar(A[n][1], plat)]
    need, st = set(), list(hedef)
    while st:
        x = st.pop()
        if x not in need: need.add(x); st += bag(x, plat)
    bitti = set()
    with cf.ThreadPoolExecutor(4) as ex:
        while need - bitti:
            l = [x for x in need - bitti if all(d in bitti for d in bag(x, plat))]
            if not l: raise SystemExit('asmdef döngüsü: ' + str(need - bitti))
            list(ex.map(lambda x: derle(x, plat), sorted(l))); bitti |= set(l)


for p in sys.argv[1:] or ['editor', 'android', 'ios']: calistir(p)
kotu = [k for k, v in sonuc.items() if v[0]]
print(f'SONUÇ: {len(sonuc) - len(kotu)}/{len(sonuc)} derleme temiz' + (', hatalı: ' + ', '.join(f'{a}/{b}' for a, b in kotu) if kotu else ''))
sys.exit(1 if kotu or sorun else 0)
