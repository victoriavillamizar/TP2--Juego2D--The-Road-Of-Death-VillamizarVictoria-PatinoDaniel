using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Gum;
using Gum.Forms;
using Gum.Forms.Controls;
using MonoGameGum;

namespace the_road_of_death;

public partial class Game1
{
    private Panel _menuPanel;

    private void CrearMenu()
    {
        _menuPanel = new Panel();
        _menuPanel.Dock(Gum.Wireframe.Dock.Fill);
        _menuPanel.AddToRoot();

        var botonJugar = new Button();
        botonJugar.Anchor(Gum.Wireframe.Anchor.Center);
        botonJugar.Y = 150;
        botonJugar.Width = 100;
        botonJugar.Text = "Jugar";
        botonJugar.Click += (sender, args) => ReiniciarPartida();
        _menuPanel.AddChild(botonJugar);

        var botonSalir = new Button();
        botonSalir.Anchor(Gum.Wireframe.Anchor.Center);
        botonSalir.Y = 190;
        botonSalir.Width = 100;
        botonSalir.Text = "Salir";
        botonSalir.Click += (sender, args) => Exit();
        _menuPanel.AddChild(botonSalir);

        botonJugar.IsFocused = true;
    }

    private void DrawMenu()
    {
        _spriteBatch.Begin();
        _spriteBatch.Draw(
            _fondoInterfaz,
            new Rectangle(0, 0, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height),
            Color.White);
        _spriteBatch.End();
    }
}
