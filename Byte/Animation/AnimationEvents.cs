using Byte.Factory;
using Byte.States;

namespace Byte.Animations
{
    public sealed class AnimationEvents
    {
        private readonly AnimationFactory factory = new();

        public AnimationEvents()
        {
            GameEvents.EnemyDefeated += e =>
                AnimationManager.Instance.Play(factory.CreateEnemyDeath(e.BoundingBox.Center.ToVector2()));
            GameEvents.ItemPickedUp += i =>
                AnimationManager.Instance.Play(factory.CreatePickup(i.BoundingBox.Center.ToVector2()));
            GameEvents.SpellCast += (spell, center) =>
                AnimationManager.Instance.Play(factory.CreateSpellCast(spell, center));
        }
    }
}