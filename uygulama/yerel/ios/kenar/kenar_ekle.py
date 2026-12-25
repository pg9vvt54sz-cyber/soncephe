#!/usr/bin/env python3
"""kenar_ekle.py <eski.ipa> <yeni.ipa> : kenar.c'yi derler (clang + ld64.lld), Frameworks/KenarKoru.framework olarak koyar, App'e yüklenecek kitaplık diye yazar."""
import os, plistlib, struct, subprocess, sys, tempfile, zipfile
K = os.path.dirname(os.path.abspath(__file__)); AD = 'KenarKoru'; YOL = f'@rpath/{AD}.framework/{AD}'
TBD = '--- !tapi-tbd\ntbd-version: 4\ntargets: [ arm64-ios ]\ninstall-name: {}\nexports:\n  - targets: [ arm64-ios ]\n    symbols: [ {} ]\n...\n'
def derle():
    d = tempfile.mkdtemp(); y = lambda a: os.path.join(d, a)
    for a, n, s in (('objc', '/usr/lib/libobjc.A.dylib', '_objc_getClass, _class_getSuperclass, _sel_registerName, _class_addMethod, _class_respondsToSelector, _objc_msgSend, _objc_msgSendSuper'),
                    ('sys', '/usr/lib/libSystem.B.dylib', 'dyld_stub_binder'), ('ui', '/System/Library/Frameworks/UIKit.framework/UIKit', '_UIApplicationDidBecomeActiveNotification, _UIKeyboardDidHideNotification')):
        open(y(a + '.tbd'), 'w').write(TBD.format(n, s))
    subprocess.run(['clang', '-target', 'arm64-apple-ios13.0', '-O2', '-nostdinc', '-ffreestanding', '-fno-stack-protector', '-Wall', '-Werror', '-c', K + '/kenar.c', '-o', y('k.o')], check=True)
    subprocess.run(['ld64.lld' if not os.path.exists('/usr/bin/ld64.lld-18') else 'ld64.lld-18', '-dylib', '-arch', 'arm64', '-platform_version', 'ios', '13.0', '18.5', '-install_name', YOL, '-headerpad', '0x2000', '-current_version', '1', '-compatibility_version', '1', '-o', y(AD), y('k.o'), y('objc.tbd'), y('sys.tbd'), y('ui.tbd')], check=True)
    return open(y(AD), 'rb').read()
def bagla(b):  # LC_LOAD_WEAK_DYLIB: parça bir nedenle yoksa uygulama yine açılır
    b = bytearray(b); mg, _, _, _, n, sz, _, _ = struct.unpack('<8I', b[:32]); assert mg == 0xfeedfacf, 'arm64 değil'
    o, mn = 32, len(b)
    for _ in range(n):
        c, s = struct.unpack('<2I', b[o:o + 8]); assert c != 0x1d, 'imzalı ikili: önce imzasız kabuk ver'
        if c in (0xc, 0x80000018): assert bytes(b[o + 24:o + s]).split(b'\0')[0].decode() != YOL, 'zaten ekli'
        if c == 0x19:
            for k in range(struct.unpack('<I', b[o + 64:o + 68])[0]):
                f = struct.unpack('<I', b[o + 72 + k * 80 + 48:o + 72 + k * 80 + 52])[0]; mn = min(mn, f) if f else mn
        o += s
    ad = YOL.encode() + b'\0'; ad += b'\0' * (-(24 + len(ad)) % 8); kmt = struct.pack('<6I', 0x80000018, 24 + len(ad), 24, 2, 0x10000, 0x10000) + ad
    assert o + len(kmt) + 32 <= mn and not any(b[o:o + len(kmt)]), 'başlıkta yer yok'
    b[o:o + len(kmt)] = kmt; b[16:24] = struct.pack('<2I', n + 1, sz + len(kmt)); return bytes(b)
def main(g, c):
    dy = derle(); P = 'Payload/App.app/'; fw = f'{P}Frameworks/{AD}.framework/'
    with zipfile.ZipFile(g) as G, zipfile.ZipFile(c + '.y', 'w', zipfile.ZIP_DEFLATED) as C:
        ana = plistlib.loads(G.read(P + 'Info.plist')); vb = 0
        for i in G.infolist():
            v = G.read(i)
            if i.filename == P + 'App': v = bagla(v); vb = 1
            C.writestr(i, v)
        assert vb
        def yaz(ad, v, m): z = zipfile.ZipInfo(ad, G.getinfo(P + 'App').date_time); z.external_attr = m << 16; z.create_system = 3; z.compress_type = 8; C.writestr(z, v)
        yaz(fw + AD, dy, 0o100755)
        yaz(fw + 'Info.plist', plistlib.dumps({'CFBundleDevelopmentRegion': 'en', 'CFBundleExecutable': AD, 'CFBundleIdentifier': ana['CFBundleIdentifier'] + '.kenarkoru', 'CFBundleInfoDictionaryVersion': '6.0', 'CFBundleName': AD, 'CFBundlePackageType': 'FMWK', 'CFBundleShortVersionString': '1.0', 'CFBundleVersion': '1', 'CFBundleSupportedPlatforms': ['iPhoneOS'], 'MinimumOSVersion': '13.0'}, fmt=plistlib.FMT_BINARY), 0o100644)
    os.replace(c + '.y', c); print('tamam', len(dy), 'bayt parça')
if __name__ == '__main__': main(*sys.argv[1:3])
