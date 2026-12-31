using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Rehine.Sunucu
{
    /// <summary>Kalıcı oyuncu kaydı. "no" herkese söylenebilen arkadaş kodudur; telefondaki gizli anahtarın kendisi değil yalnız özeti saklanır.</summary>
    sealed class Hesap { public int no { get; set; } public string ozet { get; set; } public string ad { get; set; } public long gorulen { get; set; } public List<int> arkadas { get; set; } = new List<int>(); public List<int> istek { get; set; } = new List<int>(); }

    /// <summary>Hesaplar tek JSON dosyasında durur. Yazarken önce geçici dosya yazılır, sonra yerine geçer; önceki hâli .yedek olarak kalır.</summary>
    sealed class Defter
    {
        public const int ARKADAS = 50, ISTEK = 30; const int ENCOK = 200000; readonly Dictionary<string, Hesap> ozetle = new Dictionary<string, Hesap>(); readonly Dictionary<int, Hesap> noyla = new Dictionary<int, Hesap>(); readonly string dosya; bool kirli; Task yazan = Task.CompletedTask; public int Say => noyla.Count;
        public Defter(string klasor)
        {
            if (string.IsNullOrEmpty(klasor)) return; Directory.CreateDirectory(klasor); dosya = Path.Combine(klasor, "hesaplar.json"); if (!File.Exists(dosya)) return;
            List<Hesap> l; try { l = JsonSerializer.Deserialize<List<Hesap>>(File.ReadAllBytes(dosya)); } catch (JsonException) { File.Copy(dosya, dosya + ".bozuk", true); if (!File.Exists(dosya + ".yedek")) return; l = JsonSerializer.Deserialize<List<Hesap>>(File.ReadAllBytes(dosya + ".yedek")); Console.WriteLine("hesaplar.json bozuktu, yedeği okundu"); }
            long sinir = Simdi - 90L * 86400; foreach (var h in l) if (h.arkadas.Count > 0 || h.istek.Count > 0 || h.gorulen > sinir) { ozetle[h.ozet] = h; noyla[h.no] = h; } foreach (var h in noyla.Values) { h.arkadas.RemoveAll(x => !noyla.ContainsKey(x)); h.istek.RemoveAll(x => !noyla.ContainsKey(x)); }
        }
        public static long Simdi => DateTimeOffset.UtcNow.ToUnixTimeSeconds(); static string Ozet(string a) => Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(a)));
        public Hesap Bul(string anahtar) => anahtar.Length == 32 && ozetle.TryGetValue(Ozet(anahtar), out var h) ? h : null; public Hesap No(int no) => noyla.TryGetValue(no, out var h) ? h : null;
        public Hesap Yeni(out string anahtar) { anahtar = null; if (noyla.Count >= ENCOK) return null; anahtar = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)); int no; do no = RandomNumberGenerator.GetInt32(1000000, 10000000); while (noyla.ContainsKey(no)); var h = new Hesap { no = no, ozet = Ozet(anahtar), gorulen = Simdi }; ozetle[h.ozet] = h; noyla[no] = h; kirli = true; return h; }
        public void Degisti() => kirli = true;
        /// <summary>Değişiklik varsa arka planda yazar; oyun döngüsünü bekletmez.</summary>
        public void Yaz(bool bekle = false)
        {
            if (dosya == null) return; if (bekle) yazan.Wait(5000); if (!kirli || !yazan.IsCompleted) return; kirli = false; var v = JsonSerializer.SerializeToUtf8Bytes(new List<Hesap>(noyla.Values));
            yazan = Task.Run(() => { try { File.WriteAllBytes(dosya + ".yeni", v); if (File.Exists(dosya)) File.Replace(dosya + ".yeni", dosya, dosya + ".yedek"); else File.Move(dosya + ".yeni", dosya); } catch (Exception e) { Console.WriteLine("hesaplar yazılamadı: " + e.Message); kirli = true; } }); if (bekle) yazan.Wait(5000);
        }
    }
}
