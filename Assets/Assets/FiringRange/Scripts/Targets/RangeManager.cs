using System.Collections.Generic;
using UnityEngine;

namespace FiringRange
{
    /// <summary>Spawns the targets from a prefab at the configured distances and counts how many are downed.</summary>
    public class RangeManager : MonoBehaviour
    {
        [SerializeField] RangeTarget targetPrefab;
        [SerializeField] WeaponController weapon;

        [Header("Layout")]
        public float[] distances = { 10f, 20f, 35f, 50f, 70f };
        public float[] lateralOffsets = { -2.5f, 2.0f, -1.0f, 1.5f, 0.0f };

        [Header("Board size = baseSize + distance * sizePerMetre")]
        public float baseSize = 0.5f;
        public float sizePerMetre = 0.012f;

        public int Downed { get; private set; }
        public IList<RangeTarget> Targets { get { return targets; } }

        readonly List<RangeTarget> targets = new List<RangeTarget>();

        void Awake()
        {
            if (weapon == null) weapon = SceneUtil.Find<WeaponController>();
        }

        void OnEnable() { if (weapon != null) weapon.Hit += OnHit; }
        void OnDisable() { if (weapon != null) weapon.Hit -= OnHit; }

        void Start()
        {
            if (targetPrefab == null)
            {
                Debug.LogWarning("RangeManager has no target prefab assigned.");
                return;
            }

            for (int i = 0; i < distances.Length; i++)
            {
                float d = distances[i];
                float x = i < lateralOffsets.Length ? lateralOffsets[i] : 0f;
                RangeTarget t = Instantiate(targetPrefab, new Vector3(x, 0f, d), Quaternion.identity, transform);
                t.name = "Target " + (i + 1);
                t.Setup(i + 1, d, baseSize + d * sizePerMetre);
                targets.Add(t);
            }
        }

        void OnHit(HitResult r)
        {
            if (r.downed) Downed++;
        }
    }
}
