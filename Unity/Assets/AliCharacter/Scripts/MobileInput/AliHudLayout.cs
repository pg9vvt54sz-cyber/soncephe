using System;
using System.Collections.Generic;
using UnityEngine;

namespace AliCharacter
{
    /// <summary>Oyuncunun düğme düzeni: PlayerPrefs'te saklanır, açılışta uygulanır.</summary>
    [DefaultExecutionOrder(-50)]
    public class AliHudLayout : MonoBehaviour
    {
        const string Key = "ali.hud.v1"; [Serializable] class Row { public string id; public float x, y, s, a; } [Serializable] class Data { public List<Row> rows = new List<Row>(); public int stick; public float dead = 0.08f, sens = 1f, look = 1f, aim = 0.75f, scope = 1f, volume = 1f; }
        public AliJoystick joystick; public AliCharacterController ali; AliHudItem[] m_Items; public IReadOnlyList<AliHudItem> Items => m_Items;
        void Start() { m_Items = GetComponentsInChildren<AliHudItem>(true); foreach (var i in m_Items) i.Default(); Load(); }
        public void Load()
        {
            Data d; try { d = JsonUtility.FromJson<Data>(PlayerPrefs.GetString(Key, "")); } catch (ArgumentException) { d = null; } if (d == null) return;
            foreach (var r in d.rows) foreach (var i in m_Items) if (i.id == r.id && !float.IsNaN(r.x + r.y)) i.Apply(new Vector2(r.x, r.y), r.s, r.a); if (joystick != null) { joystick.kind = (JoystickKind)Mathf.Clamp(d.stick, 0, 2); joystick.deadZone = Mathf.Clamp(d.dead, 0f, 0.4f); joystick.sensitivity = Mathf.Clamp(d.sens, 0.5f, 2f); joystick.Configure(); } if (ali != null && ali.Context != null) { var t = ali.Context.T; t.generalSensitivity = d.look; t.aimSensitivity = d.aim; t.scopeSensitivity = d.scope; } AudioListener.volume = Mathf.Clamp01(d.volume);
        }
        public void Save()
        {
            var d = new Data(); foreach (var i in m_Items) { Vector2 p = i.Target.anchoredPosition; d.rows.Add(new Row { id = i.id, x = p.x, y = p.y, s = i.Scale, a = i.Alpha }); } if (joystick != null) { d.stick = (int)joystick.kind; d.dead = joystick.deadZone; d.sens = joystick.sensitivity; } if (ali != null && ali.Context != null) { var t = ali.Context.T; d.look = t.generalSensitivity; d.aim = t.aimSensitivity; d.scope = t.scopeSensitivity; } d.volume = AudioListener.volume; PlayerPrefs.SetString(Key, JsonUtility.ToJson(d)); PlayerPrefs.Save();
        }
        public void Defaults() { PlayerPrefs.DeleteKey(Key); AudioListener.volume = 1f; foreach (var i in m_Items) i.Default(); if (joystick != null) { joystick.kind = JoystickKind.Floating; joystick.deadZone = 0.08f; joystick.sensitivity = 1f; } if (ali != null && ali.Context != null) { var t = ali.Context.T; t.generalSensitivity = 1f; t.aimSensitivity = 0.75f; t.scopeSensitivity = 1f; } }
    }
}
