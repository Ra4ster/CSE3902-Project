using Byte.Collidable;
using Byte.Player;
using Byte.Projectile;
using Byte.Sprite.Enemy;

public static class ProjectileCollisionHandler
{
    public static void Register(CollisionDispatcher dispatcher)
    {
        dispatcher.Register(CollidableTypes.Projectile, CollidableTypes.Enemy, (a, b, side) =>
        {
            if (a is IProjectile proj)
            {
                if (proj is Boomerang)
                    ByteGame.soundManager.StopBoomerangSound(proj);

                proj.Collided();
            }
            if (b is AbstractEnemy enemy)
                enemy.TakeDamage();
        });

        dispatcher.Register(CollidableTypes.Projectile, CollidableTypes.Block, (a, b, side) =>
        {
            if (a is IProjectile proj && b.Properties.BlocksPlayer) proj.Collided();
        });

        // spell fireballs go through enemies and kill them in one hit
        dispatcher.Register(CollidableTypes.Spell, CollidableTypes.Enemy, (a, b, side) =>
        {
            if (b is AbstractEnemy enemy && !enemy.IsDefeated)
            {
                enemy.Defeat();
                ByteGame.soundManager.PlaySound("Enemy_Die");
            }
        });

        dispatcher.Register(CollidableTypes.Spell, CollidableTypes.Block, (a, b, side) =>
        {
            if (a is IProjectile proj && b.Properties.BlocksPlayer) proj.Collided();
        });

        dispatcher.Register(CollidableTypes.EnemyProjectile, CollidableTypes.Player, (a, b, side) =>
        {
            if (a is IProjectile proj && b is Link link && a.BoundingBox.Intersects(link.HurtBox))
            {
                proj.Collided();
                link.TakeDamage(a.BoundingBox.Center.ToVector2());
            }
        });
    }
}