using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Performans;
using UnityEngine;

namespace SonCephe.Web.Harita
{
    /// <summary>Akışın bir parçası (arazi karesi, siper karesi, ağaç hücresi…): ağır hesap iş parçacığında, ekran kartına yükleme kare bütçesiyle ana iş parçacığında yapılır.</summary>
    internal abstract class AkisIsi : IKareIsi
    {
        internal const int Bos = 0, Bekliyor = 1, Hesapta = 2, Yukleniyor = 3, Hazir = 4;
        internal int Durum; internal float Oncelik; internal bool Iptal; internal int Son; internal bool AcilSayildi; internal AkisTezgahi T; internal AkisKuyrugu K;
        /// <summary>İş parçacığında çalışır; Unity nesnesine dokunmaz.</summary>
        internal abstract void Hesapla();
        /// <summary>Ana iş parçacığı, parça parça. true: bitti.</summary>
        internal abstract bool Yukle();
        internal abstract void Sil();
        bool IKareIsi.Adim()
        {
            if (!Iptal && !Yukle()) return false;
            K.Bitti(this); return true;
        }
    }

    /// <summary>Bir hesabın çalışma alanı. Köşe dizileri ekran kartına yüklenene dek hesabı yapan parçaya aittir, sonra geri döner.</summary>
    internal sealed class AkisTezgahi { internal SiperOrucu Siper; internal AraziOrucu Arazi; }

    /// <summary>İstenen parçaları yakından uzağa sırayla en çok iki iş parçacığında hesaplatır, bitenleri KareYonetici'nin bütçesine verir.</summary>
    internal sealed class AkisKuyrugu
    {
        readonly List<AkisIsi> _ist = new List<AkisIsi>(256); readonly ConcurrentQueue<AkisIsi> _biten = new ConcurrentQueue<AkisIsi>(); readonly Stack<AkisTezgahi> _bos = new Stack<AkisTezgahi>(); int _calisan; bool _kapali;
        const int EnCok = 2;
        internal AkisKuyrugu(Func<AkisTezgahi> tezgah) { for (int i = 0; i < EnCok + 2; i++) _bos.Push(tezgah()); }

        internal int Bekleyen => _ist.Count + _calisan + (_yuklenen);
        int _yuklenen, _acil;

        /// <summary>Önceliği sıfırın altında olan parça (oyuncunun dibindeki hendek ya da arazi) bekliyor.</summary>
        internal bool AcilVar { get { if (_acil > 0) return true; for (int i = 0; i < _ist.Count; i++) if (_ist[i].Oncelik < 0f) return true; return false; } }

        /// <summary>Her planlamada çağrılır; hazır ya da çalışan parça yeniden istenmez, yalnız önceliği yenilenir.</summary>
        internal void Iste(AkisIsi x, float oncelik) { x.Oncelik = oncelik; if (x.Durum != AkisIsi.Bos) return; x.Durum = AkisIsi.Bekliyor; x.K = this; x.Iptal = false; _ist.Add(x); }
        /// <summary>Artık gerekmeyen parça: bekliyorsa düşer, hesaptaysa sonucu atılır. Hazırsa çağıran Sil() der.</summary>
        internal void Birak(AkisIsi x)
        {
            if (x.Durum == AkisIsi.Bekliyor) { _ist.Remove(x); x.Durum = AkisIsi.Bos; } else if (x.Durum == AkisIsi.Hesapta || x.Durum == AkisIsi.Yukleniyor) x.Iptal = true; else if (x.Durum == AkisIsi.Hazir) { x.Sil(); x.Durum = AkisIsi.Bos; }
        }

        internal void Kare()
        {
            while (_biten.TryDequeue(out var b)) { _calisan--; b.Durum = AkisIsi.Yukleniyor; _yuklenen++; KareYonetici.Ekle(b, b.Oncelik < 40f ? IsOnceligi.Yuksek : IsOnceligi.Normal); }
            while (!_kapali && _calisan < EnCok && _ist.Count > 0 && _bos.Count > 0)
            {
                int e = 0; for (int i = 1; i < _ist.Count; i++) if (_ist[i].Oncelik < _ist[e].Oncelik) e = i;
                var x = _ist[e]; _ist[e] = _ist[_ist.Count - 1]; _ist.RemoveAt(_ist.Count - 1); x.Durum = AkisIsi.Hesapta; x.T = _bos.Pop(); _calisan++; x.AcilSayildi = x.Oncelik < 0f; if (x.AcilSayildi) _acil++; var q = _biten; Task.Run(() => { try { x.Hesapla(); } catch (Exception h) { x.Iptal = true; Debug.LogException(h); } q.Enqueue(x); });
            }
            KareYonetici.Acil = !_kapali && AcilVar;
        }

        internal void Bitti(AkisIsi x) { _yuklenen--; if (x.AcilSayildi) { x.AcilSayildi = false; _acil--; } if (x.T != null) { _bos.Push(x.T); x.T = null; } if (x.Iptal) { x.Sil(); x.Durum = AkisIsi.Bos; x.Iptal = false; } else x.Durum = AkisIsi.Hazir; if (_kapali) { x.Sil(); x.Durum = AkisIsi.Bos; } }
        internal void Kapat() { _kapali = true; KareYonetici.Acil = false; foreach (var x in _ist) x.Durum = AkisIsi.Bos; _ist.Clear(); }
    }
}
