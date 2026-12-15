using Byte;
using Byte.Animations;
using Byte.Collidable;
using Byte.Command;
using Byte.Controller;
using Byte.Core.Rooms;
using Byte.Drawing;
using Byte.Factory;
using Byte.InventoryAndHud;
using Byte.Map;
using Byte.Player;
using Byte.Projectile;
using Byte.Rooms;
using Byte.Sounds;
using Byte.Spells;
using Byte.Sprite;
using Byte.States;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.ObjectModel;


/// <summary>
/// Abstract MonoGame host shared by concrete game implementations.
/// </summary>
public abstract class ByteGame : Game
{
    public GraphicsDeviceManager graphicsDeviceManager;
    private const float SCREEN_FILL_RATIO = 0.85f;
    private const int LINK_SOURCE_RECT_COUNT = 10;
    private const int HALF_HEARTS_PER_HEART = 2;

    public static bool DrawBoundingBoxes { get; set; } = false;
    public Link link = null!;
    private RoomManager roomManager = null!;
    private readonly CollisionDispatcher dispatcher = new();
    private CollisionSystem collisionSystem = null!;
    private SpriteBatch? SpritePainter { get; set; }
    private DrawSystem drawSystem = null!;
    private Matrix spriteTransform = Matrix.Identity;
    private SpriteFont statusFont = null!;

    public GameStateMachine StateMachine { get; } = new();

    private readonly InputControllers inputControllers = new();
    private SpellBook spellBook = null!;
    private SpellCodeController spellCodeController = null!;

    public static SoundManager soundManager = SoundManager.Instance;

    private bool resetRequested = false;

    public InventoryData inventoryData = new();
    public InventoryManager? inventoryManager;

    public SelectionController selectionController = new(new InventoryData());
    private InventoryAndHUDGraphics? inventoryGraphics;

    public UpperMap? upperMap;

    protected ByteGame()
    {
        graphicsDeviceManager = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        int displayHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
        int windowHeight = Math.Min(GameConstants.WINDOW_SIZE.Height, (int)(displayHeight * SCREEN_FILL_RATIO));
        graphicsDeviceManager.PreferredBackBufferWidth = windowHeight * GameConstants.WINDOW_SIZE.Width / GameConstants.WINDOW_SIZE.Height;
        graphicsDeviceManager.PreferredBackBufferHeight = windowHeight;

        Window.AllowUserResizing = true;
        Window.ClientSizeChanged += OnClientSizeChanged;

        LinkCollisionHandler.Register(dispatcher);
        ProjectileCollisionHandler.Register(dispatcher);
        EnemyCollisionHandler.Register(dispatcher);

        GameEvents.TriforcePickedUp += OnTriforcePickedUp;
        GameEvents.DoorBumped += OnDoorBumped;
        GameEventSounds.Register(soundManager);
    }

    private void OnTriforcePickedUp()
    {
        if (StateMachine.Current is GameplayState)
            StateMachine.ChangeState(new WinState(this));
    }

    private void OnClientSizeChanged(object? sender, EventArgs e)
    {
        Viewport viewport = GraphicsDevice.Viewport;
        float scale = Math.Min(
            viewport.Width / (float)GameConstants.WINDOW_SIZE.Width,
            viewport.Height / (float)GameConstants.WINDOW_SIZE.Height);
        float offsetX = (viewport.Width - GameConstants.WINDOW_SIZE.Width * scale) / 2.0f;
        float offsetY = (viewport.Height - GameConstants.WINDOW_SIZE.Height * scale) / 2.0f;

        spriteTransform = Matrix.CreateScale(scale) * Matrix.CreateTranslation(offsetX, offsetY, 0.0f);
        drawSystem?.SetSpriteTransform(spriteTransform);

    }
    private void OnDoorBumped(Door door)
    {
        if (StateMachine.Current is not GameplayState)
            return;

        if (door.State != DoorState.Locked || inventoryData.Keys <= 0)
            return;

        inventoryData.Keys--;
        if (door.TryUnlock())
            soundManager.PlaySound("Door_Unlock");
    }
    public void NextRoom()
    {
        PlaceLink(roomManager.NextRoom());
        upperMap?.OnRoomEntered(roomManager.CurrentRoom.Name);

    }

    public void PreviousRoom()
    {
        PlaceLink(roomManager.PreviousRoom());
        upperMap?.OnRoomEntered(roomManager.CurrentRoom.Name);
    }

    protected override void LoadContent()
    {
        soundManager.LoadSound(Content);
        GameAssets.Load(Content);
        _ = new AnimationEvents(() => link.Position + UseProjectileCommand.LINK_CENTER_OFFSET);

        statusFont = Content.Load<SpriteFont>("NES");
        SpritePainter = new SpriteBatch(GraphicsDevice);
        drawSystem = new DrawSystem(GraphicsDevice, SpritePainter, statusFont);

        BuildLevel();
        StateMachine.Start(new GameplayState(this));

        soundManager.PlayMusic();

        OnClientSizeChanged(this, EventArgs.Empty);
        base.LoadContent();
    }

    /// <summary>
    /// Asks for a full level reload; it runs after input is handled so the keybindings aren't rebuilt mid-loop.
    /// </summary>
    public void RequestReset() => resetRequested = true;

    private void LoadRooms()
    {
        string roomsDirectory = Path.Combine(AppContext.BaseDirectory, "Content", "Rooms");
        RoomData[] rooms = Directory.GetFiles(roomsDirectory, "*.json") // Get all .json files in Content/Rooms and convert to DTO
            .Select(path => RoomLoader.GetRoomData(Path.Combine("Content", "Rooms", Path.GetFileName(path))))
            .ToArray();

        EnemyFactory enemyFactory = new EnemyFactory();
        BlockFactory blockFactory = new BlockFactory(GameAssets.Instance.BlockSheet);
        ItemFactory itemFactory = new ItemFactory();
        roomManager = new RoomManager(rooms, enemyFactory, blockFactory, itemFactory);

    }

    // Link's position is his origin, not the top-left of his hitbox.
    internal static Vector2 LinkPositionAt(Vector2 tileTopLeft) => tileTopLeft + Link.LinkOrigin * LinkConstants.SPRITE_SCALE;

    internal void PlaceLink(Vector2 tileTopLeft)
    {
        link.CorrectPosition(LinkPositionAt(tileTopLeft));
        link.Velocity = Vector2.Zero;
        ProjectileManager.Instance.Clear();
        upperMap?.OnRoomEntered(roomManager.CurrentRoom.Name);

    }

    /// <summary>
    /// Builds every object in the level from the roomManager, along with the commands bound to them.
    /// </summary>
    private void BuildLevel()
    {
        LoadRooms();
        LevelRepresentation levelRep = new LevelRepresentation(roomManager);

        float start = 4f;
        float size = 32f;
        UpperMap currentUpperMap = new UpperMap(
        levelRep,
        GameAssets.Instance.InventorySheet,
        new Rectangle(
        (int)(start * GameConstants.SCALE),
        (int)(start * GameConstants.SCALE),
        (int)(size * GameConstants.SCALE),
        (int)(size * GameConstants.SCALE)));
        upperMap = currentUpperMap;

        AnimationManager.Instance.Clear();

        inventoryManager?.Dispose();
        inventoryData = new InventoryData();
        selectionController = new SelectionController(inventoryData);
        inventoryManager = new InventoryManager(inventoryData, selectionController);

        Vector2 linkPos = LinkPositionAt(roomManager.CurrentRoom.PlayerSpawnPosition);
        link = new Link(linkPos, new StaticSprite(
            GameAssets.Instance.LinkSheet, linkPos,
            Color.White, new Rectangle(1, 11, 16, 16), 6.0f),
            GameAssets.Instance.LinkSheet);

        link.sourceRects = new Collection<Rectangle>(
            Enumerable.Repeat(Rectangle.Empty, LINK_SOURCE_RECT_COUNT).ToList());

        collisionSystem = new CollisionSystem(roomManager.Rooms, link, dispatcher);

        spellBook = new SpellBook();
        spellCodeController = new SpellCodeController(spellBook);

        HudTextures hudTextures = new HudTextures(
            GameAssets.Instance.ItemSheet,
            GameAssets.Instance.InventorySheet,
            GameAssets.Instance.SpellSheet,
            statusFont);
        LowerMap lowerMap = new LowerMap(levelRep, hudTextures.MapPixel, HudLayout.GetLowerMapBounds());
        inventoryGraphics = new InventoryAndHUDGraphics(
            hudTextures,
            inventoryData,
            selectionController,
            lowerMap,
            currentUpperMap
        );
        CommandConstants.Configure(
            inputControllers,
            this,
            roomManager,
            link,
            inventoryManager!,
            inventoryData,
            selectionController,
            soundManager,
            spellBook
        );
    }

    protected override void Update(GameTime gameTime)
    {
        StateMachine.Update(gameTime);

        if (resetRequested)
        {
            resetRequested = false;
            soundManager.ResetAudio();
            BuildLevel();
            StateMachine.Start(new GameplayState(this));
        }

        base.Update(gameTime);
    }

    internal void UpdateGameplayInput(GameTime gameTime)
    {
        inputControllers.Update(gameTime);
        spellCodeController.Update(gameTime);
    }

    internal void UpdateWorld(GameTime gameTime)
    {
        ProjectileManager.Instance.Update(gameTime);
        AnimationManager.Instance.Update(gameTime);
        roomManager.Update(gameTime);
        link.Update(gameTime);
        Door? door = collisionSystem.ProcessCollisions(roomManager.CurrentRoom);
        if (door is not null)
            StateMachine.ChangeState(new RoomTransitionState(this, door));
        selectionController.Update();
        soundManager.Update();
        inventoryData.CurrentHalfHearts = (int)(link.Health * HALF_HEARTS_PER_HEART);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(GameConstants.BG_COLOR);
        StateMachine.Draw();
        base.Draw(gameTime);
    }

    internal RoomManager Rooms => roomManager;
    internal SelectionController Selection => selectionController;
    internal DrawSystem Renderer => drawSystem;
    internal SpriteFont StatusFont => statusFont;
    internal InventoryAndHUDGraphics InventoryGraphics => inventoryGraphics!;

}
