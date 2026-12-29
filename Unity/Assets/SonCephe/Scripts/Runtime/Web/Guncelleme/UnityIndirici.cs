using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine.Networking;

namespace SonCephe.Web.Guncelleme
{
    /// <summary>UnityWebRequest ile parça parça indirme (iOS/Android'in kendi ağ katmanı ve sertifika denetimi). Ana iş parçacığında çağrılır.</summary>
    public sealed class UnityIndirici : IIndirici
    {
        const int Tampon = 128 * 1024;
        readonly Stack<byte[]> _bos = new Stack<byte[]>();

        sealed class Tutucu : DownloadHandlerScript
        {
            readonly IIndirmeAlici _a;
            public UnityWebRequest istek;
            public bool basladi, istenmedi;
            public Tutucu(byte[] tampon, IIndirmeAlici a) : base(tampon) { _a = a; }

            public void Basla()
            {
                if (basladi) return;
                basladi = true;
                istenmedi = !_a.Basla((int)istek.responseCode, AralikBasi(istek.GetResponseHeader("Content-Range")));
            }

            protected override bool ReceiveData(byte[] data, int n)
            {
                Basla();
                if (istenmedi) return false;
                if (_a.Veri(data, n)) return true;
                istenmedi = true; return false;
            }
        }

        /// <summary>"bytes 100-199/200" → 100; okunamazsa -1.</summary>
        public static long AralikBasi(string s)
        {
            if (string.IsNullOrEmpty(s)) return -1;
            int a = s.IndexOf(' '), b = s.IndexOf('-');
            return a >= 0 && b > a && long.TryParse(s.Substring(a + 1, b - a - 1), out var v) ? v : -1;
        }

        public async Task Al(string adres, long bas, IIndirmeAlici alici, CancellationToken dur)
        {
            dur.ThrowIfCancellationRequested();
            var t = _bos.Count > 0 ? _bos.Pop() : new byte[Tampon];
            try
            {
                var h = new Tutucu(t, alici);
                using (var q = new UnityWebRequest(adres, UnityWebRequest.kHttpVerbGET, h, null))
                {
                    h.istek = q; q.disposeDownloadHandlerOnDispose = true; q.redirectLimit = 3;
                    q.SetRequestHeader("Cache-Control", "no-cache");
                    if (bas > 0) q.SetRequestHeader("Range", "bytes=" + bas + "-");
                    var bitti = new TaskCompletionSource<bool>();
                    var op = q.SendWebRequest();
                    op.completed += _ => bitti.TrySetResult(true);
                    using (dur.Register(q.Abort)) await bitti.Task;
                    if (dur.IsCancellationRequested) throw new OperationCanceledException(dur);
                    if (h.istenmedi) return;                                    // alıcı kendi nedenini tuttu
                    if (q.responseCode > 0 && !h.basladi) { h.Basla(); if (h.istenmedi) return; }
                    if (q.result != UnityWebRequest.Result.Success) throw new IOException(string.IsNullOrEmpty(q.error) ? "bağlantı hatası" : q.error);
                }
            }
            finally { _bos.Push(t); }
        }
    }
}
