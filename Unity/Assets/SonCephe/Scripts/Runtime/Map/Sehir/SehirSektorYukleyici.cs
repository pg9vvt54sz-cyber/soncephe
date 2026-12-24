using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Map
{
    /// <summary>
    /// Şehir sektörlerini izleyiciye (kamera) uzaklığa göre açıp kapatır. Açma ve kapama eşikleri ayrıdır (histerezis):
    /// sınırda gidip gelen oyuncu sektörü sürekli açıp kapatmaz. Karede en çok birkaç sektör değişir (takılmayı önler).
    /// Mevcut MapStreamer sahne tabanlıdır (256 m hücre sahneleri); şehir v2 tek sahnede sektör kökleriyle kurulduğu için
    /// burada nesne açma/kapama kullanılır. Hızlı giderken (araç, koşu) hareket yönünde öngörülen nokta da hesaba katılır;
    /// oyuncunun bulunduğu sektör kapalıysa sıra beklemeden açılır (zemin/bina güvenliği).
    /// </summary>
    public class SehirSektorYukleyici : MonoBehaviour
    {
        public static SehirSektorYukleyici Instance { get; private set; }

        [Tooltip("Takip edilen nokta; boşsa ana kamera")] public Transform hedef;
        public List<SehirSektor> sektorler = new List<SehirSektor>();
        [Header("Ana katman (binalar, proplar)")]
        public float anaAc = 300f;
        public float anaKapat = 345f;
        [Header("Ayrıntı katmanı (çim, küçük eşya)")]
        public float ayrintiAc = 75f;
        public float ayrintiKapat = 95f;
        public float denetimAraligi = 0.25f;
        [Tooltip("Bir karede en çok kaç sektör katmanı açılır/kapanır")] public int kareBasinaEnCok = 2;

        struct Is { public GameObject go; public bool ac; public float d; }
        readonly List<Is> m_Kuyruk = new List<Is>(32);
        float m_Sonraki, m_SonZaman;
        Vector3 m_SonKonum, m_Hiz; bool m_KonumVar;

        public int AcikAna { get; private set; }
        public int AcikAyrinti { get; private set; }

        /// <summary>Histerezisli karar: açıkken kapama eşiğine kadar açık kalır, kapalıyken açma eşiğinin içine girince açılır.</summary>
        public static bool Karar(bool acik, float uzaklik, float ac, float kapat) => acik ? uzaklik <= kapat : uzaklik < ac;

        void Awake() { Instance = this; }
        void OnDestroy() { if (Instance == this) Instance = null; }

        void Start() => HemenUygula(Odak());

        Vector3 Odak()
        {
            if (hedef != null) return hedef.position;
            var cam = Camera.main;
            return cam != null ? cam.transform.position : transform.position;
        }

        void Update()
        {
            if (Time.unscaledTime >= m_Sonraki)
            {
                m_Sonraki = Time.unscaledTime + denetimAraligi;
                Vector3 p = Odak();
                Planla(p, Ongoru(p));
            }
            // sektör açmak ana iş parçacığını meşgul eder: mobilde karede bir katman
            int n = Mathf.Min(Performance.PerfState.Mobile ? 1 : Mathf.Max(1, kareBasinaEnCok), m_Kuyruk.Count);
            for (int i = 0; i < n; i++)
            {
                var k = m_Kuyruk[i];
                if (k.go != null) k.go.SetActive(k.ac);
            }
            if (n > 0) m_Kuyruk.RemoveRange(0, n);
        }

        /// <summary>Yatay hıza göre 2 saniye sonrası (en çok 90 m ileri); yavaşken ve ışınlanınca bulunduğu nokta.</summary>
        Vector3 Ongoru(Vector3 p)
        {
            float t = Time.unscaledTime, dt = t - m_SonZaman;
            if (m_KonumVar && dt > 0.01f && dt < 2f && (p - m_SonKonum).sqrMagnitude < 100f * 100f) m_Hiz = Vector3.Lerp(m_Hiz, (p - m_SonKonum) / dt, 0.5f);
            else m_Hiz = Vector3.zero;
            m_SonKonum = p; m_SonZaman = t; m_KonumVar = true;
            var v = new Vector3(m_Hiz.x, 0f, m_Hiz.z);
            return v.sqrMagnitude < 9f ? p : p + Vector3.ClampMagnitude(v * 2f, 90f);
        }

        void Planla(Vector3 p, Vector3 ileri)
        {
            m_Kuyruk.Clear();
            int a = 0, b = 0;
            foreach (var s in sektorler)
            {
                if (s == null) continue;
                float d = s.Uzaklik(p);
                if (d <= 0f && s.ana != null && !s.ana.activeSelf) s.ana.SetActive(true);   // ayağının altındaki sektör beklemez
                Ekle(s.ana, Mathf.Min(d, s.Uzaklik(ileri)), anaAc, anaKapat, ref a);
                Ekle(s.ayrinti, d, ayrintiAc, ayrintiKapat, ref b);
            }
            AcikAna = a; AcikAyrinti = b;
            // önce yakındaki açılacaklar, sonra uzaktaki kapanacaklar
            m_Kuyruk.Sort((x, y) => x.ac != y.ac ? (x.ac ? -1 : 1) : x.ac ? x.d.CompareTo(y.d) : y.d.CompareTo(x.d));
        }

        void Ekle(GameObject go, float d, float ac, float kapat, ref int acikSayisi)
        {
            if (go == null) return;
            bool acik = go.activeSelf, istenen = Karar(acik, d, ac, kapat);
            if (acik) acikSayisi++;
            if (istenen != acik) m_Kuyruk.Add(new Is { go = go, ac = istenen, d = d });
        }

        /// <summary>Bütün sektörleri beklemeden doğru duruma getirir (doğma/ışınlanma sonrası, yükleme ekranında).</summary>
        public void HemenUygula(Vector3 p)
        {
            m_Kuyruk.Clear();
            foreach (var s in sektorler)
            {
                if (s == null) continue;
                float d = s.Uzaklik(p);
                if (s.ana != null) s.ana.SetActive(d < anaAc);
                if (s.ayrinti != null) s.ayrinti.SetActive(d < ayrintiAc);
            }
        }

        /// <summary>Noktanın sektörü açık mı (oyuncuyu/botu yere indirmeden önce).</summary>
        public bool Hazir(Vector3 p)
        {
            foreach (var s in sektorler)
                if (s != null && s.Uzaklik(p) <= 0f) return s.ana == null || s.ana.activeSelf;
            return true;
        }
    }
}
