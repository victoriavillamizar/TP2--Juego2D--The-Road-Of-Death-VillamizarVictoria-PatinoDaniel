using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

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

        CrearMenu();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        LoadGameContent();
    }

    protected override void Update(GameTime gameTime)
    {
        ActualizarSueloAlCambiarViewport();

        if (pantallaActual == GameScreen.Menu)
        {
            ActualizarMenu();
            base.Update(gameTime);
            return;
        }

        if (pantallaActual == GameScreen.Options)
        {
            ActualizarOpciones();
            base.Update(gameTime);
            return;
        }

        if (pantallaActual == GameScreen.Controls)
        {
            ActualizarControles();
            base.Update(gameTime);
            return;
        }

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
        {
            Exit();
        }

        if (pantallaActual == GameScreen.Victory || pantallaActual == GameScreen.GameOver)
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

        if (pantallaActual == GameScreen.Menu)
            DrawMenu();
        else if (pantallaActual == GameScreen.Options)
            DrawOpciones();
        else if (pantallaActual == GameScreen.Controls)
            DrawControles();
        else if (pantallaActual == GameScreen.Victory || pantallaActual == GameScreen.GameOver)
        {
            DrawScene();
            DrawPantallaFinal();
        }
        else
            DrawScene();

        base.Draw(gameTime);
    }
}
