using Byte.Spells;
using Byte.States;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Byte.Controller;

// watches the last few arrow presses and unlocks a spell when they match its code
public class SpellCodeController : IController
{
    private static readonly Keys[] CODE_KEYS = [Keys.Up, Keys.Down, Keys.Left, Keys.Right];

    private readonly SpellBook spellBook;
    private readonly Queue<Keys> recentPresses = new();
    private KeyboardState previousState;

    public SpellCodeController(SpellBook spellBook)
    {
        this.spellBook = spellBook;
        previousState = Keyboard.GetState();
    }

    public void Update(GameTime gameTime)
    {
        KeyboardState currentState = Keyboard.GetState();

        foreach (Keys key in CODE_KEYS)
        {
            if (currentState.IsKeyDown(key) && previousState.IsKeyUp(key))
                AddPress(key);
        }

        previousState = currentState;
    }

    private void AddPress(Keys key)
    {
        recentPresses.Enqueue(key);
        if (recentPresses.Count > SpellConstants.CODE_LENGTH)
            _ = recentPresses.Dequeue();

        foreach (KeyValuePair<SpellType, Keys[]> code in SpellConstants.Codes)
        {
            if (recentPresses.SequenceEqual(code.Value) && spellBook.Unlock(code.Key))
            {
                GameEvents.RaiseSpellUnlocked(code.Key);
                recentPresses.Clear();
                return;
            }
        }
    }
}
