using UnityEngine;

namespace FiringRange
{
    /// <summary>On-screen HUD: crosshair, hit marker, ammo, reload bar, hit feedback and score.</summary>
    public class HudView : MonoBehaviour
    {
        [Header("References (auto-found if empty)")]
        [SerializeField] WeaponController weapon;
        [SerializeField] RangeManager range;
        [SerializeField] ScopeOverlay scope;

        float hitTimer;
        bool hitWasBullseye;
        float messageTimer;
        string message = "";

        void Awake()
        {
            if (weapon == null) weapon = SceneUtil.Find<WeaponController>();
            if (range == null) range = SceneUtil.Find<RangeManager>();
            if (scope == null) scope = GetComponent<ScopeOverlay>();
        }

        void OnEnable() { if (weapon != null) weapon.Hit += OnHit; }
        void OnDisable() { if (weapon != null) weapon.Hit -= OnHit; }

        void OnHit(HitResult r)
        {
            hitTimer = 0.15f;
            hitWasBullseye = r.bullseye;
            message = "Target " + r.target.Index + "   " + r.distance.ToString("0") + " m   "
                    + r.damage.ToString("0") + " dmg" + (r.bullseye ? "   bullseye x2" : "");
            messageTimer = 2.2f;
        }

        void Update()
        {
            if (hitTimer > 0f) hitTimer -= Time.deltaTime;
            if (messageTimer > 0f) messageTimer -= Time.deltaTime;
        }

        void OnGUI()
        {
            if (weapon == null || GameState.MenuOpen) return;

            float W, H;
            UiDraw.Begin(out W, out H);
            float cx = W * 0.5f;
            float cy = H * 0.5f;

            float blend = weapon.AdsBlend;
            float scopeA = scope != null ? scope.Alpha(blend) : 0f;
            Color ink = Color.Lerp(UiDraw.Ink, new Color(0.92f, 0.92f, 0.92f), scopeA);
            Color mute = Color.Lerp(UiDraw.Mute, new Color(0.62f, 0.62f, 0.62f), scopeA);

            if (scope != null) scope.Draw(W, H, scopeA);

            // crosshair (hip only)
            if (scopeA < 0.99f)
            {
                float a = 1f - scopeA;
                float gap = Mathf.Lerp(9f, 3f, blend);
                Color cc = new Color(UiDraw.Ink.r, UiDraw.Ink.g, UiDraw.Ink.b, 0.85f * a);
                UiDraw.Box(cx - gap - 7f, cy - 0.5f, 7f, 1f, cc);
                UiDraw.Box(cx + gap, cy - 0.5f, 7f, 1f, cc);
                UiDraw.Box(cx - 0.5f, cy - gap - 7f, 1f, 7f, cc);
                UiDraw.Box(cx - 0.5f, cy + gap, 1f, 7f, cc);
            }

            // hit marker
            if (hitTimer > 0f)
            {
                Color hc = hitWasBullseye ? UiDraw.Accent : ink;
                UiDraw.Box(cx - 13f, cy - 13f, 4f, 4f, hc);
                UiDraw.Box(cx + 9f, cy - 13f, 4f, 4f, hc);
                UiDraw.Box(cx - 13f, cy + 9f, 4f, 4f, hc);
                UiDraw.Box(cx + 9f, cy + 9f, 4f, 4f, hc);
            }

            // ammo
            UiDraw.Text(new Rect(W - 260f, H - 86f, 160f, 56f), weapon.Ammo.ToString(), 44,
                        TextAnchor.MiddleRight, weapon.Ammo == 0 ? UiDraw.Accent : ink, true);
            UiDraw.Text(new Rect(W - 96f, H - 70f, 70f, 30f), "/ " + weapon.MagazineSize, 18, TextAnchor.MiddleLeft, mute);

            if (weapon.Reloading)
            {
                float p = weapon.ReloadProgress;
                UiDraw.Box(cx - 45f, cy + 54f, 90f, 2f, new Color(ink.r, ink.g, ink.b, 0.2f));
                UiDraw.Box(cx - 45f, cy + 54f, 90f * p, 2f, ink);
            }
            else if (weapon.Ammo == 0)
            {
                UiDraw.Text(new Rect(cx - 100f, cy + 44f, 200f, 24f), "Press R to reload", 13, TextAnchor.MiddleCenter, mute);
            }

            // feedback and score
            if (messageTimer > 0f)
            {
                float a = Mathf.Clamp01(messageTimer / 0.5f);
                UiDraw.Text(new Rect(cx - 250f, 34f, 500f, 24f), message, 14, TextAnchor.MiddleCenter,
                            new Color(ink.r, ink.g, ink.b, a));
            }
            int downed = range != null ? range.Downed : 0;
            UiDraw.Text(new Rect(24f, 22f, 200f, 20f), "DOWNED   " + downed, 12, TextAnchor.MiddleLeft, mute, true);
            UiDraw.Text(new Rect(24f, H - 38f, 700f, 20f),
                        "LMB  fire        RMB  scope        R  reload        TAB  tune", 12, TextAnchor.MiddleLeft, mute);

            UiDraw.End();
        }
    }
}
