using Byte.Animations;
using Byte.Collidable;
using Byte.InventoryAndHud;
using Byte.Player;
using Byte.Projectile;
using Byte.Rooms;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Byte.Drawing
{
    public sealed class DrawSystem
    {
        private static readonly Rectangle RoomFrame = new(520, 11, 256, 176);
        private const float Half = 0.5f;
        private readonly Texture2D pixel;
        private readonly SpriteFont font;

        private static readonly RasterizerState ClipRasterizer = new() { ScissorTestEnable = true };
        public readonly GraphicsDevice device;
        public readonly SpriteBatch painter;
        private readonly BoundingBoxDrawer boundingBoxDrawer;
        private Matrix spriteTransform = Matrix.Identity;

        public DrawSystem(GraphicsDevice device, SpriteBatch painter, SpriteFont font)
        {
            this.device = device;
            this.painter = painter;
            this.font = font;
            pixel = new Texture2D(device, 1, 1);
            pixel.SetData(new[] { Color.White });
            boundingBoxDrawer = new BoundingBoxDrawer(device);
        }

        public void SetSpriteTransform(Matrix transform) => spriteTransform = transform;

        public void Begin(Vector2 translation, Rectangle? clip = null)
        {
            device.ScissorRectangle = ToBackBuffer(clip ?? GameConstants.WINDOW_SIZE);
            painter.Begin(
                sortMode: SpriteSortMode.Deferred,
                blendState: BlendState.NonPremultiplied,
                samplerState: SamplerState.PointClamp,
                rasterizerState: ClipRasterizer,
                transformMatrix: Matrix.CreateTranslation(translation.X, translation.Y, 0f) * spriteTransform);
        }

        public void Fill(Rectangle area, Color color)
        {
            BeginScreen();
            painter.Draw(pixel, area, color);
            EndBatch();
        }

        public void FillScreen(Color color) => Fill(GameConstants.WINDOW_SIZE, color);

        public float DrawCenteredText(string text, float centerY, Color color, float scale)
        {
            Vector2 size = font.MeasureString(text) * scale;
            Vector2 position = new((GameConstants.WINDOW_SIZE.Width - size.X) * Half, centerY - size.Y * Half);
            BeginScreen();
            painter.DrawString(font, text, position, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            EndBatch();
            return position.X;
        }

        public void DrawTextAt(string text, float left, float centerY, Color color, float scale)
        {
            float height = font.MeasureString(text).Y * scale;
            BeginScreen();
            painter.DrawString(font, text, new Vector2(left, centerY - height * Half), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            EndBatch();
        }

        public void BeginScreen() => Begin(Vector2.Zero);

        public void EndBatch() => painter.End();

        public void DrawRoom(IRoom room)
        {
            BackgroundManager.Instance.Draw(room.Background, painter);
            if (room.HasFrame)
            {
                // Draw room frame:
                Vector2 framePosition = new(
                    -2 * RoomGrid.TILE_WORLD_SIZE,
                    -2 * RoomGrid.TILE_WORLD_SIZE
                );
                painter.Draw(
                    GameAssets.Instance.BlockSheet,
                    framePosition,
                    RoomFrame,
                    Color.White,
                    0f, Vector2.Zero,
                    GameConstants.SCALE,
                    SpriteEffects.None,
                    0f);
            }

            foreach (var block in room.Blocks) block.Draw(painter);
            foreach (var item in room.Items) item.Draw(painter);
            foreach (var enemy in room.Enemies) enemy.Draw(painter);
            foreach (var doorWall in room.DoorWalls) doorWall.Draw(painter);
            foreach (var door in room.Doors) door.Draw(painter);
        }

        public void DrawLink(Link link)
        {
            Color original = link.currentSprite.Color;
            if (link.IsInvulnerable)
                link.currentSprite.Color = Color.LightBlue;
            link.currentSprite.Draw(painter);
            link.currentSprite.Color = original;
        }

        public void DrawScene(
            IRoom room,
            Link link,
            ProjectileManager projectileManager,
            SpriteFont statusFont,
            bool drawBoundingBoxes,
            Vector2 cameraOffset)
        {
            Begin(RoomLayout.RoomOffset(room) + cameraOffset);

            DrawRoom(room);
            DrawLink(link);
            projectileManager.Draw(painter);
            AnimationManager.Instance.Draw(painter);
            if (drawBoundingBoxes)
            {
                boundingBoxDrawer.Draw(painter, link.BoundingBox, Color.Red);
                if (!link.Sword.BoundingBox.IsEmpty)
                    boundingBoxDrawer.Draw(painter, link.Sword.BoundingBox, Color.Yellow);

                foreach (ICollidable collidable in room.Collidables)
                    boundingBoxDrawer.Draw(painter, collidable.BoundingBox, BoundingBoxColor(collidable));

                foreach (ICollidable projectile in projectileManager.Projectiles)
                    boundingBoxDrawer.Draw(painter, projectile.BoundingBox, Color.Cyan);
            }

            const float stringScale = 1.5f;
            const int startY = 60;
            painter.DrawString(
                statusFont,
                $"{room.Name}   HP: {link.Health:0.0}   Hits taken: {link.HitsTaken}",
                new Vector2(20, GameConstants.WINDOW_SIZE.Height - startY),
                Color.Black,
                0f,
                Vector2.Zero,
                stringScale,
                SpriteEffects.None,
                0f);

            EndBatch();
        }

        public void DrawLink(Link link, IRoom room, Vector2 cameraOffset)
        {
            DrawLink(link, link.Position + RoomLayout.RoomOffset(room) + cameraOffset);
        }

        public void DrawLink(Link link, Vector2 worldPosition, Rectangle? clip = null)
        {
            Begin(worldPosition - link.Position, clip);
            DrawLink(link);
            EndBatch();
        }

        public void DrawRoom(IRoom room, Vector2 shift, Rectangle clip)
        {
            Begin(RoomLayout.RoomOffset(room) + shift, clip);
            DrawRoom(room);
            EndBatch();
        }

        internal void DrawHud(InventoryAndHUDGraphics inventoryGraphics, string currentRoomName, float slideOffset)
        {
            Begin(Vector2.Zero);
            inventoryGraphics.Draw(painter, slideOffset, currentRoomName);
            EndBatch();
        }

        private static Color BoundingBoxColor(ICollidable collidable)
        {
            string type = collidable.Properties.Type;
            if (type == CollidableTypes.Door)
                return Color.Blue;
            if (type == CollidableTypes.ItemPickup)
                return Color.Magenta;
            if (type == CollidableTypes.Enemy)
                return Color.Orange;
            if (!collidable.Properties.BlocksPlayer)
                return Color.LightGreen;
            return Color.Green;
        }

        private Rectangle ToBackBuffer(Rectangle area)
        {
            Vector2 topLeft = Vector2.Transform(new Vector2(area.Left, area.Top), spriteTransform);
            Vector2 bottomRight = Vector2.Transform(new Vector2(area.Right, area.Bottom), spriteTransform);
            Rectangle pixels = new Rectangle((int)topLeft.X, (int)topLeft.Y,
                (int)Math.Ceiling(bottomRight.X - topLeft.X), (int)Math.Ceiling(bottomRight.Y - topLeft.Y));
            return Rectangle.Intersect(pixels, device.Viewport.Bounds);
        }
    }
}
