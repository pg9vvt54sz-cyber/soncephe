import sys
S='/tmp/claude-0/s/063057783081/scratchpad/'; W=S+'web/site/'
def yama(f,L):
    s=open(f).read()
    for a,b in L:
        if b in s and a not in b: continue
        assert s.count(a)==1,(f,s.count(a),a[:90]); s=s.replace(a,b)
    open(f,'w').write(s)
yama(W+'game.js',[
("import { dokuYukle, dokuBirak } from './doku.js';","import { dokuYukle, dokuBirak, IMG as DOKU_IMG } from './doku.js'; import { kapiKur } from './kapi50.js'; import { CEK } from './kapicek50.js'; import { evTarif } from './arazi.js';"),
("gorM: 75, tirman: true,","gorM: 75, tirman: true, otoKapi: true,"),
("function dunyaYik() { const kb","function dunyaYik() { KAPI.birak(); const kb"),
("if (!b.ray && b.h > y + 0.12 && !(b.y0 > y + 0.7)","if (!b.ray && !b.kapi && b.h > y + 0.12 && !(b.y0 > y + 0.7)"),
("const TIRMAN = tirmanKur({ Vec: V3, boxesNear, groundAt, boxTopAt, collide });","const TIRMAN = tirmanKur({ Vec: V3, boxesNear, groundAt, boxTopAt, collide });\nconst KAPI = kapiKur({ grup: () => worldGroup, camera, akis: akisKat, $, get settings() { return settings; }, player: () => player, state: () => state, play, msg, MC: () => MC, arac: p => ARAC.yakin(p), GOS: () => GOS, SEHIR, harita: () => dunyaAd, IMG: DOKU_IMG, TOUCH, botlar: () => units.bots || [], keys, cek: () => CEK, evTarif }); // açılıp kapanan kapılar (kapi50.js)"),
("function useVehicle() { ARAC.use(); }","function useVehicle() { if (!KAPI.bas()) ARAC.use(); } // araç yakında değilse aynı düğme kapıyı açar/kapatır"),
("spawnLoot(l.kind, l.x, l.z, l.y, l.n || 1, l.id, 1); // sunucu aynı listeyi aynı tohumla çıkarır","spawnLoot(l.kind, l.x, l.z, l.y, l.n || 1, l.id, 1); // sunucu aynı listeyi aynı tohumla çıkarır\n  KAPI.basla(); // ganimetten sonra: eşyanın yeri kapı kutularından etkilenmesin"),
("|| p.downed || !ARAC.yakin(p));","|| p.downed || !KAPI.dugme(ARAC.yakin(p)));"),
("  updateLamps(dt); if (worldGroup.visible) evAkis(dt)","  updateLamps(dt); KAPI.kare(dt); if (worldGroup.visible) evAkis(dt)"),
("${TGL('leanAds', 'Eğilince dürbün açılsın',","${TGL('otoKapi', 'Otomatik kapı', 'Koşarak yaklaştığın kapalı kapı kendiliğinden açılır. Kapalıyken kapıyı yalnız kapı butonu açar')}${TGL('leanAds', 'Eğilince dürbün açılsın',"),
("window.__scL = { GBK,","window.__scL = { KAPI, GBK,"),
("const MC = macKur({","const MC = macKur({ get KAPI() { return KAPI; },"),
])
yama(W+'mac.js',[("geriDon2(m); } } return; }","geriDon2(m); C.KAPI?.geriDon(m.kp); } } return; }"),("  const EL = {","  const EL = { kp: m => C.KAPI?.ag(m), // kapı durumu (kapi50.js)")])
yama(W+'tirman.js',[("{ if (b.ray || b.h <= y + .3","{ if (b.ray || b.kapi || b.h <= y + .3")])
yama(W+'sesler.js',[("yardim_et: 2 };","yardim_et: 2, kapi_ahsap_ac: 2, kapi_ahsap_kapa: 2, kapi_metal_ac: 1, kapi_metal_kapa: 1 };")])
c=open(W+'stil49.css').read()
if '#bUse.kapi' not in c:
    open(W+'stil49.css','a').write('\n/* kapı düğmesi (kapi50.js): araç düğmesiyle aynı yer; arenada yalnız kapı yanında görünür */\n#hud button#bUse.kapi{font-size:10.5px;line-height:1;border-color:rgba(255,207,87,.85);color:#ffe3a0}body.arena #hud button#bUse.kapi:not(.ctxoff){display:flex!important}\n')
l=open(W+'LISANSLAR.md').read()
if 'Kapılar (sürüm 50)' not in l:
    open(W+'LISANSLAR.md','a').write('''
## Kapılar (sürüm 50)

- Ahşap kapı sesleri ve metal mandal (`s/kapi_ahsap_*.mp3`, `s/kapi_metal_*.mp3` içinde): "RPG sounds", Kenney Vleugels (www.kenney.nl), CC0 1.0. https://opengameart.org/content/50-rpg-sound-effects
- Metal kapının gıcırtısı ve çarpması: "Door Open, Door Close Set", qubodup, CC0 1.0. https://opengameart.org/content/door-open-door-close-set Yapılan değişiklik: kesildi, tonu ve tınısı değiştirildi, seslerle birleştirildi.
- Kapı modelleri, dokuları ve düğme simgeleri: SON CEPHE için kodla üretilmiş özgün çalışmalar.
''')
yama(S+'web/vps_build.sh',[("cp \"$S/ganimet.js\" /home/user/SonCephe_VPS/sunucu/ganimet.mjs;","cp \"$S/ganimet.js\" /home/user/SonCephe_VPS/sunucu/ganimet.mjs; cp \"$S/kapiveri50.js\" /home/user/SonCephe_VPS/sunucu/kapiveri50.mjs; cp \"$S/kapicek50.js\" /home/user/SonCephe_VPS/sunucu/kapicek50.mjs;")])
print('tamam')
