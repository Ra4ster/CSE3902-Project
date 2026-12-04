using System.Collections.ObjectModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Byte.Controller;

/// <summary>
/// Controls key input.
/// </summary>
public class KeyboardController : IController
{
    private readonly Queue<KeyEvent> _events = new();
    private readonly Dictionary<KeyEvent, Collection<ICommand>> _bindings = new();
    private readonly List<Sequence> _sequences = new();
    private readonly List<(KeyEvent e, double time)> _history = new();

    public const double SEQUENCE_TIMEOUT = 1.5;

    public KeyboardState _currentState;
    public Keys[] PressedKeys() => _currentState.GetPressedKeys();
    private KeyboardState _previousState;

    public KeyboardController()
    {
        _currentState = Keyboard.GetState();
    }

    public KeyboardController(Dictionary<KeyEvent, Collection<ICommand>> bindings)
    {
        this._bindings = bindings;
        _currentState = Keyboard.GetState();
    }

    public void On(KeyEvent e, ICommand command)
    {
        if (!_bindings.TryGetValue(e, out var list))
            _bindings[e] = list = new Collection<ICommand>();

        list!.Add(command);
    }

    public void OnSequence(KeyEvent[] pattern, ICommand command)
    {
        _sequences.Add(new Sequence { pattern = pattern, callback = command });
    }

    public void Update(GameTime gameTime)
    {
        _previousState = _currentState;
        _currentState = Keyboard.GetState();
        FillQueue();

        double now = gameTime.TotalGameTime.TotalSeconds;
        while (_events.TryDequeue(out KeyEvent e))
        {
            if (_bindings.TryGetValue(e, out var commands))
            {
                foreach (var command in commands.ToList())
                    command.Execute(gameTime);

                if (e.State != KeyState.PRESSED) continue;
                _history.Add((e, gameTime.TotalGameTime.TotalSeconds));
                _ = _history.RemoveAll(x => gameTime.TotalGameTime.TotalSeconds - x.time > SEQUENCE_TIMEOUT);

                foreach (var sequence in _sequences)
                {
                    int n = sequence.pattern.Length;
                    if (_history.Count >= n &&
                        _history.Skip(_history.Count - n).Select(x => x.e).SequenceEqual(sequence.pattern))
                    {
                        sequence.callback.Execute(gameTime);
                        _history.Clear();
                        break;
                    }
                }
            }
        }
    }

    private void FillQueue()
    {
        foreach (Keys key in _currentState.GetPressedKeys())
        {
            if (_previousState.IsKeyUp(key))
                _events.Enqueue(new KeyEvent(key, KeyState.PRESSED));
            _events.Enqueue(new KeyEvent(key, KeyState.HELD));
        }
        foreach (Keys key in _previousState.GetPressedKeys())
        {
            if (_currentState.IsKeyUp(key))
                _events.Enqueue(new KeyEvent(key, KeyState.RELEASED));
            _events.Enqueue(new KeyEvent(key, KeyState.HELD));
        }
    }
}