
// ---------------------------------------------------------------- SON CEPHE: güncellenen dosyalar
// ios_ayarla.sh bu dosyayı AppDelegate.swift'in sonuna ekler ve ana ekranın sınıfını OyunGorunumu yapar.
// Oyun dosyası güncellenmişse uygulamanın kalıcı klasöründen (Library/soncephe/depo), değilse IPA'nın içinden okunur.
// Hangi dosyanın güncellendiğini ortak/guncelle.js'nin yazdığı rota.json söyler. Adres: /o/SÜRÜM/yol
final class KaynakDeposu {
    static let ortak = KaynakDeposu()
    let kok: URL
    private var rota: [String: String] = [:]

    private init() {
        let kitaplik = FileManager.default.urls(for: .libraryDirectory, in: .userDomainMask)[0]
        var klasor = kitaplik.appendingPathComponent("soncephe", isDirectory: true)
        try? FileManager.default.createDirectory(at: klasor, withIntermediateDirectories: true, attributes: nil)
        var deger = URLResourceValues()
        deger.isExcludedFromBackup = true // yeniden indirilebilen dosyalar iCloud yedeğini doldurmaz
        try? klasor.setResourceValues(deger)
        kok = klasor
        oku()
    }

    func oku() {
        var yeni: [String: String] = [:]
        for ad in ["rota.json", "rota.json.yeni"] {
            guard let veri = try? Data(contentsOf: kok.appendingPathComponent(ad)),
                  let nesne = try? JSONSerialization.jsonObject(with: veri, options: []),
                  let sozluk = nesne as? [String: Any],
                  let dosyalar = sozluk["dosyalar"] as? [String: String] else { continue }
            for (yol, ozet) in dosyalar where ozet.count == 64 && ozet.allSatisfy({ "0123456789abcdef".contains($0) }) {
                yeni[yol] = ozet
            }
            break
        }
        rota = yeni
    }

    func depoYolu(_ yol: String) -> String? {
        if yol == "config.js" { return nil } // sunucu adresi hep uygulamanın içindekidir
        guard let ozet = rota[yol] else { return nil }
        let dosya = kok.appendingPathComponent("depo").appendingPathComponent(ozet).path
        return FileManager.default.fileExists(atPath: dosya) ? dosya : nil
    }
}

struct KaynakYolu: Router {
    var basePath: String = ""

    func route(for path: String) -> String {
        if path.hasPrefix("/o/") {
            let parcalar = path.dropFirst(3).split(separator: "/", maxSplits: 1, omittingEmptySubsequences: false)
            if parcalar.count == 2 {
                let yol = String(parcalar[1])
                if yol == "index.html" { KaynakDeposu.ortak.oku() } // açılış ekranı rotayı az önce yazmış olabilir
                return KaynakDeposu.ortak.depoYolu(yol) ?? basePath + "/oyun/" + yol
            }
        }
        if URL(fileURLWithPath: path).pathExtension.isEmpty { return basePath + "/index.html" }
        return basePath + path
    }
}

class OyunGorunumu: CAPBridgeViewController {
    override func router() -> Router {
        return KaynakYolu()
    }

    // Oyunda parmak kenardan kayınca bildirim / denetim perdesi tek kaydırışta açılmasın (sistem önce yalnız küçük bir ok gösterir)
    override var preferredScreenEdgesDeferringSystemGestures: UIRectEdge {
        return .all
    }

    // prefersHomeIndicatorAutoHidden false kalmalı (true olursa iOS yukarıdaki korumayı alt kenarda yok sayar). Capacitor 8 bunu kendisi false verir ve ezilmesine izin vermez;
    // bu yüzden SystemBars eklentisinde "hidden" açılmaz.

    override var prefersStatusBarHidden: Bool {
        return true
    }

    override func viewDidAppear(_ animated: Bool) {
        super.viewDidAppear(animated)
        kenarKoru()
        NotificationCenter.default.addObserver(self, selector: #selector(kenarKoru), name: UIApplication.didBecomeActiveNotification, object: nil)
        NotificationCenter.default.addObserver(self, selector: #selector(kenarKoru), name: UIResponder.keyboardDidHideNotification, object: nil)
    }

    override func viewDidDisappear(_ animated: Bool) {
        super.viewDidDisappear(animated)
        NotificationCenter.default.removeObserver(self, name: UIApplication.didBecomeActiveNotification, object: nil)
        NotificationCenter.default.removeObserver(self, name: UIResponder.keyboardDidHideNotification, object: nil)
    }

    // iOS kenar korumasını uygulamaya dönünce ve klavye kapanınca unutabiliyor: yeniden sorması istenir
    @objc private func kenarKoru() {
        setNeedsUpdateOfScreenEdgesDeferringSystemGestures()
        setNeedsUpdateOfHomeIndicatorAutoHidden()
        setNeedsStatusBarAppearanceUpdate()
    }

    // Telefon belleği azalınca oyuna haber verilir; oyun kullanmadığı model ve dokuları bırakır
    override func capacitorDidLoad() {
        super.capacitorDidLoad()
        bridge?.registerPluginInstance(CihazKanit()) // uygulama oturumunun kanıtı
        NotificationCenter.default.addObserver(forName: UIApplication.didReceiveMemoryWarningNotification, object: nil, queue: .main) { [weak self] _ in
            self?.webView?.evaluateJavaScript("window.dispatchEvent(new Event('scBellekAz'))", completionHandler: nil)
        }
    }
}

// Uygulama kanıtı: iPhone'un anahtar kasasında (varsa Secure Enclave) dışarı çıkarılamayan bir anahtar üretir ve sunucunun tek kullanımlık sorusunu imzalar.
// Sunucudaki karşılığı: sunucu/uygkanit.js. Uygulamanın içinde hiçbir gizli bilgi yoktur.
@objc(CihazKanit)
class CihazKanit: CAPPlugin, CAPBridgedPlugin {
    let identifier = "CihazKanit"
    let jsName = "CihazKanit"
    let pluginMethods: [CAPPluginMethod] = [CAPPluginMethod(name: "kanit", returnType: CAPPluginReturnPromise)]
    private static let etiket = Data("com.soncephe.oyun.cihaz".utf8)
    private let sira = DispatchQueue(label: "com.soncephe.oyun.kanit")

    @objc func kanit(_ call: CAPPluginCall) {
        guard let veri = call.getString("veri"), veri.hasPrefix("sc1|") else { return call.reject("istek") }
        sira.async {
            do {
                let anahtar = try Self.bul() ?? Self.uret()
                var hata: Unmanaged<CFError>?
                guard let acik = SecKeyCopyPublicKey(anahtar), let k = SecKeyCopyExternalRepresentation(acik, &hata) as Data?,
                      let i = SecKeyCreateSignature(anahtar, .ecdsaSignatureMessageX962SHA256, Data(veri.utf8) as CFData, &hata) as Data? else {
                    return call.reject(hata.map { "\($0.takeRetainedValue())" } ?? "imza")
                }
                call.resolve(["k": k.base64EncodedString(), "i": i.base64EncodedString(), "z": [String]()])
            } catch { call.reject("\(error)") }
        }
    }

    private static func bul() throws -> SecKey? {
        let sorgu: [String: Any] = [kSecClass as String: kSecClassKey, kSecAttrApplicationTag as String: etiket,
                                    kSecAttrKeyType as String: kSecAttrKeyTypeECSECPrimeRandom, kSecReturnRef as String: true]
        var sonuc: CFTypeRef?
        let durum = SecItemCopyMatching(sorgu as CFDictionary, &sonuc)
        if durum == errSecItemNotFound { return nil }
        guard durum == errSecSuccess, let s = sonuc else { throw NSError(domain: "CihazKanit", code: Int(durum)) } // kasa meşgul: yeni anahtar üretilmez
        return (s as! SecKey)
    }

    private static func uret() throws -> SecKey {
        var hata: Unmanaged<CFError>?
        for enklav in [true, false] { // Secure Enclave yoksa (benzetici) olağan anahtar kasası
            var ek: [String: Any] = [kSecAttrIsPermanent as String: true, kSecAttrApplicationTag as String: etiket]
            if enklav {
                guard let izin = SecAccessControlCreateWithFlags(nil, kSecAttrAccessibleAfterFirstUnlockThisDeviceOnly, .privateKeyUsage, nil) else { continue }
                ek[kSecAttrAccessControl as String] = izin
            } else {
                ek[kSecAttrAccessible as String] = kSecAttrAccessibleAfterFirstUnlockThisDeviceOnly
            }
            var ozellik: [String: Any] = [kSecAttrKeyType as String: kSecAttrKeyTypeECSECPrimeRandom, kSecAttrKeySizeInBits as String: 256, kSecPrivateKeyAttrs as String: ek]
            if enklav { ozellik[kSecAttrTokenID as String] = kSecAttrTokenIDSecureEnclave }
            if let k = SecKeyCreateRandomKey(ozellik as CFDictionary, &hata) { return k }
        }
        throw hata.map { $0.takeRetainedValue() as Error } ?? NSError(domain: "CihazKanit", code: -1)
    }
}
