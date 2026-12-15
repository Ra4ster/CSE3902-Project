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
            GameEvents.RoomEntered += room =>
            {
                foreach (var enemy in room.Enemies)
                {
                    if (enemy.IsDefeated)
                        continue;

                    enemy.BeginSpawn();
                    AnimationManager.Instance.Play(factory.CreateEnemySpawn(
                        enemy.BoundingBox.Center.ToVector2(),
                        enemy.CompleteSpawn));
                }
            };
            GameEvents.ItemPickedUp += i =>
                AnimationManager.Instance.Play(factory.CreatePickup(i.BoundingBox.Center.ToVector2()));
            GameEvents.SpellCast += spell => AnimationManager.Instance.Play(factory.CreateSpellCast(spell, linkCenter()));
        }
    }
}