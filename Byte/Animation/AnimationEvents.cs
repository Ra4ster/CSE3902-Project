using Byte.Factory;
using Byte.Spells;
using Byte.States;
using Microsoft.Xna.Framework;

namespace Byte.Animations
{
    public sealed class AnimationEvents
    {
        private readonly AnimationFactory factory = new();

        public AnimationEvents(Func<Vector2> linkCenter)
        {
            GameEvents.EnemyKilled += e =>
                AnimationManager.Instance.Play(factory.CreateEnemyDeath(e.BoundingBox.Center.ToVector2()));
            GameEvents.EnemySpawned += e =>
                AnimationManager.Instance.Play(factory.CreateEnemySpawn(e.BoundingBox.Center.ToVector2()));
            GameEvents.ItemPickedUp += i =>
                AnimationManager.Instance.Play(factory.CreatePickup(i.BoundingBox.Center.ToVector2()));
            GameEvents.SpellCast += spell => AnimationManager.Instance.Play(factory.CreateSpellCast(spell, linkCenter()));
        }
    }
}