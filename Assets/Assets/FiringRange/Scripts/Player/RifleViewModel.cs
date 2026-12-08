using UnityEngine;

namespace FiringRange
{
    /// <summary>
    /// Moves the rifle model between hip and scoped poses, adds kick and the reload dip,
    /// and hides the model once the scope picture takes over.
    /// </summary>
    public class RifleViewModel : MonoBehaviour
    {
        [Header("References (auto-found if empty)")]
        [SerializeField] WeaponController weapon;
        [Tooltip("The rifle model. Hidden when fully scoped.")]
        [SerializeField] GameObject model;
        [SerializeField] GameObject muzzleFlash;

        [Header("Poses (camera space)")]
        public Vector3 hipPosition = new Vector3(0.2f, -0.2f, 0.35f);
        [Tooltip("Tweak so the scope axis sits at screen centre. Matters most if you swap in your own model.")]
        public Vector3 adsPosition = new Vector3(0f, -0.085f, 0.12f);
        [Range(0.5f, 1f)] public float hideAtAds = 0.85f;
        public float flashSeconds = 0.04f;

        float kick;
        float flashTimer;

        void Awake()
        {
            if (weapon == null) weapon = GetComponentInParent<WeaponController>();
        }

        public void Kick(float amount) { kick = Mathf.Min(kick + amount, 0.12f); }
        public void Flash() { flashTimer = flashSeconds; }

        void Update()
        {
            float dt = Time.deltaTime;
            float blend = weapon.AdsBlend;
            float dip = weapon.Reloading ? Mathf.Sin(weapon.ReloadProgress * Mathf.PI) : 0f;

            kick = Mathf.Lerp(kick, 0f, dt * 14f);

            Vector3 p = Vector3.Lerp(hipPosition, adsPosition, blend);
            p += new Vector3(0f, -0.25f * dip, -kick);
            transform.localPosition = p;
            transform.localRotation = Quaternion.Euler(dip * 35f - kick * 60f, 0f, dip * -15f);

            if (model != null) model.SetActive(blend < hideAtAds);

            if (flashTimer > 0f) flashTimer -= dt;
            if (muzzleFlash != null) muzzleFlash.SetActive(flashTimer > 0f);
        }
    }
}
