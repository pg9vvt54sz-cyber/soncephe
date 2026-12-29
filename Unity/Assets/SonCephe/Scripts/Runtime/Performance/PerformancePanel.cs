#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Text;
using SonCephe.Map;
using SonCephe.Vehicles;
using Unity.Profiling;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SonCephe.Performance
{
    /// <summary>
    /// Geliştirici performans paneli. Yalnızca Editor'de ve geliştirme derlemesinde derlenir; yayın paketinde bu sınıf hiç yoktur.
    /// F8 ya da dört parmakla dokunma açıp kapatır. F9: çizim durumu kaydını başlatır/bitirir (ShaderWarmupManager).
    /// Kapalıyken sayaç açık değildir, işi yoktur. Okunamayan değer uydurulmaz, "ölçülemiyor" yazar.
    /// </summary>
    public class PerformancePanel : MonoBehaviour
    {
        const string None = "ölçülemiyor";
        ProfilerRecorder m_Draw, m_Batch, m_SetPass, m_Tris, m_Verts, m_Gc, m_Mem;
        readonly StringBuilder m_Sb = new StringBuilder(1024);
        string m_Text = ""; float m_Next; bool m_Open, m_Held; GUIStyle m_Style;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init() { var m = MobilePerformanceManager.Instance; if (m != null && m.GetComponent<PerformancePanel>() == null) m.gameObject.AddComponent<PerformancePanel>(); }

        void SetOpen(bool on)
        {
            if (m_Open == on) return;
            m_Open = on; m_Next = 0f;
            if (on)
            {
                m_Draw = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count"); m_Batch = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
                m_SetPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count"); m_Tris = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
                m_Verts = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Vertices Count"); m_Gc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
                m_Mem = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total Used Memory");
            }
            else { m_Draw.Dispose(); m_Batch.Dispose(); m_SetPass.Dispose(); m_Tris.Dispose(); m_Verts.Dispose(); m_Gc.Dispose(); m_Mem.Dispose(); }
        }

        void OnDestroy() => SetOpen(false);

        void Update()
        {
            bool key = false, trace = false;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            var kb = Keyboard.current; var ts = Touchscreen.current;
            if (kb != null) { key = kb.f8Key.isPressed; trace = kb.f9Key.wasPressedThisFrame; }
            if (ts != null) { int n = 0; var t = ts.touches; for (int i = 0; i < t.Count; i++) if (t[i].press.isPressed) n++; key |= n == 4; }
#endif
            if (key && !m_Held) SetOpen(!m_Open);
            m_Held = key;
#if UNITY_6000_0_OR_NEWER
            if (trace && GameOptimizationManager.Instance != null)
            {
                var sh = GameOptimizationManager.Instance.Shaders;
                if (sh.Tracing) Debug.Log("[Performans] Çizim durumu kaydı: " + (sh.StopTrace() ?? "yazılamadı")); else if (sh.StartTrace()) Debug.Log("[Performans] Çizim durumu kaydı başladı");
            }
#endif
            if (!m_Open || Time.unscaledTime < m_Next) return;
            m_Next = Time.unscaledTime + 0.5f;
            Build();
        }

        static StringBuilder Num(StringBuilder b, ProfilerRecorder r) => r.Valid ? b.Append(r.LastValue) : b.Append(None);

        void Build()
        {
            var pm = MobilePerformanceManager.Instance; if (pm == null) return;
            var s = pm.Monitor.Stats.Summarize(); var g = GameOptimizationManager.Instance; var st = MapStreamer.Instance; var b = m_Sb; b.Clear();
            b.Append("FPS          ").Append((1f / Mathf.Max(1e-4f, Time.unscaledDeltaTime)).ToString("0")).Append("   ort ").Append((s.avgMs > 0f ? 1000f / s.avgMs : 0f).ToString("0.0")).Append("   %1 en düşük ").Append(s.low1Fps.ToString("0.0")).Append('\n');
            b.Append("Kare süresi  en uzun ").Append(s.maxMs.ToString("0.0")).Append(" ms   sıçrama ").Append(s.spikes).Append('\n');
            b.Append("CPU / GPU    ").Append(pm.Monitor.HasCpu ? pm.Monitor.CpuMs.ToString("0.0") + " ms" : None).Append(" / ").Append(pm.Monitor.HasGpu ? pm.Monitor.GpuMs.ToString("0.0") + " ms" : None).Append('\n');
            b.Append("Bellek       ").Append(m_Mem.Valid ? (m_Mem.LastValue / 1048576f).ToString("0") + " MB" : None).Append("   çöp/kare ").Append(m_Gc.Valid ? m_Gc.LastValue + " B" : None).Append('\n');
            Num(b.Append("Çizim        "), m_Draw); Num(b.Append("   toplu "), m_Batch); Num(b.Append("   SetPass "), m_SetPass).Append('\n');
            Num(b.Append("Üçgen        "), m_Tris); Num(b.Append("   köşe "), m_Verts).Append('\n');
            int alive = 0; var mm = Match.MatchManager.Instance; if (mm != null) alive = mm.AliveCount;
            b.Append("Oyuncu       ").Append(alive).Append("   araç ").Append(Vehicle.All.Count).Append("   efekt ").Append(ObjectPoolManager.TotalActive).Append('\n');
            b.Append("Harita       ").Append(g != null ? g.Map.ToString() : "-").Append("   yüklü bölge ").Append(st != null ? st.LoadedCount : 0).Append(g != null && g.Preparing ? "   hazırlanıyor" : "").Append('\n');
            b.Append("Ping / kayıp ").Append("ağ kodu yok").Append('\n').Append("Havuz        ");
            var pools = ObjectPoolManager.Pools;
            for (int i = 0; i < pools.Count; i++) b.Append(pools[i].Name).Append(' ').Append(pools[i].ActiveCount).Append('/').Append(pools[i].ActiveCount + pools[i].IdleCount).Append("  ");
            m_Text = b.ToString();
        }

        void OnGUI()
        {
            if (!m_Open || Event.current.type != EventType.Repaint) return;
            float k = Mathf.Max(1f, Screen.height / 720f);
            m_Style ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, wordWrap = false };
            m_Style.fontSize = Mathf.RoundToInt(13f * k);
            var c = new GUIContent(m_Text); var sz = m_Style.CalcSize(c); var sa = Screen.safeArea;
            GUI.Box(new Rect(sa.x + 8f * k, Screen.height - sa.yMax + 60f * k, sz.x + 8f, sz.y + 6f), c, m_Style);
        }
    }
}
#endif
