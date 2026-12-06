using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Byte.Animations
{
    public class AnimationManager
    {
        public static AnimationManager Instance { get; } = new();
        private readonly List<IAnimation> active = new();

        public void Clear() => active.Clear();

        public void Update(GameTime gameTime)
        {
            for (int i = active.Count - 1; i >= 0; --i)
            {
                active[i].Update(gameTime);
                if (active[i].IsFinished) active.RemoveAt(i);
            }
        }

        public void Draw(SpriteBatch painter)
        {
            foreach (IAnimation a in active) a.Draw(painter);
        }

        public void Play(IAnimation animation)
        {
            active.Add(animation);
        }
    };
}
