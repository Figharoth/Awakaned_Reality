using AwakenedReality.Enums;
using AwakenedReality.Managers;
using AwakenedReality.Player;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace AwakenedReality;

public class Game1 : Game
{
    private PlayerCharacter player;
    private InputManager inputManager;
    private GameManager gameManager;
    private AssetManager assets;
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        inputManager = new InputManager();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        assets = new AssetManager(Content);
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        player = new PlayerCharacter(assets.Get(SpriteID.Player));
        
        gameManager = new GameManager(player, inputManager, assets);
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        inputManager.Update();
        gameManager.Update();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();
        player.Draw(_spriteBatch);
        gameManager.Draw(_spriteBatch);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
