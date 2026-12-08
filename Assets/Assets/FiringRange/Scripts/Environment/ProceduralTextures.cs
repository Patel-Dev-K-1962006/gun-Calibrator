using UnityEngine;

namespace FiringRange
{
    /// <summary>Textures generated in code: floor grid, target face and scope overlay.</summary>
    public static class ProceduralTextures
    {
        static readonly Color Ink = new Color(0.10f, 0.10f, 0.11f);
        static readonly Color Accent = new Color(1.00f, 0.40f, 0.10f);

        public static Texture2D Grid(int size = 128)
        {
            Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, true);
            Color32[] px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    byte v = (x < 2 || y < 2) ? (byte)206 : (byte)236;
                    px[y * size + x] = new Color32(v, v, (byte)(v + 2), 255);
                }
            }
            t.SetPixels32(px);
            t.wrapMode = TextureWrapMode.Repeat;
            t.filterMode = FilterMode.Bilinear;
            t.anisoLevel = 8;
            t.Apply(true);
            return t;
        }

        public static Texture2D TargetFace(int size = 256)
        {
            Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, true);
            Color32[] px = new Color32[size * size];
            float[] rings = { 0.28f, 0.48f, 0.68f, 0.88f };
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f) / size * 2f - 1f;
                    float ny = (y + 0.5f) / size * 2f - 1f;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    Color c = new Color(0.96f, 0.96f, 0.94f);
                    for (int k = 0; k < rings.Length; k++)
                        if (Mathf.Abs(r - rings[k]) < 0.014f) c = Ink;
                    if (r < 0.12f) c = Accent;
                    if (Mathf.Max(Mathf.Abs(nx), Mathf.Abs(ny)) > 0.95f) c = Ink;
                    px[y * size + x] = c;
                }
            }
            t.SetPixels32(px);
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Bilinear;
            t.anisoLevel = 8;
            t.Apply(true);
            return t;
        }

        /// <summary>Black outside a lens circle, transparent inside, with a duplex reticle.</summary>
        public static Texture2D Scope(int size = 512)
        {
            Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color32[] px = new Color32[size * size];
            float half = size / 2f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x + 0.5f - half) / half;
                    float ny = (y + 0.5f - half) / half;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float a = Mathf.Clamp01((r - 0.94f) / 0.02f);

                    // heavy outer posts, fine centre lines, small ticks
                    float w = r < 0.35f ? 0.004f : 0.014f;
                    bool line = r < 0.94f &&
                        ((Mathf.Abs(ny) < w && Mathf.Abs(nx) > 0.025f) || (Mathf.Abs(nx) < w && Mathf.Abs(ny) > 0.025f));
                    for (int k = 1; k <= 3; k++)
                    {
                        float p = k * 0.1f;
                        if (Mathf.Abs(Mathf.Abs(nx) - p) < 0.004f && Mathf.Abs(ny) < 0.014f) line = true;
                        if (Mathf.Abs(Mathf.Abs(ny) - p) < 0.004f && Mathf.Abs(nx) < 0.014f) line = true;
                    }
                    if (r < 0.006f) line = true;

                    float alpha = Mathf.Max(a, line ? 0.92f : 0f);
                    px[y * size + x] = new Color32(8, 8, 9, (byte)(alpha * 255f));
                }
            }
            t.SetPixels32(px);
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Bilinear;
            t.Apply(false);
            return t;
        }
    }
}
