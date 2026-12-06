using Byte.Item;
using Byte.Player;
using Byte.Core.Rooms;
using Byte.Rooms;
using Byte.Sprite.Enemy;
using Byte.States;
using Microsoft.Xna.Framework;

namespace Byte.Collidable;

public static class LinkCollisionHandler
{
    // Link's hitbox is exactly one tile, so door gaps need some help lining up.
    public const int CornerAssist = 24;

    public static event Action<IItem>? PickUpItemEvent;

    public static void Register(CollisionDispatcher dispatcher)
    {
        dispatcher.Register(CollidableTypes.Player, CollidableTypes.Enemy, DamagePlayer);
        dispatcher.Register(CollidableTypes.Player, CollidableTypes.Block, ResolveBlock);
        dispatcher.Register(CollidableTypes.Player, CollidableTypes.Door,
            (player, door, side) => door.Properties.OnCollide?.Invoke(player));
        dispatcher.Register(CollidableTypes.Player, CollidableTypes.ItemPickup, PickUpItem);
        dispatcher.Register(CollidableTypes.Sword, CollidableTypes.Enemy,
            (sword, enemy, side) =>
            {
                if (sword is SwordHitbox hitbox && enemy is AbstractEnemy target)
                    hitbox.Hit(target);
            });
    }

    private static void DamagePlayer(ICollidable player, ICollidable enemy, CollisionSide side)
    {
        if (player is Link link
            && enemy.Properties.DamagesPlayer
            && enemy.BoundingBox.Intersects(link.HurtBox))
            link.TakeDamage(enemy.BoundingBox.Center.ToVector2());
    }

    public static void PickUpItem(ICollidable player, ICollidable pickup, CollisionSide side)
    {
        if (pickup is GreenSpell) return;
        if (player is Link link && pickup is IItem item)
        {
            item.Collect();
            PickUpItemEvent?.Invoke(item);
            if (item is Rupee)
                ByteGame.soundManager.PlaySound("Get_Rupee");
            else if (item is Heart)
            {
                ByteGame.soundManager.PlaySound("Get_Heart");
                link.Heal(1f);
            }
            else if (item is Triforce)
            {
                ByteGame.soundManager.PlaySound("Fanfare");
                GameEvents.RaiseTriforcePickedUp();
            }
            else
                ByteGame.soundManager.PlaySound("Get_Item");
        }
    }

    private static void ResolveBlock(ICollidable player, ICollidable block, CollisionSide side)
    {
        if (player is not Link link || !block.Properties.BlocksPlayer)
            return;

        Rectangle overlap = Rectangle.Intersect(link.BoundingBox, block.BoundingBox);
        if (overlap.Width <= 0 || overlap.Height <= 0)
            return;

        bool horizontalHit = side is CollisionSide.Left or CollisionSide.Right;
        Vector2 correction;
        if (horizontalHit && overlap.Height <= CornerAssist)
            correction = new Vector2(0, link.BoundingBox.Center.Y < block.BoundingBox.Center.Y ? -overlap.Height : overlap.Height);
        else if (!horizontalHit && overlap.Width <= CornerAssist)
            correction = new Vector2(link.BoundingBox.Center.X < block.BoundingBox.Center.X ? -overlap.Width : overlap.Width, 0);
        else
            correction = side switch
            {
                CollisionSide.Right => new Vector2(-overlap.Width, 0),
                CollisionSide.Left => new Vector2(overlap.Width, 0),
                CollisionSide.Bottom => new Vector2(0, -overlap.Height),
                CollisionSide.Top => new Vector2(0, overlap.Height),
                _ => Vector2.Zero
            };
        link.CorrectPosition(link.Position + correction);
    }

    public static void ClampToRoom(Link link, Rectangle roomBounds)
        => ClampToRoom(link, roomBounds, Array.Empty<Door>());

    public static void ClampToRoom(Link link, Rectangle roomBounds, IEnumerable<Door> doors)
    {
        Rectangle body = link.BoundingBox;
        Vector2 offset = link.Position - new Vector2(body.Left, body.Top);
        Vector2 min = new Vector2(roomBounds.Left, roomBounds.Top) + offset;
        Vector2 max = new Vector2(roomBounds.Right - body.Width, roomBounds.Bottom - body.Height) + offset;

        foreach (Door door in doors)
        {
            if (!door.CanEnter)
                continue;

            int tileSize = (int)RoomGrid.TILE_WORLD_SIZE;
            Vector2 doorPosition = RoomGrid.ToWorld(door.Data.Position);
            const float half = 2f;
            switch (door.doorDirection)
            {
                case DoorDirection.West when
                    Math.Abs(body.Center.Y - (doorPosition.Y + tileSize / half)) <= tileSize / half ||
                    body.Right <= roomBounds.Left:
                    min.X = Math.Min(
                        min.X,
                        door.BoundingBox.Left + offset.X - body.Width + 1);
                    break;
                case DoorDirection.East when
                    Math.Abs(body.Center.Y - (doorPosition.Y + tileSize / half)) <= tileSize / half ||
                    body.Left >= roomBounds.Right:
                    max.X = Math.Max(
                        max.X,
                        door.BoundingBox.Right + offset.X - 1);
                    break;
                case DoorDirection.North when
                    Math.Abs(body.Center.X - doorPosition.X) <= tileSize / half ||
                    body.Bottom <= roomBounds.Top:
                    min.Y = Math.Min(
                        min.Y,
                        door.BoundingBox.Top + offset.Y - body.Height + 1);
                    break;
                case DoorDirection.South when
                    Math.Abs(body.Center.X - doorPosition.X) <= tileSize / half ||
                    body.Top >= roomBounds.Bottom:
                    max.Y = Math.Max(
                        max.Y,
                        door.BoundingBox.Bottom + offset.Y - 1);
                    break;
            }
        }

        link.CorrectPosition(Vector2.Clamp(link.Position, min, Vector2.Max(min, max)));
    }
}
