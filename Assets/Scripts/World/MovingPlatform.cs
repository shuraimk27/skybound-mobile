using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// A platform on a sine path. It moves with MovePosition so the physics engine
    /// sees a solid, moving surface, and it publishes the step it just took so a
    /// rider can be carried without parenting (parenting a Rigidbody2D mid-play is
    /// a reliable way to break physics).
    /// </summary>
    public sealed class MovingPlatform : MonoBehaviour
    {
        public Vector2 Origin;
        public Vector2 Travel = new Vector2(0f, 3f);
        public float Speed = 1.2f;
        public float Phase;

        public Vector2 DeltaThisStep { get; private set; }

        Rigidbody2D body;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        void FixedUpdate()
        {
            float t = (Mathf.Sin(Time.time * Speed + Phase) + 1f) * 0.5f;
            Vector2 target = Origin + Travel * t;
            DeltaThisStep = target - body.position;
            body.MovePosition(target);
        }
    }
}
