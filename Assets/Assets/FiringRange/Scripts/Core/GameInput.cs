using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

namespace FiringRange
{
    /// <summary>Input wrapper that compiles against either the old Input Manager or the new Input System.</summary>
    public static class GameInput
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        public static bool Tab() { return Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame; }
        public static bool Reload() { return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame; }
        public static bool Fire() { return Mouse.current != null && Mouse.current.leftButton.isPressed; }
        public static bool Ads() { return Mouse.current != null && Mouse.current.rightButton.isPressed; }
        public static Vector2 Look() { return Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero; }
#else
        public static bool Tab() { return Input.GetKeyDown(KeyCode.Tab); }
        public static bool Reload() { return Input.GetKeyDown(KeyCode.R); }
        public static bool Fire() { return Input.GetMouseButton(0); }
        public static bool Ads() { return Input.GetMouseButton(1); }
        public static Vector2 Look() { return new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 10f; }
#endif
    }
}
