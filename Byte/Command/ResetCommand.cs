using Microsoft.Xna.Framework;

namespace Byte.Command
{
    // reloads the whole level, every object is rebuilt from the dungeon
    public class ResetCommand : ICommand
    {
        private readonly ByteGame game;

        public ResetCommand(ByteGame game)
        {
            this.game = game;
        }

        public void Execute(GameTime _)
        {
            game.RequestReset();
        }
    }
}
