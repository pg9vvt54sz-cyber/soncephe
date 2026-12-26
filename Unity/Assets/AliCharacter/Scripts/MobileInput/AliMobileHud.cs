using UnityEngine;

namespace AliCharacter
{
    /// <summary>Hangi düğmenin ne zaman görüneceği ve göstergeler. Metin yalnız değer değişince yazılır (çöp üretmez).</summary>
    public class AliMobileHud : MonoBehaviour
    {
        public AliCharacterController ali; public AliTouchButton[] buttons = new AliTouchButton[0]; public UnityEngine.UI.Text ammo, hint, state, life; public UnityEngine.UI.Image hpFill, oxygenFill, progressFill; public RectTransform crosshair, crossL, crossR, crossU, crossD; public GameObject scopeFull, dotReticle, holoReticle, oxygenBar, progressBar, respawnButton; public UnityEngine.UI.Image hitMark; public Transform respawnPoint;
        public bool ShowAll { get; set; } AliContext m_C; int m_Mag = -1, m_Res = -1, m_Slot = -9; string m_Hint; float m_Hit; bool m_Dirty = true; readonly string[] m_States = System.Enum.GetNames(typeof(AliState));

        void Start() { m_C = ali.Context; m_C.Weapons.Changed += () => m_Dirty = true; m_C.Weapons.Hit += _ => m_Hit = 0.18f; ali.StateChanged += s => { if (state != null) state.text = m_States[(int)s]; }; }
        public void Respawn() { if (respawnPoint != null) m_C.Health.Respawn(respawnPoint.position, respawnPoint.eulerAngles.y); }

        public bool Visible(AliButton b)
        {
            var c = m_C; ref AliSnapshot s = ref c.S; bool ground = s.Mode == MoveMode.Ground, foot = ground || s.Mode == MoveMode.Air, passenger = s.Mode == MoveMode.Vehicle && !s.Driver, hands = s.Able && (foot || passenger), gun = hands && s.Gun;
            switch (b)
            {
                case AliButton.Sprint: case AliButton.AutoRun: return s.Able && (foot || s.Mode == MoveMode.Swim || s.Mode == MoveMode.Dive || s.Mode == MoveMode.Ladder);
                case AliButton.FireRight: case AliButton.FireLeft: return hands && (s.Gun || s.Weapon == WeaponClass.Melee);
                case AliButton.Aim: case AliButton.Scope: case AliButton.Reload: return gun;
                case AliButton.Crouch: case AliButton.Prone: return s.Able && (ground || b == AliButton.Crouch && s.Mode == MoveMode.Ladder); case AliButton.Jump: return s.Able && (foot || s.Mode == MoveMode.Ladder || s.Mode == MoveMode.Parkour || (s.Mode == MoveMode.Vehicle && s.Driver));
                case AliButton.Climb: return s.Able && (c.Parkour.Preview != ParkourKind.None || c.Ladder.Near != null) && s.Mode != MoveMode.Parkour && s.Mode != MoveMode.Ladder; case AliButton.LeanLeft: case AliButton.LeanRight: return s.Able && ground && s.Stance != Stance.Prone;
                case AliButton.SwitchWeapon: case AliButton.Holster: return hands; case AliButton.PickUp: return c.Interactor.Pickup != null; case AliButton.Vehicle: return s.Mode == MoveMode.Vehicle || c.Interactor.NearVehicle != null; case AliButton.ChangeSeat: return s.Mode == MoveMode.Vehicle;
                case AliButton.Dive: return s.Able && (s.Mode == MoveMode.Dive || (s.Mode == MoveMode.Swim && c.T.water.CanDive(c.Swim.WaterDepth))); case AliButton.Surface: return s.Able && s.Mode == MoveMode.Dive; case AliButton.Parachute: return s.Mode == MoveMode.Plane || c.Parachute.CanOpen;
                case AliButton.FreeLook: return s.Alive; case AliButton.Heal: return hands && c.Weapons.medkits > 0; case AliButton.Throw: return s.Able && foot && c.Weapons.grenades > 0 && s.Stance != Stance.Prone; case AliButton.Melee: return s.Able && ground && s.Stance != Stance.Prone && c.Weapons.Slots[AliWeaponController.Melee] != null; case AliButton.Revive: return c.Interactor.Patient != null && !s.Reviving; case AliButton.ShoulderSwap: return s.Able && ground;
            }
            return true;
        }

        void LateUpdate()
        {
            if (m_C == null) return; var c = m_C; foreach (var b in buttons) { bool on = ShowAll || Visible(b.button); if (b.gameObject.activeSelf != on) b.gameObject.SetActive(on); }
            var w = c.Weapons.Current; bool gun = w != null && w.definition.weaponClass != WeaponClass.Melee; int mag = gun ? w.Ammo.mag : -1, res = gun ? w.Ammo.reserve : -1; if (m_Dirty || mag != m_Mag || res != m_Res || m_Slot != c.Weapons.Index) { m_Dirty = false; m_Mag = mag; m_Res = res; m_Slot = c.Weapons.Index; ammo.text = w == null ? "Silahsız" : gun ? w.definition.displayName + "  " + mag + " / " + res + "  " + AliScope.Label(w.Scope) : w.definition.displayName; }
            var h = c.Health.Logic; bool down = c.S.Life == LifeState.Knocked; hpFill.fillAmount = down ? h.knockHp / h.knockMax : h.hp / h.max; hpFill.color = down ? new Color(0.9f, 0.25f, 0.2f) : c.S.Life == LifeState.Injured ? new Color(1f, 0.7f, 0.25f) : Color.white; bool o2 = c.S.Mode == MoveMode.Dive || c.T.oxygen.Ratio < 0.99f; if (oxygenBar.activeSelf != o2) oxygenBar.SetActive(o2); if (o2) oxygenFill.fillAmount = c.T.oxygen.Ratio;
            float p = c.S.Reviving ? c.Interactor.ReviveProgress : c.S.Reloading || c.S.Action == UpperAction.Heal ? c.Weapons.ActionProgress : 0f; bool pb = p > 0f; if (progressBar.activeSelf != pb) progressBar.SetActive(pb); if (pb) progressFill.fillAmount = p;
            string t = c.Interactor.Pickup != null ? c.Interactor.Pickup.Label : down ? "Yaralısın: yardım noktasına sürün" : !c.S.Alive ? "Öldün" : ""; if (!ReferenceEquals(t, m_Hint) && t != m_Hint) { m_Hint = t; hint.text = t; } if (respawnButton.activeSelf == c.S.Alive) respawnButton.SetActive(!c.S.Alive);
            bool scoped = c.Camera != null && c.Camera.Scoped && w != null, full = scoped && AliScope.FullScreen(w.Scope), dot = scoped && w.Scope == AliScopeType.RedDot, holo = scoped && w.Scope == AliScopeType.Holo, cross = gun && !scoped && c.S.Gun; Show(scopeFull, full); Show(dotReticle, dot); Show(holoReticle, holo); Show(crosshair.gameObject, cross);
            if (cross) { float r = 10f + c.Weapons.CurrentSpread * 9f; crossL.anchoredPosition = new Vector2(-r, 0f); crossR.anchoredPosition = new Vector2(r, 0f); crossU.anchoredPosition = new Vector2(0f, r); crossD.anchoredPosition = new Vector2(0f, -r); } m_Hit -= Time.deltaTime; if (hitMark.enabled != m_Hit > 0f) hitMark.enabled = m_Hit > 0f;
        }
        static void Show(GameObject g, bool on) { if (g != null && g.activeSelf != on) g.SetActive(on); }
    }
}
