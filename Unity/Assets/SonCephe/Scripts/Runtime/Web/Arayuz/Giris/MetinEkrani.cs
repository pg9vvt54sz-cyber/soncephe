using System;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Kullanım koşulları ve gizlilik politikası (web/kapi.js METIN).</summary>
    public sealed class MetinEkrani : Ekran
    {
        public bool kosul;
        // "#" ile başlayan satır ara başlıktır
        static readonly string[] Kosul = {
            "Oyunu kurup hesap açarak bu koşulları kabul etmiş olursun.", "#Hesabın", "Kullanıcı adın başkasına hakaret, tehdit ya da nefret içeremez. Şifreni kimseyle paylaşma; hesabınla yapılanlardan sen sorumlusun.",
            "#Oyun içi davranış", "Hile yazılımı kullanmak, sunucuya zarar vermek, sesli sohbette hakaret ve taciz yasaktır. Oyuncular birbirini susturabilir, engelleyebilir ve şikâyet edebilir. Kurallara uymayan hesap kapatılabilir.",
            "#Yaş", "Oyun savaş temalıdır. 18 yaşından küçüksen ebeveyninin izniyle oynamalısın.", "#Hizmet", "Oyun ücretsizdir ve olduğu gibi sunulur. Bakım, güncelleme ya da arıza nedeniyle sunucu geçici olarak kapanabilir." };
        static readonly string[] Gizlilik = {
            "#Saklanan bilgiler", "Kullanıcı adın, şifrenin geri çevrilemeyen özeti, oyuncu ID'n, oyun içi adın, arkadaş listen, maç sonuçların, envanterin ve ayarların oyun sunucusunda saklanır. E-posta ve telefon numarası istenmez.",
            "#Bağlantı bilgisi", "IP adresin yalnız bağlantı ve çok sayıda hatalı girişi engellemek için geçici olarak bellekte tutulur.", "#Mikrofon", "Mikrofon yalnız sen mikrofon butonuna basıp izin verirsen açılır. Ses, seçtiğin kanaldaki oyunculara iletilir; kaydedilmez.",
            "#Paylaşım", "Bilgilerin reklam için kullanılmaz ve üçüncü kişilere satılmaz. Diğer oyuncular adını, ID'ni, rütbeni ve görünümünü görür.", "#Silme", "Hesabının silinmesini istersen oyunun yöneticisine oyuncu ID'nle başvurabilirsin." };
        public override Dugum Ciz()
        {
            var g = Dugum.Sutun().Esne().EnCok(560).Kaydir("metin"); foreach (var s in kosul ? Kosul : Gizlilik) g.Ekle(s[0] == '#' ? Dugum.Yaz(s.Substring(1), 14, Tip.B7, "#fff").Lh(1.45f).Dis(12, 0, 2, 0).Kucul(0) : Dugum.Yaz(s, 13, Tip.B5, "#cfd4d9").Lh(1.45f).Dis(0, 0, 6, 0).Kucul(0));
            float y = Y.En * .08f;
            return Dugum.Sutun(Dugum.Yaz(kosul ? "Kullanım koşulları" : "Gizlilik politikası", 20, Tip.O7, "#e9ecef").Dis(0, 0, 6, 0), g,
                Dugum.Yaz("Kapat", 14, Tip.C7, "#1a1306").Ara(.42f).Tek().YOrta().Boy(32).Ic(0, 18).Kose(3).Zemin("#e2ad36").Kendi(Hiza.Bas).Dis(10, 0, 0, 0).Tikla(Kapat))
                .Ic(Math.Max(Y.GU, 14), Math.Max(Y.GR, y), Math.Max(Y.GA, 14), Math.Max(Y.GS, y)).Zemin("rgba(9,11,13,.95)");
        }
        public override bool Kaplar => false;
    }
}
