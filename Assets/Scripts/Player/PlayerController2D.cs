using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// The player: accelerated running, coyote time, a jump buffer, variable jump
    /// height, knockback, invulnerability frames and the fall-out-of-the-world
    /// check. Everything is read from InputRouter, so the same controller plays
    /// with a keyboard or a thumb-stick.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class PlayerController2D : MonoBehaviour
    {
        public static PlayerController2D Instance;

        public InputRouter Input;
        public PlayerAnimator Animator;

        public bool IsInvulnerable { get { return Time.time < invulnerableUntil; } }
        public bool IsDead { get { return dead; } }
        public float Facing { get { return facing; } }
        public float VerticalSpeed { get { return body != null ? body.linearVelocity.y : 0f; } }
        public bool ControlEnabled { get; private set; }

        Rigidbody2D body;
        BoxCollider2D box;
        float lastGroundedAt = -10f;
        float jumpRequestedAt = -10f;
        float invulnerableUntil;
        float facing = 1f;
        float killY = -3f;
        float previousFallSpeed;
        Vector2 carryDelta;
        bool jumpCut;
        bool dead;

        void Awake()
        {
            Instance = this;
            body = GetComponent<Rigidbody2D>();
            box = GetComponent<BoxCollider2D>();
            body.gravityScale = Tuning.GravityScale;
            body.freezeRotation = true;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        public void SetKillY(float value)
        {
            killY = value;
        }

        public void SetControl(bool enabled)
        {
            ControlEnabled = enabled;
            if (!enabled) body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
        }

        public void Teleport(Vector2 position)
        {
            body.position = position;
            body.linearVelocity = Vector2.zero;
            lastGroundedAt = -10f;
            jumpRequestedAt = -10f;
            dead = false;
            carryDelta = Vector2.zero;
            invulnerableUntil = Time.time + 0.6f;
            ControlEnabled = true;
        }

        void Update()
        {
            if (dead || Input == null) return;
            if (Input.JumpDown) jumpRequestedAt = Time.time;

            if (Animator != null)
            {
                bool grounded = Time.time - lastGroundedAt <= 0.06f;
                Animator.Tick(body.linearVelocity.x, body.linearVelocity.y, grounded, facing, IsInvulnerable);
            }
        }

        void FixedUpdate()
        {
            if (dead) return;

            float dt = Time.fixedDeltaTime;

            if (carryDelta != Vector2.zero)
            {
                body.position += carryDelta;
                carryDelta = Vector2.zero;
            }

            Vector2 velocity = body.linearVelocity;

            if (ControlEnabled && Input != null)
            {
                float target = Input.MoveAxis * Tuning.MoveSpeed;
                bool grounded = Time.time - lastGroundedAt <= 0.08f;
                float acceleration = grounded ? Tuning.GroundAcceleration : Tuning.AirAcceleration;
                if (Mathf.Abs(Input.MoveAxis) < 0.01f && grounded) acceleration = Tuning.GroundFriction;

                velocity.x = Mathf.MoveTowards(velocity.x, target, acceleration * dt);
                if (Mathf.Abs(Input.MoveAxis) > 0.15f) facing = Mathf.Sign(Input.MoveAxis);

                bool canJump = Time.time - lastGroundedAt <= Tuning.CoyoteTime;
                if (Time.time - jumpRequestedAt <= Tuning.JumpBufferTime && canJump && velocity.y <= 0.05f)
                {
                    velocity.y = Tuning.JumpVelocity;
                    jumpRequestedAt = -10f;
                    lastGroundedAt = -10f;
                    jumpCut = false;
                    if (GameManager.Instance != null) GameManager.Instance.PlayJump(transform.position);
                }
                else if (!Input.JumpHeld && velocity.y > 0f && !jumpCut)
                {
                    velocity.y *= Tuning.JumpCutMultiplier;
                    jumpCut = true;
                }
            }
            else
            {
                velocity.x = Mathf.MoveTowards(velocity.x, 0f, Tuning.GroundFriction * dt);
            }

            if (velocity.y < -Tuning.MaxFallSpeed) velocity.y = -Tuning.MaxFallSpeed;
            previousFallSpeed = velocity.y;
            body.linearVelocity = velocity;

            if (transform.position.y < killY && !dead)
            {
                Kill();
            }
        }

        void OnCollisionStay2D(Collision2D collision)
        {
            if (dead) return;

            for (int i = 0; i < collision.contactCount; i++)
            {
                ContactPoint2D contact = collision.GetContact(i);
                if (contact.normal.y <= 0.5f) continue;

                bool landed = Time.time - lastGroundedAt > 0.1f;
                lastGroundedAt = Time.time;

                MovingPlatform mover = collision.collider.GetComponent<MovingPlatform>();
                if (mover != null) carryDelta = mover.DeltaThisStep;

                if (landed && previousFallSpeed < -8f && GameManager.Instance != null)
                {
                    GameManager.Instance.OnPlayerLanded(transform.position);
                }
                break;
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (dead) return;
            if (other.GetComponent<Hazard>() != null)
            {
                TakeHit(other.transform.position);
            }
        }

        public void TakeHit(Vector2 source)
        {
            if (dead || IsInvulnerable) return;

            invulnerableUntil = Time.time + Tuning.HurtInvulnerability;
            float direction = transform.position.x >= source.x ? 1f : -1f;
            body.linearVelocity = new Vector2(direction * Tuning.HurtKnockbackX, Tuning.HurtKnockbackY);
            jumpCut = true;

            if (GameManager.Instance != null) GameManager.Instance.OnPlayerHurt(transform.position);
        }

        public void Bounce()
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, Tuning.StompBounce);
            jumpCut = true;
        }

        public void Kill()
        {
            if (dead) return;
            dead = true;
            ControlEnabled = false;
            body.linearVelocity = Vector2.zero;
            if (GameManager.Instance != null) GameManager.Instance.OnPlayerDeath(transform.position);
        }
    }
}
