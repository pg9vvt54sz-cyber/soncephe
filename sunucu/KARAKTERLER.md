# Kişisel karakterler

Hesap sahibi kendi karakterini, Çanakkale Askeri ve Kobra arasından seçebilir. Diğer hesaplarda yalnızca ortak karakterler görünür. Başkalarının seçtiği modelleri takım ve maç ekranları göstermeye devam eder.

Sunucu, yetki listesini başlangıçta veri klasöründeki `karakter-sahipleri.json` dosyasından okur. Varsayılan klasör `/opt/soncephe/sunucu/veri` olup `DATA_DIR` ile değiştirilebilir. Bu dosyayı web klasörüne veya Git deposuna koymayın. Dosyayı sunucu hesabı okuyabilmelidir.

JSON nesnesinde `Ali`, `Askim` (Esma), `Ahu`, `Aysun` ve `Kumru` anahtarlarının her birine farklı bir dokuz haneli oyuncu ID’sini metin olarak yazın. Önceki dört kişilik dosya da geçerlidir. Bu durumda Kumru kimseye açılmaz. Eski `Erkek` adı Ali ile aynı kurala tabidir. Boş veya yinelenen değerler yapılandırma hatasıdır.

Önce özel dosyayı kurun, sonra oyunun normal sunucu güncellemesini çalıştırın. Sunucu yetki dosyası olmadan başlarsa kişisel seçimler kapanır ve yetkisiz eski seçimler Çanakkale Askeri olarak kaydedilir. Yetki değişikliği için sunucuya yeniden yükleme gerekir.

Deneme için `node sunucu/testler/karakter59.cjs` komutunu çalıştırın. Test geçici hesapları ve geçici bir veri klasörünü kullanır.

Kişisel karakterini seçen hesap oyundaki bütün giysileri giyebilir. Sunucu bu hakkı yalnız sahibin hesabında ve o karakter seçiliyken tanır; silah desenleri ve araçlar kapsam dışıdır. Ortak karaktere geçince sahip olunmayan parçalar standarda döner.
