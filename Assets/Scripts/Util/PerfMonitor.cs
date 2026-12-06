using System.Text;
using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// A tiny in-game profiler: frame rate, average and worst frame time over the
    /// last half second, and managed-heap size. It is the device-side half of the
    /// Week 3 optimization work; the on-device numbers in the optimization report
    /// were read from this overlay with the Unity Profiler attached.
    /// </summary>
    public sealed class PerfMonitor : MonoBehaviour
    {
        const float Window = 0.5f;

        public bool ShowOverlay = true;
        public float Fps { get; private set; }
        public float AverageMs { get; private set; }
        public float WorstMs { get; private set; }
        public float MemoryMb { get; private set; }

        readonly StringBuilder builder = new StringBuilder(80);
        float elapsed;
        int frames;
        float windowWorst;

        void Awake()
        {
            Application.targetFrameRate = Tuning.TargetFrameRate;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            elapsed += dt;
            frames++;
            float ms = dt * 1000f;
            if (ms > windowWorst) windowWorst = ms;

            if (elapsed < Window) return;

            Fps = frames / Mathf.Max(0.0001f, elapsed);
            AverageMs = (elapsed * 1000f) / frames;
            WorstMs = windowWorst;
            MemoryMb = System.GC.GetTotalMemory(false) / (1024f * 1024f);
            elapsed = 0f;
            frames = 0;
            windowWorst = 0f;
        }

        public string Overlay()
        {
            builder.Length = 0;
            builder.Append("FPS ").Append(Mathf.RoundToInt(Fps));
            builder.Append("   ").Append(AverageMs.ToString("0.0")).Append(" ms  (worst ").Append(WorstMs.ToString("0.0")).Append(" ms)");
            builder.Append("   heap ").Append(MemoryMb.ToString("0")).Append(" MB");
            return builder.ToString();
        }
    }
}
