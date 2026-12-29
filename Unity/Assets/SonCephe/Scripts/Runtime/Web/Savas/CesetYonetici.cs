using System.Collections.Generic;
using SonCephe.Web.Hareket;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Ölenin son duruşu (web/aliOlum.js olumKare): düşüş kaydı oynarken gövde yamaca yatar, başı, elleri ve ayakları yere girmez, duvarın içinde kalmaz, havada vurulan önce yere iner. Web'de fizik iskeleti (ragdoll) yoktur; kural budur.
    /// Yalnız kalça kemiği değişir. Kayıt bitip gövde oturunca hesap durur; aynı karede en çok üç ceset hesaplanır.
    /// </summary>
    public sealed class CesetYonetici
    {
        const int EnCok = 3; const float BitSn = 6f;
        static readonly HumanBodyBones[] Uc = { HumanBodyBones.Head, HumanBodyBones.UpperChest, HumanBodyBones.Hips, HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftLowerArm, HumanBodyBones.RightLowerArm, HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot };
        static readonly float[] Kal = { .11f, .12f, .1f, .035f, .035f, .045f, .045f, .06f, .06f, .055f, .055f };
        sealed class Ceset
        {
            public Transform kok, kalca; public Animator an; public readonly Transform[] uc = new Transform[Uc.Length]; public bool yat, bit, var; public float t, dus, dy, v, ex, ez, kx, kz, kal, it, bekleyen; public Vector3 yer, yazP, hamP; public Quaternion yazQ, hamQ;
        }
        readonly List<Ceset> _l = new List<Ceset>(); readonly Stack<Ceset> _bos = new Stack<Ceset>(); int _sira; readonly Nokta _n = new Nokta();
        /// <summary>Haritanın çarpışma sorusu; yoksa duvardan itme yapılmaz.</summary>
        public IHareketDunyasi Duvar;
        public int Sayi => _l.Count;

        /// <summary>yatarak: zaten yerdeydi (yığılır, yamaca döndürülmez). ani: ölü bulundu, düşüş oynamaz.</summary>
        public void Ekle(Transform kok, Animator an, bool yatarak, bool ani = false)
        {
            Sil(kok); if (kok == null || an == null || !an.isHuman) return; var c = _bos.Count > 0 ? _bos.Pop() : new Ceset(); c.kok = kok; c.an = an; c.kalca = an.GetBoneTransform(HumanBodyBones.Hips); if (c.kalca == null) { _bos.Push(c); return; }
            for (int i = 0; i < Uc.Length; i++) c.uc[i] = an.GetBoneTransform(Uc[i]); c.yat = yatarak; c.bit = c.var = false; c.t = ani ? 9f : 0f; c.dy = c.v = c.ex = c.ez = c.kx = c.kz = c.kal = c.it = c.bekleyen = 0f; c.yer = kok.position;
            float g = SavasDunyasi.Aktif.Zemin(c.yer.x, c.yer.z, c.yer.y + .2f), f = c.yer.y - g; c.dus = !yatarak && f > .35f && f < 200f ? f : 0f; if (ani) c.dy = c.dus; _l.Add(c);
        }
        /// <summary>Gövde kalktı (yeniden doğdu, kaldırıldı).</summary>
        public void Sil(Transform kok) { for (int i = _l.Count - 1; i >= 0; i--) if (_l[i].kok == kok || _l[i].kok == null) { var c = _l[i]; if (c.var && c.kalca != null) Geri(c); c.kok = c.kalca = null; c.an = null; _bos.Push(c); _l.RemoveAt(i); } }
        public void Temizle() { for (int i = _l.Count - 1; i >= 0; i--) _bos.Push(_l[i]); _l.Clear(); }

        /// <summary>Animasyon ve HareketIK'dan sonra.</summary>
        public void Kare(float dt)
        {
            int n = 0; for (int i = _l.Count - 1; i >= 0; i--) if (_l[i].kok == null) { _bos.Push(_l[i]); _l.RemoveAt(i); } if (_l.Count == 0) return; _sira = (_sira + 1) % _l.Count;
            for (int j = 0; j < _l.Count; j++)
            {
                var c = _l[(j + _sira) % _l.Count]; c.bekleyen += dt; Geri(c); if (c.bit && (c.kok.position - c.yer).sqrMagnitude > 4e-4f) { c.bit = false; c.yer = c.kok.position; } if (!c.bit && n < EnCok) { n++; Hesap(c, Mathf.Min(.1f, c.bekleyen)); c.bekleyen = 0f; } Yaz(c);
            }
        }
        // Animator bu karede yazmadıysa kemik bizim bıraktığımız yerdedir: üst üste binmesin
        static void Geri(Ceset c) { if (!c.var) return; c.var = false; var k = c.kalca; if (k.localPosition == c.yazP && k.localRotation == c.yazQ) k.SetLocalPositionAndRotation(c.hamP, c.hamQ); }
        static void Yaz(Ceset c)
        {
            var k = c.kalca; c.hamP = k.localPosition; c.hamQ = k.localRotation; k.SetPositionAndRotation(k.position + new Vector3(c.kx, c.kal - c.dy, c.kz), Egim(c) * k.rotation); c.yazP = k.localPosition; c.yazQ = k.localRotation; c.var = true;
        }
        static Quaternion Egim(Ceset c) { float g = Mathf.Sqrt(c.ex * c.ex + c.ez * c.ez); return g > .004f ? Quaternion.FromToRotation(Vector3.up, new Vector3(-c.ex, 1f, -c.ez).normalized) : Quaternion.identity; }

        void Hesap(Ceset c, float dt)
        {
            c.t += dt; float taban = c.kok.position.y; var D = SavasDunyasi.Aktif; if (c.dus > 0f && c.dy < c.dus) { c.v += 11f * dt; c.dy = Mathf.Min(c.dus, c.dy + c.v * dt); } float yer0 = taban - c.dy;
            var s = c.an.GetCurrentAnimatorStateInfo(0); float ev = c.t > 8f ? 1f : Mathf.Clamp01(s.normalizedTime), w = DolumEgrisi.Yum(0f, c.yat ? .45f : .22f, c.t); bool son = c.yat ? c.t > .8f : ev >= .995f && !c.an.IsInTransition(0); var ote = new Vector3(c.kx, -c.dy, c.kz);
            float Y(float x, float z, float y) { float h = D.Zemin(x, z, y + .5f); return Mathf.Abs(h - yer0) < 1.2f ? h : yer0; }
            var bas = c.uc[0]; var a1 = c.uc[9]; var a2 = c.uc[10];
            if (c.dy >= c.dus && bas != null && a1 != null && a2 != null)
            {
                var a = bas.position + ote; var b = (a1.position + a2.position) * .5f + ote; float dx = a.x - b.x, dz = a.z - b.z, l = Mathf.Sqrt(dx * dx + dz * dz), ww = c.yat ? 0f : DolumEgrisi.Yum(.35f, 1.1f, l * .5f / Mathf.Max(.1f, c.kok.lossyScale.y)) * w, hx = 0f, hz = 0f;
                if (l > .45f) { float nx = dx / l, nz = dz / l, m = Mathf.Clamp((Y(a.x, a.z, a.y) - Y(b.x, b.z, b.y)) / l, -.7f, .7f), mx = (a.x + b.x) * .5f, mz = (a.z + b.z) * .5f, q = Mathf.Clamp((Y(mx - nz * .22f, mz + nx * .22f, yer0) - Y(mx + nz * .22f, mz - nx * .22f, yer0)) / .44f, -.6f, .6f); hx = (nx * m - nz * q) * ww; hz = (nz * m + nx * q) * ww; }
                float k = 1f - Mathf.Exp(-dt / .07f); c.ex += (hx - c.ex) * k; c.ez += (hz - c.ez) * k;
            }
            var eg = Egim(c); var kp = c.kalca.position; float kal = -9f; for (int j = 0; j < Uc.Length; j++) { var u = c.uc[j]; if (u == null) continue; var p = kp + eg * (u.position - kp) + ote; kal = Mathf.Max(kal, Y(p.x, p.z, p.y) + Kal[j] - p.y); }
            kal = kal > 0f ? kal : c.yat ? 0f : kal * DolumEgrisi.Yum(.7f, 1f, ev); c.kal += (kal - c.kal) * (kal > c.kal ? 1f - Mathf.Exp(-dt / .02f) : 1f - Mathf.Exp(-dt / .08f)); c.it = 0f;
            if (Duvar != null)
            {
                float ix = 0f, iz = 0f; Itme(bas, .16f); Itme(c.kalca, .2f); Itme(a1, .1f); void Itme(Transform t, float r) { if (t == null) return; var p = kp + eg * (t.position - kp) + ote; _n.x = -p.x; _n.y = p.y; _n.z = p.z; Duvar.Carp(_n, r, yer0, .5); float x = -(float)_n.x - p.x, z = (float)_n.z - p.z; if (x * x + z * z < .8f) { ix += x; iz += z; } }
                float e = Mathf.Min(1f, dt * 12f); c.kx = Mathf.Clamp(c.kx + ix * e, -1.2f, 1.2f); c.kz = Mathf.Clamp(c.kz + iz * e, -1.2f, 1.2f); c.it = Mathf.Sqrt(ix * ix + iz * iz);
            }
            if (son && c.t > 1.2f && c.dy >= c.dus && !(c.it > .01f) || c.t > BitSn && c.t < 9f || c.t > 9.5f) { c.bit = true; c.yer = c.kok.position; }
        }
    }

    /// <summary>Ölenin elinden düşen silah (web/kavrama.js birak, dusenGuncelle; game.js silahDusur): hafifçe sıçrar, yan yatıp yere oturur, 15 sn sonra kalkar. En çok 24 tane.</summary>
    public sealed class DusenSilahlar
    {
        const int EnCok = 24; const float Sn = 15f; struct Dusen { public Transform w; public float v, y, t; public Quaternion q; } readonly List<Dusen> _l = new List<Dusen>();
        public void Ekle(Silah.SilahGorunum g)
        {
            if (g == null) return; var w = g.transform; w.gameObject.SetActive(true); float yer = SavasDunyasi.Aktif.Zemin(w.position.x, w.position.z, w.position.y + .3f); if (_l.Count >= EnCok) { if (_l[0].w != null) Object.Destroy(_l[0].w.gameObject); _l.RemoveAt(0); }
            // web: z ekseninde 90° (sağ yanı aşağı); Unity'de x çevrildiğinden dönüş ters işaretlidir, alta kutunun +x yüzü gelir
            _l.Add(new Dusen { w = w, v = .6f, q = Quaternion.Euler(0f, w.eulerAngles.y, -90f * .97f), y = yer + .03f + g.Bilgi.kutu.max.x });
        }
        public void Kare(float dt)
        {
            for (int i = _l.Count - 1; i >= 0; i--)
            {
                var d = _l[i]; if (d.w == null) { _l.RemoveAt(i); continue; } d.t += dt; if (d.t > Sn) { Object.Destroy(d.w.gameObject); _l.RemoveAt(i); continue; } if (d.t > 2f && d.w.position.y <= d.y) { _l[i] = d; continue; }
                var p = d.w.position; float h = 20f; if (p.y > d.y) { d.v -= 9.8f * dt; p.y = Mathf.Max(d.y, p.y + d.v * dt); d.w.position = p; h = 7f; } d.w.rotation = Quaternion.Slerp(d.w.rotation, d.q, 1f - Mathf.Exp(-dt * h)); _l[i] = d;
            }
        }
        public void Temizle() { foreach (var d in _l) if (d.w != null) Object.Destroy(d.w.gameObject); _l.Clear(); }
    }
}
