using UnityEngine;

namespace FiringRange
{
    /// <summary>Draws the circular scope picture with a duplex reticle when the player is aiming down sights.</summary>
    public class ScopeOverlay : MonoBehaviour
    {
        [SerializeField] int textureSize = 512;

        Texture2D tex;

        void Awake()
        {
            tex = ProceduralTextures.Scope(textureSize);
        }

        /// <summary>0 = no scope picture, 1 = fully scoped.</summary>
        public float Alpha(float adsBlend)
        {
            return Mathf.InverseLerp(0.5f, 0.8f, adsBlend);
        }

        /// <summary>Call from OnGUI after UiDraw.Begin().</summary>
        public void Draw(float width, float height, float alpha)
        {
            if (tex == null || alpha <= 0f) return;
            float cx = width * 0.5f;

            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.DrawTexture(new Rect(cx - height / 2f, 0f, height, height), tex);
            GUI.color = Color.white;

            Color bar = new Color(0.03f, 0.03f, 0.035f, alpha);
            UiDraw.Box(0f, 0f, cx - height / 2f, height, bar);
            UiDraw.Box(cx + height / 2f, 0f, width - (cx + height / 2f), height, bar);
        }

        void OnDestroy()
        {
            if (tex != null) Destroy(tex);
        }
    }
}
