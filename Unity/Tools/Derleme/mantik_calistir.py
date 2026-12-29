#!/usr/bin/env python3
"""Unity Editor açmadan C# mantığını gerçekten ÇALIŞTIRIR: küçük bir konsol programını SonCephe.Runtime.dll ile derleyip Unity'nin .NET'inde koşar.

  SC_UNITY=… SC_IS=… python3 mantik_calistir.py Test.cs [Ortak.cs…] [--derle] [program değişkenleri…]

Test.cs içinde `static int Main(string[] a)` olmalı (0: geçti). --derle: önce derleme_denetimi.py editor ile dll'leri tazeler.
Yalnız yönetilen kod çalışır: GameObject, fizik, Quaternion.Slerp gibi motorun C++ tarafını isteyen çağrılar burada hata verir."""
import glob, json, os, subprocess, sys
BU = os.path.dirname(os.path.abspath(__file__)); D = os.path.join(os.environ['SC_UNITY'], 'Data') + '/'; IS = os.environ.get('SC_IS', '/tmp/sc_derle'); a = [x for x in sys.argv[1:] if x != '--derle']
if '--derle' in sys.argv and subprocess.run([sys.executable, BU + '/derleme_denetimi.py', 'editor'], stdout=subprocess.DEVNULL).returncode: sys.exit('derleme hatalı: derleme_denetimi.py editor')
KA = [a.pop(0)]
while a and a[0].endswith('.cs'): KA.append(a.pop(0)) # ek kaynaklar
ad = os.path.splitext(os.path.basename(KA[0]))[0]; C = f'{IS}/mantik/{ad}' + os.environ.get('SC_EK', '') # SC_EK: aynı anda ikinci koşu için ayrı klasör
os.makedirs(C, exist_ok=True)
rt = sorted(glob.glob(D + 'NetCoreRuntime/shared/Microsoft.NETCore.App/*'))[-1]; sistem = [f for f in glob.glob(rt + '/*.dll') if os.path.basename(f).startswith(('System', 'mscorlib', 'netstandard', 'Microsoft.CSharp', 'Microsoft.Win32'))]
biz = glob.glob(f'{IS}/editor/*.dll'); motor = glob.glob(D + 'Managed/UnityEngine/*.dll')
r = subprocess.run([D + 'NetCoreRuntime/dotnet', D + 'DotNetSdkRoslyn/csc.dll', '-noconfig', '-nologo', '-nostdlib+', '-langversion:9.0', '-unsafe+', '-nowarn:1701,1702,0436', f'-out:{C}/{ad}.dll'] + [f'-r:{f}' for f in sistem + biz + [m for m in motor if 'UnityEngine' in os.path.basename(m)]] + KA, capture_output=True, text=True)
if r.returncode: sys.exit(r.stdout + r.stderr)
json.dump({'runtimeOptions': {'tfm': 'net' + os.path.basename(rt)[:3], 'framework': {'name': 'Microsoft.NETCore.App', 'version': os.path.basename(rt)}}}, open(f'{C}/{ad}.runtimeconfig.json', 'w'))
for f in biz + motor:
    h = f'{C}/{os.path.basename(f)}'
    if os.path.islink(h): os.unlink(h)
    if not os.path.exists(h): os.symlink(f, h)
sys.stdout.flush(); os.execv(D + 'NetCoreRuntime/dotnet', [D + 'NetCoreRuntime/dotnet', f'{C}/{ad}.dll'] + a) # aynı süreç: durdurulunca sınama da durur
