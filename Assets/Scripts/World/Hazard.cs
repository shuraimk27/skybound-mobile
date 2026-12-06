using UnityEngine;

namespace Skybound
{
    /// <summary>Marker for anything that hurts on contact: spikes, and anything a
    /// designer wants to add later.</summary>
    public sealed class Hazard : MonoBehaviour
    {
        public float Damage = 1f;
    }
}
