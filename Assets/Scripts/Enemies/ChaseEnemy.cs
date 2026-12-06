using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// Enemy type 2: the chaser. It has a line of sight, a vertical tolerance and a
    /// short memory: spot the player, run at them for a few seconds, then give up
    /// and walk home. It refuses to step off a ledge, so it is dangerous on open
    /// ground and safe to escape by climbing — the opposite lesson to the patrol.
    /// </summary>
    public sealed class ChaseEnemy : EnemyBase
    {
        static readonly Color Calm = Color.white;
        static readonly Color Alert = new Color(1f, 0.62f, 0.42f, 1f);

        float memoryUntil;
        bool announced;

        protected override Sprite[] LoadFrames()
        {
            SpriteAtlas atlas = SpriteAtlas.Shared;
            return new Sprite[] { atlas.Get("chaser0"), atlas.Get("chaser1") };
        }

        protected override void Think()
        {
            PlayerController2D player = PlayerController2D.Instance;

            if (player != null && !player.IsDead && CanSee(player))
            {
                if (!announced)
                {
                    announced = true;
                    memoryUntil = Time.time + Tuning.ChaseMemory;
                    if (GameManager.Instance != null) GameManager.Instance.PlayAlert(transform.position);
                }
                memoryUntil = Mathf.Max(memoryUntil, Time.time + 0.35f);
            }

            if (player != null && !player.IsDead && Time.time < memoryUntil)
            {
                float dx = player.transform.position.x - transform.position.x;
                if (Mathf.Abs(dx) > 0.2f)
                {
                    Walk(Speed, Mathf.Sign(dx));
                }
                SetTint(Alert);
                return;
            }

            announced = false;
            SetTint(Calm);

            float homeDistance = transform.position.x - Origin.x;
            if (Mathf.Abs(homeDistance) > 0.75f)
            {
                Walk(Speed * 0.6f, -Mathf.Sign(homeDistance));
                return;
            }

            if (Time.time < TurnAroundAt)
            {
                return;
            }

            if (!GroundAhead(Direction) || WallAhead(Direction) || Mathf.Abs(transform.position.x - Origin.x) > 2.2f)
            {
                Direction = -Direction;
                TurnAroundAt = Time.time + 0.4f;
            }
            Walk(Speed * 0.45f, Direction);
        }

        void SetTint(Color color)
        {
            if (Renderer != null) Renderer.color = color;
        }

        bool CanSee(PlayerController2D player)
        {
            Vector2 from = transform.position;
            Vector2 to = player.transform.position;
            if (Mathf.Abs(to.y - from.y) > Tuning.ChaseVerticalRange) return false;
            if (Vector2.Distance(from, to) > Tuning.ChaseSightRange) return false;

            RaycastHit2D hit = Physics2D.Linecast(from, to);
            if (hit.collider == null) return true;
            return hit.collider.GetComponent<PlayerController2D>() != null;
        }
    }
}
