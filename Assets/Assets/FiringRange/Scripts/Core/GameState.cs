using UnityEngine;

namespace FiringRange
{
    /// <summary>Tiny shared state: is the tuning menu open, and who wants to know when it changes.</summary>
    public static class GameState
    {
        public static bool MenuOpen { get; private set; }

        public static event System.Action<bool> MenuToggled;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            MenuOpen = false;
            MenuToggled = null;
        }

        public static void SetMenuOpen(bool open)
        {
            if (MenuOpen == open) return;
            MenuOpen = open;
            Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = open;
            if (MenuToggled != null) MenuToggled(open);
        }
    }
}
