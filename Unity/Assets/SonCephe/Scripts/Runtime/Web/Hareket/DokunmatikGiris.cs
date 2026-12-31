using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Dokunus = UnityEngine.InputSystem.EnhancedTouch.Touch;
using Evre = UnityEngine.InputSystem.TouchPhase;
#endif

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Ekrandaki parmakları DokunmaMotoru'na, klavye ve fareyi KontrolMantigi'na taşır. Düğmelerin yeri HudDuzeni'nden gelir: arayüz yalnız çizer (YerBul), dokunuşu burası çözer; bu yüzden bir düğmenin çizimi geç gelse de basış kaçmaz.
    /// Üstte bir pencere varsa (EventSystem'in ışınını yakalayan arayüz) dokunuş oyuna geçmez.
    /// </summary>
    public sealed class DokunmatikGiris
    {
        public readonly DokunmaMotoru motor; readonly KontrolAyari _ayar; readonly HashSet<string> _gizli = new HashSet<string> { "zmK", "bDur", "bUse", "bAct", "bChute", "pick", "aGor", "compass" }; readonly Func<string, bool> _gor; readonly Func<int, bool> _var;
        readonly List<int> _canli = new List<int>(10), _bitti = new List<int>(8); readonly List<RaycastResult> _isin = new List<RaycastResult>(8); PointerEventData _ped; EventSystem _pedS;
        /// <summary>Araç, uçak ve havan düğmeleri (Surus kolu): (x, y, ekran, güvenli alan) → düğme kimliği ya da null. HudDuzeni'nden önce sorulur.</summary>
        public Func<double, double, HudDuzeni.Kutu, HudDuzeni.Kutu, string> ekDugme;
        /// <summary>Kipin izin vermediği düğmeler (araçta zıpla, çömel…) hem çizilmez hem dokunulmaz; null: hepsi. cubukYok: joystik bu kipte yok.</summary>
        public Func<string, bool> izin; public bool cubukYok;
        /// <summary>Düzenleyici açık: parmaklar düğmeleri taşır.</summary>
        public bool Duzenleme { get; private set; } /// <summary>Düzenleyicide yaya yerine araç düğmeleri taşınıyor.</summary>
        public bool AracDuzenleme; HudDuzeni Dz => AracDuzenleme ? _ayar.aracDuzen : _ayar.duzen;
        int _edP = -1, _edP2 = -1; double _edX, _edY, _edL, _edS; Vector2 _p1, _p2;

        public DokunmatikGiris(DokunmaMotoru m, KontrolAyari a)
        {
            motor = m; _ayar = a; _gor = Gorunur; _var = id => _canli.Contains(id);
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            if (!EnhancedTouchSupport.enabled) EnhancedTouchSupport.Enable();
#endif
        }

        // ---- yerler (web'in CSS pikseli: 1/160 inç)
        /// <summary>Arayüzle aynı ölçek (ArayuzCizici.OlcekBul): çizilen düğme ile dokunulan yer hep üst üste.</summary>
        public static float Olcek => Arayuz.ArayuzCizici.OlcekBul(Screen.width, Screen.height, Screen.dpi);
        public static HudDuzeni.Kutu Ekran { get { float o = Olcek; return new HudDuzeni.Kutu(0, 0, Screen.width / o, Screen.height / o); } }
        public static HudDuzeni.Kutu Guvenli { get { float o = Olcek; var g = Screen.safeArea; return new HudDuzeni.Kutu(g.x / o, (Screen.height - g.yMax) / o, g.width / o, g.height / o); } }

        /// <summary>Arayüz çizimi için: ögenin ekran pikselinde ortası (y yukarı), boyu ve saydamlığı. false: çizilmez.</summary>
        public bool YerBul(string id, out Vector2 orta, out Vector2 boy, out float saydam)
        {
            float o = Olcek; var g = HudDuzeni.Oge(id); bool v = _ayar.duzen.YerBul(id, Ekran, Guvenli, out double x, out double y, out double s, out double a); orta = new Vector2((float)x * o, Screen.height - (float)y * o); boy = g == null ? Vector2.zero : new Vector2((float)(g.en * s), (float)(g.boy * s)) * o; saydam = (float)a * (v ? 1f : .3f); return Duzenleme || v && Gorunur(id);
        }
        /// <summary>Oyunun belirlediği görünürlük (yerdeki eşya, kaldır, paraşüt, araca bin, dürbün düğmesi…).</summary>
        public void Goster(string id, bool acik) { if (acik) _gizli.Remove(id); else _gizli.Add(id); }
        bool Gorunur(string id) => !_gizli.Contains(id) && (izin == null || izin(id)) && !(cubukYok && id == "joy");
        /// <summary>Joystik çizimi: tabanın ve topuzun ortası (ekran pikseli), yarıçap.</summary>
        public void Cubuk(out Vector2 taban, out Vector2 topuz, out float yaricap) { float o = Olcek; bool t = motor.CubukTutuk; double x = t ? motor.cx : motor.jx, y = t ? motor.cy : motor.jy, r = t ? motor.R : motor.jw * CubukMotoru.Yaricap; taban = new Vector2((float)x * o, Screen.height - (float)y * o); yaricap = (float)motor.jw * .5f * o; topuz = taban + new Vector2((float)(motor.TopuzX * r), -(float)(motor.TopuzY * r)) * o; }

        bool Engel(Vector2 p)
        {
            var s = EventSystem.current; if (s == null) return false; if (_ped == null || _pedS != s) { _ped = new PointerEventData(s); _pedS = s; } _ped.position = p; _isin.Clear(); s.RaycastAll(_ped, _isin); return _isin.Count > 0;
        }
        string Hedef(Vector2 p, double x, double y)
        {
            if (Engel(p)) return "#"; double w = motor.jw; if (motor.cubuk.kilit && Math.Abs(x - motor.jx) < w * .16 && Math.Abs(y - (motor.jy - w * .71)) < w * .16) return "kilit"; // simge dairenin üstünde (%32 boy, −%37)
            if (ekDugme != null) { string e = ekDugme(x, y, Ekran, Guvenli); if (e != null) return e; } return _ayar.duzen.Vur(x, y, Ekran, Guvenli, _gor);
        }

        /// <summary>Her karede bir kez, oyuncu mantığından önce.</summary>
        public void Kare()
        {
            _ayar.duzen.YerBul("joy", Ekran, Guvenli, out motor.jx, out motor.jy, out double s, out _); motor.jw = HudDuzeni.Oge("joy").en * s; if (cubukYok) motor.jx = -1e5;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            float o = Olcek; _canli.Clear(); var L = Dokunus.activeTouches;
            for (int i = 0; i < L.Count; i++) { var t = L[i]; if (t.phase != Evre.Ended && t.phase != Evre.Canceled) _canli.Add(t.touchId); }
            if (!Duzenleme) motor.Canli(_var);
            for (int i = 0; i < L.Count; i++)
            {
                var t = L[i]; int id = t.touchId; Vector2 p = t.screenPosition; double x = p.x / o, y = (Screen.height - p.y) / o, cap = Mathf.Max(t.radius.x, t.radius.y) / o; bool son = t.phase == Evre.Ended || t.phase == Evre.Canceled;
                if (Duzenleme) { Duzenle(id, p, x, y, t.phase == Evre.Began, son); continue; }
                if (t.phase == Evre.Began || son && !_bitti.Contains(id) && t.startTime >= Time.realtimeSinceStartupAsDouble - .1 && !_gorulen.Contains(id))
                {   // iki kare arasında basılıp kalkan parmak da işlenir
                    Vector2 b = t.startScreenPosition; _gorulen.Add(id); if (_gorulen.Count > 16) _gorulen.RemoveAt(0); motor.Basla(id, b.x / o, (Screen.height - b.y) / o, cap, Hedef(b, b.x / o, (Screen.height - b.y) / o)); if (p != b) motor.Tasi(id, x, y, cap);
                }
                else if (!son) motor.Tasi(id, x, y, cap);
                if (son) { motor.Bitir(id); if (!_bitti.Contains(id)) { _bitti.Add(id); if (_bitti.Count > 16) _bitti.RemoveAt(0); } }
            }
#endif
        }
        readonly List<int> _gorulen = new List<int>(18);

        // ---- düzenleyici: tek parmak taşır, ikinci parmak açılıp kapanarak boyutlandırır
        public void DuzenlemeAc() { motor.Hepsi(); Duzenleme = true; AracDuzenleme = false; _ayar.duzen.Ac(); _ayar.aracDuzen.Ac(); _edP = _edP2 = -1; }
        public void DuzenlemeKapat(bool kaydet) { if (!Duzenleme) return; Duzenleme = AracDuzenleme = false; if (kaydet) { _ayar.duzen.Kaydet(); _ayar.aracDuzen.Kaydet(); KontrolAyarlari.Kaydet(); } else { _ayar.duzen.Vazgec(); _ayar.aracDuzen.Vazgec(); } }
        void Duzenle(int id, Vector2 p, double x, double y, bool ilk, bool son)
        {
            var d = Dz; var E = Ekran; if (ilk)
            {
                if (_edP < 0) { if (Engel(p)) return; string h = d.Vur(x, y, E, Guvenli, null); if (h.Length == 0) return; d.secili = h; _edP = id; _p1 = p; d.YerBul(h, E, Guvenli, out double mx, out double my, out _edS, out _); _edX = mx - x; _edY = my - y; }
                else if (_edP2 < 0 && id != _edP) { _edP2 = id; _p2 = p; _edL = Math.Max(20, Vector2.Distance(_p1, _p2)); d.YerBul(d.secili, E, Guvenli, out _, out _, out _edS, out _); }
            }
            else if (id == _edP) { _p1 = p; if (_edP2 < 0) d.Tasi(d.secili, x + _edX, y + _edY, E.en, E.boy); else d.Boy(d.secili, _edS * Vector2.Distance(_p1, _p2) / _edL, E.en, E.boy); }
            else if (id == _edP2) { _p2 = p; d.Boy(d.secili, _edS * Vector2.Distance(_p1, _p2) / _edL, E.en, E.boy); }
            if (son) { if (id == _edP) _edP = _edP2 = -1; else if (id == _edP2) _edP2 = -1; }
        }
        /// <summary>Düzenleyici panelindeki kaydırıcılar.</summary>
        public void SeciliBoy(float s) { var E = Ekran; if (Dz.secili != null) Dz.Boy(Dz.secili, s, E.en, E.boy); }
        public void SeciliSaydam(float a) { var E = Ekran; if (Dz.secili != null) Dz.Saydam(Dz.secili, a, E.en, E.boy); }
        public bool SeciliGizle() { var E = Ekran; return Dz.secili != null && Dz.Gizle(Dz.secili, E.en, E.boy); }

        // ---- klavye ve fare (tuslar.js varsayılanları): bilgisayarda deneme ve editör için
        /// <summary>Dönen: hareket yönü (sağ, ileri) ve depar.</summary>
        public Vector2 Klavye(KontrolMantigi k, out bool depar)
        {
            depar = false; Vector2 v = Vector2.zero;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            var t = Keyboard.current; var f = Mouse.current;
            if (t != null)
            {
                v.x = (t.dKey.isPressed ? 1 : 0) - (t.aKey.isPressed ? 1 : 0); v.y = (t.wKey.isPressed ? 1 : 0) - (t.sKey.isPressed ? 1 : 0); depar = t.leftShiftKey.isPressed;
                Tus(t.spaceKey, "bJump"); Tus(t.cKey, "bCrouch"); Tus(t.zKey, "bProne"); Tus(t.nKey, "bKos"); Tus(t.vKey, "bCam"); Tus(t.rKey, "bReload"); Tus(t.kKey, "bKnife"); Tus(t.fKey, "bUse"); Tus(t.gKey, "sNade"); Tus(t.hKey, "sMed"); Tus(t.oKey, "bJest"); Tus(t.tabKey, "bBag"); Tus(t.mKey, "mm"); Tus(t.digit1Key, "s1"); Tus(t.digit2Key, "s2"); Tus(t.digit3Key, "s3"); Tus(t.digit6Key, "bElD");
                Egil(t.qKey, -1); Egil(t.eKey, 1); void Tus(UnityEngine.InputSystem.Controls.KeyControl a, string d) { if (a.wasPressedThisFrame) k.Dokun(d); } void Egil(UnityEngine.InputSystem.Controls.KeyControl a, int y) { if (a.wasPressedThisFrame) k.oyuncu.EgilBas(y, k.nisanIstek, k.b.silahElde); if (a.wasReleasedThisFrame) k.oyuncu.EgilBirak(y); }
            }
            if (f != null && Cursor.lockState == CursorLockMode.Locked)
            {
                if (f.leftButton.wasPressedThisFrame) k.AtesBas(); if (f.rightButton.wasPressedThisFrame) k.NisanTus(true); if (f.middleButton.wasPressedThisFrame) k.GozBas(); Vector2 d = f.delta.ReadValue(); if (d != Vector2.zero) k.Bak(d.x, -d.y, KontrolMantigi.Fare * _ayar.fareHiz, "fare");
            }
            if (f != null) { if (f.leftButton.wasReleasedThisFrame) k.AtesBirak(); if (f.rightButton.wasReleasedThisFrame) k.NisanTus(false); if (f.middleButton.wasReleasedThisFrame) k.GozBirak(); }
#endif
            return v;
        }
    }
}
