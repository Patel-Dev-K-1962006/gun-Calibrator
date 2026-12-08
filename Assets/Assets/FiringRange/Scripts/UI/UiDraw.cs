using UnityEngine;

namespace FiringRange
{
    /// <summary>
    /// Small immediate-mode drawing helpers: flat boxes, text, a minimal slider and button.
    /// Everything is drawn in a virtual space at least 720 units tall, scaled to the screen.
    /// </summary>
    public static class UiDraw
    {
        public static readonly Color Ink = new Color(0.10f, 0.10f, 0.11f);
        public static readonly Color Mute = new Color(0.45f, 0.46f, 0.48f);
        public static readonly Color Accent = new Color(1.00f, 0.40f, 0.10f);

        static Texture2D white;
        static GUIStyle style;

        public static void Begin(out float width, out float height)
        {
            if (white == null)
            {
                white = new Texture2D(1, 1);
                white.SetPixel(0, 0, Color.white);
                white.Apply();
            }
            float k = Mathf.Max(1f, Screen.height / 720f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
            width = Screen.width / k;
            height = Screen.height / k;
        }

        public static void End()
        {
            GUI.matrix = Matrix4x4.identity;
            GUI.color = Color.white;
        }

        public static void Box(float x, float y, float w, float h, Color c)
        {
            if (w <= 0f || h <= 0f) return;
            GUI.color = c;
            GUI.DrawTexture(new Rect(x, y, w, h), white);
            GUI.color = Color.white;
        }

        public static void Outline(Rect r, Color c)
        {
            Box(r.x, r.y, r.width, 1f, c);
            Box(r.x, r.yMax - 1f, r.width, 1f, c);
            Box(r.x, r.y, 1f, r.height, c);
            Box(r.xMax - 1f, r.y, 1f, r.height, c);
        }

        public static void Text(Rect r, string s, int size, TextAnchor anchor, Color c, bool bold = false, bool wrap = false)
        {
            if (style == null) style = new GUIStyle(GUI.skin.label);
            style.fontSize = size;
            style.alignment = anchor;
            style.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            style.wordWrap = wrap;
            style.normal.textColor = c;
            GUI.Label(r, s, style);
        }

        /// <summary>Horizontal 0..1 slider. Returns the (possibly changed) value.</summary>
        public static float Slider(Rect r, float v)
        {
            int id = GUIUtility.GetControlID(FocusType.Passive);
            Event e = Event.current;
            Rect grab = new Rect(r.x - 6f, r.y - 10f, r.width + 12f, r.height + 20f);

            switch (e.GetTypeForControl(id))
            {
                case EventType.MouseDown:
                    if (grab.Contains(e.mousePosition))
                    {
                        GUIUtility.hotControl = id;
                        v = Mathf.Clamp01((e.mousePosition.x - r.x) / r.width);
                        e.Use();
                    }
                    break;
                case EventType.MouseDrag:
                    if (GUIUtility.hotControl == id)
                    {
                        v = Mathf.Clamp01((e.mousePosition.x - r.x) / r.width);
                        e.Use();
                    }
                    break;
                case EventType.MouseUp:
                    if (GUIUtility.hotControl == id)
                    {
                        GUIUtility.hotControl = 0;
                        e.Use();
                    }
                    break;
                case EventType.Repaint:
                    Box(r.x, r.y, r.width, r.height, new Color(0f, 0f, 0f, 0.10f));
                    Box(r.x, r.y, r.width * v, r.height, Ink);
                    Box(r.x + r.width * v - 1.5f, r.y + r.height / 2f - 9f, 3f, 18f, Accent);
                    break;
            }
            return v;
        }

        public static bool Button(Rect r, string label, bool filled)
        {
            bool hover = r.Contains(Event.current.mousePosition);
            if (filled)
            {
                Box(r.x, r.y, r.width, r.height, hover ? new Color(0.26f, 0.26f, 0.28f) : Ink);
                Text(r, label, 13, TextAnchor.MiddleCenter, Color.white, true);
            }
            else
            {
                if (hover) Box(r.x, r.y, r.width, r.height, new Color(0f, 0f, 0f, 0.05f));
                Outline(r, new Color(0.1f, 0.1f, 0.11f, 0.55f));
                Text(r, label, 13, TextAnchor.MiddleCenter, Ink, true);
            }
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }
    }
}
