using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Drop
{
    /// <summary>
    /// Maç başındaki nakliye uçağı: <see cref="DropRoute"/> hattı boyunca sabit irtifa ve hızla uçar.
    /// Görsel: sahnede atanmış model (NakliyeUcagi.fbx) varsa o, yoksa <see cref="DropPlaneVisual"/> yedeği.
    /// Karakterler uçuş sırasında <see cref="Cabin"/> altında gizli taşınır; atlayan karakter <see cref="ExitPoint"/>'ten çıkar.
    /// </summary>
    public class DropPlane : MonoBehaviour
    {
        [Tooltip("Uçuş hızı (m/sn)")] public float speed = 70f;
        [Tooltip("Görsel model kökü (boşsa kodla yedek uçak kurulur)")] public Transform visualRoot;
        public Material bodyMaterial;
        [Tooltip("Arka rampa çıkış noktası (yerel)")] public Vector3 exitLocal = new Vector3(0f, -1.2f, -19.5f);
        [Tooltip("Kabin (taşınan karakterlerin bağlandığı nokta, yerel)")] public Vector3 cabinLocal = new Vector3(0f, -0.6f, 0f);

        [Header("Pervaneler")]
        public Transform[] propellers;
        public Vector3 propellerAxis = Vector3.forward;
        public float propellerRpm = 1020f;

        [Header("Ses (yuva: ses dosyası atanırsa çalar)")]
        public AudioSource engineAudio;
        public AudioClip engineClip;

        public DropRoute Route { get; private set; }
        /// <summary>Hat parametresi (0 başlangıç, 1 bitiş).</summary>
        public float T { get; private set; }
        public float EntryT { get; private set; }
        public float EjectT { get; private set; }
        public bool Flying { get; private set; }
        public bool OverMap => ParachuteRules.CanJump(T, EntryT, EjectT);
        public bool PastEject => T > EjectT;
        public Transform Cabin { get; private set; }
        public Vector3 ExitPoint => transform.TransformPoint(exitLocal);
        public float Heading => Route.Heading;
        public Vector3 Velocity => Flying ? new Vector3(Route.Dir.x, 0f, Route.Dir.y) * speed : Vector3.zero;

        public event Action EnteredMap;
        public event Action ReachedEject;
        public event Action Finished;

        bool m_Entered, m_Ejected;
        float m_Bob;
        readonly List<Renderer> m_Renderers = new List<Renderer>();

        void Awake()
        {
            EnsureVisual();
            var cab = transform.Find("Kabin");
            if (cab == null) { cab = new GameObject("Kabin").transform; cab.SetParent(transform, false); cab.localPosition = cabinLocal; }
            Cabin = cab;
            if (engineAudio == null && engineClip != null)
            {
                engineAudio = gameObject.AddComponent<AudioSource>();
                engineAudio.spatialBlend = 1f; engineAudio.minDistance = 40f; engineAudio.maxDistance = 1500f;
                engineAudio.rolloffMode = AudioRolloffMode.Linear; engineAudio.loop = true; engineAudio.playOnAwake = false;
            }
            if (engineAudio != null && engineClip != null) engineAudio.clip = engineClip;
            SetVisible(false);
        }

        void EnsureVisual()
        {
            bool hasRenderer = visualRoot != null && visualRoot.GetComponentInChildren<Renderer>(true) != null;
            if (!hasRenderer)
            {
                var v = DropPlaneVisual.Build(transform, bodyMaterial, out var props);
                visualRoot = v.transform;
                propellers = props;
            }
            else if (propellers == null || propellers.Length == 0)
            {
                var list = new List<Transform>();
                foreach (var t in visualRoot.GetComponentsInChildren<Transform>(true))
                    if (t.name.StartsWith("Pervane", StringComparison.OrdinalIgnoreCase)) list.Add(t);
                propellers = list.ToArray();
            }
            m_Renderers.Clear();
            m_Renderers.AddRange(visualRoot.GetComponentsInChildren<Renderer>(true));
        }

        void SetVisible(bool v)
        {
            foreach (var r in m_Renderers) if (r != null) r.enabled = v;
        }

        /// <summary>Uçuşu başlat. <paramref name="worldSize"/> harita kenarı; atlama penceresi harita içinde kalır.</summary>
        public void Begin(DropRoute route, float worldSize, float entryMargin = 60f, float ejectMargin = 150f)
        {
            Route = route;
            EntryT = ParachuteRules.EntryParam(route, worldSize, entryMargin);
            EjectT = ParachuteRules.EjectParam(route, worldSize, ejectMargin);
            T = 0f;
            m_Entered = m_Ejected = false;
            Flying = true;
            gameObject.SetActive(true);
            SetVisible(true);
            Place(0f);
            if (engineAudio != null && engineAudio.clip != null) engineAudio.Play();
        }

        public void Stop()
        {
            Flying = false;
            SetVisible(false);
            if (engineAudio != null) engineAudio.Stop();
        }

        void Place(float dt)
        {
            m_Bob += dt;
            Vector3 p = Route.WorldAt(T) + Vector3.up * (Mathf.Sin(m_Bob * 0.6f) * 0.8f);
            float roll = Mathf.Sin(m_Bob * 0.35f) * 1.5f;
            transform.SetPositionAndRotation(p, Quaternion.Euler(Mathf.Sin(m_Bob * 0.5f) * 0.6f, Route.Heading, roll));
        }

        void Update()
        {
            if (!Flying) return;
            float dt = Time.deltaTime;
            float len = Mathf.Max(1f, Route.Length);
            T += speed * dt / len;
            Place(dt);
            if (propellers != null)
                foreach (var p in propellers) if (p != null) p.Rotate(propellerAxis, propellerRpm * 6f * dt, Space.Self);
            if (!m_Entered && T >= EntryT) { m_Entered = true; EnteredMap?.Invoke(); }
            if (!m_Ejected && T > EjectT) { m_Ejected = true; ReachedEject?.Invoke(); }
            if (T >= 1f) { Stop(); Finished?.Invoke(); }
        }
    }
}
