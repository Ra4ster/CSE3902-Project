using Byte.Controller;
using Microsoft.Xna.Framework.Input;

namespace Byte.States;

public static class StateInput
{
    public static KeyboardController PressOnly(Dictionary<Keys, ICommand> bindings)
    {
        KeyboardController keyboard = new();
        foreach ((Keys key, ICommand command) in bindings)
            keyboard.On(new KeyEvent(key, Controller.KeyState.PRESSED), command);
        return keyboard;
    }
}
