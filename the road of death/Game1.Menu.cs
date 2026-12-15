using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace the_road_of_death;

public partial class Game1
{
    private GameScreen pantallaActual = GameScreen.Menu;
    private MouseState mouseMenuAnterior;
    private MouseState mouseOpcionesAnterior;
    private MouseState mouseControlesAnterior;

    private void CrearMenu()
    {
        pantallaActual = GameScreen.Menu;
        mouseMenuAnterior = Mouse.GetState();
        mouseOpcionesAnterior = Mouse.GetState();
        mouseControlesAnterior = Mouse.GetState();
    }

    private void ActualizarMenu()
    {
        MouseState mouseActual = Mouse.GetState();
        int centroX = GraphicsDevice.Viewport.Width / 2;
        int centroY = GraphicsDevice.Viewport.Height / 2;
        Rectangle botonJugar = new Rectangle(centroX - 75, centroY + 105, 150, 32);
        Rectangle botonOpciones = new Rectangle(centroX - 75, centroY + 147, 150, 32);
        Rectangle botonSalir = new Rectangle(centroX - 75, centroY + 189, 150, 32);

        if (mouseActual.LeftButton == ButtonState.Pressed && mouseMenuAnterior.LeftButton == ButtonState.Released)
        {
            if (botonJugar.Contains(mouseActual.Position))
            {
                ReiniciarPartida();
                pantallaActual = GameScreen.Playing;
            }
            else if (botonOpciones.Contains(mouseActual.Position))
            {
                pantallaActual = GameScreen.Options;
                mouseOpcionesAnterior = mouseActual;
            }
            else if (botonSalir.Contains(mouseActual.Position))
            {
                Exit();
            }
        }

        mouseMenuAnterior = mouseActual;
    }

    private void DrawMenu()
    {
        int centroX = GraphicsDevice.Viewport.Width / 2;
        int centroY = GraphicsDevice.Viewport.Height / 2;
        Rectangle botonJugar = new Rectangle(centroX - 75, centroY + 105, 150, 32);
        Rectangle botonOpciones = new Rectangle(centroX - 75, centroY + 147, 150, 32);
        Rectangle botonSalir = new Rectangle(centroX - 75, centroY + 189, 150, 32);
        Point raton = Mouse.GetState().Position;

        _spriteBatch.Begin();
        _spriteBatch.Draw(
            _fondoInterfaz,
            new Rectangle(0, 0, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height),
            Color.White);
        DibujarBotonFinal(botonJugar, "JUGAR", raton);
        DibujarBotonFinal(botonOpciones, "OPCIONES", raton);
        DibujarBotonFinal(botonSalir, "SALIR", raton);
        _spriteBatch.End();
    }

    private void ActualizarOpciones()
    {
        MouseState mouseActual = Mouse.GetState();
        int centroX = GraphicsDevice.Viewport.Width / 2;
        int centroY = GraphicsDevice.Viewport.Height / 2;
        Rectangle botonPantalla = new Rectangle(centroX - 110, centroY - 35, 220, 38);
        Rectangle botonControles = new Rectangle(centroX - 110, centroY + 13, 220, 38);
        Rectangle botonVolver = new Rectangle(centroX - 110, centroY + 61, 220, 38);

        if (mouseActual.LeftButton == ButtonState.Pressed && mouseOpcionesAnterior.LeftButton == ButtonState.Released)
        {
            if (botonPantalla.Contains(mouseActual.Position))
            {
                _graphics.ToggleFullScreen();
            }
            else if (botonControles.Contains(mouseActual.Position))
            {
                pantallaActual = GameScreen.Controls;
                mouseControlesAnterior = mouseActual;
            }
            else if (botonVolver.Contains(mouseActual.Position))
            {
                pantallaActual = GameScreen.Menu;
            }
        }

        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            pantallaActual = GameScreen.Menu;

        mouseOpcionesAnterior = mouseActual;
    }

    private void DrawOpciones()
    {
        int centroX = GraphicsDevice.Viewport.Width / 2;
        int centroY = GraphicsDevice.Viewport.Height / 2;
        Rectangle botonPantalla = new Rectangle(centroX - 110, centroY - 35, 220, 38);
        Rectangle botonControles = new Rectangle(centroX - 110, centroY + 13, 220, 38);
        Rectangle botonVolver = new Rectangle(centroX - 110, centroY + 61, 220, 38);
        Point raton = Mouse.GetState().Position;

        _spriteBatch.Begin();
        _spriteBatch.Draw(pixel, new Rectangle(0, 0, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height), Color.Black * 0.82f);
        DibujarTextoCentrado("OPCIONES", centroX, centroY - 100, 4, Color.Gold);
        DibujarBotonFinal(botonPantalla, _graphics.IsFullScreen ? "VENTANA" : "PANTALLA COMPLETA", raton);
        DibujarBotonFinal(botonControles, "CONTROLES", raton);
        DibujarBotonFinal(botonVolver, "VOLVER", raton);
        _spriteBatch.End();
    }

    private void ActualizarControles()
    {
        MouseState mouseActual = Mouse.GetState();
        int centroX = GraphicsDevice.Viewport.Width / 2;
        int centroY = GraphicsDevice.Viewport.Height / 2;
        Rectangle botonVolver = new Rectangle(centroX - 90, centroY + 120, 180, 38);

        if (mouseActual.LeftButton == ButtonState.Pressed && mouseControlesAnterior.LeftButton == ButtonState.Released)
        {
            if (botonVolver.Contains(mouseActual.Position))
                pantallaActual = GameScreen.Options;
        }

        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            pantallaActual = GameScreen.Options;

        mouseControlesAnterior = mouseActual;
    }

    private void DrawControles()
    {
        int centroX = GraphicsDevice.Viewport.Width / 2;
        int centroY = GraphicsDevice.Viewport.Height / 2;
        Rectangle botonVolver = new Rectangle(centroX - 90, centroY + 120, 180, 38);
        Point raton = Mouse.GetState().Position;

        _spriteBatch.Begin();
        _spriteBatch.Draw(pixel, new Rectangle(0, 0, GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height), Color.Black * 0.82f);
        DibujarTextoCentrado("CONTROLES", centroX, centroY - 145, 4, Color.Gold);
        DrawHudText("KHALEESI", centroX - 210, centroY - 75, 2, Color.White);
        DrawHudText("IZQUIERDA <- DERECHA ->", centroX - 210, centroY - 45, 1, Color.White);
        DrawHudText("SALTAR UP AGACHARSE DOWN PODER M", centroX - 210, centroY - 25, 1, Color.White);
        DrawHudText("IRONSIDE", centroX - 210, centroY + 15, 2, Color.White);
        DrawHudText("IZQUIERDA A DERECHA D", centroX - 210, centroY + 45, 1, Color.White);
        DrawHudText("SALTAR W AGACHARSE S PODER F", centroX - 210, centroY + 65, 1, Color.White);
        DibujarBotonFinal(botonVolver, "VOLVER", raton);
        _spriteBatch.End();
    }
}
