using UnityEngine;

namespace Skybound
{
    /// <summary>Short camera kicks on a hit or a death. Decays to zero and costs one
    /// vector add per frame.</summary>
    [DefaultExecutionOrder(-50)]
    public sealed class ScreenShake : MonoBehaviour
    {
        public Vector3 Offset { get; private set; }

        float duration;
        float remaining;
        float amplitude;

        public void Shake(float strength, float time)
        {
            amplitude = Mathf.Max(amplitude, strength);
            duration = Mathf.Max(duration, time);
            remaining = Mathf.Max(remaining, time);
        }

        void LateUpdate()
        {
            if (remaining <= 0f)
            {
                Offset = Vector3.zero;
                return;
            }

            remaining -= Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(remaining / Mathf.Max(0.001f, duration));
            Offset = (Vector3)(Random.insideUnitCircle * amplitude * t);
            if (remaining <= 0f)
            {
                Offset = Vector3.zero;
                amplitude = 0f;
                duration = 0f;
            }
        }
    }
}
