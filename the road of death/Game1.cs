using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Gum.Forms;
using MonoGameGum;

namespace the_road_of_death;

public partial class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        InitializePlayers();
        base.Initialize();

        GumService.Default.Initialize(this, DefaultVisualsVersion.V3);
        CrearMenu();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        LoadGameContent();
    }

    protected override void Update(GameTime gameTime)
    {
        GumService.Default.Update(gameTime);

        if (_menuPanel.IsVisible)
            return;

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
        {
            Exit();
        }

        if (pantallaFinal)
        {
            ActualizarPantallaFinal();
            base.Update(gameTime);
            return;
        }

        UpdatePlayers(gameTime);
        UpdateCombat(gameTime);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.MonoGameOrange);

        if (_menuPanel.IsVisible)
            DrawMenu();
        else if (pantallaFinal)
        {
            DrawScene();
            DrawPantallaFinal();
        }
        else
            DrawScene();

        GumService.Default.Draw();
        base.Draw(gameTime);
    }
}
