using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Byte.InventoryAndHud;


public class InventoryData
{
    public int Rupees { get; set; } = 0;
    public int Keys { get; set; } = 0;
    public int Bombs { get; set; } = 0;

    public int MaxHalfHearts { get; set; } = 6;
    public int CurrentHalfHearts { get; set; } = 6;

    public bool HasMap { get; set; } = false;
    public bool HasCompass { get; set; } = false;

    public bool HasBoomerang { get; set; } = false;
    public bool HasBomb { get; set; } = false;
    public bool HasBow { get; set; } = false;

    public bool HasBlueSpell { get; set; } = false;
    public bool HasRedSpell { get; set; } = false;
    public bool HasGreenSpell { get; set; } = false;
    public bool HasYellowSpell { get; set; } = false;

    public bool HasSword { get; set; } = true;

    public Collection<Point> VisitedRooms { get; private set; } = new Collection<Point>();
    public Point CurrentRoomCoords { get; set; } = new Point(0, 0);

}
