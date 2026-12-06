using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// Shared enemy behaviour: walking that refuses to step off a ledge or into a
    /// wall, contact damage, and a stomp that kills the enemy. Subclasses decide
    /// where to walk — that is the only difference between the two enemy types,
    /// which keeps the AI readable.
    /// </summary>
    public abstract class EnemyBase : MonoBehaviour
    {
        public float Speed = 2f;
        public Vector2 Origin;

        protected Rigidbody2D Body;
        protected SpriteRenderer Renderer;
        protected float Direction = 1f;
        protected float TurnAroundAt;
        protected bool Dead;

        Sprite[] frames;
        float animationClock;
        int frame;

        protected virtual void Awake()
        {
            Body = GetComponent<Rigidbody2D>();
            Renderer = GetComponentInChildren<SpriteRenderer>();
            frames = LoadFrames();
            Direction = Random.value > 0.5f ? 1f : -1f;
            Origin = transform.position;
        }

        protected abstract Sprite[] LoadFrames();

        /// <summary>One AI step, called from FixedUpdate.</summary>
        protected abstract void Think();

        void FixedUpdate()
        {
            if (Dead) return;
            Think();
            Animate();
        }

        /// <summary>Move on the ground at the given speed; reverses when blocked.</summary>
        protected void Walk(float speed, float direction)
        {
            if (Mathf.Abs(direction) < 0.01f) return;

            Direction = direction;
            if (Renderer != null) Renderer.flipX = direction < 0f;

            if (!GroundAhead(direction))
            {
                Direction = -direction;
                return;
            }
            if (WallAhead(direction))
            {
                Direction = -direction;
                return;
            }

            Body.MovePosition(Body.position + new Vector2(speed * direction * Time.fixedDeltaTime, 0f));
        }

        protected bool GroundAhead(float direction)
        {
            Vector2 start = Body.position + new Vector2(direction * 0.52f, -0.15f);
            RaycastHit2D hit = Physics2D.Raycast(start, Vector2.down, 0.55f);
            return hit.collider != null;
        }

        protected bool WallAhead(float direction)
        {
            Vector2 start = Body.position + new Vector2(0f, 0.05f);
            RaycastHit2D hit = Physics2D.Raycast(start, new Vector2(direction, 0f), 0.55f);
            if (hit.collider == null) return false;
            return hit.collider.GetComponent<PlayerController2D>() == null;
        }

        protected float DistanceTo(Transform target)
        {
            return Vector2.Distance(transform.position, target.position);
        }

        void Animate()
        {
            if (frames == null || frames.Length == 0 || Renderer == null) return;
            animationClock += Time.fixedDeltaTime;
            if (animationClock < 0.16f) return;
            animationClock = 0f;
            frame = (frame + 1) % frames.Length;
            Renderer.sprite = frames[frame];
        }

        protected virtual void OnTriggerStay2D(Collider2D other)
        {
            if (Dead) return;
            PlayerController2D player = other.GetComponent<PlayerController2D>();
            if (player == null) return;
            if (player.IsInvulnerable || player.IsDead) return;

            bool fromAbove = player.transform.position.y > transform.position.y + 0.3f;
            if (fromAbove && player.VerticalSpeed < -1f)
            {
                player.Bounce();
                Die();
                return;
            }

            player.TakeHit(transform.position);
        }

        public virtual void Die()
        {
            if (Dead) return;
            Dead = true;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnEnemyDefeated(transform.position);
            }
            Destroy(gameObject, 0.05f);
        }
    }
}
