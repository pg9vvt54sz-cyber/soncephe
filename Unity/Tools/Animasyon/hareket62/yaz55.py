import json
C=json.load(open('klip55.json')); W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
open(W+'savasklip55.js','w').write('''// SON CEPHE – Çanakkale'nin savaş hareketleri: temkinli yürüyüş, eğik koşu, teçhizatlı depar, dizler kırık hazır bekleme, merdiven tırmanışı.
// Kaynak: CMU Motion Capture Database (77_31, 77_10, 102_10, 77_03, 13_33; ücretsiz, ticari kullanım serbest). Üretim: Tools/Animasyon/savas55 (uret55.py + ayar55.json). Elle düzenlenmez.
// s süre (sn), v doğal hız ve y tırmanma hızı (iskelet birimi/sn), k kare, q kemik dönüşleri (int16/32767), p kalça yeri (int16/30000). Evre 0: sol ayak öne geçerken.
export const KLIP = '''+json.dumps(C,separators=(',',':'))+';\n')
