using UnityEngine;

namespace FiringRange
{
    /// <summary>
    /// Firing, ammo, reload, aim-down-sights blend and hit detection.
    /// Reads every number from <see cref="WeaponStats"/>. Lives on the camera object.
    /// </summary>
    public class WeaponController : MonoBehaviour
    {
        [Header("References (auto-found if empty)")]
        [SerializeField] WeaponStats stats;
        [SerializeField] PlayerAim aim;
        [SerializeField] RifleViewModel viewModel;
        [SerializeField] GameObject bulletHolePrefab;

        [Header("Tuning")]
        public float maxRange = 300f;
        public float reloadTime = 1.6f;
        public float hipSpreadDegrees = 1.0f;
        public float adsSpreadDegrees = 0.05f;
        public LayerMask hitMask = ~0;

        public event System.Action<HitResult> Hit;
        public event System.Action Fired;

        public int Ammo { get; private set; }
        public bool Reloading { get; private set; }
        public float AdsBlend { get; private set; }
        public int MagazineSize { get { return stats.MagazineSize; } }

        public float ReloadProgress
        {
            get { return Reloading ? Mathf.Clamp01((Time.time - reloadStart) / reloadTime) : 0f; }
        }

        float reloadStart;
        float nextFire;

        void Awake()
        {
            if (aim == null) aim = GetComponent<PlayerAim>();
            if (stats == null) stats = GetComponentInParent<WeaponStats>();
            if (viewModel == null) viewModel = GetComponentInChildren<RifleViewModel>();
        }

        void OnEnable() { GameState.MenuToggled += OnMenuToggled; }
        void OnDisable() { GameState.MenuToggled -= OnMenuToggled; }

        void Start() { Ammo = MagazineSize; }

        // closing the tuning menu hands you a fresh magazine of the new size
        void OnMenuToggled(bool open)
        {
            if (open) return;
            Reloading = false;
            Ammo = MagazineSize;
        }

        void Update()
        {
            bool active = !GameState.MenuOpen;

            if (active)
            {
                if (Reloading && Time.time >= reloadStart + reloadTime)
                {
                    Reloading = false;
                    Ammo = MagazineSize;
                }

                bool fire = GameInput.Fire();
                if (!Reloading && Ammo < MagazineSize && (GameInput.Reload() || (Ammo <= 0 && fire)))
                {
                    Reloading = true;
                    reloadStart = Time.time;
                }

                if (!Reloading && Ammo > 0 && fire && Time.time >= nextFire)
                    Shoot();
            }

            bool wantAds = active && GameInput.Ads() && !Reloading;
            AdsBlend = Mathf.MoveTowards(AdsBlend, wantAds ? 1f : 0f, Time.deltaTime / stats.AdsTime);
        }

        void Shoot()
        {
            Ammo--;
            nextFire = Time.time + 60f / stats.RoundsPerMinute;

            // recoil: ADS tames it a little
            float m = stats.RecoilMultiplier * Mathf.Lerp(1f, 0.7f, AdsBlend);
            aim.AddRecoil(0.9f * m, UnityEngine.Random.Range(-0.35f, 0.35f) * m);
            if (viewModel != null)
            {
                viewModel.Kick(0.03f * m);
                viewModel.Flash();
            }
            if (Fired != null) Fired();

            // spread: wide on the hip, tiny when scoped, tightened by Control
            float spread = Mathf.Lerp(hipSpreadDegrees, adsSpreadDegrees, AdsBlend)
                         * Mathf.Lerp(1.4f, 0.6f, stats.Get(StatType.Control));
            Transform t = aim.transform;
            Vector3 dir = Quaternion.AngleAxis(UnityEngine.Random.Range(0f, 360f), t.forward)
                        * Quaternion.AngleAxis(UnityEngine.Random.Range(0f, spread), t.up) * t.forward;

            RaycastHit hit;
            if (!Physics.Raycast(t.position, dir, out hit, maxRange, hitMask, QueryTriggerInteraction.Ignore))
                return;

            Transform holeParent = null;
            RangeTarget target = hit.collider.GetComponentInParent<RangeTarget>();
            if (target != null)
            {
                HitResult result;
                if (target.TryHit(hit, stats.Damage, out result))
                {
                    holeParent = target.transform;
                    if (Hit != null) Hit(result);
                }
            }
            SpawnHole(hit, holeParent);
        }

        void SpawnHole(RaycastHit hit, Transform parent)
        {
            if (bulletHolePrefab == null) return;
            Vector3 pos = hit.point + hit.normal * 0.004f;
            Quaternion rot = Quaternion.FromToRotation(Vector3.up, hit.normal);
            GameObject hole = Instantiate(bulletHolePrefab, pos, rot);
            if (parent != null) hole.transform.SetParent(parent, true);
            Destroy(hole, 8f);
        }
    }
}
