using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// Thin wrapper over Screen.safeArea. The UI is laid out inside the safe area
    /// so the notch, the rounded corners and the Android gesture bar never sit on
    /// top of a button. All values are in screen pixels with a top-left origin,
    /// which is what IMGUI uses.
    /// </summary>
    public static class SafeArea
    {
        public static Rect Gui
        {
            get
            {
                Rect safe = Screen.safeArea;
                if (safe.width < 1f || safe.height < 1f) return new Rect(0f, 0f, Screen.width, Screen.height);
                return new Rect(safe.x, Screen.height - safe.y - safe.height, safe.width, safe.height);
            }
        }

        /// <summary>The layout scale: the design is 540 px tall, whatever the panel.</summary>
        public static float Scale
        {
            get { return Mathf.Max(0.5f, Screen.height / 540f); }
        }

        /// <summary>Convert a screen-space touch (bottom-left origin) into GUI space.</summary>
        public static Vector2 TouchToGui(Vector2 touch)
        {
            return new Vector2(touch.x, Screen.height - touch.y);
        }
    }
}
