using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// Follows the player with a little look-ahead in the direction they face and
    /// clamps to the level bounds, so the camera never shows the void past the end
    /// of a level. The offset from ScreenShake is applied after the smoothing so a
    /// hit reads immediately instead of being averaged away.
    /// </summary>
    public sealed class CameraFollow : MonoBehaviour
    {
        public Transform Target;
        public float LookAhead = Tuning.CameraLookAhead;
        public float Smoothing = 0.10f;
        public ScreenShake Shake;

        public float MinX { get; private set; }
        public float MaxX { get; private set; }
        public float MinY { get; private set; }
        public float MaxY { get; private set; }

        Camera cam;
        PlayerController2D player;
        Vector3 velocity;
        bool snapNext;

        void Awake()
        {
            cam = GetComponent<Camera>();
            MinX = 0f;
            MaxX = 100f;
            MinY = 0f;
            MaxY = 20f;
        }

        public void Follow(Transform target)
        {
            Target = target;
            player = target != null ? target.GetComponent<PlayerController2D>() : null;
            snapNext = true;
        }

        public void SetBounds(float minX, float maxX, float minY, float maxY)
        {
            MinX = minX;
            MaxX = maxX;
            MinY = minY;
            MaxY = maxY;
        }

        void LateUpdate()
        {
            if (Target == null) return;

            float facing = player != null ? player.Facing : 1f;
            Vector3 desired = new Vector3(
                Target.position.x + facing * LookAhead,
                Target.position.y + 1.1f,
                -10f);

            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;

            if (MaxX - MinX > halfWidth * 2f)
                desired.x = Mathf.Clamp(desired.x, MinX + halfWidth, MaxX - halfWidth);
            else
                desired.x = (MinX + MaxX) * 0.5f;

            if (MaxY - MinY > halfHeight * 2f)
                desired.y = Mathf.Clamp(desired.y, MinY + halfHeight, MaxY - halfHeight);
            else
                desired.y = (MinY + MaxY) * 0.5f;

            if (snapNext)
            {
                transform.position = desired;
                velocity = Vector3.zero;
                snapNext = false;
            }
            else
            {
                transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, Smoothing, Mathf.Infinity, Time.unscaledDeltaTime);
            }

            if (Shake != null) transform.position += Shake.Offset;
        }
    }
}
