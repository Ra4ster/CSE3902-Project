using System.Collections.ObjectModel;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Byte.Projectile;

// holds every projectile currently in the world and removes them once they expire
public class ProjectileManager
{
    private static readonly ProjectileManager instance = new();
    public static ProjectileManager Instance => instance;
    private readonly Collection<IProjectile> projectiles = new Collection<IProjectile>();

    public Collection<IProjectile> Projectiles => projectiles;

    public void Add(IProjectile projectile) => projectiles.Add(projectile);

    public void Clear()
    {
        foreach (IProjectile projectile in projectiles)
        {
            projectile.Expire();
            if (projectile is Boomerang) // Special case... not sure how else to do this
                ByteGame.soundManager.StopBoomerangSound(projectile);
        }
        projectiles.Clear();
    }

    public void Update(GameTime gameTime)
    {
        for (int i = projectiles.Count - 1; i >= 0; i--)
        {
            IProjectile projectile = projectiles[i];

            projectile.Update(gameTime);

            if (projectile.IsExpired || projectile.HasCollided)
            {
                if (projectile is Boomerang)
                    ByteGame.soundManager.StopBoomerangSound(projectile);

                projectiles.RemoveAt(i);
            }
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (IProjectile projectile in projectiles)
            projectile.Draw(spriteBatch);
    }
}
