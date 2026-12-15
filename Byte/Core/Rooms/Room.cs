
using Byte.Block;
using Byte.Collidable;
using Byte.Core.Rooms;
using Byte.Factory;
using Byte.Item;
using Byte.Sprite.Enemy;
using Byte.States;
using Microsoft.Xna.Framework;

namespace Byte.Rooms
{
    internal class Room : IRoom
    {
        private readonly List<AbstractEnemy> enemies = [];
        private readonly List<IBlock> blocks = [];
        private readonly List<IItem> items = [];
        private readonly List<Door> doors = [];
        private readonly List<DoorWall> doorWalls = [];

        public GridPosition? MapPosition { get; set; }

        public Rectangle Bounds { get; }

        public IReadOnlyList<AbstractEnemy> Enemies => enemies;
        public IReadOnlyList<IBlock> Blocks => blocks;
        public IReadOnlyList<IItem> Items => items;
        public IReadOnlyList<Door> Doors => doors;
        public IReadOnlyList<DoorWall> DoorWalls => doorWalls;
        public string Name { get; }
        public string Background { get; }
        public Vector2 PlayerSpawnPosition { get; }
        public bool IsStartingRoom { get; }
        public bool HasFrame { get; }

        public IEnumerable<ICollidable> Collidables =>
            blocks.OfType<ICollidable>()
                .Concat(enemies.Where(enemy => !enemy.IsSpawning))
                .Concat(items)
                .Concat(doors);

        public Room(RoomData data,
        IFactory<EnemyFactoryData, AbstractEnemy> enemyFactory,
        BlockFactory blockFactory,
        IFactory<ItemFactoryData, IItem> itemFactory)
        {
            Name = data.Name;
            Background = data.Background;
            MapPosition = data.MapPosition;
            PlayerSpawnPosition = RoomGrid.ToWorld(data.PlayerSpawn);
            IsStartingRoom = data.IsStartingRoom;
            HasFrame = data.HasFrame;
            Bounds = new Rectangle(0, 0,
            (int)(data.Width * RoomGrid.TILE_WORLD_SIZE),
            (int)(data.Height * RoomGrid.TILE_WORLD_SIZE));

            foreach ((string tileType, List<GridPosition> positions) in data.Tiles)
                foreach (GridPosition position in positions)
                {
                    IBlock block = blockFactory.Create(tileType, RoomGrid.ToWorld(position));
                    blocks.Add(block);
                }

            AddBoundary(data, blockFactory);

            foreach (EnemyData enemyData in data.Enemies)
            {
                EnemyFactoryData worldData = new EnemyFactoryData
                {
                    Type = enemyData.Type,
                    Position = RoomGrid.ToWorld(enemyData.Position),
                    Path = enemyData.Path?.Select(RoomGrid.ToWorld).ToArray(),
                    Speed = enemyData.Speed,
                    FrameDuration = enemyData.FrameDuration,
                    WaitDuration = enemyData.WaitDuration,
                    Scale = enemyData.Scale
                };
                AbstractEnemy enemy = enemyFactory.Create(worldData);
                enemy.Bounds = Bounds;
                enemies.Add(enemy);
            }

            foreach (ItemData itemData in data.Items)
            {
                ItemFactoryData worldData = new ItemFactoryData
                {
                    Type = itemData.Type,
                    Position = RoomGrid.ToWorld(itemData.Position)
                };
                IItem item = itemFactory.Create(worldData);
                items.Add(item);
            }
            DoorFactory doorFactory = new DoorFactory(GameAssets.Instance.BlockSheet);
            HashSet<DoorDirection> doorDirections = [];
            foreach (DoorData doorData in data.Doors)
            {
                if (!Enum.TryParse(doorData.Direction, true, out DoorDirection direction))
                    throw new InvalidDataException(
                        $"Room '{data.Name}' contains invalid door direction '{doorData.Direction}'.");

                _ = doorDirections.Add(direction);
                if (doorData.Type == DoorState.Wall)
                {
                    doorWalls.Add(doorFactory.CreateDoorWall(direction, doorData.Position));
                    continue;
                }

                Door door = doorFactory.CreateDoor(doorData);
                doors.Add(door);
            }
            foreach (DoorDirection direction in Enum.GetValues<DoorDirection>())
                if (HasFrame && direction is not (DoorDirection.Default or DoorDirection.Stairs) && !doorDirections.Contains(direction))
                {
                    GridPosition position = direction switch
                    {
                        DoorDirection.North => new GridPosition(data.Width / 2, 0),
                        DoorDirection.South => new GridPosition(data.Width / 2, data.Height - 1),
                        DoorDirection.West => new GridPosition(0, data.Height / 2),
                        DoorDirection.East => new GridPosition(data.Width - 1, data.Height / 2),
                        _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
                    };
                    doorWalls.Add(doorFactory.CreateDoorWall(direction, position));
                }
        }

        public void AddBlock(IBlock block)
        {
            ArgumentNullException.ThrowIfNull(block);
            blocks.Add(block);
        }

        public void AddItem(IItem item)
        {
            ArgumentNullException.ThrowIfNull(item);
            items.Add(item);
        }
        public void Update(GameTime gametime)
        {
            foreach (AbstractEnemy enemy in enemies)
                enemy.Update(gametime);
            foreach (AbstractEnemy enemy in enemies.Where(enemy => enemy.IsDefeated))
                GameEvents.RaiseEnemyKilled(enemy);
            _ = enemies.RemoveAll(enemy => enemy.IsDefeated);
            foreach (IBlock block in blocks)
                block.Update(gametime);
            _ = blocks.RemoveAll(block => block is SpellWallBlock { IsExpired: true });
            foreach (IItem item in items)
                item.Update(gametime);
            _ = items.RemoveAll(item => item.IsCollected);
        }

        private void AddBoundary(RoomData data, BlockFactory blockFactory)
        {
            void Add(float x, float y) =>
                blocks.Add(blockFactory.CreateBoundaryBlock(new Vector2(
                    x * RoomGrid.TILE_WORLD_SIZE,
                    y * RoomGrid.TILE_WORLD_SIZE)));

            for (int x = 0; x < data.Width; ++x)
            {
                if (!IsDoorOpening(data.Doors, x, -1, DoorDirection.North))
                    Add(x, -1);
                if (!IsDoorOpening(data.Doors, x, data.Height, DoorDirection.South))
                    Add(x, data.Height);
            }
            for (int y = 0; y < data.Height; ++y)
            {
                float shiftedY = y - 0.5f;
                if (!IsDoorOpening(data.Doors, -1, shiftedY, DoorDirection.West))
                    Add(-1, shiftedY);
                if (!IsDoorOpening(data.Doors, data.Width, shiftedY, DoorDirection.East))
                    Add(data.Width, shiftedY);
            }
        }

        private static bool IsDoorOpening(
            IEnumerable<DoorData> doors,
            float boundaryX,
            float boundaryY,
            DoorDirection direction)
        {
            foreach (DoorData door in doors)
            {
                if (door.Type == DoorState.Wall)
                    continue;

                if (!Enum.TryParse(door.Direction, true, out DoorDirection doorDirection) ||
                    doorDirection != direction)
                    continue;

                const float insetBottom = 0.5f;
                const float insetTop = 1.5f;

                if (direction is DoorDirection.North or DoorDirection.South)
                {
                    if (boundaryX >= door.Position.X - 1 && boundaryX < door.Position.X + 1)
                        return true;
                }
                else if (boundaryY >= door.Position.Y - insetBottom &&
                    boundaryY < door.Position.Y + insetTop)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
