using Byte.Collidable;
using Byte.Command;
using Byte.Item;
using Byte.Projectile;
using Byte.Spells;
using Byte.States;
using System;
using System.Collections.Generic;
using System.Text;

namespace Byte.InventoryAndHud
{
    public sealed class InventoryManager : IDisposable
    {
        private readonly SelectionController selectionController;
        private readonly InventoryData inventoryData;

        public InventoryManager(InventoryData invData, SelectionController selectionController)
        {
            this.selectionController = selectionController;
            this.inventoryData = invData;
            GameEvents.ItemPickedUp += HandleItemPickUp;
            GameEvents.SpellUnlocked += HandleSpellDiscovery;
            UseProjectileCommand.OnProjectileFired += HandleProjectileFired;
        }

        public void Dispose()
        {
            GameEvents.ItemPickedUp -= HandleItemPickUp;
            GameEvents.SpellUnlocked -= HandleSpellDiscovery;
            UseProjectileCommand.OnProjectileFired -= HandleProjectileFired;
        }

        public bool CanUseItem(IProjectile projectile)
        {
            return projectile switch
            {
                Projectile.Bomb => inventoryData.Bombs > 0,
                Projectile.Arrow => inventoryData.HasBow && inventoryData.Rupees > 0,
                Projectile.Boomerang => inventoryData.HasBoomerang,
                _ => true
            };
        }

        private void HandleItemPickUp(IItem item)
        {
            switch (item)
            {
                case Rupee:
                    inventoryData.Rupees++;
                    break;
                case Item.Bomb:
                    inventoryData.Bombs++;
                    inventoryData.HasBomb = true;
                    break;
                case Item.Boomerang:
                    inventoryData.HasBoomerang = true;
                    break;
                case Bow:
                    inventoryData.HasBow = true;
                    break;
                case Key:
                    inventoryData.Keys++;
                    break;
                case Item.Map:
                    inventoryData.HasMap = true;
                    break;
                case Item.Compass:
                    inventoryData.HasCompass = true;
                    break;
            }
        }

        private void HandleSpellDiscovery(SpellType spellType)
        {
            switch (spellType)
            {
                case SpellType.Red:
                    inventoryData.HasRedSpell = true; 
                    break;
                case SpellType.Green:
                    inventoryData.HasGreenSpell = true;
                    break;
                case SpellType.Blue:
                    inventoryData.HasBlueSpell = true;
                    break;
                case SpellType.Yellow:
                    inventoryData.HasYellowSpell = true;
                    break;
            }
        }

        private void HandleProjectileFired(IProjectile item)
        {
            if (item is Projectile.Bomb)
            {
                inventoryData.Bombs--;
                if (inventoryData.Bombs <= 0)
                {
                    inventoryData.Bombs = 0;
                    inventoryData.HasBomb = false;
                    if (selectionController.EquippedItem == ItemType.Bomb)
                    {
                        selectionController.UnequipItem();
                    }
                }
            }
            else if (item is Projectile.Arrow)
            {
                inventoryData.Rupees--;
                if (inventoryData.Rupees <= 0)
                {
                    inventoryData.Rupees = 0;
                }
                if (selectionController.EquippedItem == ItemType.Bow && inventoryData.Rupees <= 0)
                {
                    selectionController.UnequipItem();
                }
            }
        }
    }
}