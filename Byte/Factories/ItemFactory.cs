using Byte.Item;
using Byte.Sprite;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Byte.Factory
{
    public class ItemFactory : IFactory<ItemFactoryData, IItem>
    {

        private readonly Texture2D tileSheet = GameAssets.Instance.ItemSheet;

        private readonly Texture2D spellSheet = GameAssets.Instance.SpellSheet;
        const float itemSize = 5f;

        public ItemFactory()
        {
        }

        public IItem Create(ItemFactoryData data) => data.Type switch
        {
            "Rupee" => CreateRupee(data.Position),
            "Heart" => CreateHeart(data.Position),
            "Bomb" => CreateBomb(data.Position),
            "Bow" => CreateBow(data.Position),
            "Boomerang" => CreateBoomerang(data.Position),
            "Key" => CreateKey(data.Position),
            "Map" => CreateMap(data.Position),
            "Compass" => CreateCompass(data.Position),
            "Triforce" => CreateTriforce(data.Position),
            _ => throw new InvalidDataException($"Could not find item data with type: {data.Type}")
        };

        // hitbox size = frame size after scaling
        private static Point ScaledSize(Rectangle frame, float scale) =>
            new Point((int)(frame.Width * scale), (int)(frame.Height * scale));

        public IItem CreateRupee(Vector2 position)
        {
            Rectangle[] rupeeFrames =
            {
                new Rectangle(72, 0, 8, 16),
                new Rectangle(72, 16, 8, 16)
            };

            AnimatedSprite rupeeSprite = new AnimatedSprite(
                tileSheet,
                ref position,
                Color.White,
                rupeeFrames,
                1f,
                5f
            );

            return new Rupee(rupeeSprite, position, ScaledSize(rupeeFrames[0], itemSize));
        }

        public IItem CreateHeart(Vector2 position)
        {
            Rectangle[] heartFrames =
            {
                new Rectangle(0, 0, 7, 7), //red frame
                new Rectangle(0, 8, 7, 7) //blue frame
            };


            AnimatedSprite HeartSprite = new AnimatedSprite(
                tileSheet,
                ref position,
                Color.White,
                heartFrames,
                1f,
                5f
            );

            return new Heart(HeartSprite, position, ScaledSize(heartFrames[0], itemSize));
        }
        public IItem CreateBomb(Vector2 position)
        {
            Rectangle bombFrame = new Rectangle(136, 0, 8, 16);
            StaticSprite BombSprite = new StaticSprite(
                tileSheet,
                position,
                Color.White,
                bombFrame,
                5f
            );

            return new Bomb(BombSprite, position, ScaledSize(bombFrame, itemSize));
        }
        public IItem CreateBow(Vector2 position)
        {
            Rectangle bowFrame = new Rectangle(144, 0, 8, 16);
            StaticSprite BowSprite = new StaticSprite(
                tileSheet,
                position,
                Color.White,
                bowFrame,
                5f
            );
            return new Bow(BowSprite, position, ScaledSize(bowFrame, itemSize));
        }

        public IItem CreateBoomerang(Vector2 position)
        {
            Rectangle[] boomerangFrames =
            {
                new Rectangle(129, 3, 5, 8), // brown frame
                new Rectangle(129, 19, 5, 8) //blue frame
            };

            AnimatedSprite boomerangSprite = new AnimatedSprite(
                tileSheet,
                ref position,
                Color.White,
                boomerangFrames,
                1f,
                5f
            );

            return new Boomerang(boomerangSprite, position, ScaledSize(boomerangFrames[0], itemSize));
        }

        public IItem CreateKey(Vector2 position)
        {
            Rectangle keyFrame = new Rectangle(240, 0, 8, 16);
            StaticSprite keySprite = new StaticSprite(
                tileSheet,
                position,
                Color.White,
                keyFrame,
                5f
            );
            return new Key(keySprite, position, ScaledSize(keyFrame, itemSize));
        }

        public IItem CreateMap(Vector2 position)
        {
            Rectangle mapFrame = new Rectangle(88, 0, 8, 16);
            StaticSprite mapSprite = new StaticSprite(
                tileSheet,
                position,
                Color.White,
                mapFrame,
                5f
            );
            return new Byte.Item.Map(mapSprite, position, ScaledSize(mapFrame, itemSize));
        }

        public IItem CreateCompass(Vector2 position)
        {

            Rectangle compassFrame = new Rectangle(258, 0, 16, 16);

            StaticSprite compassSprite = new StaticSprite(
                    tileSheet,
                    position,
                    Color.White,
                    compassFrame,
                    5f
                );
            return new Compass(compassSprite, position, ScaledSize(compassFrame, itemSize));
        }

        public IItem CreateTriforce(Vector2 position)
        {
            Rectangle[] triforceFrames =
            {
                new Rectangle(275, 3, 10, 10),
                new Rectangle(275, 19, 10, 10)
            };

            AnimatedSprite triforceSprite = new AnimatedSprite(
                tileSheet,
                ref position,
                Color.White,
                triforceFrames,
                0.5f,
                5f
            );

            return new Triforce(triforceSprite, position, ScaledSize(triforceFrames[0], itemSize));
        }

        public IItem CreateGreenSpell(Vector2 position)
        {
            Rectangle greenSpellFrame = new Rectangle(36, 1, 16, 16);

            StaticSprite greenSpellSprite = new StaticSprite(
                spellSheet,
                position,
                Color.White,
                greenSpellFrame,
                5f
            );

            return new GreenSpell(greenSpellSprite, position, ScaledSize(greenSpellFrame, itemSize), true);

        }
    }
}
