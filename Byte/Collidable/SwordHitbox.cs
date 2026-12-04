using Byte.Player;
using Byte.Sprite.Enemy;
using Microsoft.Xna.Framework;

namespace Byte.Collidable;

// A separate collider keeps sword contact from being treated as body contact.
public sealed class SwordHitbox : ICollidable
{
    private readonly HashSet<AbstractEnemy> hitEnemies = new();
    public Rectangle BoundingBox { get; private set; }
    public CollisionProperties Properties { get; } = new CollisionProperties
    {
        Type = CollidableTypes.Sword,
        DamagesEnemies = true
    };

    public void BeginAttack() => hitEnemies.Clear();

    public void Update(Link link)
    {
        BoundingBox = Rectangle.Empty;
#pragma warning disable S109 // Magic numbers should not be used
        if (link.state is not PlayerAttackState || !link.IsAttacking ||
            link.currentSprite is not MovingAnimatedSprite sprite ||
            sprite.currentFrame is not (1 or 2))
            return;

        Rectangle body = link.BoundingBox;
        int reach = 10 * LinkConstants.SPRITE_SCALE;
        int width = 8 * LinkConstants.SPRITE_SCALE;
        if (link.Direction == CardinalDirections.North)
            BoundingBox = new Rectangle(body.Center.X - width / 2, body.Top - reach, width, reach);
        else if (link.Direction == CardinalDirections.South)
            BoundingBox = new Rectangle(body.Center.X - width / 2, body.Bottom, width, reach);
        else if (link.Direction == CardinalDirections.West)
            BoundingBox = new Rectangle(body.Left - reach, body.Center.Y - width / 2, reach, width);
        else
            BoundingBox = new Rectangle(body.Right, body.Center.Y - width / 2, reach, width);
#pragma warning restore S109 // Magic numbers should not be used
    }

    public void Hit(AbstractEnemy enemy)
    {
        if (!BoundingBox.IsEmpty && BoundingBox.Intersects(enemy.BoundingBox) && hitEnemies.Add(enemy))
        {
            enemy.TakeDamage();
            if (enemy is not Aquamentus)
                ByteGame.soundManager.PlaySound("Enemy_Hit");
            else
                ByteGame.soundManager.PlaySound("Boss_Hit");
        }
    }
}
