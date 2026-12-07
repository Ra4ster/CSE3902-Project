using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace Byte.InventoryAndHud;

internal class HudTextures
{
    public Texture2D SpriteSheet { get; }
    public Texture2D ItemSheet { get; }

    public Texture2D SpellSheet { get; }
    public SpriteFont Font { get; }
    public Texture2D BlackPixel { get; }
    public Texture2D MapPixel { get; }

    public HudTextures(
        Texture2D itemSheet,
        Texture2D spriteSheet,
        Texture2D spellSheet,
        SpriteFont font)
    {
        ItemSheet = itemSheet;
        SpriteSheet = spriteSheet;
        Font = font;
        SpellSheet = spellSheet;

        GraphicsDevice device = SpriteSheet.GraphicsDevice;
        BlackPixel = CreateSolidPixel(device, Color.Black);
        MapPixel = CreateSolidPixel(device, Color.White);
    }


    private static Texture2D CreateSolidPixel(GraphicsDevice device, Color color)
    {
        Texture2D pixel = new Texture2D(device, 1, 1);
        pixel.SetData(new[] { color });
        return pixel;
    }
}