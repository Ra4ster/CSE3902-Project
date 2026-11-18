using Microsoft.Xna.Framework;

namespace Byte.Command
{
    // debug only, jumps to the next room without using a door
    public class NextRoomCommand : ICommand
    {
        private readonly ByteGame game;

        public NextRoomCommand(ByteGame game)
        {
            this.game = game;
        }

        public void Execute(GameTime gameTime) => game.NextRoom();
    }
}
