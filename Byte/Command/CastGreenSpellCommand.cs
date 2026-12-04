using Byte.Factory;
using Byte.Item;
using Byte.Player;
using Byte.Projectile;
using Byte.Spells;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace Byte.Command;

internal class CastGreenSpellCommand
{

    private readonly Link link;
    private readonly SpellBook spellBook;
    private readonly ItemFactory itemFactory;

    private bool isPlaced; 
    private TimeSpan? lastCast;

    IItem greenSpell;


    public CastGreenSpellCommand(Link link, SpellBook spellBook, ItemFactory itemFactory){
        this.link = link;
        this.spellBook = spellBook;
        this.itemFactory = itemFactory;
    }

    public void Execute(GameTime gameTime)
    {
        if (!isPlaced)
        {

            if (!spellBook.IsUnlocked(SpellType.Green))
                return;

            if (lastCast.HasValue && gameTime.TotalGameTime - lastCast.Value < SpellConstants.GREEN_COOLDOWN)
                return;

            lastCast = gameTime.TotalGameTime;
            ByteGame.soundManager.PlaySound("MagicalRod");

            greenSpell = itemFactory.CreateGreenSpell(link.Position);

            isPlaced = true;

        }
        else if (isPlaced)
        {
            link.Position = greenSpell.Position;
            greenSpell.Collect();
        }

    }
}


