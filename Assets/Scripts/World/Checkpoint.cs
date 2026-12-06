using UnityEngine;

namespace Skybound
{
    /// <summary>A flag that becomes the new respawn point once touched.</summary>
    public sealed class Checkpoint : MonoBehaviour
    {
        SpriteRenderer renderer;
        bool claimed;

        void Awake()
        {
            renderer = GetComponentInChildren<SpriteRenderer>();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (claimed) return;
            if (other.GetComponent<PlayerController2D>() == null) return;

            claimed = true;
            renderer.sprite = SpriteAtlas.Shared.Get("checkpoint_on");
            if (GameManager.Instance != null) GameManager.Instance.ActivateCheckpoint(transform.position);
        }
    }
}
