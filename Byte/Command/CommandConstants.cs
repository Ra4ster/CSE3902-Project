using Byte.Controller;
using Byte.Factory;
using Byte.InventoryAndHud;
using Byte.Player;
using Byte.Projectile;
using Byte.Rooms;
using Byte.Sounds;
using Byte.Spells;
using Byte.States;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using KeyState = Byte.Controller.KeyState;

namespace Byte.Command;

public static class CommandConstants
{
    public static void Configure(
        InputControllers inputControllers,
        ByteGame game,
        RoomManager roomManager,
        Link link,
        InventoryManager inventoryManager,
        InventoryData inventoryData,
        SelectionController selectionController,
        SoundManager soundManager,
        SpellBook spellBook)
    {
        inputControllers.Clear();
        KeyboardController keyboard = inputControllers.Keyboard;
        void Bind(Keys key, ICommand command, KeyState state = KeyState.PRESSED) => keyboard.On(new KeyEvent(key, state), command);

        ProjectileFactory projectileFactory = new(
            GameAssets.Instance.LinkSheet,
            GameAssets.Instance.BossSheet);
        ItemFactory itemFactory = new ItemFactory();

        ICommand openInventory = new ChangeStateCommand(
            game.StateMachine,
            () => new InventoryState(game));
        ICommand pause = new ChangeStateCommand(
            game.StateMachine,
            () => new PausedState(game));
        ICommand triggerWin = new TriggerWinCommand();
        ICommand attack = new AttackCommand(game, link);
        ICommand moveUp = new MoveUpCommand(game, link);
        ICommand moveDown = new MoveDownCommand(game, link);
        ICommand moveLeft = new MoveLeftCommand(game, link);
        ICommand moveRight = new MoveRightCommand(game, link);
        ICommand quit = new QuitCommand(game);
        ICommand reset = new ResetCommand(game);
        ICommand takeDamage = new PlayerTakeDamageCommand(link);
        ICommand nextRoom = new NextRoomCommand(game);
        ICommand previousRoom = new PreviousRoomCommand(game);
        ICommand toggleBoundingBoxes = new ToggleBoundingBoxesCommand();
        ICommand pauseMusic = new PauseMusicCommand();
        ICommand interactWithDoor = new InteractWithDoorCommand(
            roomManager,
            link,
            inventoryData,
            soundManager);
        ICommand useEquippedItem = CreateProjectileCommand(
            link,
            inventoryManager,
            inventoryData,
            selectionController,
            projectileFactory);
        ICommand castRedSpell = new CastRedSpellCommand(link, spellBook, projectileFactory);
        ICommand castGreenSpell = new CastGreenSpellCommand(game, link, spellBook, itemFactory);
        ICommand castBlueSpell = new CastBlueSpellCommand(link, spellBook);
        ICommand castYellowSpell = new CastYellowSpellCommand(
            roomManager,
            link,
            spellBook,
            new BlockFactory(GameAssets.Instance.BlockSheet));

        Bind(Keys.D0, quit);
        Bind(Keys.Q, quit);
        Bind(Keys.W, moveUp, KeyState.HELD);
        Bind(Keys.S, moveDown, KeyState.HELD);
        Bind(Keys.A, moveLeft, KeyState.HELD);
        Bind(Keys.D, moveRight, KeyState.HELD);
        Bind(Keys.Up, moveUp, KeyState.HELD);
        Bind(Keys.Down, moveDown, KeyState.HELD);
        Bind(Keys.Left, moveLeft, KeyState.HELD);
        Bind(Keys.Right, moveRight, KeyState.HELD);
        Bind(Keys.Z, attack);
        Bind(Keys.N, attack);
        Bind(Keys.R, reset);
        Bind(Keys.E, takeDamage);
        Bind(Keys.Enter, interactWithDoor);
        Bind(Keys.OemCloseBrackets, nextRoom);
        Bind(Keys.OemOpenBrackets, previousRoom);
        Bind(Keys.H, toggleBoundingBoxes);
        Bind(Keys.M, pauseMusic);
        Bind(Keys.I, openInventory);
        Bind(Keys.P, pause);
        Bind(Keys.T, triggerWin);
        Bind(Keys.B, useEquippedItem);
        Bind(Keys.D1, castRedSpell);
        Bind(Keys.D2, castBlueSpell);
        Bind(Keys.D3, castGreenSpell);
        Bind(Keys.D4, castYellowSpell);

        inputControllers.LeftClickBindings.Add(GameConstants.WINDOW_SIZE, previousRoom);
        inputControllers.RightClickBindings.Add(GameConstants.WINDOW_SIZE, nextRoom);
    }

    private static ICommand CreateProjectileCommand(
        Link link,
        InventoryManager inventoryManager,
        InventoryData inventoryData,
        SelectionController selectionController,
        ProjectileFactory projectileFactory)
    {
        Func<IProjectile, bool> canUse = inventoryManager.CanUseItem;
        Func<Vector2, Vector2, IProjectile?> createProjectile = (position, direction) =>
        {
            if (selectionController.EquippedItem == ItemType.Bomb && !inventoryData.HasBomb)
            {
                selectionController.UnequipItem();
                return null;
            }
            if (selectionController.EquippedItem == ItemType.Bow && !inventoryData.HasBow)
            {
                selectionController.UnequipItem();
                return null;
            }

            if (selectionController.EquippedItem == ItemType.None)
                return null;

            return selectionController.EquippedItem switch
            {
                ItemType.Bow => projectileFactory.CreateArrow(position, direction),
                ItemType.Bomb => projectileFactory.CreateBomb(position),
                ItemType.Boomerang => projectileFactory.CreateBoomerang(position, direction),
                _ => null
            };
        };

        return new UseProjectileCommand(
            link,
            createProjectile!,
            canUse);
    }
}
