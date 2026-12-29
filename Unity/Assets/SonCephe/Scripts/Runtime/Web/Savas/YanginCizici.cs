using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Yanan nesnenin öbek sayaçları (çağıran saklar).</summary>
    public struct YanginDurumu { public float alev, duman, kuyruk; }

    /// <summary>Yangın ve kara duman (ates55.js): düşen uçağın kuyruğu, yanan enkaz, patlayan tank. 360 öbek, tek çizim; hareket gölgelendiricide.</summary>
    public sealed class YanginCizici
    {
        const int N = 360; readonly EfektAgi _ag; float _z, _son = -99f; int _no;
        public YanginCizici(Material m, Transform e) { _ag = new EfektAgi("Yangin", m, N, EfektAgi.Dortgen, e); _ag.Bosalt(); }
        static float R(float a, float b) => Random.Range(a, b);
        void At(bool alev, Vector3 p, Vector3 v, float r, float b, float om) { _ag.Acik = true; _son = Mathf.Max(_son, _z + om); _ag.Yaz(_no, new Vector4(p.x, p.y, p.z, _z), new Vector4(v.x, v.y, v.z, om), new Vector4(r, b, alev ? 1f : 0f, Random.value), default); _no = (_no + 1) % N; }

        /// <summary>Yanan enkaz: her kare çağrılır. b büyüklük, u kameraya uzaklık.</summary>
        public void Yan(ref YanginDurumu s, float dt, Vector3 p, float b, float u)
        {
            if (u > 420f) return; float a = u > 160f ? .5f : 1f;
            if ((s.alev -= dt) <= 0f) { s.alev = .085f / a; At(true, p + new Vector3(R(-.9f, .9f), R(0f, .4f), R(-.9f, .9f)) * b, new Vector3(0f, R(1.2f, 2.6f), 0f), R(.35f, .7f) * b, .35f * b, R(.5f, .95f)); }
            if ((s.duman -= dt) <= 0f) { s.duman = .17f / a; At(false, p + new Vector3(R(-.6f, .6f), R(.8f, 1.5f), R(-.6f, .6f)) * b, new Vector3(R(-.4f, .4f), R(2.6f, 4.2f), R(-.4f, .4f)), R(.7f, 1.1f) * b, 3.1f * b, R(4.5f, 7f)); }
        }
        /// <summary>Düşen uçağın kuyruğu: bir önceki yerden şimdikine öbek serpilir.</summary>
        public void Kuyruk(ref YanginDurumu s, float dt, Vector3 simdi, Vector3 once)
        {
            s.kuyruk += dt;
            while (s.kuyruk > .026f)
            {
                s.kuyruk -= .026f; var p = Vector3.Lerp(simdi, once, Random.value);
                At(false, p + new Vector3(R(-.4f, .4f), R(-.4f, .4f), R(-.4f, .4f)), new Vector3(R(-1f, 1f), R(.3f, 1.6f), R(-1f, 1f)), R(.9f, 1.4f), 3.4f, R(3f, 4.6f)); At(true, p, new Vector3(R(-1f, 1f), R(-.5f, 1f), R(-1f, 1f)), R(.8f, 1.35f), .4f, R(.28f, .5f));
            }
        }
        public void Kare(float dt) { if (!_ag.Acik) return; _ag.Gonder(); _z += dt; _ag.Zaman = _z; if (_z > _son) { _ag.Acik = false; if (_z > 3000f) { _z = 0f; _son = -99f; _ag.Bosalt(); } } }
        public void Temizle() { _ag.Bosalt(); _ag.Acik = false; }
    }
}
