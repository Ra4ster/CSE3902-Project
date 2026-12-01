using Byte.Core.Rooms;
using Byte.InventoryAndHud;
using Byte.Player;
using Byte.Rooms;
using Byte.Sounds;
using Microsoft.Xna.Framework;

namespace Byte.Command
{
    public sealed class InteractWithDoorCommand : ICommand
    {
        private readonly RoomManager roomManager;
        private readonly Link link;
        private readonly InventoryData inventoryData;
        private readonly SoundManager soundManager;

        public InteractWithDoorCommand(
            RoomManager roomManager,
            Link link,
            InventoryData inventoryData,
            SoundManager soundManager)
        {
            this.roomManager = roomManager;
            this.link = link;
            this.inventoryData = inventoryData;
            this.soundManager = soundManager;
        }

        public void Execute(GameTime gameTime)
        {
            IRoom room = roomManager.CurrentRoom;
            Door? door = room.Doors.FirstOrDefault(candidate =>
                !candidate.CanEnter &&
                candidate.InteractionBounds(room.Bounds).Intersects(link.BoundingBox));

            if (door is null)
                return;

            if (door.State == DoorState.Locked && inventoryData.Keys > 0)
            {
                inventoryData.Keys--;
                _ = door.TryUnlock();
                soundManager.PlaySound("Door_Unlock");
            }
            else
                _ = door.TryOpen();
        }
    }
}
