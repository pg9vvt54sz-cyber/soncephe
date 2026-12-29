using System;
using System.Collections.Generic;
using SonCephe.Character;
using SonCephe.Core;
using UnityEngine;
#if SC_AI_NAV
using UnityEngine.AI;
#endif

namespace SonCephe.AI
{
    /// <summary>Oyun içi sesler (atış, patlama, koşma): botlar bu olaylara tepki verir.</summary>
    public static class AINoise
    {
        public struct Noise { public Vector3 position; public float radius; public GameObject source; public float time; }
        static readonly Noise[] s_Ring = new Noise[64];
        static int s_Head;

        public static void Emit(Vector3 position, float radius, GameObject source)
        {
            s_Ring[s_Head] = new Noise { position = position, radius = radius, source = source, time = Time.time };
            s_Head = (s_Head + 1) % s_Ring.Length;
        }

        /// <summary>Son maxAge saniyedeki, dinleyiciye en yakın duyulabilir ses.</summary>
        public static bool Hear(Vector3 listener, float hearingMul, float maxAge, GameObject ignore, out Noise best)
        {
            best = default;
            float bestD = float.MaxValue; bool found = false; float now = Time.time;
            for (int i = 0; i < s_Ring.Length; i++)
            {
                var n = s_Ring[i];
                if (n.radius <= 0f || now - n.time > maxAge || n.source == ignore) continue;
                float d = (n.position - listener).sqrMagnitude;
                float r = n.radius * hearingMul;
                if (d < r * r && d < bestD) { bestD = d; best = n; found = true; }
            }
            return found;
        }

        public static void Clear() { Array.Clear(s_Ring, 0, s_Ring.Length); }

        /// <summary>Son maxAge saniyedeki sesler (mini haritada atış yönü işaretleri için).</summary>
        public static void Recent(float maxAge, List<Noise> into)
        {
            into.Clear(); float now = Time.time;
            foreach (var n in s_Ring) if (n.radius > 0f && now - n.time <= maxAge) into.Add(n);
        }
    }

    /// <summary>Görme kontrolü: görüş açısı, menzil ve duvar/zemin engeli (duvarın arkasındaki hedef görünmez).</summary>
    public static class AIPerception
    {
        public static bool CanSee(Vector3 eye, Vector3 forward, Vector3 target, float range, float fovDeg, float darkness01 = 0f)
        {
            Vector3 d = target - eye;
            float dist = d.magnitude;
            float effRange = range * Mathf.Lerp(1f, 0.35f, darkness01);   // gece görüş mesafesi kısalır
            if (dist > effRange) return false;
            if (dist > 2.5f && Vector3.Angle(forward, d) > fovDeg * 0.5f) return false;
            return !Physics.Linecast(eye, target, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore);
        }

        /// <summary>Hedefin göz/göğüs noktası.</summary>
        public static Vector3 AimPoint(Transform t, Stance stance)
        {
            float h = stance == Stance.Prone ? 0.35f : stance == Stance.Crouch ? 0.95f : 1.4f;
            return t.position + Vector3.up * h;
        }
    }

    /// <summary>Ayrıntı seviyesi: oyuncu kamerasına uzaklığa göre düşünme sıklığı (mobil performans).</summary>
    public static class AILod
    {
        public static Vector3 ViewerPosition()
        {
            // bütün botlar aynı karede aynı noktayı sorar: kamera karede bir kez aranır
            if (s_Frame == Time.frameCount) return s_Viewer;
            s_Frame = Time.frameCount;
            var cam = Camera.main;
            return s_Viewer = cam != null ? cam.transform.position : Vector3.zero;
        }
        static int s_Frame = -1; static Vector3 s_Viewer;

        /// <summary>0: yakın (her 0.12 sn), 1: orta (0.4 sn), 2: uzak (1.5 sn, animasyon kapalı).</summary>
        public static int Level(Vector3 p, out float interval)
        {
            float d = (p - ViewerPosition()).sqrMagnitude;
            if (d < 70f * 70f) { interval = 0.12f; return 0; }
            if (d < 220f * 220f) { interval = 0.4f; return 1; }
            interval = 1.5f; return 2;
        }
    }
}
