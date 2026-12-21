using System.Collections.Generic;
using SonCephe.Cameras;
using SonCephe.Character;
using SonCephe.Core;
using SonCephe.Dog;
using SonCephe.Player;
using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.DebugTools
{
    /// <summary>
    /// Karakter test sahnesi paneli (geliştirici aracı, IMGUI; dokunmatikte de çalışır).
    /// Bütün animasyonları oyuncuda ve yan yana dizilmiş karakterlerde (retarget karşılaştırması) tetikler.
    /// Asıl oyun arayüzü (HUD/lobi) uGUI ile ayrı aşamalarda yapılır.
    /// </summary>
    public class AnimationTestPanel : MonoBehaviour
    {
        public PlayerController player;
        public List<CharacterPuppet> puppets = new List<CharacterPuppet>();
        public DogCompanion dog;
        public CameraRig cameraRig;
        public bool visible = true;

        enum Page { Hareket, Silah, Durum, Kamera, Kopek }
        Page m_Page;
        Vector2 m_Scroll;
        bool m_Aim, m_Fire;
        GUIStyle m_Btn, m_Box, m_Label, m_Title;
        string m_Last = "";

        void Start()
        {
            if (player == null) player = FindFirstObjectByType<PlayerController>();
            if (cameraRig == null) cameraRig = FindFirstObjectByType<CameraRig>();
            if (dog == null) dog = FindFirstObjectByType<DogCompanion>();
            if (puppets.Count == 0) puppets.AddRange(FindObjectsByType<CharacterPuppet>(FindObjectsSortMode.None));
        }

        void Styles()
        {
            if (m_Btn != null) return;
            m_Btn = new GUIStyle(GUI.skin.button) { fontSize = 22, fixedHeight = 46, margin = new RectOffset(4, 4, 4, 4) };
            m_Box = new GUIStyle(GUI.skin.box) { padding = new RectOffset(10, 10, 10, 10) };
            m_Label = new GUIStyle(GUI.skin.label) { fontSize = 20, wordWrap = true };
            m_Title = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold };
            m_Title.normal.textColor = new Color(1f, 0.78f, 0.2f);
        }

        void OnGUI()
        {
            Styles();
            float scale = Mathf.Max(0.6f, Screen.height / 1080f);
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
            float w = 430f, h = Screen.height / scale - 20f;
            if (GUI.Button(new Rect(10, 10, 220, 46), visible ? "Paneli Gizle" : "Test Paneli", m_Btn)) visible = !visible;
            SCInput.ImguiBlockRect = visible ? new Rect(0, 0, (w + 20) * scale, Screen.height) : new Rect(0, 0, 240 * scale, 60 * scale);
            if (!visible) return;

            GUILayout.BeginArea(new Rect(10, 62, w, h - 52), m_Box);
            GUILayout.Label("SON CEPHE – Karakter Testi", m_Title);
            GUILayout.BeginHorizontal();
            foreach (Page p in System.Enum.GetValues(typeof(Page)))
            {
                string n = p == Page.Kopek ? "Köpek" : p.ToString();
                var st = new GUIStyle(m_Btn) { fontSize = 17 };
                if (m_Page == p) st.normal.textColor = new Color(1f, 0.78f, 0.2f);
                if (GUILayout.Button(n, st)) m_Page = p;
            }
            GUILayout.EndHorizontal();
            m_Scroll = GUILayout.BeginScrollView(m_Scroll);
            switch (m_Page)
            {
                case Page.Hareket: MovePage(); break;
                case Page.Silah: WeaponPage(); break;
                case Page.Durum: StatePage(); break;
                case Page.Kamera: CameraPage(); break;
                case Page.Kopek: DogPage(); break;
            }
            GUILayout.EndScrollView();
            GUILayout.Label(m_Last, m_Label);
            GUILayout.EndArea();
        }

        bool B(string label)
        {
            bool r = GUILayout.Button(label, m_Btn);
            if (r) m_Last = "Son komut: " + label;
            return r;
        }

        void All(System.Action<CharacterPuppet> a) { foreach (var p in puppets) if (p != null) a(p); }

        void MovePage()
        {
            GUILayout.Label("Yan yana karakterler yerinde oynar; oyuncu klavye/fare ile kontrol edilir (WASD, Shift, C, Z, Boşluk).", m_Label);
            if (B("Bekle")) All(p => p.SetMove(Vector3.zero));
            if (B("Yürü (ileri)")) All(p => p.SetMove(new Vector3(0, 0, 1.25f)));
            if (B("Yürü (geri)")) All(p => p.SetMove(new Vector3(0, 0, -0.9f)));
            if (B("Yana yürü (sol)")) All(p => p.SetMove(new Vector3(-1.0f, 0, 0)));
            if (B("Yana yürü (sağ)")) All(p => p.SetMove(new Vector3(1.0f, 0, 0)));
            if (B("Koş")) All(p => p.SetMove(new Vector3(0, 0, 4.2f)));
            if (B("Depar")) All(p => p.SetMove(new Vector3(0, 0, 5.6f)));
            if (B("Ayakta dur")) All(p => p.SetStance(Stance.Stand));
            if (B("Eğil (çömel)")) All(p => p.SetStance(Stance.Crouch));
            if (B("Eğilerek yürü")) All(p => { p.SetStance(Stance.Crouch); p.SetMove(new Vector3(0, 0, 1.2f)); });
            if (B("Yere yat")) All(p => p.SetStance(Stance.Prone));
            if (B("Sürün")) All(p => { p.SetStance(Stance.Prone); p.SetMove(new Vector3(0, 0, 0.6f)); });
            if (B("Zıpla")) All(p => p.Jump());
            if (B("Etrafa bak")) All(p => p.LookAround());
        }

        void WeaponPage()
        {
            GUILayout.Label("Silahlar: 1 ana, 2 ikinci, 3 tabanca, 4 bıçak, G bomba. Sol tık ateş, sağ tık nişan, R şarjör.", m_Label);
            if (B("Ana silah (1)")) { All(p => p.Equip(0)); player?.weapons?.Equip(0); }
            if (B("İkinci silah (2)")) { All(p => p.Equip(1)); player?.weapons?.Equip(1); }
            if (B("Bıçak (4)")) { All(p => p.Equip(3)); player?.weapons?.Equip(3); }
            if (B("El bombası (G)")) { All(p => p.Equip(4)); player?.weapons?.Equip(4); }
            if (B("Silahı indir")) { All(p => p.Equip(-1)); player?.weapons?.Equip(-1); }
            if (B(m_Aim ? "Nişanı bırak" : "Nişan al")) { m_Aim = !m_Aim; All(p => p.SetAim(m_Aim)); }
            if (B(m_Fire ? "Ateşi kes" : "Ateş et (sürekli)")) { m_Fire = !m_Fire; All(p => p.SetFire(m_Fire)); }
            if (B("Şarjör değiştir")) { All(p => p.Reload()); player?.weapons?.Reload(); }
            if (B("Bıçak saldırısı")) { All(p => p.Knife()); player?.animDriver?.PlayKnifeAttack(); }
            if (B("Bomba at")) { All(p => p.Throw()); player?.animDriver?.PlayThrow(); }
        }

        void StatePage()
        {
            if (B("Hasar al")) { All(p => p.Hit()); player?.animDriver?.PlayHit(); cameraRig?.AddShake(0.35f); }
            if (B("Öl")) { All(p => p.Die()); player?.motor?.SetMode(MoveMode.Dead); }
            if (B("Dirilt (test)")) { All(p => p.Revive()); player?.motor?.SetMode(MoveMode.Normal); }
            GUILayout.Label("Hava pozları (yan yana karakterlerde yerinde):", m_Label);
            if (B("Serbest düşüş pozu")) All(p => p.PreviewMode((int)MoveMode.Freefall));
            if (B("Paraşüt pozu")) All(p => p.PreviewMode((int)MoveMode.Parachute));
            if (B("Sürücü koltuğu pozu")) All(p => p.PreviewMode((int)MoveMode.Seated, 0));
            if (B("Yolcu koltuğu pozu")) All(p => p.PreviewMode((int)MoveMode.Seated, 1));
            if (B("Normal poza dön")) All(p => p.PreviewMode(-1));
            GUILayout.Label("Oyuncu ile gerçek atlayış (150 m yukarıdan; Boşluk = paraşüt aç):", m_Label);
            if (player != null && B("Oyuncuyu havaya ışınla + serbest düşüş"))
            {
                var m = player.motor;
                m.Teleport(m.transform.position + Vector3.up * 150f, m.transform.eulerAngles.y);
                m.SetMode(MoveMode.Freefall);
            }
            if (player != null && B("Paraşütü aç")) { if (player.motor.Mode == MoveMode.Freefall) player.motor.SetMode(MoveMode.Parachute); }
        }

        void CameraPage()
        {
            if (cameraRig == null) { GUILayout.Label("Kamera bulunamadı.", m_Label); return; }
            GUILayout.Label("Mod: " + (cameraRig.Mode == CameraMode.FPP ? "Birinci şahıs (FPP)" : "Üçüncü şahıs (TPP)") + "  •  V değiştir, X omuz, Q/E eğil, Alt serbest bakış", m_Label);
            if (B("FPP / TPP değiştir")) cameraRig.ToggleMode();
            if (B("Omuz değiştir")) cameraRig.SwapShoulder();
            GUILayout.Label($"Kamera mesafesi: {SCSettings.TppDistance:0.00}", m_Label);
            SCSettings.TppDistance = GUILayout.HorizontalSlider(SCSettings.TppDistance, 0.7f, 1.6f);
            GUILayout.Label($"Görüş açısı (yatay): {SCSettings.FieldOfView:0}°", m_Label);
            SCSettings.FieldOfView = GUILayout.HorizontalSlider(SCSettings.FieldOfView, 70f, 103f);
            GUILayout.Label($"Kamera hassasiyeti: {SCSettings.CameraSensitivity:0.00}", m_Label);
            SCSettings.CameraSensitivity = GUILayout.HorizontalSlider(SCSettings.CameraSensitivity, 0.1f, 3f);
            if (B("Sarsıntı testi")) cameraRig.AddShake(0.6f);
        }

        void DogPage()
        {
            if (dog == null) { GUILayout.Label("Köpek bulunamadı.", m_Label); return; }
            GUILayout.Label("Durum: " + dog.State + $"  •  hız {dog.Speed:0.0} m/sn", m_Label);
            if (B("Otur")) dog.SitCommand();
            if (B("Havla")) dog.Bark();
            if (B("Tehlike bildir (önde)") && player != null) dog.Alert(player.transform.position + player.transform.forward * 12f);
            if (B("Takip et")) dog.SetOwner(player != null ? player.transform : null);
        }
    }
}
