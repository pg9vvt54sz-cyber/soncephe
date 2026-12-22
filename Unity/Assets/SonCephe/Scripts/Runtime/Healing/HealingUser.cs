using System;
using SonCephe.Character;
using SonCephe.Combat;
using SonCephe.Core;
using UnityEngine;
#if SC_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SonCephe.Healing
{
    /// <summary>
    /// Oyuncunun iyileştirme eşyası kullanması. Kullanım süresince yavaş yürüme serbesttir;
    /// ateş etme, zıplama, depar, araca binme/paraşüt (MoveMode Normal dışı) ve ölüm kullanımı iptal eder.
    /// Eşya, süre dolunca IConsumableSource'tan düşülür ve IHealable.Heal ile can verilir.
    /// Klavye: 7 bandaj, 8 ilk yardım, 9 sağlık çantası (mobilde HUD butonları).
    /// </summary>
    public class HealingUser : MonoBehaviour
    {
        [Tooltip("Envanter bulunamazsa (test sahnesi) eşya sınırsız sayılır")] public bool unlimitedWithoutSource = true;
        public bool keyboardShortcuts = true;

        public bool IsHealing { get; private set; }
        public float Progress => IsHealing ? Mathf.Clamp01(m_Elapsed / m_Item.duration) : 0f;
        public HealItemSpec Current => m_Item;
        public string LastMessage { get; private set; }

        public event Action<HealItemSpec> Started, Completed, Cancelled;

        IHealable m_Health;
        IConsumableSource m_Source;
        CharacterMotor m_Motor;
        HealItemSpec m_Item;
        float m_Elapsed;

        void Awake()
        {
            m_Health = GetComponentInChildren<IHealable>();
            m_Source = GetComponentInChildren<IConsumableSource>();
            m_Motor = GetComponent<CharacterMotor>();
            if (m_Motor != null) m_Motor.Jumped += OnJumped;
        }

        void OnDestroy() { if (m_Motor != null) m_Motor.Jumped -= OnJumped; }

        void OnJumped() { if (IsHealing) Cancel("Zıplama iyileştirmeyi iptal etti"); }

        public int CountOf(string itemId)
        {
            if (m_Source == null) m_Source = GetComponentInChildren<IConsumableSource>();
            if (m_Source == null) return unlimitedWithoutSource ? 99 : 0;
            return m_Source.Count(itemId);
        }

        /// <summary>İyileştirmeye başla. Başlayamazsa nedenini LastMessage'a yazar ve false döner.</summary>
        public bool Begin(string itemId)
        {
            var spec = HealingRules.Get(itemId);
            if (!spec.IsValid) { LastMessage = "Bilinmeyen eşya"; return false; }
            if (m_Health == null) m_Health = GetComponentInChildren<IHealable>();
            if (m_Health == null) { LastMessage = "Can sistemi yok"; return false; }
            if (m_Health.Health <= 0f) return false;
            if (CountOf(itemId) <= 0) { LastMessage = spec.displayName + " yok"; return false; }
            if (!HealingRules.CanUse(m_Health.Health, m_Health.MaxHealth, spec))
            {
                LastMessage = spec.cap < m_Health.MaxHealth ? $"{spec.displayName} canı en fazla {spec.cap:0} yapar" : "Canın zaten dolu";
                return false;
            }
            if (m_Motor != null && m_Motor.Mode != MoveMode.Normal) { LastMessage = "Şu an kullanılamaz"; return false; }
            if (IsHealing) Cancel(null);
            m_Item = spec; m_Elapsed = 0f; IsHealing = true;
            LastMessage = spec.displayName + " kullanılıyor…";
            Started?.Invoke(spec);
            var anim = GetComponent<CharacterAnimatorDriver>();
            if (anim != null) anim.PlayUse(SCAnim.UseHeal);
            return true;
        }

        /// <summary>Canı en iyi dolduracak eşyayı seçer (sağlık çantası > ilk yardım > bandaj).</summary>
        public bool UseBest()
        {
            if (m_Health == null) return false;
            float hp = m_Health.Health;
            if (hp < 75f - 20f && CountOf(HealingRules.IlkYardim.id) > 0) return Begin(HealingRules.IlkYardim.id);
            if (hp < 75f && CountOf(HealingRules.Bandaj.id) > 0) return Begin(HealingRules.Bandaj.id);
            if (CountOf(HealingRules.SaglikCantasi.id) > 0) return Begin(HealingRules.SaglikCantasi.id);
            return Begin(HealingRules.Bandaj.id);
        }

        public void Cancel(string reason)
        {
            if (!IsHealing) return;
            IsHealing = false;
            LastMessage = reason;
            Cancelled?.Invoke(m_Item);
        }

        void Update()
        {
            if (keyboardShortcuts && !SCInput.BlockGameplay) ReadKeys();
            if (!IsHealing) return;
            if (m_Health == null || m_Health.Health <= 0f) { Cancel(null); return; }
            if (m_Motor != null && (m_Motor.Mode != MoveMode.Normal || m_Motor.IsSprinting)) { Cancel("İyileştirme iptal edildi"); return; }
            if (SCInput.Down(SCAction.Fire)) { Cancel("Ateş etmek iyileştirmeyi iptal etti"); return; }
            m_Elapsed += Time.deltaTime;
            if (m_Elapsed < m_Item.duration) return;
            IsHealing = false;
            bool ok = m_Source == null ? unlimitedWithoutSource : m_Source.Consume(m_Item.id, 1);
            if (!ok) { LastMessage = m_Item.displayName + " yok"; Cancelled?.Invoke(m_Item); return; }
            float before = m_Health.Health;
            m_Health.Heal(m_Item.amount, m_Item.cap);
            LastMessage = $"+{Mathf.Max(0f, m_Health.Health - before):0} can";
            Completed?.Invoke(m_Item);
        }

        void ReadKeys()
        {
#if SC_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb == null) return;
            if (kb.digit7Key.wasPressedThisFrame) Begin(HealingRules.Bandaj.id);
            if (kb.digit8Key.wasPressedThisFrame) Begin(HealingRules.IlkYardim.id);
            if (kb.digit9Key.wasPressedThisFrame) Begin(HealingRules.SaglikCantasi.id);
#else
            if (Input.GetKeyDown(KeyCode.Alpha7)) Begin(HealingRules.Bandaj.id);
            if (Input.GetKeyDown(KeyCode.Alpha8)) Begin(HealingRules.IlkYardim.id);
            if (Input.GetKeyDown(KeyCode.Alpha9)) Begin(HealingRules.SaglikCantasi.id);
#endif
        }
    }
}
