import sys; W=sys.argv[1]
exec(open('/tmp/claude-0/s/063057783081/scratchpad/v51/t/yama1.py').read().split("aralik('game.js'")[0])
yama('mac.js',[("r.du = u.bot ? (u.botDu ??= botDu(d.i)) : d.du;","if (u.bot && u.botG !== u.gun) { u.botG = u.gun; u.botDu = botDu(d.i, u.gun); } r.du = u.bot ? u.botDu : d.du;")])
yama('game.js',[("SARJOR, yeniAd } from './silahlar.js';","SARJOR, yeniAd } from './silahlar.js'; import './silahyedek.js';")])
s=open(W+'s/SES_LISANS_EK.md').read(); k='Ben Jaszczak, Brian Nelson, Kevin Heras, Matthew Nanney (Still North Media) | https://github.com/buddingmonkey/FreeFirearmsSFXLibrary | CC0 1.0 | tek atışa kırpma, yakın + uzak kayıt katmanı, yankı, seviye |'
s=s.rstrip('\n')+'\n\n## Sürüm 50: yeni silahların sesleri\n\nates_keskin, ates_makineli ve ates_vz61 artık oyunda çalmaz; yerlerine bunlar geçti.\n\n| Dosya (.mp3) | Tür | Kaynak adı | Yapan | Adres | Lisans | Yapılan düzenleme |\n|---|---|---|---|---|---|---|\n'
for a,b in [('ates_m249, _2, _3','AR-15 / D_30, D_31, D_32 + D_23, D_25'),('ates_kar98, _2','Mosin Nagant / M_19, M_21 + Tikka T3 / W_28 ve Benelli Nova / N_28 (orta mesafe)'),('ates_m24, _2','Tikka T3 / W_27, W_29 + W_28'),('ates_ump, _2, _3','1911 .45 / A_42P + Walther PPQ / X_41'),('ates_uzi, _2, _3','Carl Gustav M45 (ates_vz61 kaydı) + Walther PPQ / X_39P')]: s+=f'| {a} | katmanlı düzenleme | aynı kitaplık (The Free Firearm Sound Library): {b} | {k}\n'
s+='| kafa_tik | sentez | SON CEPHE için kodla üretildi (kısa metal tık) | SON CEPHE | – | özgün | – |\n'; open(W+'s/SES_LISANS_EK.md','w').write(s)
