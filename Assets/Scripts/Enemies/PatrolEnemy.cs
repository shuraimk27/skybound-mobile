using UnityEngine;

namespace Skybound
{
    /// <summary>
    /// Enemy type 1: the patrol. Walks back and forth on its ledge, turning at the
    /// edge and at walls. Predictable and readable — the player can learn its
    /// rhythm and time a jump over it.
    /// </summary>
    public sealed class PatrolEnemy : EnemyBase
    {
        protected override Sprite[] LoadFrames()
        {
            SpriteAtlas atlas = SpriteAtlas.Shared;
            return new Sprite[] { atlas.Get("patrol0"), atlas.Get("patrol1") };
        }

        protected override void Think()
        {
            Walk(Speed, Direction);
        }
    }
}
