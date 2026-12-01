using Microsoft.Xna.Framework;

namespace Byte.Command
{
    // debug only, jumps to the previous room without using a door
    public class PreviousRoomCommand : ICommand
    {
        private readonly ByteGame game;

        public PreviousRoomCommand(ByteGame game)
        {
            this.game = game;
        }

        public void Execute(GameTime gameTime) => game.PreviousRoom();
    }
}
