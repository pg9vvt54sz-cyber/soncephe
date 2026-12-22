import sys,re; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(W+'kademe.js') as g:
    g.x("Resimler img/rutbe/:","\n","Resimler img/rutbe/ içinde 5 dosyadır: rozet.webp ve rozetb.webp (küçük/büyük rozetler, 5x2), cerk.webp (küçük durağan çerçeveler, 5x2), cer.webp (çerçeve + son sırada sol kanatlar, 5x3), rozet3b.bin (3B modeller).")
    g.x("const Y = 'img/rutbe/';","export function rozet(k","// büyük resimlerden bir hücre. <cer-p>: sayfaların <i>/<b>/<img> kuralları etkilemesin diye ayrı ad\nconst hucre = (cls, i, sira = 2) => `<cer-p class=\"${cls}\" style=\"--x:${i % 5 * 25}%;--y:${Math.floor(i / 5) * 100 / (sira - 1)}%\"></cer-p>`;\nexport const rozetI = (g, b) => hucre(b ? 'rI rB' : 'rI', g);\n")
    g.r("""<img src="${rozetYol(g, boy > 44)}" alt="" draggable="false" decoding="async">""","${rozetI(g, boy > 44)}")
    g.r("const KANAT = new Set(['elmas', 'as', 'asusta', 'ashakim', 'fatih']);","const KANAT = ['elmas', 'as', 'asusta', 'ashakim', 'fatih'];")
    g.r("""<img src="${Y}cs_${a}.webp" alt="" draggable="false" decoding="async">${s}""","${hucre('cS', g)}${s}")
    i=g.t.index("  const im = (q, k) =>"); j=g.t.index("// çerçeveli yuvarlak avatar"); t=g.t[i:j]
    t=re.sub(r'  const im = .*?; return','  const kn = KANAT.indexOf(a), K = kn < 0 ? \'\' : hucre(\'cKs\', 10 + kn, 3); return',t,count=1,flags=re.S)
    assert "${KANAT.has(a) ? im('k', 'cKs') + `<span class=\"cKg\">${im('k', 'cKs')}</span>` : ''}${im('c', 'cAn')}" in t, t[:900]
    t=t.replace("${KANAT.has(a) ? im('k', 'cKs') + `<span class=\"cKg\">${im('k', 'cKs')}</span>` : ''}${im('c', 'cAn')}","${K && K + `<span class=\"cKg\">${K}</span>`}${hucre('cAn', g, 3)}")
    t=re.sub(r'<i class="(\w+)"></i>',r'<cer-p class="\1"></cer-p>',t); g.t=g.t[:i]+t+g.t[j:]
with F(W+'rutbe.js') as g:
    n=g.t.count('<img src="${KD.rozetYol(g, 1)}" alt="">'); assert n==3,n; g.t=g.t.replace('<img src="${KD.rozetYol(g, 1)}" alt="">','${KD.rozetI(g, 1)}')
with F(W+'rozet3b.js') as g:
    g.r("(içinde yedek resim)","(içinde yedek resim)") if 0 else None
    g.x("async function yukle(ad) {","function ac() {","""// rozet3b.bin: bütün modeller tek dosyada; bir kez iner, sonra tarayıcı önbelleğinden okunur. Yalnız istenen parça açılır, dosyanın kendisi bellekte tutulmaz.
async function yukle(...L) { const y = await fetch(YOL + 'rozet3b.bin'); if (!y.ok) throw new Error('rozet modeli ' + y.status); const b = await y.arrayBuffer(), D = new DataView(b); if (D.getUint32(0, true) !== 0x00315a52) throw new Error('rozet dosyası bozuk'); const n = D.getUint32(4, true), I = JSON.parse(new TextDecoder().decode(new Uint8Array(b, 8, n))), R = A.R; return Promise.all(L.map(async ad => (await modelAc(b.slice(8 + n + I[ad][0], 8 + n + I[ad][0] + I[ad][1]), null, new GLTFLoader(), R, true)).scene)); }
""")
    g.r("L = await Promise.all([yukle(ad), K ? yukle('kanat') : null]);","L = await yukle(ad, ...(K ? ['kanat'] : []));")
    g.r("görünen rb_ resmi","görünen resim") if "görünen rb_ resmi" in g.t else None
    g.t=g.t.replace("kabın içindeki rb_ resmi görünür","kabın içindeki 2B rozet görünür")
with F(W+'stil29rank.css') as g:
    g.r(".kdR>img{display:block;width:100%!important;height:100%!important;object-fit:contain;","cer-p{display:block}.rI,.cS{background:url(img/rutbe/rozet.webp) var(--x) var(--y)/500% 200% no-repeat}.rB{background-image:url(img/rutbe/rozetb.webp)}.cS{background-image:url(img/rutbe/cerk.webp)}.cAn,.cKs{background:url(img/rutbe/cer.webp) var(--x) var(--y)/500% 300% no-repeat}\n.kdR>.rI{width:100%;height:100%;")
    g.r(".cerK>img,.cKg,.cKg>img{position:absolute;inset:0;width:100%!important;height:100%!important;max-width:none}",".cS,.cAn,.cKg,.cKs{position:absolute;inset:0}")
    g.t=g.t.replace(".u3K>img",".u3K>.rI").replace(".u3K.u3>img",".u3K.u3>.rI").replace(".ruN>img",".ruN>.rI")
    g.r("width:82%;height:82%;object-fit:contain;","width:82%;height:82%;")
    g.r("margin:calc(var(--u)*-7) 0 calc(var(--u)*-7) calc(var(--u)*-4)}","margin:calc(var(--u)*-7) calc(var(--u)*7) calc(var(--u)*-7) calc(var(--u)*-5)}")
    g.r("--b:min(92px,24vh)!important}","--b:min(74px,21vh)!important}")
    g.r(".okS .avK{width:min(148px,34vh);height:min(148px,34vh);font-size:34px}",".okS .avK{width:min(140px,32vh);height:min(140px,32vh);margin:min(18px,4vh) 24px min(26px,6vh);font-size:34px}")
    g.r(".cerG .avK{width:min(78px,19vh);height:min(78px,19vh)}.cerG b{",".cerG .avK{--fo:62%;width:min(80px,20vh);height:min(80px,20vh)}.cerG b{position:relative;z-index:1;text-shadow:0 1px 3px #000,0 0 4px #000;")
    g.r(".cerOn .cerB{width:min(78%,44vh);aspect-ratio:1;margin-bottom:2px}",".cerOn .cerB{width:min(70%,40vh);aspect-ratio:1;margin-bottom:7%}")
    g.r(".rkS .avK{width:44px;height:44px}",".rkS .avK{--fo:60%;width:44px;height:44px}")
    g.r("grid-template-columns:44px 46px minmax(90px","grid-template-columns:40px 54px minmax(90px")
    g.r(".rkO>div.uz{",".rkO>div:only-child{grid-column:1/-1}.rkO>div.uz{")
    g.r("32px 44px minmax(70px","30px 50px minmax(70px")
