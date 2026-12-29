# SON CEPHE toplu Unity aktarımı: ortak yönerge
Kullanıcı (Türkçe konuşur) web oyununun (three.js, `claude/oyun` 150.0-1) BÜTÜNÜYLE Unity 6000.3.31f1 (URP 17.3) projesine taşınmasını istedi. Sen bir iş kolunu yürütüyorsun.

## Yerler
- Senin çalışma kopyan ve dalın: S/is/<KOL> (dal is/<KOL>). YALNIZ burada dosya değiştir. S = S (devam_kur.sh yazdırır)
- Her bash çağrısının başında: `. S/ortam.sh; export SC_IS=S/unity/is_<KOL>; unset SC_HEDEF; export U=S/is/<KOL>/Unity A=$U/Tools/Aktarim` (değişkenler çağrılar arası KALMAZ)
- Web kaynağı (SALT OKUNUR): S/web150 (web/, sunucu/ + node_modules). Bazı dosyaların daha okunur biçimi Gelistirme/WebOyun altındadır ama ESKİDİR; doğru olan web/ ve sunucu/'dur.
- Önce oku: $U/Tools/Aktarim/BENIOKU.md, sayfa/dok.js, yaz.mjs, tarayici.mjs; $U/Assets/SonCephe/Scripts/Runtime/Web/*, Editor/SCWeb*.cs; $U/Belgeler/GECIS_LISTESI.md içinde kendi bölümlerin; CLAUDE.md.
- Geçici dosyaların: S/tmp_<KOL>/

## Kurallar
- Değerler (hasar, hız, ölçü, koordinat, fiyat, süre) web/sunucu kaynağından OTOMATİK dökülür ya da birebir alınır; tahmin yok. Kaynağı kod yorumunda dosya adıyla an.
- Gerçek uygulama yaz: boş işlev, sahte veri, "TODO" yok. Yapamadığını raporda açıkça söyle; yapılmamış şeyi yapılmış gösterme.
- C#: adlar/yorumlar Türkçe (mevcut koda uy, kısa yorum), ad alanı `SonCephe.Web.<Kol>`; klasör Scripts/Runtime/Web/<Kol>/ ve Scripts/Editor/Web<Kol>/. C# 9. Her MonoBehaviour/ScriptableObject kendi adlı dosyada (sınıf adı bütün projede tek). `GetComponent<X>() ?? …`, `Shader.Find(..) ?? …`, Unity nesnesinde `?.` YASAK. Runtime'da UnityEditor/platform çağrısı #if ile. Reflection'a dayanma (IL2CPP); JSON için SonCephe.Map.SCJson.
- Mümkün olan her mantığı motor bağımsız sınıflara koy ki S'de gerçekten çalıştırılıp web'in sonucuyla karşılaştırılabilsin (mantik_calistir.py; web tarafını node ya da oyunAc ile koşup sayıları karşılaştır). Bu karşılaştırma testleri $U/Tools/Derleme/mantik/ altına, EditMode'da anlamlı olanlar Tests/Editor'e.
- Performans: her nesneye Update koyma (yönetici sınıf), karede bellek ayırma, LINQ'siz sıcak yol, malzemeyi çoğaltma (sharedMaterial / MaterialPropertyBlock), havuz kullan.
- Görsel çıktıyı goster.mjs ile üret ve Read ile KENDİN BAK (web'deki görüntüyle karşılaştır).
- Mevcut kodu bozma; ortak dosyalara (SCSetup, SCDenetim, SCWebModelImporter, dok.js, asmdef'ler, manifest) dokunman gerekiyorsa küçük ve ekleyici yap, raporda yaz. GECIS_LISTESI.md, ILERLEME.md, CLAUDE.md'ye DOKUNMA: durumunu raporla, ana oturum yazar.
- Terörist, Zombi, RP saçı, Yıkık Şehir gibi kaldırılan içerik geri gelmez (listenin 14. bölümü). Canlı sunucuya/internete bağlanma. web/ ve sunucu/ değişmez.
- Yeni ikili içerik için yaklaşık üst sınır kol başına 200 MB; doku kalitesini düşürme ama aynı içeriği iki kez yazma. Tek dosya < 50 MB.
- Makine ortak (4 çekirdek, 6 kol): aynı anda en çok BİR tarayıcı ya da derleme; komutları 100 sn altında tut, uzunsa arka planda çalıştır. Kendi başlattığın süreçler dışındakileri durdurma. Alt ajan açma.
- Çıktılarını kısalt (cut/head); kaynak satırları çok uzun: `cut -c1-1500`, `grep -o`.

## Bitirme
meta_uret.py, kaynak_denetimi.py, derleme_denetimi.py (editor android ios), varsa golge_denetimi.py ve GlbTesti temiz olmalı. Anlamlı aşamalarda is/<KOL> dalına Türkçe commit (push YOK). Commit sonu satırları:
Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_014MmSR83uFtbJ7LdfxJTqYd
Son rapor (en çok 500 sözcük): yapılanlar; başka kolların kullanacağı genel API (sınıf.işlev imzaları, adresler); çalıştırılan testler ve gerçek sonuçları; eksik kalanlar ve nedeni; liste maddelerinin durumu; MB.
