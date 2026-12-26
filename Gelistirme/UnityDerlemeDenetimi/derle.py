# Unity Editor açmadan, Unity 6000.0.32f1'in GERÇEK dll'leri ve paket kaynaklarıyla derleme denetimi (lisans gerekmez, Editor çalışmaz).
# 1) SC_IS klasörü seç (varsayılan /tmp/sc_derle), Linux Editor arşivini indir (4,5 GB):
#    https://download.unity3d.com/download_unity/b2e806cf271c/LinuxEditorInstaller/Unity-6000.0.32f1.tar.xz
# 2) mkdir -p $SC_IS/ed && tar -xJf Unity-6000.0.32f1.tar.xz -C $SC_IS/ed --wildcards 'Editor/Data/Managed/*' 'Editor/Data/NetStandard/*' \
#      'Editor/Data/NetCoreRuntime/*' 'Editor/Data/DotNetSdkRoslyn/*' 'Editor/Data/Resources/PackageManager/*.tgz*' \
#      'Editor/Data/Resources/PackageManager/BuiltInPackages/*.cs' '*BuiltInPackages/*.asmdef' '*BuiltInPackages/*package.json' '*BuiltInPackages/*.dll'
# 3) python3 derle.py editor SonCephe.Runtime SonCephe.Editor SonCephe.Tests.Editor
#    python3 derle.py editor AliCharacter.Editor AliCharacter.Tests.Logic AliCharacter.Tests.Editor AliCharacter.Tests.Play
#    python3 derle.py android SonCephe.Runtime AliCharacter.Runtime ; python3 derle.py ios SonCephe.Runtime
import sys,os,json,glob,re,subprocess,tarfile,concurrent.futures as cf
S=os.environ.get('SC_IS','/tmp/sc_derle').rstrip('/')+'/'; D=S+'ed/Editor/Data/'; PM=D+'Resources/PackageManager/'; OUT=S+'out/'
P=os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../Unity/Assets/SonCephe'))+'/'
os.makedirs(OUT,exist_ok=True); os.makedirs(S+'pk',exist_ok=True)
for t in glob.glob(PM+'Editor/*.tgz'):
    n=os.path.basename(t)[:-4]
    if not os.path.isdir(S+'pk/'+n) and re.search('mathematics|burst|test-framework-1|inputsystem|ai.navigation|ext.nunit|animation.rigging|collections',n): tarfile.open(t).extractall(S+'pk/'+n,filter='data')
roots=[S+'pk/'+n for n in os.listdir(S+'pk')]+glob.glob(PM+'BuiltInPackages/com.unity.*')
A={}; G={}
for r in roots:
    for f in glob.glob(r+'/**/*.asmdef',recursive=True):
        if '~' in f: continue
        j=json.load(open(f,encoding='utf-8-sig')); A[j['name']]=(f,j)
        if os.path.exists(f+'.meta'): G[re.search(r'guid: (\w+)',open(f+'.meta').read())[1]]=j['name']
ALI=P.replace('SonCephe/','AliCharacter/'); BIZ=('SonCephe','AliCharacter')
for f in glob.glob(P+'Scripts/*/*.asmdef')+glob.glob(P+'Tests/*/*.asmdef')+glob.glob(ALI+'**/*.asmdef',recursive=True): j=json.load(open(f)); A[j['name']]=(f,j)
dirs={os.path.dirname(f):n for n,(f,j) in A.items()}
def srcs(n):
    b=os.path.dirname(A[n][0]); o=[]
    for d,sub,fs in os.walk(b):
        if d!=b and (d in dirs): sub[:]=[]; continue
        sub[:]=[s for s in sub if not s.endswith('~')]
        if any(x.endswith('.asmref') for x in fs): sub[:]=[]; continue
        o+=[os.path.join(d,x) for x in fs if x.endswith('.cs')]
    if n=='Unity.RenderPipelines.Universal.Runtime': o+=[f for f in glob.glob(PM+'BuiltInPackages/com.unity.render-pipelines.universal/ShaderLibrary/**/*.cs',recursive=True)]; o=[f for f in o if 'VFXGraph' not in f]
    return o
eng=sorted(set(glob.glob(D+'Managed/UnityEngine/*.dll')))
ns=[f for f in glob.glob(D+'NetStandard/ref/2.1.0/*.dll')+glob.glob(D+'NetStandard/compat/2.1.0/shims/*/*.dll')+glob.glob(D+'NetStandard/EditorExtensions/*.dll')]
plug=[f for f in glob.glob(S+'pk/**/*.dll',recursive=True) if re.search(r'nunit.framework.dll|Unity.Burst.Unsafe|Collections.LowLevel.ILSupport',f)]
VER='UNITY_6000 UNITY_6000_0 UNITY_6000_0_32'.split()+['UNITY_6000_0_OR_NEWER']+[f'UNITY_{y}_{k}_OR_NEWER' for y in range(2017,2024) for k in range(1,5)]+['UNITY_5_3_OR_NEWER','CSHARP_7_3_OR_NEWER','NET_STANDARD','NET_STANDARD_2_0','NET_STANDARD_2_1','NETSTANDARD','NETSTANDARD2_1','TRACE','ENABLE_INPUT_SYSTEM','UNITY_64','ENABLE_PROFILER','UNITY_INCLUDE_TESTS','ENABLE_UNITYWEBREQUEST','ENABLE_AUDIO','ENABLE_PHYSICS','ENABLE_UNITY_COLLECTIONS_CHECKS','ENABLE_TEXTURE_STREAMING','ENABLE_VIRTUALTEXTURING','ENABLE_BURST_AOT','TEXTCORE_1_0_OR_NEWER']
PLAT={'editor':['UNITY_EDITOR','UNITY_EDITOR_64','UNITY_EDITOR_LINUX','UNITY_STANDALONE','UNITY_STANDALONE_LINUX','ENABLE_MONO','DEBUG','UNITY_ASSERTIONS'],'android':['UNITY_ANDROID','ENABLE_IL2CPP','UNITY_ANDROID_API'],'ios':['UNITY_IOS','UNITY_IPHONE','ENABLE_IL2CPP']}
vers={}
for r in roots:
    try: j=json.load(open(r+'/package.json')); vers[j['name']]=j['version']
    except Exception: pass
def vd(j):
    o=[]; nv=lambda v:tuple(int(x) for x in (re.findall(r'\d+',v)+['0','0','0'])[:3])
    for d in j.get('versionDefines',[]):
        n,e=d['name'],d['expression']; v=vers.get(n) or ('6000.0.32' if n=='Unity' else '1.0.0' if n.startswith('com.unity.modules') else None)
        if v is None: continue
        m=re.findall(r'[\d][\w.\-]*',e)
        if not m or (nv(v)>=nv(m[0]) and (len(m)<2 or nv(v)<nv(m[1]))): o.append(d['define'])
    return o
def deps(n): 
    r=[]
    for x in A[n][1].get('references',[]):
        x=G.get(x[5:],x) if x.startswith('GUID:') else x
        if x in A: r.append(x)
    if n.startswith(('Unity.InputSystem','Unity.RenderPipelines')) : r.append('UnityEngine.UI')
    un=[x for x in A[n][1].get('references',[]) if x.startswith('GUID:') and x[5:] not in G]
    if n=='Unity.InputSystem' and sys.argv[1]=='editor': r.append('UnityEditor.UI')
    if n in MAN: r+=[x for x in MAN[n] if x in A and x not in r]
    return r
C='Unity.RenderPipelines.Core.Runtime'; M=['Unity.Mathematics','Unity.Burst','Unity.Collections']
MAN={C:M+['Unity.InputSystem'],'Unity.RenderPipelines.Core.Runtime.Shared':[C],
'Unity.RenderPipelines.Universal.Runtime':M+[C,'Unity.RenderPipelines.Core.Runtime.Shared','Unity.RenderPipelines.Universal.Config.Runtime','Unity.RenderPipelines.Universal.Shaders','UnityEngine.UI','Unity.RenderPipelines.GPUDriven.Runtime'],
'Unity.RenderPipelines.GPUDriven.Runtime':M+[C],'Unity.RenderPipelines.Universal.Config.Runtime':[C],'Unity.RenderPipelines.Universal.Shaders':[]}
G.update({'df380645f10b7bc4b97d4f5eb6303d95':C,'75469ad4d38634e559750d17036d5f7c':'Unity.InputSystem'})
RR={}
def one(n,plat):
    j=A[n][1]; out=f'{OUT}{plat}/{n}.dll'
    if n.startswith(BIZ) or not os.path.exists(out):
        seen=set(); st=deps(n)
        while st:
            x=st.pop()
            if x not in seen: seen.add(x); st+=deps(x)
        refs=ns+[f for f in eng if plat=='editor' or 'UnityEditor' not in os.path.basename(f)]+plug+[f'{OUT}{plat}/{x}.dll' for x in seen]
        if plat=='editor': refs+=[f for f in glob.glob(D+'Managed/UnityEditor.*.dll')+glob.glob(D+'Managed/Unity.Cecil*.dll')+glob.glob(D+'Managed/unityplastic.dll')]
        rsp=OUT+plat+'/'+n+'.rsp'; os.makedirs(OUT+plat,exist_ok=True)
        L=['-target:library','-nologo','-nostdlib+','-langversion:9.0','-deterministic','-unsafe+','-out:'+out,'-nowarn:0649,0414,1591,0169,0618,0612,0108,0219,0067,1701,1702,8632']
        L+=['-define:'+';'.join(VER+PLAT[plat]+vd(j))]+[f'-r:"{f}"' for f in refs if os.path.exists(f)]+[f'"{s}"' for s in srcs(n)]
        open(rsp,'w').write('\n'.join(L))
        r=subprocess.run([D+'NetCoreRuntime/dotnet',D+'DotNetSdkRoslyn/csc.dll','-noconfig','@'+rsp],capture_output=True,text=True)
        o=r.stdout+r.stderr; er=sorted(set(l for l in o.splitlines() if ' error ' in l or l.startswith('error'))); wr=[l for l in o.splitlines() if ' warning ' in l]
        print(f'{plat:8s}{n:45s} {"TAMAM" if r.returncode==0 else "HATA"} hata {len(er)} uyarı {len(wr)} dosya {len(srcs(n))}',flush=True)
        for l in er[:12 if n.startswith(BIZ) else 5]: print('   ',l.replace(P,'').replace(ALI,'')[:300])
        if n.startswith(BIZ): 
            for l in wr[:6]: print('    u',l.replace(P,'').replace(ALI,'')[:220])
def plan(T,plat):
    done=set(); lvl=[]
    need=set(); st=list(T)
    while st:
        x=st.pop()
        if x not in need: need.add(x); st+=deps(x)
    while need-done:
        l=[x for x in need-done if all(d in done for d in deps(x))]
        if not l: print('döngü',need-done); break
        lvl.append(l); done|=set(l)
    with cf.ThreadPoolExecutor(4) as ex:
        for l in lvl: list(ex.map(lambda x:one(x,plat),sorted(l)))
plat=sys.argv[1]; plan(sys.argv[2:],plat)
