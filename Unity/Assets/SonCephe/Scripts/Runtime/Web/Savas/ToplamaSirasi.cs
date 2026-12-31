using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Yerdeki ya da sandıktaki bir eşya.</summary>
    public sealed class YerdekiEsya
    {
        public string id, tur, desen = ""; public int adet = 1; public Vector3 yer; public float yon;
        /// <summary>Eğitim masasındaki eşya: alınca bitmez, kendiliğinden toplanmaz. sandik: ait olduğu ölüm/yardım sandığı.</summary>
        public bool masa; public string sandik;
        /// <summary>Maçta birinin yere attığı eşya: yeri zemine göre ölçülür.</summary>
        public bool dustu;
        /// <summary>Alınması istenen yuva (yardım sandığında silah değiştirirken); -1 yok.</summary>
        public int yuva = -1;
        internal double gorIlk, doluMs, istekMs; internal int gorKare = -9; internal bool alindi, dolu, zorla; internal float uzak;
        /// <summary>Görünüm katmanının kendi verisi.</summary>
        public object gorunum;
        public bool Silah => SavasCantasi.SilahMi(tur);
    }

    /// <summary>
    /// Yerden alma (web/game.js otoTopla, alSirala, alAdim; web/aliAl.js AL): eşyanın yanında kısa süre durulur, eşyalar teker teker alınır, el eşyaya değdiği an eşya çantaya girer. Elle dokunulan hemen sıraya girer.
    /// </summary>
    public sealed class ToplamaSirasi
    {
        // web'den çok daha çabuk (kullanıcı isteği): dokununca eşya hemen alınır, kendiliğinden toplama saniyede 6–7 eşyaya çıkar
        public const double SilahMs = 150, EsyaMs = 60, AraSilahMs = 260, AraMs = 110, AlSn = .14, AlSilahSn = .22, AlAn = .25, SilahIstekMs = 320, IstekMs = 900; public const float Yakin = 2.2f, Uzak = 3.8f;
        sealed class Is { public YerdekiEsya e; public bool elle, bitti; public double t, sure; }
        public bool Otomatik = true, OtoKask = true;
        /// <summary>Çevrim içi maç: eşyayı ilk alanı sunucu belirler; önce sorulur (<see cref="Sor"/>), onay gelince <see cref="Onay"/> çağrılır.</summary>
        public bool Cevrimici;
        public Func<YerdekiEsya, bool> Var; public Action<YerdekiEsya, bool> Sor; /// <summary>Eşya çantaya girer: (eşya, elle).</summary>
        public Action<YerdekiEsya, bool> Al; /// <summary>Alma hareketi başlar (eşya, süre).</summary>
        public Action<YerdekiEsya, double> Hareket;
        readonly SavasCantasi _c; readonly List<Is> _L = new List<Is>(8); readonly Stack<Is> _bos = new Stack<Is>(); Is _is; double _son; int _kare; double _sonIstek = -9e9;
        public ToplamaSirasi(SavasCantasi c) { _c = c; }
        public bool Mesgul => _is != null || _L.Count > 0;
        public void Sil() { if (_is != null) { _bos.Push(_is); _is = null; } for (int i = 0; i < _L.Count; i++) _bos.Push(_L[i]); _L.Clear(); }

        /// <summary>Her karede. Y: 2,2 m içindeki eşyalar (uzak alanı dolu, yakından uzağa); olur: yerde, ayakta, araçsız; mesgul: ateş ya da nişan sürüyor.</summary>
        public void Kare(double dt, double ms, List<YerdekiEsya> Y, bool olur, bool mesgul)
        {
            _kare++;
            for (int i = 0; i < Y.Count; i++) { var l = Y[i]; if (l.gorKare != _kare - 1) l.gorIlk = ms; l.gorKare = _kare; if (l.dolu && l.doluMs > 0 && ms - l.doluMs > 3000) { l.dolu = false; l.doluMs = 0; } }
            if (Otomatik && olur && !mesgul && ms >= _son && !Mesgul) OtoSec(ms, Y);
            Adim(dt, ms, olur);
        }

        void OtoSec(double ms, List<YerdekiEsya> Y)
        {
            YerdekiEsya sil = null, es = null;
            for (int i = 0; i < Y.Count; i++)
            {
                var l = Y[i]; if (l.masa || l.istekMs > 0 && ms - l.istekMs < IstekMs) continue;
                if (l.Silah) { if (ms - _sonIstek >= SilahIstekMs && (sil == null || l.uzak < sil.uzak) && _c.SilahOto(l.tur)) sil = l; }
                else if (!l.alindi && !l.dolu && (OtoKask || !l.tur.StartsWith("helmet", StringComparison.Ordinal)) && ms - l.gorIlk >= EsyaMs && (es == null || l.uzak < es.uzak) && _c.OtoAlinir(l.tur)) es = l;
            }
            bool s = sil != null && ms - sil.gorIlk >= SilahMs; var k = s ? sil : es; if (k == null) return;
            if (s) _sonIstek = ms; _son = ms + (s ? AraSilahMs : AraMs);
            if (!Sirala(k, false, true)) { k.gorIlk = ms + 1500; if (k.dolu) { k.doluMs = ms; _son = ms + 60; } }
        }

        /// <summary>Eşyayı sıraya koyar. elle: oyuncu kendisi seçti.</summary>
        public bool Sirala(YerdekiEsya l, bool elle, bool olur)
        {
            if (!olur || _L.Count > 7 || _is != null && _is.e == l) return false; for (int i = 0; i < _L.Count; i++) if (_L[i].e == l) return false;
            var s = _c.Alinir(l.tur, l.adet, elle); if (s != SavasCantasi.AlSonuc.Olur) { if (s == SavasCantasi.AlSonuc.CantaDolu) l.dolu = true; else l.alindi = true; return false; }
            var q = _bos.Count > 0 ? _bos.Pop() : new Is(); q.e = l; q.elle = elle; q.bitti = false; q.t = 0; q.sure = l.Silah ? AlSilahSn : AlSn; _L.Add(q); return true;
        }
        void Adim(double dt, double ms, bool olur)
        {
            if (!olur) { Sil(); return; }
            if (_is == null)
            {
                while (_L.Count > 0) { var q = _L[0]; _L.RemoveAt(0); if (Var == null || Var(q.e)) { _is = q; break; } _bos.Push(q); }
                if (_is == null) return; if (Hareket != null) Hareket(_is.e, _is.sure);
            }
            _is.t += dt;
            if (!_is.bitti && _is.t >= _is.sure * AlAn)
            {
                _is.bitti = true; var l = _is.e;
                if (Var == null || Var(l)) { if (Cevrimici) { if (!(l.istekMs > 0 && ms - l.istekMs < IstekMs)) { l.istekMs = ms; l.zorla = _is.elle; if (Sor != null) Sor(l, _is.elle); } } else if (_c.Alinir(l.tur, l.adet, _is.elle) == SavasCantasi.AlSonuc.Olur && Al != null) Al(l, _is.elle); }
            }
            if (_is.t >= _is.sure) { _bos.Push(_is); _is = null; }
        }
        /// <summary>Sunucu verdi: sayısı sunucununkidir.</summary>
        public void Onay(YerdekiEsya l, int adet, bool elle) { l.adet = adet; l.istekMs = 0; if (Al != null) Al(l, elle); }
    }
}
