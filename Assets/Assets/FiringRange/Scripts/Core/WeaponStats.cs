using UnityEngine;

namespace FiringRange
{
    /// <summary>
    /// Runtime weapon stats. Every stat is stored 0..1. Moving one stat moves the others
    /// according to the coupling matrix in <see cref="WeaponStatsConfig"/>.
    /// </summary>
    public class WeaponStats : MonoBehaviour
    {
        [SerializeField] WeaponStatsConfig config;

        readonly float[] values = new float[WeaponStatsConfig.Count];

        public event System.Action Changed;

        public bool HasMoved { get; private set; }
        public StatType LastMoved { get; private set; }
        public float LastDirection { get; private set; }

        public WeaponStatsConfig Config { get { return config; } }

        void Awake()
        {
            if (config == null) config = ScriptableObject.CreateInstance<WeaponStatsConfig>();
            LastDirection = 1f;
            ResetToDefaults();
        }

        // ---- reading ----
        public float Get(StatType stat) { return values[(int)stat]; }

        public float Damage { get { return config.damage.Evaluate(values[(int)StatType.Damage]); } }
        public float RoundsPerMinute { get { return config.roundsPerMinute.Evaluate(values[(int)StatType.FireRate]); } }
        public int MagazineSize { get { return Mathf.RoundToInt(config.magazine.Evaluate(values[(int)StatType.Magazine])); } }
        public float AdsTime { get { return config.adsTime.Evaluate(values[(int)StatType.AdsSpeed]); } }
        public float RecoilMultiplier { get { return config.recoilMultiplier.Evaluate(values[(int)StatType.Control]); } }
        public float ZoomFactor { get { return config.zoom.Evaluate(values[(int)StatType.Zoom]); } }

        public float OverallPower
        {
            get
            {
                float sum = 0f;
                for (int i = 0; i < values.Length; i++) sum += values[i];
                return sum / values.Length;
            }
        }

        // ---- writing ----
        public void Set(StatType stat, float value)
        {
            int i = (int)stat;
            value = Mathf.Clamp01(value);
            float delta = value - values[i];
            if (Mathf.Approximately(delta, 0f)) return;

            values[i] = value;
            for (int j = 0; j < values.Length; j++)
            {
                if (j == i) continue;
                values[j] = Mathf.Clamp01(values[j] + delta * config.GetCoupling(i, j));
            }

            HasMoved = true;
            LastMoved = stat;
            LastDirection = Mathf.Sign(delta);
            if (Changed != null) Changed();
        }

        public void ResetToDefaults()
        {
            for (int i = 0; i < values.Length; i++) values[i] = config.GetDefault(i);
            HasMoved = false;
            if (Changed != null) Changed();
        }

        // ---- text helpers for the UI ----
        public static string DisplayName(StatType stat)
        {
            switch (stat)
            {
                case StatType.Damage: return "Damage";
                case StatType.FireRate: return "Fire Rate";
                case StatType.Magazine: return "Magazine";
                case StatType.AdsSpeed: return "ADS Speed";
                case StatType.Control: return "Control";
                default: return "Zoom";
            }
        }

        public string FormatValue(StatType stat)
        {
            switch (stat)
            {
                case StatType.Damage: return Damage.ToString("0") + " dmg";
                case StatType.FireRate: return RoundsPerMinute.ToString("0") + " RPM";
                case StatType.Magazine: return MagazineSize + " rounds";
                case StatType.AdsSpeed: return AdsTime.ToString("0.00") + " s";
                case StatType.Control: return (Get(StatType.Control) * 100f).ToString("0") + "%";
                default: return ZoomFactor.ToString("0.0") + "x";
            }
        }

        /// <summary>One line describing which stats reacted to the last slider move.</summary>
        public string ReactionHint()
        {
            if (!HasMoved) return "Move a slider - the other stats will react.";

            string raised = "";
            string lowered = "";
            int i = (int)LastMoved;
            for (int j = 0; j < values.Length; j++)
            {
                if (j == i) continue;
                float c = config.GetCoupling(i, j) * LastDirection;
                string name = DisplayName((StatType)j);
                if (c > 0.01f) raised += (raised.Length > 0 ? ", " : "") + name;
                else if (c < -0.01f) lowered += (lowered.Length > 0 ? ", " : "") + name;
            }

            string hint = DisplayName(LastMoved) + (LastDirection > 0f ? " raised" : " lowered");
            if (lowered.Length > 0) hint += "  -  " + lowered + " lowered";
            if (raised.Length > 0) hint += "  -  " + raised + " raised";
            return hint;
        }
    }
}
