"""LiveKit Unity v2.2.0 çevrimdışı paket denetimi. Proje dosyalarına yazmaz.

python3 Unity/Tools/Derleme/livekit_kontrol.py /sdk/klasoru
https://github.com/livekit/client-sdk-unity.git#v2.2.0
Kaynak: v2.2.0 .gitattributes ve Git LFS işaretçileri. GitHub üzerinden
yalnız işaretçiler alınabildi. Linux arm64 yolu 404, sürümde doğrulanamadı.
Liste fiziksel cihazlar, simülatör ve Editor kitaplıklarını birlikte içerir.
"""
import argparse
import hashlib
import json
from pathlib import Path

FILES = [
    ["Runtime/Plugins/Google.Protobuf.dll",472864,"f55f748003e177094d832b5177fc79749f2a93912cafd176503a45826b05d787"],
    ["Runtime/Plugins/System.Runtime.CompilerServices.Unsafe.dll",18024,"37768488e8ef45729bc7d9a2677633c6450042975bb96516e186da6cb9cd0dcf"],
    ["Runtime/Plugins/ffi-windows-arm64/livekit_ffi.dll",18117632,"b3c5dc67f682a5fdf1892071bd785572a2659a95fd77b252382bd270695ad110"],
    ["Runtime/Plugins/ffi-windows-x86_64/livekit_ffi.dll",24517632,"69598dae929bdfa01322c640c6118735e814d41055d602241d1c277f726fe03f"],
    ["Runtime/Plugins/ffi-android-armv7/liblivekit_ffi.so",10662488,"7fb671e3ce045de8ad0a86019a519ce3f8fde6e025624f0bac713f6541f6f3bb"],
    ["Runtime/Plugins/ffi-android-x86_64/liblivekit_ffi.so",22364864,"442d3c424a5fdfabed6023048ef43eb83e1bb27d0bfae9bb73970ec8edc2408b"],
    ["Runtime/Plugins/ffi-linux-x86_64/liblivekit_ffi.so",26360392,"65d91435e7251827d9c325ff11b811f9c1479f78beeba815b73c4c2357965f70"],
    ["Runtime/Plugins/ffi-android-arm64/liblivekit_ffi.so",18082808,"111bb11d2cac18f2b8c043fd6bf323bbefa50a8a758426231a999576f7aff985"],
    ["Runtime/Plugins/ffi-macos-x86_64/liblivekit_ffi.dylib",22577552,"60d4b6ba213282421a1049a0007620c55b2c419a5859749d1c4a4f0714776698"],
    ["Runtime/Plugins/ffi-macos-arm64/liblivekit_ffi.dylib",17594464,"7f1935173f2e91251da1e3848a1ad79c628d321cc7bbbd92f6840ad180e2c942"],
    ["Runtime/Plugins/ffi-android-arm64/libwebrtc.jar",560299,"c386cdc83f7b4018d0208c908ba2e35d0832110fa1f20b0fc581e4420ff72b29"],
    ["Runtime/Plugins/ffi-android-armv7/libwebrtc.jar",560299,"c386cdc83f7b4018d0208c908ba2e35d0832110fa1f20b0fc581e4420ff72b29"],
    ["Runtime/Plugins/ffi-android-x86_64/libwebrtc.jar",560299,"c386cdc83f7b4018d0208c908ba2e35d0832110fa1f20b0fc581e4420ff72b29"],
    ["Runtime/Plugins/ffi-ios-arm64/liblivekit_ffi.a",49446640,"42f4fe99ca007e821446bac275bc0d128d7ddaf4d1b3ce3c10052b38b46b0e1d"],
    ["Runtime/Plugins/ffi-ios-sim-arm64/liblivekit_ffi.a",49518384,"4524f394ad70e76f29a6a1312d467be8636e980bb292e161838555308ac540b7"],
]


def check(root):
    errors = []
    try:
        package = json.loads((root / 'package.json').read_text(encoding='utf-8'))
        if package.get('name') != 'io.livekit.livekit-sdk' or package.get('version') != '2.2.0':
            errors.append('SDK adı veya sürümü uyuşmuyor')
    except (OSError, ValueError) as exc:
        errors.append(str(exc))
    for name, size, digest in FILES:
        path = root / name
        try:
            with path.open('rb') as stream:
                if stream.read(64).startswith(b'version https://git-lfs.github.com/spec/'):
                    errors.append(f'{name}: Git LFS işaretçisi, {size} bayt gerekli')
                    continue
                if path.stat().st_size != size:
                    errors.append(f'{name}: beklenen {size} bayt')
                    continue
                stream.seek(0)
                h = hashlib.sha256()
                for chunk in iter(lambda: stream.read(1024 * 1024), b''):
                    h.update(chunk)
                if h.hexdigest() != digest:
                    errors.append(f'{name}: SHA-256 uyuşmuyor')
        except OSError as exc:
            errors.append(f'{name}: {exc.strerror}, {size} bayt gerekli')
    return errors


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('root', type=Path)
    issues = check(parser.parse_args().root)
    for issue in issues:
        print(issue)
    print(f'{len(FILES)} kitaplık, {len(issues)} sorun')
    raise SystemExit(int(bool(issues)))
