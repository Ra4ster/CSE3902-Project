using Byte.Spells;
using Microsoft.Xna.Framework;

namespace Byte.InventoryAndHud
{
    internal static class HudSpriteGetter
    {
        private static readonly Rectangle BoomerangRect = new Rectangle(129, 3, 5, 8);
        private static readonly Rectangle BombRect = new Rectangle(136, 0, 8, 16);
        private static readonly Rectangle BowRect = new Rectangle(144, 0, 8, 16);
        private static readonly Rectangle SwordRect = new Rectangle(104, 0, 8, 16);

        private static readonly Rectangle yellowSpellRect = new Rectangle(1, 1, 16, 16);

        private static readonly Rectangle redSpellRect = new Rectangle(18, 1, 16, 16);
        private static readonly Rectangle greenSpellRect = new Rectangle(36, 1, 16, 16);

        private static readonly Rectangle blueSpellRect = new Rectangle(54, 1, 16, 16);


        public static Rectangle GetHeartRect(int currentHalfHearts, int containerIndex)
        {
            int remainingHalfHearts = currentHalfHearts - (containerIndex * HudLayout.HalfHeartsPerContainer);

            if (remainingHalfHearts >= HudLayout.HalfHeartsPerContainer)
                return HudLayout.FullHeartRect;

            return remainingHalfHearts == 1
                ? HudLayout.HalfHeartRect
                : HudLayout.EmptyHeartRect;
        }

        public static Rectangle GetItemRect(ItemType itemType)
        {
            return itemType switch
            {
                ItemType.Boomerang => BoomerangRect,
                ItemType.Bomb => BombRect,
                ItemType.Bow => BowRect,
                ItemType.Sword => SwordRect,
                _ => Rectangle.Empty
            };
        }

        public static Rectangle GetSpellRect(SpellType spellType)
        {
            return spellType switch
            {
                SpellType.Red => redSpellRect,
                SpellType.Blue => blueSpellRect,
                SpellType.Green => greenSpellRect,
                SpellType.Yellow => yellowSpellRect,
                _ => Rectangle.Empty
            };
        }
    }
}