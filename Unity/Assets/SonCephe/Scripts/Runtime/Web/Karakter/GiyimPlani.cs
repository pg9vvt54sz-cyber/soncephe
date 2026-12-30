using UnityEngine;

namespace SonCephe.Web.Karakter
{
    /// <summary>Kıyafetin dışında görünüşü belirleyen durumlar.</summary>
    [System.Serializable]
    public struct GiyimDurum : System.IEquatable<GiyimDurum>
    {
        /// <summary>Lobi/profil duruşu: destansı kıyafetin başlığı görünür, kanat tam boy açılıp kapanır.</summary>
        public bool lobi;
        /// <summary>Kask takılı değil · ayarlardan gizlendi.</summary>
        public bool kaskYok, kaskGizli;
        /// <summary>Çanakkale: asker üniforması. rol: "", "cavus", "komutan".</summary>
        public bool uniforma, dusman, haritaCantasi; public string rol; public int ton, bulunanKask;
        /// <summary>0 yok, 1 ve 2 kamuflaj takımı.</summary>
        public int kamuflaj;
        /// <summary>Sahra doktoru (yalnız Elif'in gövdesi).</summary>
        public bool doktor;
        /// <summary>Silah desenlerindeki eldiven ("karbon"…; boş: yok).</summary>
        public string eldiven;
        /// <summary>Arenada kırmızı takımın beresi.</summary>
        public bool bere;

        public bool Equals(GiyimDurum o) => lobi == o.lobi && kaskYok == o.kaskYok && kaskGizli == o.kaskGizli && uniforma == o.uniforma && dusman == o.dusman && haritaCantasi == o.haritaCantasi && (rol ?? "") == (o.rol ?? "")
            && ton == o.ton && bulunanKask == o.bulunanKask && kamuflaj == o.kamuflaj && doktor == o.doktor && (eldiven ?? "") == (o.eldiven ?? "") && bere == o.bere;
    }

    /// <summary>
    /// Kıyafet + durum → ne çizilecek. Motor nesnesi kullanmaz. Kurallar: kiyafet.js › giydir, sivilSec, sivilGiydir; kostum50.js › gizle, basKalsin; rpesya.js › rpGiydir; uniforma55.js › uniEq, bitler, uniSon; eldiven.js › eldivenGiy.
    /// </summary>
    public sealed class GiyimPlani
    {
        public enum Ust { Kendi, Kostum, KostumRp, Sivil, Uniforma }
        [System.Flags] public enum UniParca { Baz = 1, Kabalak = 2, Techizat = 4, Canta = 8, Cavus = 16, Komutan = 32, Migfer = 64 }

        public Ust tur;
        /// <summary>Gövdenin yerine takılan derili ağın adresi (boş: kendi gövdesi).</summary>
        public string dosya = "";
        /// <summary>Kendi gövde ağı · Can'ın çelik miğferi · Elif'in eteği · sivil etek.</summary>
        public bool govde, migfer, etek;
        public string kostum = "";
        public bool kask; public Vector3 kaskRenk = Vector3.one;
        public string maske = "", gozluk = "", canta = "", aksesuar = "", tac = "", kanat = "", eldiven = "";
        /// <summary>Kanat yeri: mac, lobi, mac_kos, lobi_kos.</summary>
        public string kanatHal = "";
        public float sirtEk;
        public UniParca uni; public Vector3 uniTon = Vector3.one; public string kamo = "";
        // asker takımı: bölge başına iki renk + güç (kiyafet.js › malzeme)
        public readonly Vector3[] r1 = new Vector3[4], r2 = new Vector3[4]; public Vector4 guc;
        // sivil: üst, alt, ayakkabı rengi · hangisi boyanır · x uzun paça, y uzun kol, z çizgi · kumaş eldiven (w: var)
        public readonly Vector3[] sr = new Vector3[3]; public Vector3 sAc, sUz; public Vector4 sEl;
        /// <summary>Kamuflaj: üst ve alt parçanın ikinci, üçüncü rengi · hangisi kamuflajlı (web/sivil61.js › kamKur).</summary>
        public readonly Vector3[] kam = new Vector3[4]; public Vector2 kamAc;
        /// <summary>Ağı başka kıyafetle ortak olan kıyafetin renk dokusu (boş: modelin kendi dokusu).</summary>
        public string kostumDoku = "";

        const float BOYA = .94f;   // kiyafet.js › kK

        static bool Sec(KarakterKatalog K, string kat, string id, string kar, out Vector3 renk, out bool uzun, out bool cizgi, out bool etek)
        {
            renk = Vector3.zero; uzun = cizgi = etek = false;
            var e = K.Bul(kat, id);
            if (e != null && e.sivil) { if (!K.Giyer(e, kar)) return false; renk = e.renk; uzun = e.uzun; cizgi = e.cizgi; etek = e.etek; return true; }
            return false;
        }

        void Kamuflaj(KarakterKatalog K, int i, string id) { if (i > 1) return; var e = K.Bul(KarakterEq.Sira[i], id); if (e == null || e.kam == null) return; kam[i * 2] = e.kam[0]; kam[i * 2 + 1] = e.kam[1]; kamAc[i] = 1f; }

        static bool TakimRengi(KarakterKatalog K, string kat, string id, out Vector3 renk)
        {
            renk = Vector3.zero;
            if (!K.takimlar.TryGetValue(id, out var t) || !t.boyali) return false;
            renk = kat == "pantolon" ? t.r1 : t.r2; return true;
        }

        /// <summary>kiyafet.js › sivilVar: asker gövdeli karakterde sivil parça seçili mi?</summary>
        public static bool SivilVar(KarakterKatalog K, string kar, KarakterEq q)
        {
            if (K.kisiler[kar].sivil) return false;
            for (int i = 0; i < 3; i++) { var e = K.Bul(KarakterEq.Sira[i], q[i]); if (e != null && e.sivil && K.Giyer(e, kar)) return true; }
            return false;
        }

        public static GiyimPlani Kur(KarakterKatalog K, string kar, KarakterEq q0, GiyimDurum d)
        {
            var p = new GiyimPlani(); var q = new KarakterEq(q0); bool sivilKar = K.kisiler[kar].sivil, uni = d.uniforma && !d.doktor, kaskYok = d.kaskYok, can = kar == "Can";
            if (uni)
            {   // Çanakkale: herkes üniformayla; bulunan kask ve çanta üniformanınkinin yerini alır
                q[KarakterEq.Kostum] = q[KarakterEq.Maske] = q[KarakterEq.Gozluk] = q[KarakterEq.Aksesuar] = "";
                if (!d.haritaCantasi) q[KarakterEq.Canta] = "";
                if (d.bulunanKask <= 0) kaskYok = true;
            }
            string kos = K.kostumler.TryGetValue(q[KarakterEq.Kostum], out var ko) ? ko.id : "";
            bool siv = kos.Length == 0 && !uni && !sivilKar && !d.doktor && SivilVar(K, kar, q);
            if (kos.Length > 0) { q[KarakterEq.Maske] = q[KarakterEq.Gozluk] = q[KarakterEq.Aksesuar] = ""; if (!ko.kask || d.lobi) kaskYok = true; }
            p.kostum = kos; p.tur = uni ? Ust.Uniforma : kos.Length > 0 ? ko.rp ? Ust.KostumRp : Ust.Kostum : siv ? Ust.Sivil : Ust.Kendi;
            p.dosya = uni ? "Kostum/asker55_" + kar : kos.Length > 0 ? "Kostum/" + ko.asil + "_" + kar : siv ? "Kostum/sivil_" + kar : "";
            if (!uni && kos.Length > 0 && ko.renk.Length > 0) p.kostumDoku = "KarakterDoku/" + ko.renk;
            p.govde = p.tur == Ust.Kendi;

            // ---- renkler
            if (sivilKar)
            {
                for (int i = 0; i < 3; i++)
                {
                    string kat = KarakterEq.Sira[i], id = q[i]; var e = K.Bul(kat, id); Vector3 r; bool uz = false, cz = false, et = false, var;
                    if (e != null && e.sivil) var = Sec(K, kat, id, kar, out r, out uz, out cz, out et);
                    else { var = TakimRengi(K, kat, id, out r); uz = kat == "pantolon"; }
                    if (!var) continue;
                    p.sAc[i] = 1f; p.sr[i] = r; p.Kamuflaj(K, i, id); if (i == 0) { p.sUz.y = uz ? 1f : 0f; p.sUz.z = cz ? 1f : 0f; } else if (i == 1) { p.sUz.x = uz ? 1f : 0f; p.etek = et; }
                }
                if (!p.govde) p.etek = false;
            }
            else
            {
                for (int i = 0; i < 4; i++)
                {
                    if (!K.takimlar.TryGetValue(q[i], out var t)) t = K.takimlar["std"];
                    if (t.boyali) { p.guc[i] = BOYA; p.r1[i] = t.r1; p.r2[i] = t.r2; }
                }
                if (siv)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        string kat = KarakterEq.Sira[i], id = q[i];
                        if (!Sec(K, kat, id, kar, out var r, out bool uz, out bool cz, out bool et)) { if (!TakimRengi(K, kat, id, out r)) r = K.sivilBos[i]; uz = true; cz = et = false; }
                        p.sAc[i] = 1f; p.sr[i] = r; p.Kamuflaj(K, i, id); if (i == 0) { p.sUz.y = uz ? 1f : 0f; p.sUz.z = cz ? 1f : 0f; } else if (i == 1) { p.sUz.x = uz ? 1f : 0f; p.etek = et; }
                    }
                    if (K.takimlar.TryGetValue(q[KarakterEq.Eldiven], out var te) && te.boyali) p.sEl = new Vector4(te.r2.x, te.r2.y, te.r2.z, 1f);
                }
            }

            // ---- baş: taç takılıyken kask çizilmez (koruması aynı); Can'ın kendi çelik miğferi standart kasktır
            bool tacli = !uni && (kos.Length == 0 || ko.rp) && q[KarakterEq.Tac].Length > 0; if (tacli) kaskYok = true;
            if (can)
            {
                // üniformada kendi miğferi gövdeyle gizlidir: bulunan kask çizilir (web'de bu durumda baş açık kalıyordu)
                bool std = (q[KarakterEq.Kask].Length == 0 || q[KarakterEq.Kask] == "std") && kos.Length == 0 && !uni; if (std) kaskYok = true;
                p.migfer = !uni && kos.Length == 0 && !tacli && (std || kaskYok) && !d.kaskGizli;
            }
            p.kask = q[KarakterEq.Kask].Length > 0 && !kaskYok && !d.kaskGizli;
            if (K.kaskRenk.TryGetValue(q[KarakterEq.Kask], out var kr)) p.kaskRenk = kr;
            else if (K.takimlar.TryGetValue(q[KarakterEq.Kask], out var kt) && kt.boyali) p.kaskRenk = kt.r2 * 1.9f;
            p.maske = q[KarakterEq.Maske]; p.gozluk = p.maske.Length > 0 ? "" : q[KarakterEq.Gozluk];
            p.tac = tacli && !p.kask && !p.migfer ? q[KarakterEq.Tac] : "";

            // ---- sırt ve bel
            p.kanat = uni ? "" : q[KarakterEq.Kanat]; if (p.kanat.Length > 0) p.kanatHal = (d.lobi ? "lobi" : "mac") + (kos.Length > 0 ? "_kos" : "");
            p.canta = p.kanat.Length > 0 ? "" : q[KarakterEq.Canta];
            p.sirtEk = p.canta.Length > 0 && K.cantaEn.TryGetValue(p.canta, out var en) ? en : 0f; if (uni && !d.haritaCantasi) p.sirtEk = d.kamuflaj > 0 ? .02f : .13f;
            p.aksesuar = q[KarakterEq.Aksesuar] == "kopek" ? "" : q[KarakterEq.Aksesuar];
            p.eldiven = !string.IsNullOrEmpty(d.eldiven) && K.eldivenler.ContainsKey(d.eldiven) ? d.eldiven : kos.Length > 0 ? ko.eld : "";

            if (uni)
            {
                p.uni = d.kamuflaj > 0 ? UniParca.Baz : UniParca.Baz | UniParca.Techizat | (d.bulunanKask > 0 ? 0 : d.dusman ? UniParca.Migfer : UniParca.Kabalak) | (d.haritaCantasi ? 0 : UniParca.Canta) | (d.rol == "cavus" ? UniParca.Cavus : 0) | (d.rol == "komutan" ? UniParca.Komutan : 0);
                p.uniTon = K.uniformaTon[(d.ton % 4 + 4) % 4]; if (d.kamuflaj > 0) p.kamo = "Kostum/kamo" + d.kamuflaj + "_" + kar;
            }
            return p;
        }
    }
}
