using Byte.Core.Rooms;
using Byte.Player;
using Byte.Projectile;
using Byte.Rooms;
using Byte.Sounds;
using Byte.Sprite.Enemy;
using Byte.States;
using Microsoft.Xna.Framework;

namespace Byte.Collidable
{

    public class CollisionSystem
    {
        private readonly Link _link;
        private readonly CollisionDispatcher _dispatcher;
        private readonly CollisionDetector detector = new CollisionDetector();
        private Door? pendingDoor;

        public CollisionSystem(
            IEnumerable<IRoom> rooms,
            Link player,
            CollisionDispatcher dispatcher
        )
        {
            this._link = player;
            this._dispatcher = dispatcher;

            foreach (IRoom room in rooms)
            {
                foreach (Door door in room.Doors)
                {
                    door.Properties.OnCollide = _ =>
                    {
                        if (door.CanEnter)
                            pendingDoor = door;
                    };
                }
            }
        }

        public Door? ProcessCollisions(IRoom currentRoom)
        {
            // Resolve barriers first, so body and sword contacts use the corrected position.
            foreach (ICollidable block in currentRoom.Blocks.OfType<ICollidable>())
                DispatchPair(_link, block);
            Vector2 roomOffset = RoomLayout.RoomOffset(currentRoom);
            Rectangle visibleWorldBounds = new(
                (int)-roomOffset.X,
                (int)-roomOffset.Y,
                GameConstants.WINDOW_SIZE.Width,
                GameConstants.WINDOW_SIZE.Height);
            LinkCollisionHandler.ClampToRoom(_link, visibleWorldBounds);
            LinkCollisionHandler.ClampToRoom(_link, currentRoom.Bounds, currentRoom.Doors);

            foreach (Door door in currentRoom.Doors)
            {
                if (door.State != DoorState.Locked)
                    continue;

                Rectangle edge = door.doorDirection switch
                {
                    DoorDirection.North => new Rectangle(door.BoundingBox.X, currentRoom.Bounds.Top - 4, door.BoundingBox.Width, 8),
                    DoorDirection.South => new Rectangle(door.BoundingBox.X, currentRoom.Bounds.Bottom - 4, door.BoundingBox.Width, 8),
                    DoorDirection.West => new Rectangle(currentRoom.Bounds.Left - 4, door.BoundingBox.Y, 8, door.BoundingBox.Height),
                    DoorDirection.East => new Rectangle(currentRoom.Bounds.Right - 4, door.BoundingBox.Y, 8, door.BoundingBox.Height),
                    _ => Rectangle.Empty
                };

                if (!edge.IsEmpty && _link.BoundingBox.Intersects(edge))
                    GameEvents.RaiseDoorBumped(door);
            }

            foreach (ICollidable block in currentRoom.Blocks.OfType<ICollidable>())
            {
                foreach (IProjectile projectile in ProjectileManager.Instance.Projectiles)
                    DispatchPair(block, projectile);
                foreach (AbstractEnemy enemy in currentRoom.Enemies)
                    if (!enemy.IsSpawning)
                        DispatchPair(enemy, block);
            }

            foreach (Bomb bomb in ProjectileManager.Instance.Projectiles.OfType<Bomb>())
            {
                if (!bomb.IsExploding)
                    continue;

                foreach (Door bombableDoor in currentRoom.Doors)
                    if (bomb.BoundingBox.Intersects(bombableDoor.InteractionBounds(currentRoom.Bounds)) &&
                        bombableDoor.TryBlowOpen())
                        SoundManager.Instance.PlaySound("Secret");
            }

            var collidables = new List<ICollidable> { _link };
            collidables.AddRange(currentRoom.Enemies.Where(enemy => !enemy.IsSpawning));
            collidables.AddRange(currentRoom.Items);
            collidables.AddRange(currentRoom.Doors);
            collidables.AddRange(ProjectileManager.Instance.Projectiles);

            _link.Sword.Update(_link);
            if (!_link.Sword.BoundingBox.IsEmpty)
                collidables.Add(_link.Sword);
            DispatchCollisions(collidables);

            Door? requestedDoor = pendingDoor;
            pendingDoor = null;
            return requestedDoor;
        }

        private void DispatchCollisions(IReadOnlyList<ICollidable> collidables)
        {
            foreach (var collision in detector.DetectCollisions(collidables))
                _dispatcher.Dispatch(collision.A, collision.B, collision.Side);
        }

        private void DispatchPair(ICollidable a, ICollidable b)
        { // Checks pair without object creation
            Rectangle boxA = a.BoundingBox;
            Rectangle boxB = b.BoundingBox;
            if (!boxA.Intersects(boxB))
                return;

            CollisionSide side = CollisionDetector.GetCollisionSide(
                    boxA, boxB,
                    Rectangle.Intersect(boxA, boxB));
            _dispatcher.Dispatch(a, b, side);
        }

    };
}
