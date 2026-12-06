using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// A fixed pool of sprite particles. Creating a Particle System per coin would
    /// allocate on every pickup; this pool is built once, never allocates during
    /// play, and gives the coin burst, the death burst and the landing dust their
    /// distinct looks.
    /// </summary>
    public sealed class ParticleFx : MonoBehaviour
    {
        const int Capacity = 160;

        struct Particle
        {
            public SpriteRenderer Renderer;
            public Vector2 Position;
            public Vector2 Velocity;
            public float Age;
            public float Life;
            public float Gravity;
            public float Size;
            public Color Color;
        }

        Particle[] particles = new Particle[Capacity];
        int next;

        void Awake()
        {
            Sprite sprite = SpriteAtlas.Shared.Get("dot");

            for (int i = 0; i < Capacity; i++)
            {
                GameObject go = new GameObject("Particle");
                go.transform.SetParent(transform, false);
                SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.sortingOrder = 20;
                go.SetActive(false);
                particles[i].Renderer = renderer;
            }
        }

        public void Burst(Vector2 position, Color color, int count, float minSpeed, float maxSpeed, float life, float size, float gravity)
        {
            for (int i = 0; i < count; i++)
            {
                int index = next;
                next = (next + 1) % Capacity;

                ref Particle particle = ref particles[index];
                float angle = Random.value * Mathf.PI * 2f;
                float speed = Random.Range(minSpeed, maxSpeed);

                particle.Position = position + Random.insideUnitCircle * 0.12f;
                particle.Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
                particle.Age = 0f;
                particle.Life = life * Random.Range(0.75f, 1.25f);
                particle.Gravity = gravity;
                particle.Size = size * Random.Range(0.7f, 1.3f);
                particle.Color = color;

                GameObject go = particle.Renderer.gameObject;
                go.SetActive(true);
                go.transform.position = particle.Position;
                go.transform.localScale = Vector3.one * particle.Size;
                particle.Renderer.color = color;
            }
        }

        public void CoinBurst(Vector2 position)
        {
            Burst(position, Palette.GoldLight, 10, 2.2f, 5.4f, 0.5f, 0.26f, 24f);
            Burst(position, Palette.GoldShine, 4, 1.2f, 2.6f, 0.35f, 0.18f, 12f);
        }

        public void DeathBurst(Vector2 position)
        {
            Burst(position, Palette.Cyan, 20, 3f, 8.5f, 0.85f, 0.3f, 20f);
            Burst(position, Palette.CyanDark, 10, 1.5f, 4f, 0.65f, 0.22f, 14f);
        }

        public void EnemyBurst(Vector2 position)
        {
            Burst(position, Palette.Patrol, 8, 2f, 5f, 0.5f, 0.26f, 20f);
            Burst(position, Palette.PatrolLight, 6, 1f, 3f, 0.4f, 0.18f, 16f);
        }

        public void LandDust(Vector2 position)
        {
            Burst(new Vector2(position.x, position.y - 0.42f), new Color(0.82f, 0.88f, 0.96f, 0.85f), 6, 0.7f, 2.2f, 0.35f, 0.2f, 5f);
        }

        public void JumpPuff(Vector2 position)
        {
            Burst(new Vector2(position.x, position.y - 0.4f), new Color(0.72f, 0.92f, 1f, 0.6f), 4, 0.5f, 1.6f, 0.25f, 0.16f, 4f);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            for (int i = 0; i < Capacity; i++)
            {
                ref Particle particle = ref particles[i];
                if (particle.Life <= 0f || particle.Age >= particle.Life) continue;

                particle.Age += dt;
                particle.Velocity.y -= particle.Gravity * dt;
                particle.Position += particle.Velocity * dt;

                float t = Mathf.Clamp01(particle.Age / particle.Life);
                Color color = particle.Color;
                color.a *= 1f - t;

                particle.Renderer.transform.position = particle.Position;
                particle.Renderer.color = color;
                particle.Renderer.transform.localScale = Vector3.one * particle.Size * (1f - t * 0.35f);

                if (particle.Age >= particle.Life)
                {
                    particle.Life = 0f;
                    particle.Renderer.gameObject.SetActive(false);
                }
            }
        }
    }
}
