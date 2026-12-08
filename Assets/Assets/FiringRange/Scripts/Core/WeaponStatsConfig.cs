using System;
using UnityEngine;

namespace FiringRange
{
    /// <summary>A real-world value range that a 0..1 slider is mapped onto.</summary>
    [Serializable]
    public struct ValueRange
    {
        public float atZero;
        public float atOne;

        public ValueRange(float zero, float one)
        {
            atZero = zero;
            atOne = one;
        }

        public float Evaluate(float t)
        {
            return Mathf.Lerp(atZero, atOne, t);
        }
    }

    /// <summary>
    /// All balance data for the weapon: value ranges, starting sliders and the coupling matrix.
    /// Edit the asset in the Inspector to rebalance the weapon without touching code.
    /// </summary>
    [CreateAssetMenu(fileName = "WeaponStatsConfig", menuName = "Firing Range/Weapon Stats Config")]
    public class WeaponStatsConfig : ScriptableObject
    {
        public const int Count = 6;

        [Header("Real value at slider 0 and at slider 1")]
        public ValueRange damage = new ValueRange(15f, 90f);
        public ValueRange roundsPerMinute = new ValueRange(120f, 900f);
        public ValueRange magazine = new ValueRange(8f, 60f);
        public ValueRange adsTime = new ValueRange(0.55f, 0.10f);
        public ValueRange recoilMultiplier = new ValueRange(1.6f, 0.25f);
        public ValueRange zoom = new ValueRange(1.5f, 6f);

        [Header("Starting slider values (0..1), in StatType order")]
        public float[] defaults = { 0.5f, 0.5f, 0.5f, 0.5f, 0.5f, 0.5f };

        [Header("Coupling matrix, row-major (36 values). Row = stat the player moves, column = stat that reacts.")]
        [Tooltip("Order: Damage, Fire Rate, Magazine, ADS Speed, Control, Zoom. Negative = trade-off.")]
        public float[] coupling =
        {
            //  DMG    ROF    MAG    ADS    CTL    ZOOM
             0.0f, -0.5f, -0.3f,  0.0f, -0.4f,  0.0f,   // Damage
            -0.4f,  0.0f,  0.0f,  0.0f, -0.6f,  0.0f,   // Fire Rate
             0.0f,  0.0f,  0.0f, -0.5f, -0.2f,  0.0f,   // Magazine
            -0.2f,  0.0f, -0.4f,  0.0f, -0.2f, -0.4f,   // ADS Speed
            -0.3f, -0.4f,  0.0f, -0.3f,  0.0f,  0.0f,   // Control
             0.0f,  0.0f,  0.0f, -0.6f, -0.3f,  0.0f    // Zoom
        };

        public float GetCoupling(int moved, int reacting)
        {
            return coupling[moved * Count + reacting];
        }

        public float GetDefault(int index)
        {
            return defaults[index];
        }

        void OnValidate()
        {
            if (defaults == null || defaults.Length != Count) Array.Resize(ref defaults, Count);
            if (coupling == null || coupling.Length != Count * Count) Array.Resize(ref coupling, Count * Count);
        }
    }
}
