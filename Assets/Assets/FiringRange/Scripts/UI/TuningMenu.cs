using UnityEngine;

namespace FiringRange
{
    /// <summary>The Tab weapon tuning panel: six sliders, a hint line, an overall power bar, Reset and Close.</summary>
    public class TuningMenu : MonoBehaviour
    {
        [Header("References (auto-found if empty)")]
        [SerializeField] WeaponStats stats;

        bool closeRequested;

        void Awake()
        {
            if (stats == null) stats = SceneUtil.Find<WeaponStats>();
        }

        void Update()
        {
            if (GameInput.Tab() || closeRequested)
            {
                closeRequested = false;
                GameState.SetMenuOpen(!GameState.MenuOpen);
            }
        }

        void OnGUI()
        {
            if (!GameState.MenuOpen || stats == null) return;

            float W, H;
            UiDraw.Begin(out W, out H);
            float cx = W * 0.5f;
            float cy = H * 0.5f;

            UiDraw.Box(0f, 0f, W, H, new Color(0f, 0f, 0f, 0.16f));

            float pw = 480f;
            float ph = 530f;
            Rect p = new Rect(cx - pw / 2f, cy - ph / 2f, pw, ph);
            UiDraw.Box(p.x - 1f, p.y - 1f, pw + 2f, ph + 2f, new Color(0f, 0f, 0f, 0.12f));
            UiDraw.Box(p.x, p.y, pw, ph, new Color(0.985f, 0.985f, 0.985f, 1f));

            float lx = p.x + 32f;
            float rw = pw - 64f;
            UiDraw.Text(new Rect(lx, p.y + 26f, 200f, 16f), "WEAPON", 11, TextAnchor.MiddleLeft, UiDraw.Mute, true);
            UiDraw.Text(new Rect(lx, p.y + 42f, 300f, 36f), "Tuning", 28, TextAnchor.MiddleLeft, UiDraw.Ink, true);

            float y = p.y + 100f;
            for (int i = 0; i < WeaponStatsConfig.Count; i++)
            {
                StatType stat = (StatType)i;
                UiDraw.Text(new Rect(lx, y, 200f, 20f), WeaponStats.DisplayName(stat), 14, TextAnchor.MiddleLeft, UiDraw.Ink);
                UiDraw.Text(new Rect(lx + rw - 140f, y, 140f, 20f), stats.FormatValue(stat), 14, TextAnchor.MiddleRight, UiDraw.Ink, true);

                float current = stats.Get(stat);
                float next = UiDraw.Slider(new Rect(lx, y + 30f, rw, 4f), current);
                if (!Mathf.Approximately(next, current)) stats.Set(stat, next);
                y += 50f;
            }

            UiDraw.Text(new Rect(lx, p.y + 404f, rw, 34f), stats.ReactionHint(), 13, TextAnchor.UpperLeft, UiDraw.Mute, false, true);

            float power = stats.OverallPower;
            UiDraw.Text(new Rect(lx, p.y + 440f, 200f, 16f), "OVERALL", 11, TextAnchor.MiddleLeft, UiDraw.Mute, true);
            UiDraw.Text(new Rect(lx + rw - 100f, p.y + 440f, 100f, 16f), (power * 100f).ToString("0") + "%", 11, TextAnchor.MiddleRight, UiDraw.Mute, true);
            UiDraw.Box(lx, p.y + 462f, rw, 3f, new Color(0f, 0f, 0f, 0.10f));
            UiDraw.Box(lx, p.y + 462f, rw * power, 3f, UiDraw.Ink);

            float by = p.y + 480f;
            if (UiDraw.Button(new Rect(lx, by, 120f, 34f), "Reset", false))
                stats.ResetToDefaults();
            if (UiDraw.Button(new Rect(lx + rw - 130f, by, 130f, 34f), "Close  (Tab)", true))
                closeRequested = true;   // handled in Update so the layout never changes mid-GUI-event

            UiDraw.End();
        }
    }
}
