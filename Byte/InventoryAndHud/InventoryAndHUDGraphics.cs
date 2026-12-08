using Byte.Map;
using Byte.Spells;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Byte.InventoryAndHud
{
    internal sealed class InventoryAndHUDGraphics
    {
        private readonly HudTextures assets;
        private readonly InventoryData inventory;
        private readonly SelectionController selectionController;
        private readonly LowerMap lowerMap;
        private readonly UpperMap upperMap;

        public InventoryAndHUDGraphics(
            HudTextures assets,
            InventoryData inventory,
            SelectionController selectionController,
            LowerMap lowerMap,
            UpperMap upperMap)
        {
            this.assets = assets;
            this.inventory = inventory;
            this.selectionController = selectionController;
            this.lowerMap = lowerMap;
            this.upperMap = upperMap;
        }

        public void Draw(SpriteBatch spriteBatch, float slideOffset, string currentRoomName)
        {
            Vector2 inventoryPosition = new Vector2(0f, -HudLayout.MaxSlideOffset + slideOffset);
            Vector2 hudPosition = new Vector2(0f, slideOffset);

            DrawSlideBackdrop(spriteBatch, slideOffset, inventoryPosition);
            DrawInventoryScreen(spriteBatch, inventoryPosition);
            DrawHud(spriteBatch, hudPosition, currentRoomName);
        }

        private void DrawSlideBackdrop(SpriteBatch spriteBatch, float slideOffset, Vector2 inventoryPosition)
        {
            if (slideOffset <= 0f)
                return;

            Rectangle backdropRect = new Rectangle(
                0,
                (int)inventoryPosition.Y,
                GameConstants.WINDOW_SIZE.Width,
                (int)HudLayout.MaxSlideOffset);

            spriteBatch.Draw(assets.BlackPixel, backdropRect, Color.Black);
        }

        private void DrawHud(SpriteBatch spriteBatch, Vector2 hudPosition, string currentRoomName)
        {
            DrawSprite(spriteBatch, assets.SpriteSheet, hudPosition, HudLayout.HudBgRect);
            lowerMap.Draw(spriteBatch, currentRoomName, hudPosition, inventory.HasMap);

            DrawCounters(spriteBatch, hudPosition);
            DrawEquippedSlots(spriteBatch, hudPosition);
            DrawHearts(spriteBatch, hudPosition);
        }

        private void DrawCounters(SpriteBatch spriteBatch, Vector2 hudPosition)
        {
            spriteBatch.DrawString(assets.Font, $"X{inventory.Rupees}", HudLayout.ToScreenPos(hudPosition, HudLayout.RupeesOffset), Color.White);
            spriteBatch.DrawString(assets.Font, $"X{inventory.Keys}", HudLayout.ToScreenPos(hudPosition, HudLayout.KeysOffset), Color.White);
            spriteBatch.DrawString(assets.Font, $"X{inventory.Bombs}", HudLayout.ToScreenPos(hudPosition, HudLayout.BombsOffset), Color.White);
        }

        private void DrawEquippedSlots(SpriteBatch spriteBatch, Vector2 hudPosition)
        {
            DrawItem(spriteBatch, selectionController.EquippedItem, HudLayout.ToScreenPos(hudPosition, HudLayout.BItemHudOffset));
            DrawItem(spriteBatch, selectionController.EquippedAItem, HudLayout.ToScreenPos(hudPosition, HudLayout.AItemHudOffset));
        }

        private void DrawHearts(SpriteBatch spriteBatch, Vector2 hudPosition)
        {
            Vector2 heartStartPos = HudLayout.ToScreenPos(hudPosition, HudLayout.HeartsStartOffset);
            int maxContainers = inventory.MaxHalfHearts / HudLayout.HalfHeartsPerContainer;

            for (int i = 0; i < maxContainers; i++)
            {
                Rectangle heartRect = HudSpriteGetter.GetHeartRect(inventory.CurrentHalfHearts, i);
                int row = i / HudLayout.HeartsPerRow;
                int col = i % HudLayout.HeartsPerRow;
                Vector2 offset = new Vector2(col * HudLayout.HeartSize, row * HudLayout.HeartSize) * HudLayout.ScaleVector;

                DrawSprite(spriteBatch, assets.SpriteSheet, heartStartPos + offset, heartRect);
            }
        }

        private void DrawInventoryScreen(SpriteBatch spriteBatch, Vector2 inventoryPosition)
        {
            Vector2 mapPanelPosition = inventoryPosition + new Vector2(0f, HudLayout.InvBgRect.Height * GameConstants.SCALE);

            DrawSprite(spriteBatch, assets.SpriteSheet, inventoryPosition, HudLayout.InvBgRect);
            DrawSprite(spriteBatch, assets.SpriteSheet, mapPanelPosition, HudLayout.MapBgRect);

            upperMap.Draw(spriteBatch, HudLayout.ToScreenPos(inventoryPosition, HudLayout.UpperMapOffset));

            DrawCollectedMapAndCompassIcons(spriteBatch, inventoryPosition);
            DrawItem(spriteBatch, selectionController.EquippedItem, HudLayout.ToScreenPos(inventoryPosition, HudLayout.BItemInvOffset));
            DrawCursor(spriteBatch, inventoryPosition);
            DrawSelectableItems(spriteBatch, inventoryPosition);
            DraweSpells(spriteBatch, inventoryPosition);
        }

        private void DrawCollectedMapAndCompassIcons(SpriteBatch spriteBatch, Vector2 inventoryPosition)
        {
            if (inventory.HasMap)
            {
                DrawSprite(
                    spriteBatch,
                    assets.ItemSheet,
                    HudLayout.ToScreenPos(inventoryPosition, HudLayout.MapInvOffset),
                    HudLayout.MapIconRect);
            }

            if (inventory.HasCompass)
            {
                DrawSprite(
                    spriteBatch,
                    assets.ItemSheet,
                    HudLayout.ToScreenPos(inventoryPosition, HudLayout.CompassInvOffset),
                    HudLayout.CompassIconRect);
            }
        }

        private void DrawCursor(SpriteBatch spriteBatch, Vector2 inventoryPosition)
        {
            Point gridPos = selectionController.CursorGridPosition;
            Vector2 cursorOffset = HudLayout.CursorOrigin + new Vector2(
                gridPos.X * HudLayout.ItemGridSpacing.X,
                gridPos.Y * HudLayout.ItemGridSpacing.Y);

            DrawSprite(spriteBatch, assets.SpriteSheet, HudLayout.ToScreenPos(inventoryPosition, cursorOffset), HudLayout.CursorSelectRectangle);
        }

        private void DrawSelectableItems(SpriteBatch spriteBatch, Vector2 inventoryPosition)
        {
            if (inventory.HasBoomerang)
                DrawGridItem(spriteBatch, inventoryPosition, column: 0, HudSpriteGetter.GetItemRect(ItemType.Boomerang));

            if (inventory.HasBomb)
                DrawGridItem(spriteBatch, inventoryPosition, column: 1, HudSpriteGetter.GetItemRect(ItemType.Bomb));

            if (inventory.HasBow)
                DrawGridItem(spriteBatch, inventoryPosition, column: 2, HudSpriteGetter.GetItemRect(ItemType.Bow));
        }

        private void DrawGridItem(SpriteBatch spriteBatch, Vector2 inventoryPosition, int column, Rectangle sourceRect)
        {
            Vector2 gridOffset = HudLayout.ItemGridOrigin + new Vector2(column * HudLayout.ItemGridSpacing.X, 0f);
            DrawSprite(spriteBatch, assets.ItemSheet, HudLayout.ToScreenPos(inventoryPosition, gridOffset), sourceRect);
        }

        private void DrawItem(SpriteBatch spriteBatch, ItemType itemType, Vector2 screenPosition)
        {
            Rectangle sourceRect = HudSpriteGetter.GetItemRect(itemType);
            if (sourceRect != Rectangle.Empty)
            {
                DrawSprite(spriteBatch, assets.ItemSheet, screenPosition, sourceRect);
            }

        }

        private void DraweSpells(SpriteBatch spriteBatch, Vector2 inventoryPosition)
        {
            Vector2 basePos = HudLayout.ToScreenPos(inventoryPosition, HudLayout.SpellInventoryOffset);
            float spacingX = HudLayout.ItemGridSpacing.X * GameConstants.SCALE;
            int slotIndex = 0;

            if (inventory.HasRedSpell)
                DrawSpellAtSlot(spriteBatch, SpellType.Red, basePos, spacingX, slotIndex++);

            if (inventory.HasBlueSpell)
                DrawSpellAtSlot(spriteBatch, SpellType.Blue, basePos, spacingX, slotIndex++);

            if (inventory.HasGreenSpell)
                DrawSpellAtSlot(spriteBatch, SpellType.Green, basePos, spacingX, slotIndex++);

            if (inventory.HasYellowSpell)
                DrawSpellAtSlot(spriteBatch, SpellType.Yellow, basePos, spacingX, slotIndex++);
        }

        private void DrawSpellAtSlot(SpriteBatch spriteBatch, SpellType spellType, Vector2 basePos, float spacingX, int slotIndex)
        {
            Vector2 spellPos = basePos + new Vector2(slotIndex * spacingX, 0f);
            DrawSpell(spriteBatch, spellType, spellPos);
        }

        private void DrawSpell(SpriteBatch spriteBatch, SpellType spellType, Vector2 screenPosition)
        {
            Rectangle sourceRect = HudSpriteGetter.GetSpellRect(spellType);
            if (sourceRect != Rectangle.Empty)
            {
                DrawSprite(spriteBatch, assets.SpellSheet, screenPosition, sourceRect);
            }
        }

        private static void DrawSprite(SpriteBatch spriteBatch, Texture2D texture, Vector2 position, Rectangle sourceRect)
        {
            spriteBatch.Draw(
                texture,
                position,
                sourceRect,
                Color.White,
                0f,
                Vector2.Zero,
                GameConstants.SCALE,
                SpriteEffects.None,
                0f);
        }
    }
}