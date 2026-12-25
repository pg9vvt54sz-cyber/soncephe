import shutil
W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
for f in ('profilsalon.js','profil50.js','stil50prof.css'): shutil.copyfile(f,W+f)
def yama(dosya,L):
    s=open(W+dosya).read()
    for a,b in L: assert s.count(a)==1,(dosya,s.count(a),a[:70]); s=s.replace(a,b)
    open(W+dosya,'w').write(s)
yama('kalite.js',[("export const lobiHizi = (cap, bosSn, ortulu) => ortulu ?","export const lobiHizi = (cap, bosSn, ortulu, duran = false) => duran && bosSn > 2.5 ? Math.min(cap, 15) : ortulu ?"),("sahneyi bütünüyle örten sayfada saniyede 4.","sahneyi bütünüyle örten sayfada saniyede 4. duran: profil garajı; yalnız silahlar hafifçe salınır, 15 kare yeter.")])
yama('game.js',[("const SALON = salonKur({ scene, camera, renderer, EK, canvas, ASSETS, loadSet,","const SALON = salonKur({ scene, camera, renderer, EK, canvas, ASSETS, loadSet, normalized,"),
 ("(now - sonDok) / 1000, sayfaOrter())","(now - sonDok) / 1000, sayfaOrter(), SALON.duragan)"),
 ("L.rim.color.set(s ? 0xdfeaff : 0xbcd6ff); L.rim.intensity = s ? 3.2 : 2.4; L.key.color.set(s ? 0xffffff : 0xfff0dc); L.key.intensity = s ? 3 : 3.5; L.fill.color.set(s ? 0xe6f0ff : 0xd8e6ff); hemi.color.set(s ? 0xe8f1ff : 0xc9dcf5); hemi.groundColor.set(s ? 0x6d7683 : 0x5b5140); hemi.intensity = s ? 1.9 : 1.45;","L.rim.color.set(s ? 0xfff6ea : 0xbcd6ff); L.rim.intensity = s ? 2.5 : 2.4; L.key.color.set(s ? 0xffe2b8 : 0xfff0dc); L.key.intensity = s ? 3.6 : 3.5; L.fill.color.set(0xd8e6ff); L.fill.intensity = s ? 1.2 : .9; hemi.color.set(s ? 0xdcebff : 0xc9dcf5); hemi.groundColor.set(s ? 0x7d756c : 0x5b5140); hemi.intensity = s ? 1.5 : 1.45; /* salon: ışıkların yerini profilsalon.js koyar */")])
