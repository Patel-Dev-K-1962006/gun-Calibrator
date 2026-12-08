using UnityEngine;

namespace FiringRange
{
    /// <summary>What a hit did. Sent to the HUD and the range manager.</summary>
    public struct HitResult
    {
        public RangeTarget target;
        public float distance;
        public float damage;
        public bool bullseye;
        public bool downed;
    }

    /// <summary>
    /// A single target: health, bullseye detection, hit flash, falling over and resetting.
    /// The prefab root sits at floor level so rotating it tips the whole stand backwards.
    /// </summary>
    public class RangeTarget : MonoBehaviour
    {
        [Header("Parts")]
        [Tooltip("Scaled to the board size by Setup().")]
        [SerializeField] Transform plate;
        [SerializeField] Collider hitCollider;
        [SerializeField] Renderer faceRenderer;

        [Header("Behaviour")]
        public float maxHealth = 100f;
        public float resetDelay = 2.5f;
        [Tooltip("Bullseye radius as a fraction of the board's half-width.")]
        [Range(0.05f, 0.5f)] public float bullseyeRadius = 0.12f;
        public Color flashTint = new Color(1f, 0.62f, 0.4f);

        public int Index { get; private set; }
        public float Distance { get; private set; }
        public float Size { get; private set; }
        public bool IsDown { get; private set; }

        float health;
        float flashTimer;
        float downTimer;
        float fall;
        Material faceMaterial;

        void Awake()
        {
            health = maxHealth;
            Size = 1f;
            if (faceRenderer != null) faceMaterial = faceRenderer.material;   // own instance for the flash
        }

        public void Setup(int index, float distance, float size)
        {
            Index = index;
            Distance = distance;
            Size = size;
            if (plate != null) plate.localScale = new Vector3(size, size, 1f);
        }

        /// <summary>Returns false if the target is down or the ray hit something else.</summary>
        public bool TryHit(RaycastHit hit, float baseDamage, out HitResult result)
        {
            result = default(HitResult);
            if (IsDown || hit.collider != hitCollider) return false;

            Vector3 centre = hitCollider.bounds.center;
            float lateral = Vector2.Distance(new Vector2(hit.point.x, hit.point.y), new Vector2(centre.x, centre.y));
            bool bullseye = lateral < Size * 0.5f * bullseyeRadius;
            float damage = baseDamage * (bullseye ? 2f : 1f);

            health -= damage;
            flashTimer = 0.09f;

            bool downed = health <= 0f;
            if (downed)
            {
                IsDown = true;
                downTimer = resetDelay;
                hitCollider.enabled = false;
            }

            result.target = this;
            result.distance = hit.distance;
            result.damage = damage;
            result.bullseye = bullseye;
            result.downed = downed;
            return true;
        }

        void Update()
        {
            float dt = Time.deltaTime;

            if (flashTimer > 0f)
            {
                flashTimer -= dt;
                if (faceMaterial != null) faceMaterial.color = flashTimer > 0f ? flashTint : Color.white;
            }

            if (IsDown)
            {
                fall = Mathf.MoveTowards(fall, 1f, dt * 4f);
                downTimer -= dt;
                if (downTimer <= 0f)
                {
                    IsDown = false;
                    health = maxHealth;
                    hitCollider.enabled = true;
                }
            }
            else
            {
                fall = Mathf.MoveTowards(fall, 0f, dt * 3f);
            }

            transform.localRotation = Quaternion.Euler(Mathf.SmoothStep(0f, 80f, fall), 0f, 0f);
        }
    }
}
