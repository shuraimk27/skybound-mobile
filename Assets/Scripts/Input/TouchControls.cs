using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// The on-screen controls: a floating thumb-stick on the left, a jump button on
    /// the right, swipe-up as an alternate jump, and a pause button in the top right.
    /// Everything is laid out inside Screen.safeArea and scaled from the panel height
    /// so the same code works on a 4.7" phone and a tablet.
    ///
    /// The component only produces state; HudView draws it, InputRouter merges it
    /// with the keyboard.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public sealed class TouchControls : MonoBehaviour
    {
        public float MoveAxis { get; private set; }
        public bool JumpHeld { get; private set; }
        public bool JumpDown { get; private set; }
        public bool PauseDown { get; private set; }
        public bool Available { get; private set; }

        // Visual state, in screen pixels with a bottom-left origin.
        public Vector2 StickOrigin { get; private set; }
        public Vector2 StickKnob { get; private set; }
        public bool StickVisible { get; private set; }
        public Rect JumpRect { get; private set; }
        public Rect PauseRect { get; private set; }
        public bool JumpTouching { get; private set; }

        int stickFinger = -1;
        int jumpFinger = -1;
        int swipeFinger = -1;
        Vector2 swipeStart;
        bool swipeJumped;

        public void Layout()
        {
            Available = Application.isMobilePlatform || Input.touchSupported;
            Rect safe = Screen.safeArea;
            float s = SafeArea.Scale;

            JumpRect = new Rect(safe.x + safe.width - 168f * s, safe.y + 74f * s, 132f * s, 132f * s);
            PauseRect = new Rect(safe.x + safe.width - 70f * s, safe.y + safe.height - 70f * s, 54f * s, 54f * s);

            if (!StickVisible)
            {
                StickOrigin = new Vector2(safe.x + 132f * s, safe.y + 128f * s);
                StickKnob = StickOrigin;
            }
        }

        void Update()
        {
            Layout();

            JumpDown = false;
            JumpHeld = false;
            PauseDown = false;
            MoveAxis = 0f;

            if (!Available)
            {
                StickVisible = false;
                JumpTouching = false;
                return;
            }

            float s = SafeArea.Scale;
            bool stickInUse = false;
            bool jumpInUse = false;
            bool pausePressed = false;

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                Vector2 position = touch.position;
                bool began = touch.phase == TouchPhase.Began;
                bool ended = touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled;

                if (ended)
                {
                    if (touch.fingerId == stickFinger) { stickFinger = -1; StickVisible = false; }
                    if (touch.fingerId == jumpFinger) jumpFinger = -1;
                    if (touch.fingerId == swipeFinger) { swipeFinger = -1; swipeJumped = false; }
                    continue;
                }

                if (began && PauseRect.Contains(position))
                {
                    pausePressed = true;
                    continue;
                }

                if (began && JumpRect.Contains(position) && jumpFinger == -1)
                {
                    jumpFinger = touch.fingerId;
                    JumpDown = true;
                }
                if (touch.fingerId == jumpFinger)
                {
                    jumpInUse = true;
                    JumpHeld = true;
                    continue;
                }

                if (began && position.x > Screen.width * 0.5f && swipeFinger == -1 && jumpFinger == -1)
                {
                    swipeFinger = touch.fingerId;
                    swipeStart = position;
                    swipeJumped = false;
                }
                if (touch.fingerId == swipeFinger && !swipeJumped)
                {
                    float rise = position.y - swipeStart.y;
                    if (rise > 52f * s && Mathf.Abs(position.x - swipeStart.x) < rise * 1.5f)
                    {
                        swipeJumped = true;
                        JumpDown = true;
                        JumpHeld = true;
                    }
                    continue;
                }

                if (position.x < Screen.width * 0.5f)
                {
                    if (began && stickFinger == -1)
                    {
                        stickFinger = touch.fingerId;
                        StickOrigin = position;
                        StickKnob = position;
                    }
                    if (touch.fingerId == stickFinger)
                    {
                        stickInUse = true;
                        float radius = 96f * s;
                        Vector2 delta = position - StickOrigin;
                        delta = Vector2.ClampMagnitude(delta, radius);
                        StickKnob = StickOrigin + delta;
                        StickVisible = true;
                        float axis = delta.x / radius;
                        MoveAxis = Mathf.Abs(axis) < 0.14f ? 0f : Mathf.Clamp(axis, -1f, 1f);
                    }
                }
            }

            if (!stickInUse && stickFinger == -1) StickVisible = false;
            JumpTouching = jumpInUse || JumpHeld;
            PauseDown = pausePressed;
        }
    }
}
