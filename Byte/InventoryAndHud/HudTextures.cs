using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Byte.Map;
using Microsoft.Xna.Framework;

namespace InventoryAndHud;
internal class HudTextures
{
    public Texture2D SpriteSheet { get; }
    public Texture2D ItemSheet { get; }
    public SpriteFont Font { get; }
    public Texture2D BlackPixel { get; }
    public Texture2D MapPixel { get; }

    public HudTextures(
        Texture2D itemSheet,
        Texture2D spriteSheet,
        SpriteFont font)
    {
        ItemSheet = itemSheet ?? throw new ArgumentNullException(nameof(itemSheet));
        SpriteSheet = spriteSheet ?? throw new ArgumentNullException(nameof(spriteSheet));
        Font = font ?? throw new ArgumentNullException(nameof(font));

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