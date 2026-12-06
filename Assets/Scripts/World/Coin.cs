using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// A spinning coin. It bobs, it spins through four frames, and it tells the
    /// particle system and the audio system when it is taken.
    /// </summary>
    public sealed class Coin : MonoBehaviour
    {
        static Sprite[] frames;

        SpriteRenderer renderer;
        Vector3 restPosition;
        float phase;
        float frameClock;
        int frame;
        bool taken;

        void Awake()
        {
            renderer = GetComponentInChildren<SpriteRenderer>();
            restPosition = transform.position;
            phase = Random.value * Mathf.PI * 2f;
            if (frames == null)
            {
                SpriteAtlas atlas = SpriteAtlas.Shared;
                frames = new Sprite[] { atlas.Get("coin0"), atlas.Get("coin1"), atlas.Get("coin2"), atlas.Get("coin3") };
            }
        }

        void Update()
        {
            if (taken) return;

            float bob = Mathf.Sin(Time.time * 3.1f + phase) * 0.09f;
            transform.position = restPosition + new Vector3(0f, bob, 0f);

            frameClock += Time.deltaTime;
            if (frameClock > 0.09f)
            {
                frameClock = 0f;
                frame = (frame + 1) % frames.Length;
                renderer.sprite = frames[frame];
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (taken) return;
            if (other.GetComponent<PlayerController2D>() == null) return;

            taken = true;
            if (GameManager.Instance != null) GameManager.Instance.CollectCoin(transform.position);
            Destroy(gameObject);
        }
    }
}
