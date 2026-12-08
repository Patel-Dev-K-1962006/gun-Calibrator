using UnityEngine;
using UnityEngine.Rendering;

namespace FiringRange
{
    /// <summary>Sets the white-room look: flat ambient light, white fog that swallows the far end, white background.</summary>
    public class RoomAtmosphere : MonoBehaviour
    {
        public Color roomWhite = new Color(0.94f, 0.94f, 0.95f);
        public Color ambient = new Color(0.76f, 0.76f, 0.78f);
        public float fogStart = 50f;
        public float fogEnd = 170f;
        public float shadowDistance = 110f;

        void OnEnable() { Apply(); }

        void Start()
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = roomWhite;
            }
        }

        public void Apply()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = roomWhite;
            RenderSettings.fogStartDistance = fogStart;
            RenderSettings.fogEndDistance = fogEnd;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = ambient;
            QualitySettings.shadowDistance = shadowDistance;
        }
    }
}
