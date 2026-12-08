using UnityEngine;

namespace FiringRange
{
    /// <summary>
    /// Mouse look for a player who cannot move, plus recoil recovery and the zoom field of view.
    /// Lives on the camera object.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class PlayerAim : MonoBehaviour
    {
        [Header("References (auto-found if empty)")]
        [SerializeField] WeaponStats stats;
        [SerializeField] WeaponController weapon;

        [Header("Look")]
        public float sensitivity = 0.08f;
        public float yawLimit = 45f;
        public float lookUpLimit = 25f;
        public float lookDownLimit = 15f;
        public float baseFov = 60f;
        public float maxRecoilPitch = 15f;

        Camera cam;
        float yaw;
        float pitch;
        float recoilPitch;
        float recoilYaw;

        public Camera Cam { get { return cam; } }

        void Awake()
        {
            cam = GetComponent<Camera>();
            cam.nearClipPlane = 0.01f;   // stops the rifle being clipped
            cam.farClipPlane = 300f;
            cam.fieldOfView = baseFov;

            if (stats == null) stats = GetComponentInParent<WeaponStats>();
            if (weapon == null) weapon = GetComponent<WeaponController>();
        }

        void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        /// <summary>Called by the weapon every shot.</summary>
        public void AddRecoil(float pitchKick, float yawKick)
        {
            recoilPitch = Mathf.Min(recoilPitch + pitchKick, maxRecoilPitch);
            recoilYaw += yawKick;
        }

        void Update()
        {
            float dt = Time.deltaTime;

            if (!GameState.MenuOpen)
            {
                Vector2 look = GameInput.Look();
                float sens = sensitivity * (cam.fieldOfView / baseFov);   // slower when zoomed
                yaw = Mathf.Clamp(yaw + look.x * sens, -yawLimit, yawLimit);
                pitch = Mathf.Clamp(pitch - look.y * sens, -lookUpLimit, lookDownLimit);
            }

            // better Control recovers faster
            float recover = 3f + (stats != null ? stats.Get(StatType.Control) : 0.5f) * 5f;
            recoilPitch = Mathf.Lerp(recoilPitch, 0f, dt * recover);
            recoilYaw = Mathf.Lerp(recoilYaw, 0f, dt * recover);

            transform.localRotation = Quaternion.Euler(pitch - recoilPitch, yaw + recoilYaw, 0f);

            float blend = weapon != null ? weapon.AdsBlend : 0f;
            float zoom = stats != null ? stats.ZoomFactor : 1f;
            cam.fieldOfView = Mathf.Lerp(baseFov, baseFov / zoom, blend);
        }
    }
}
