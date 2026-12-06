using UnityEngine;

namespace Skybound
{
    /// <summary>The finish line. Touching it clears the level.</summary>
    public sealed class GoalFlag : MonoBehaviour
    {
        SpriteRenderer renderer;
        Sprite[] frames;
        float clock;
        int frame;
        bool cleared;

        void Awake()
        {
            renderer = GetComponentInChildren<SpriteRenderer>();
            SpriteAtlas atlas = SpriteAtlas.Shared;
            frames = new Sprite[] { atlas.Get("flag0"), atlas.Get("flag1") };
        }

        void Update()
        {
            clock += Time.deltaTime;
            if (clock < 0.35f) return;
            clock = 0f;
            frame = (frame + 1) % frames.Length;
            renderer.sprite = frames[frame];
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (cleared) return;
            if (other.GetComponent<PlayerController2D>() == null) return;

            cleared = true;
            if (GameManager.Instance != null) GameManager.Instance.ReachGoal();
        }
    }
}
