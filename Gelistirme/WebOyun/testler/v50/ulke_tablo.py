# Ülke tablosu + bayrak resmi. Girdi: @ip-location-db/geo-whois-asn-country (CSV, veri: NRO, CC BY 4.0) ve flag-icons (MIT) paketleri.
# kullanım: python -I yap.py <csv klasörü> <4x3 svg klasörü> <çıktı: ulke.bin.gz> <çıktı: bayrak.webp> <çıktı: kodlar.txt>
import csv, gzip, heapq, ipaddress, os, struct, sys
A, F, B, W, KD = sys.argv[1:]
svg = sorted(f[:-4] for f in os.listdir(F) if len(f) == 6 and f.endswith('.svg')); svg = [k for k in svg if k not in ('eu', 'un', 'xx')]
open(KD, 'w').write(' '.join(svg)); no = {k.upper(): i + 1 for i, k in enumerate(svg)}; assert len(svg) < 255
out = [b'SCU1', bytes([len(svg)]), ''.join(svg).encode()]
for v in (4, 6):
    s = 64 if v == 6 else 0                                             # IPv6'da ilk 64 bit yeter (ev/telefon ağı)
    L = [(int(ipaddress.ip_address(a)) >> s, int(ipaddress.ip_address(b)) >> s, no.get(c, 0)) for a, b, c in csv.reader(open(f'{A}/geo-whois-asn-country-ipv{v}.csv'))]
    for q in (['10.0.0.0/8', '100.64.0.0/10', '127.0.0.0/8', '169.254.0.0/16', '172.16.0.0/12', '192.168.0.0/16'] if v == 4 else ['::/16', 'fc00::/7', 'fe80::/10']):
        g = ipaddress.ip_network(q); L += [(int(g[0]) >> s, int(g[-1]) >> s, 0)]
    L = sorted((a, b - a, b, c) for a, b, c in L)
    T = [(0, 0)]; H = []; P = sorted({a for a, *_ in L} | {b + 1 for _, _, b, _ in L}); i = 0
    for x in P:                                                         # üst üste binen aralıklarda en dar olan geçerlidir
        while i < len(L) and L[i][0] == x: heapq.heappush(H, (L[i][1], L[i][2], L[i][3])); i += 1
        while H and H[0][1] < x: heapq.heappop(H)
        c = H[0][2] if H else 0
        if T[-1][0] == x: T[-1] = (x, c)
        elif T[-1][1] != c: T.append((x, c))
    if v == 6 and T[-1][0] >> 64: T.pop()
    if v == 4 and T[-1][0] >> 32: T.pop()
    T = [t for i, t in enumerate(T) if i == 0 or t[1] != T[i - 1][1]]; n = len(T); print('ipv', v, n)
    out.append(struct.pack('<I', n)); w = 8 if v == 6 else 4
    d = b''.join(((t[0] - (T[i - 1][0] if i else 0)) & (2 ** 64 - 1)).to_bytes(w, 'little') for i, t in enumerate(T))   # farklar, sütun sütun: küçük dosya
    out += [d[i::w] for i in range(w)] + [bytes(t[1] for t in T)]
z = gzip.compress(b''.join(out), 9, mtime=0); open(B, 'wb').write(z); print('tablo', len(z) // 1024, 'KB', len(svg), 'ülke')
