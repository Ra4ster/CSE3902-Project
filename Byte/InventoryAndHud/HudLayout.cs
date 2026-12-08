using Microsoft.Xna.Framework;
namespace Byte.InventoryAndHud;

internal static class HudLayout
{
    public static readonly Vector2 ScaleVector = new Vector2(GameConstants.SCALE, GameConstants.SCALE);

    public static readonly Rectangle HudBgRect = new Rectangle(258, 11, 256, 55);
    public static readonly Rectangle InvBgRect = new Rectangle(1, 11, 255, 87);
    public static readonly Rectangle MapBgRect = new Rectangle(258, 112, 255, 87);
    public static readonly Rectangle CursorSelectRectangle = new Rectangle(519, 137, 16, 16);

    public static readonly Rectangle FullHeartRect = new Rectangle(645, 117, 8, 8);
    public static readonly Rectangle HalfHeartRect = new Rectangle(636, 117, 8, 8);
    public static readonly Rectangle EmptyHeartRect = new Rectangle(627, 117, 8, 8);
    public static readonly Rectangle MapIconRect = new Rectangle(88, 0, 8, 16);
    public static readonly Rectangle CompassIconRect = new Rectangle(258, 0, 16, 16);

    public const int HeartsPerRow = 8;
    public const int HeartSize = 8;
    public const int HalfHeartsPerContainer = 2;

    public const int LowerMapPos = 4;
    public const int LowerMapWidth = 87;
    public const int LowerMapHeight = 47;

    public static readonly Vector2 MapInvOffset = new Vector2(44f, 118f);
    public static readonly Vector2 CompassInvOffset = new Vector2(44f, 150f);
    public static readonly Vector2 RupeesOffset = new Vector2(95f, 16f);
    public static readonly Vector2 KeysOffset = new Vector2(95f, 32f);
    public static readonly Vector2 BombsOffset = new Vector2(95f, 40f);
    public static readonly Vector2 BItemHudOffset = new Vector2(126f, 24f);
    public static readonly Vector2 AItemHudOffset = new Vector2(153f, 24f);
    public static readonly Vector2 HeartsStartOffset = new Vector2(176f, 24f);
    public static readonly Vector2 SpellInventoryOffset = new Vector2(128f, 68f);
    public static readonly Vector2 BItemInvOffset = new Vector2(65f, 50f);
    public static readonly Vector2 ItemGridOrigin = new Vector2(128f, 28f);
    public static readonly Vector2 CursorOrigin = new Vector2(125f, 28f);
    public static readonly Vector2 ItemGridSpacing = new Vector2(24f, 24f);
    public static readonly Vector2 UpperMapOffset = new Vector2(
        864f / GameConstants.SCALE,
        516f / GameConstants.SCALE);

    public const float MaxSlideOffset = 174f * GameConstants.SCALE;
    public const float HudHeight = 55f * GameConstants.SCALE;

    public static Rectangle GetLowerMapBounds()
    {
        return new Rectangle(
            (int)(LowerMapPos * GameConstants.SCALE),
            (int)(LowerMapPos * GameConstants.SCALE),
            (int)(LowerMapWidth * GameConstants.SCALE),
            (int)(LowerMapHeight * GameConstants.SCALE));
    }

    public static Vector2 ToScreenPos(Vector2 origin, Vector2 unscaledOffset)
    {
        return origin + unscaledOffset * ScaleVector;
    }
}