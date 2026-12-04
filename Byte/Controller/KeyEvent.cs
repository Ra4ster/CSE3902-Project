

using Microsoft.Xna.Framework.Input;

namespace Byte.Controller
{
    public enum KeyState { PRESSED, RELEASED, HELD }

    public class Sequence
    {
        public required KeyEvent[] pattern;
        public required ICommand callback;
    }
    public readonly record struct KeyEvent(Keys Key, KeyState State);
}