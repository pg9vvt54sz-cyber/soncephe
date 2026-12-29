using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SonCephe.Web.Performans
{
    /// <summary>
    /// Uzun süreli ölçümün hesabı (saf): dakika dakika ortalama FPS, en yavaş %1, takılma, ısı ve bellek. Kare süreleri 0,5 ms'lik gözlerde sayılır:
    /// saatlerce sürse de bellek büyümez, kare başına bellek ayrılmaz. Kurallar olcum.js ile aynıdır: ilk 6 sn ve 1,5 sn'yi aşan kareler sayılmaz, 100 ms üstü takılmadır.
    /// </summary>
    public sealed class OlcumOzeti
    {
        public struct Dakika
        {
            public float fps, dusuk1, isMs, enUzunMs, p95, p99, p999;
            public int kare, takilma, hedef, isi, duzey, basamak, bellekMb, bosMb;
            public float olcek, sn;
        }

        const int Goz = 400; const float GozMs = 0.5f;   // 0-200 ms; üstü son gözde
        readonly int[] _h = new int[Goz];
        double _sure, _is; int _n, _nIs, _takilma, _isi, _basamak; float _enUzun, _atla, _olcek;
        public readonly List<Dakika> Dakikalar = new List<Dakika>(64);
        public int EnCokDakika = 180;

        public void Sifirla(float atlaSn = 6f) { Bos(); Dakikalar.Clear(); _atla = atlaSn; }
        /// <summary>Sahne geçişi, arka plandan dönüş: sıradaki birkaç saniye ölçüme girmez.</summary>
        public void Ara(float sn) => _atla = Math.Max(_atla, sn);
        void Bos() { Array.Clear(_h, 0, Goz); _sure = _is = 0; _n = _nIs = _takilma = _isi = _basamak = 0; _enUzun = 0; _olcek = 1f; }

        /// <summary>Bir kare. isMs: işlemci/ekran kartı iş süresinin büyüğü, bilinmiyorsa 0. Dakika dolduysa true.</summary>
        public bool Kare(float ms, float isMs, int isi, int basamak, float olcek)
        {
            if (!(ms > 0f) || ms > 1500f) return false;
            if (_atla > 0f) { _atla -= ms * 0.001f; return false; }
            _h[Math.Min(Goz - 1, (int)(ms / GozMs))]++; _n++; _sure += ms;
            if (isMs > 0.01f) { _is += isMs; _nIs++; }
            if (ms > 100f) _takilma++;
            if (ms > _enUzun) _enUzun = ms;
            if (isi > _isi) _isi = isi;
            if (basamak > _basamak) _basamak = basamak;
            if (olcek < _olcek) _olcek = olcek;
            return _sure >= 60000.0;
        }

        /// <summary>Biriken dakikayı kapatır.</summary>
        public Dakika Kapat(int hedef, int duzey, int bellekMb, int bosMb)
        {
            var d = new Dakika { kare = _n, sn = (float)(_sure * 0.001), hedef = hedef, duzey = duzey, bellekMb = bellekMb, bosMb = bosMb, isi = _isi, basamak = _basamak, olcek = _olcek, takilma = _takilma, enUzunMs = _enUzun };
            if (_n > 0)
            {
                d.fps = (float)(_n * 1000.0 / _sure); d.isMs = _nIs > 0 ? (float)(_is / _nIs) : 0f;
                int k = Math.Max(1, (int)Math.Round(_n * 0.01)), a = 0; double t = 0;
                for (int i = Goz - 1; i >= 0 && a < k; i--) { int c = Math.Min(_h[i], k - a); a += c; t += c * (i == Goz - 1 ? _enUzun : (i + 0.5) * GozMs); }
                d.dusuk1 = (float)(1000.0 * k / t);
                d.p95 = Yuzde(.95); d.p99 = Yuzde(.99); d.p999 = Yuzde(.999);
                if (Dakikalar.Count >= EnCokDakika) Dakikalar.RemoveAt(0);
                Dakikalar.Add(d);
            }
            Bos();
            return d;
        }

        /// <summary>Kare süresinin yüzdeliği (ms; olcum.js yuzde).</summary>
        float Yuzde(double o) { int k = Math.Min(_n - 1, (int)Math.Floor(_n * o)), a = 0; for (int i = 0; i < Goz; i++) { a += _h[i]; if (a > k) return i == Goz - 1 ? _enUzun : (i + 0.5f) * GozMs; } return _enUzun; }

        public float YarimSn => (float)(_sure * 0.001);

        static readonly string[] Isi = { "serin", "ılık", "sıcak", "çok sıcak" };

        /// <summary>Paylaşılabilir metin. Cihaz adı dışında kişisel bilgi içermez.</summary>
        public string Metin(string baslik)
        {
            var tr = CultureInfo.InvariantCulture; var b = new StringBuilder(baslik).Append('\n');
            if (Dakikalar.Count == 0) return b.Append("Henüz tam bir dakika ölçülmedi.\n").ToString();
            b.Append("dk  ort  %1düşük  hedef  iş ms  takılma  ısı  düzey  bellek MB (boş)\n");
            double f = 0, sn = 0; float enAz = 1e9f; int takilma = 0;
            for (int i = 0; i < Dakikalar.Count; i++)
            {
                var d = Dakikalar[i]; f += (double)d.fps * d.sn; sn += d.sn; enAz = Math.Min(enAz, d.dusuk1); takilma += d.takilma;
                b.Append((i + 1).ToString(tr)).Append("  ").Append(d.fps.ToString("0.0", tr)).Append("  ").Append(d.dusuk1.ToString("0.0", tr)).Append("  ").Append(d.hedef.ToString(tr)).Append("  ")
                 .Append(d.isMs > 0f ? d.isMs.ToString("0.0", tr) : "-").Append("  ").Append(d.takilma.ToString(tr)).Append("  ").Append(Isi[Math.Max(0, Math.Min(3, d.isi))]).Append("  ").Append(d.duzey.ToString(tr));
                if (d.basamak > 0) b.Append('-').Append(d.basamak.ToString(tr));
                if (d.olcek < 0.995f) b.Append(" x").Append(d.olcek.ToString("0.00", tr));
                b.Append("  ").Append(d.bellekMb.ToString(tr)); if (d.bosMb > 0) b.Append(" (").Append(d.bosMb.ToString(tr)).Append(')');
                b.Append('\n');
            }
            b.Append("Toplam: ").Append((sn / 60).ToString("0.0", tr)).Append(" dk, ortalama ").Append((f / Math.Max(1e-6, sn)).ToString("0.0", tr)).Append(" FPS, en kötü %1 düşük ").Append(enAz.ToString("0.0", tr)).Append(", takılma ").Append(takilma.ToString(tr)).Append('\n');
            if (Dakikalar.Count >= 6)
            {   // ısınma etkisi: ilk üç dakikaya göre son üç dakika
                float a = 0, z = 0; for (int i = 0; i < 3; i++) { a += Dakikalar[i].fps; z += Dakikalar[Dakikalar.Count - 1 - i].fps; }
                b.Append("Süreyle değişim: ").Append(((z / a - 1) * 100).ToString("+0.0;-0.0;0.0", tr)).Append("% (ilk 3 dk ").Append((a / 3).ToString("0.0", tr)).Append(", son 3 dk ").Append((z / 3).ToString("0.0", tr)).Append(")\n");
            }
            return b.ToString();
        }
    }
}
