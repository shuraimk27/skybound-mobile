using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// Drives the player's sprite: idle, run, jump and fall states, a squash and
    /// stretch that follows vertical speed, a landing squash, and the flashing of
    /// the invulnerability window. This replaces an Animator Controller with about
    /// forty lines that are readable in one go.
    /// </summary>
    public sealed class PlayerAnimator : MonoBehaviour
    {
        SpriteRenderer renderer;
        Sprite idle;
        Sprite jump;
        Sprite fall;
        Sprite hurt;
        Sprite[] run;
        float runClock;
        int runFrame;
        float squash = 1f;
        bool wasGrounded = true;

        void Awake()
        {
            renderer = GetComponent<SpriteRenderer>();
            SpriteAtlas atlas = SpriteAtlas.Shared;
            idle = atlas.Get("hero_idle");
            jump = atlas.Get("hero_jump");
            fall = atlas.Get("hero_fall");
            hurt = atlas.Get("hero_hurt");
            run = new Sprite[] { atlas.Get("hero_run0"), atlas.Get("hero_idle"), atlas.Get("hero_run1"), atlas.Get("hero_idle") };
            renderer.sprite = idle;
        }

        public void Tick(float horizontalSpeed, float verticalSpeed, bool grounded, float facing, bool invulnerable)
        {
            bool running = Mathf.Abs(horizontalSpeed) > 0.6f;

            if (!grounded)
            {
                renderer.sprite = verticalSpeed > 0.1f ? jump : fall;
                runClock = 0f;
            }
            else if (running)
            {
                runClock += Time.deltaTime;
                if (runClock > 0.11f)
                {
                    runClock = 0f;
                    runFrame = (runFrame + 1) % run.Length;
                }
                renderer.sprite = run[runFrame];
            }
            else
            {
                renderer.sprite = idle;
                runClock = 0f;
            }

            if (invulnerable && !grounded) renderer.sprite = hurt;

            renderer.flipX = facing < 0f;

            float target = 1f;
            if (!grounded) target = Mathf.Clamp(1f + verticalSpeed * 0.012f, 0.9f, 1.08f);
            if (grounded && !wasGrounded) squash = 0.82f;
            squash = Mathf.MoveTowards(squash, target, Time.deltaTime * 4f);

            float width = 1f + (1f - squash) * 0.8f;
            transform.localScale = new Vector3(width, squash, 1f);
            wasGrounded = grounded;

            if (invulnerable)
            {
                renderer.color = Mathf.FloorToInt(Time.time * 16f) % 2 == 0
                    ? new Color(1f, 1f, 1f, 0.35f)
                    : Color.white;
            }
            else
            {
                renderer.color = Color.white;
            }
        }
    }
}
