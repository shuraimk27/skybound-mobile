using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// One place that reads input. Keyboard and the on-screen controls are merged
    /// into the same small state object, so gameplay never asks "is this a phone?".
    /// The legacy Input API is used on purpose: the project ships without the Input
    /// System package, which keeps the build small.
    /// </summary>
    [DefaultExecutionOrder(-150)]
    public sealed class InputRouter : MonoBehaviour
    {
        public TouchControls Touch;

        public float MoveAxis { get; private set; }
        public bool JumpHeld { get; private set; }
        public bool JumpDown { get; private set; }
        public bool PauseDown { get; private set; }
        public bool ConfirmDown { get; private set; }
        public bool BackDown { get; private set; }
        public bool PerfDown { get; private set; }
        public bool RestartDown { get; private set; }

        public bool TouchAvailable
        {
            get { return Touch != null && Touch.Available; }
        }

        void Update()
        {
            float keyboardAxis = 0f;
            bool jumpHeld = false;
            bool jumpDown = false;
            bool pause = false;
            bool confirm = false;
            bool back = false;
            bool perf = false;
            bool restart = false;

#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) keyboardAxis -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) keyboardAxis += 1f;

            jumpHeld = Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
            jumpDown = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);

            pause = Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
            back = Input.GetKeyDown(KeyCode.Escape);
            confirm = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
            perf = Input.GetKeyDown(KeyCode.F1) || Input.GetKeyDown(KeyCode.BackQuote);
            restart = Input.GetKeyDown(KeyCode.R);
#endif

            float touchAxis = 0f;
            bool touchJumpHeld = false;
            bool touchJumpDown = false;
            bool touchPause = false;

            if (Touch != null && Touch.Available)
            {
                touchAxis = Touch.MoveAxis;
                touchJumpHeld = Touch.JumpHeld;
                touchJumpDown = Touch.JumpDown;
                touchPause = Touch.PauseDown;
            }

            MoveAxis = Mathf.Clamp(keyboardAxis + touchAxis, -1f, 1f);
            if (Mathf.Abs(MoveAxis) < 0.08f) MoveAxis = 0f;

            JumpHeld = jumpHeld || touchJumpHeld;
            JumpDown = jumpDown || touchJumpDown;
            PauseDown = pause || touchPause;
            ConfirmDown = confirm || touchJumpDown;
            BackDown = back || touchPause;
            PerfDown = perf;
            RestartDown = restart;
        }
    }
}
