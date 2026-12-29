using System;
using System.Collections.Generic;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Hangi dosya hangi pakete girer (Unity'den bağımsız hesap). Birden çok paketin kullandığı kaynak (doku, malzeme, ortak model) pakete kendi adına yazılır;
    /// yazılmasa Addressables onu kullanan her pakete ayrı ayrı kopyalardı.
    /// </summary>
    public static class PaketPlani
    {
        public sealed class Giris
        {
            /// <summary>Assets/… yolu.</summary>
            public string yol;
            /// <summary>Icerik adresi; boşsa yalnız ortak kaynaktır, adla yüklenmez.</summary>
            public string adres = "", birim, paket;
        }

        public sealed class Sonuc
        {
            public readonly List<Giris> girisler = new List<Giris>();
            /// <summary>uzakSorun: yalnız uzak birimler gerçekten dışarıda kalacaksa sorundur.</summary>
            public readonly List<string> sorunlar = new List<string>(), uzakSorun = new List<string>(), notlar = new List<string>();
            /// <summary>Uzak birim → birlikte inmesi gereken uzak birimler.</summary>
            public readonly SortedDictionary<string, SortedSet<string>> bag = new SortedDictionary<string, SortedSet<string>>(StringComparer.Ordinal);
        }

        /// <param name="kok">"Assets/SonCephe/Art/Web/"</param>
        /// <param name="dosyalar">Art/Web altındaki bütün varlıklar (Assets/… yolu).</param>
        /// <param name="tur">Ana varlığın türü ("GameObject", "SceneAsset"…).</param>
        /// <param name="bagimli">Doğrudan bağımlılıklar (kendisi hariç).</param>
        public static Sonuc Kur(string kok, IEnumerable<string> dosyalar, Func<string, string> tur, Func<string, IReadOnlyList<string>> bagimli)
        {
            var s = new Sonuc(); var L = new List<string>(dosyalar); L.Sort(StringComparer.Ordinal);
            var acik = new Dictionary<string, Giris>(StringComparer.Ordinal); var adres = new Dictionary<(string, string), string>(); var doku = new List<string>();
            var prefab = new HashSet<string>(StringComparer.Ordinal);
            foreach (var y in L) if (y.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)) prefab.Add(IcerikTablosu.Uzantisiz(y));
            var bilinmeyen = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var y in L)
            {
                string g = y.Substring(kok.Length), a = IcerikTablosu.Uzantisiz(g), t = tur(y);
                if (t == "GameObject" && !y.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase) && prefab.Contains(IcerikTablosu.Uzantisiz(y))) continue;   // aynı adda prefab varsa adres onundur; ham model onun parçası olarak girer
                if (adres.TryGetValue((a, t), out var eski)) { s.sorunlar.Add(y + ": \"" + a + "\" adresi " + eski + " ile çakışıyor (aynı ad, aynı tür)"); continue; }
                adres[(a, t)] = y;
                var b = IcerikTablosu.Bul(g, out bool yok);
                if (yok) bilinmeyen.Add(g.IndexOf('/') < 0 ? g : g.Substring(0, g.IndexOf('/')));
                if (b == null) { doku.Add(y); continue; }
                acik[y] = new Giris { yol = y, adres = a, birim = b.Value.birim, paket = b.Value.paket };
            }
            foreach (var k in bilinmeyen) s.notlar.Add("tabloda olmayan klasör, kendi adıyla uygulamaya girdi: " + k);

            // her kaynağı hangi paketler kullanıyor (kendi paketi olan kaynakta durulur: onun gerisini o taşır)
            var kullanan = new SortedDictionary<string, SortedDictionary<string, string>>(StringComparer.Ordinal);
            foreach (var g in acik.Values)
            {
                var gor = new HashSet<string>(StringComparer.Ordinal) { g.yol }; var yigin = new Stack<string>(); yigin.Push(g.yol);
                while (yigin.Count > 0)
                    foreach (var d in bagimli(yigin.Pop()))
                    {
                        if (acik.ContainsKey(d) || !gor.Add(d)) continue;
                        if (!kullanan.TryGetValue(d, out var k)) kullanan[d] = k = new SortedDictionary<string, string>(StringComparer.Ordinal);
                        k[g.paket] = g.birim; yigin.Push(d);
                    }
            }

            var dokuK = new HashSet<string>(doku, StringComparer.Ordinal);
            string Adres(string y) => dokuK.Contains(y) ? IcerikTablosu.Uzantisiz(y.Substring(kok.Length)) : "";
            foreach (var y in doku) if (!kullanan.ContainsKey(y)) acik[y] = new Giris { yol = y, adres = Adres(y), birim = "Doku", paket = "doku_" + IcerikTablosu.Kova(y, 8) };
            foreach (var x in kullanan)
            {
                string y = x.Key; bool golge = y.EndsWith(".shader", StringComparison.OrdinalIgnoreCase) || y.EndsWith(".shadergraph", StringComparison.OrdinalIgnoreCase);
                if (golge) { acik[y] = new Giris { yol = y, birim = IcerikTablosu.Ortak, paket = "ortak_golge" }; continue; }
                string ilkP = null, ilkB = null; bool cokP = false, cokB = false, uzak = true;
                foreach (var p in x.Value) { if (ilkP == null) { ilkP = p.Key; ilkB = p.Value; } else { cokP = true; cokB |= p.Value != ilkB; } uzak &= IcerikTablosu.Uzak(p.Value); }
                if (!cokP && !dokuK.Contains(y)) continue;                       // tek paketin kaynağı: kendiliğinden onunla girer
                string birim = !cokB ? ilkB : uzak ? IcerikTablosu.UzakOrtak : IcerikTablosu.Ortak;
                acik[y] = new Giris { yol = y, adres = Adres(y), birim = birim, paket = !cokP ? ilkP : IcerikTablosu.Etiket(birim) + (cokB ? "_" : "_ortak_") + IcerikTablosu.Kova(y, cokB ? 16 : 4) };
            }

            // uzak birimler arası bağ: gerçek başvurular + tablodaki kural
            void Bag(string a, string b) { if (a == b || !IcerikTablosu.Uzak(a) || !IcerikTablosu.Uzak(b)) return; if (!s.bag.TryGetValue(a, out var k)) s.bag[a] = k = new SortedSet<string>(StringComparer.Ordinal); k.Add(b); }
            var birimler = new HashSet<string>(StringComparer.Ordinal);
            foreach (var g in acik.Values) birimler.Add(g.birim);
            foreach (var h in IcerikTablosu.Haritalar) if (birimler.Contains(h.birim)) foreach (var b in h.bag) if (birimler.Contains(b)) Bag(h.birim, b);
            foreach (var g in acik.Values)
            {
                var gor = new HashSet<string>(StringComparer.Ordinal) { g.yol }; var yigin = new Stack<string>(); yigin.Push(g.yol);
                while (yigin.Count > 0)
                    foreach (var d in bagimli(yigin.Pop()))
                    {
                        if (!gor.Add(d)) continue;
                        if (acik.TryGetValue(d, out var h))
                        {
                            Bag(g.birim, h.birim);
                            if (!IcerikTablosu.Uzak(g.birim) && IcerikTablosu.Uzak(h.birim)) s.uzakSorun.Add(g.yol + ": uygulamayla gelen içerik, sonradan inen " + h.yol + " dosyasını kullanıyor; IcerikTablosu'nda yerini değiştirin");
                            continue;
                        }
                        yigin.Push(d);
                    }
            }
            s.girisler.AddRange(acik.Values);
            s.girisler.Sort((a, b) => string.CompareOrdinal(a.yol, b.yol));
            return s;
        }
    }
}
