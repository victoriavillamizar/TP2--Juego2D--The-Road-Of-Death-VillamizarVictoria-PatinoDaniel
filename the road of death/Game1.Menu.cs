using System;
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
        int ancho = GraphicsDevice.Viewport.Width;
        int alto = GraphicsDevice.Viewport.Height;
        int centroX = ancho / 2;
        int centroY = alto / 2;
        Rectangle botonPantalla = new Rectangle(centroX - 110, centroY - 35, 220, 38);
        Rectangle botonControles = new Rectangle(centroX - 110, centroY + 13, 220, 38);
        Rectangle botonVolver = new Rectangle(centroX - 110, centroY + 61, 220, 38);
        Rectangle panel = new Rectangle(centroX - 205, centroY - 154, 410, 308);
        Point raton = Mouse.GetState().Position;

        _spriteBatch.Begin();
        _spriteBatch.Draw(_fondoInterfaz, new Rectangle(0, 0, ancho, alto), Color.White);
        _spriteBatch.Draw(pixel, new Rectangle(0, 0, ancho, alto), Color.Black * 0.48f);
        _spriteBatch.Draw(pixel, panel, new Color(10, 15, 29) * 0.92f);
        _spriteBatch.Draw(pixel, new Rectangle(panel.X, panel.Y, panel.Width, 4), new Color(210, 165, 55));
        _spriteBatch.Draw(pixel, new Rectangle(panel.X + 18, panel.Bottom - 3, panel.Width - 36, 2), new Color(100, 82, 45));
        DibujarTextoCentrado("OPCIONES", centroX, centroY - 112, 4, Color.Gold);
        DibujarTextoCentrado("CONFIGURA EL JUEGO", centroX, centroY - 75, 1, Color.White);
        DibujarBotonFinal(botonPantalla, _graphics.IsFullScreen ? "VENTANA" : "PANTALLA COMPLETA", raton);
        DibujarBotonFinal(botonControles, "CONTROLES", raton);
        DibujarBotonFinal(botonVolver, "VOLVER", raton);
        _spriteBatch.End();
    }

    private void ActualizarControles()
    {
        MouseState mouseActual = Mouse.GetState();
        Rectangle botonVolver = ObtenerBotonVolverControles();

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
        int ancho = GraphicsDevice.Viewport.Width;
        int alto = GraphicsDevice.Viewport.Height;
        int centroX = ancho / 2;
        int centroY = alto / 2;
        Rectangle botonVolver = ObtenerBotonVolverControles();
        Point raton = Mouse.GetState().Position;
        int anchoPanel = Math.Min(ancho - 32, 820);
        int separacion = 18;
        int anchoTarjeta = (anchoPanel - separacion) / 2;
        int altoTarjeta = Math.Min(250, Math.Max(220, alto - 205));
        int xInicial = centroX - anchoPanel / 2;
        int yTarjeta = centroY - altoTarjeta / 2 - 12;
        Rectangle tarjetaJugador1 = new Rectangle(xInicial, yTarjeta, anchoTarjeta, altoTarjeta);
        Rectangle tarjetaJugador2 = new Rectangle(xInicial + anchoTarjeta + separacion, yTarjeta, anchoTarjeta, altoTarjeta);

        _spriteBatch.Begin();
        _spriteBatch.Draw(_fondoInterfaz, new Rectangle(0, 0, ancho, alto), Color.White);
        _spriteBatch.Draw(pixel, new Rectangle(0, 0, ancho, alto), Color.Black * 0.54f);
        DibujarTextoCentrado("CONTROLES", centroX, yTarjeta - 66, 4, Color.Gold);
        DibujarTextoCentrado("MOVIMIENTO Y HABILIDAD", centroX, yTarjeta - 32, 1, Color.White);
        DibujarTarjetaControles(tarjetaJugador1, "KHALEESI", "LEFT", "RIGHT", "UP", "DOWN", "V", true);
        DibujarTarjetaControles(tarjetaJugador2, "IRONSIDE", "A", "D", "W", "S", "M", false);
        DibujarBotonFinal(botonVolver, "VOLVER", raton);
        _spriteBatch.End();
    }

    private Rectangle ObtenerBotonVolverControles()
    {
        int centroX = GraphicsDevice.Viewport.Width / 2;
        int centroY = GraphicsDevice.Viewport.Height / 2;
        int altoTarjeta = Math.Min(250, Math.Max(220, GraphicsDevice.Viewport.Height - 205));
        int y = Math.Min(GraphicsDevice.Viewport.Height - 48, centroY + altoTarjeta / 2 + 18);
        return new Rectangle(centroX - 90, y, 180, 38);
    }

    private void DibujarTarjetaControles(
        Rectangle tarjeta,
        string nombre,
        string izquierda,
        string derecha,
        string saltar,
        string agacharse,
        string habilidad,
        bool usarFlechas)
    {
        _spriteBatch.Draw(pixel, tarjeta, Color.Black * 0.78f);
        _spriteBatch.Draw(pixel, new Rectangle(tarjeta.X, tarjeta.Y, tarjeta.Width, 3), new Color(210, 165, 55));
        _spriteBatch.Draw(pixel, new Rectangle(tarjeta.X + 12, tarjeta.Y + 54, tarjeta.Width - 24, 2), new Color(100, 82, 45));
        DibujarTextoCentrado(nombre, tarjeta.Center.X, tarjeta.Y + 17, 3, Color.White);

        DrawHudText("MOVER", tarjeta.X + 20, tarjeta.Y + 66, 2, new Color(220, 205, 165));
        int anchoTeclaMovimiento = 48;
        int anchoGrupoMovimiento = anchoTeclaMovimiento * 2 + 10;
        int xMovimiento = tarjeta.Center.X - anchoGrupoMovimiento / 2;
        Rectangle teclaIzquierda = new Rectangle(xMovimiento, tarjeta.Y + 88, anchoTeclaMovimiento, 32);
        Rectangle teclaDerecha = new Rectangle(xMovimiento + anchoTeclaMovimiento + 10, tarjeta.Y + 88, anchoTeclaMovimiento, 32);
        if (usarFlechas)
        {
            DibujarTeclaFlecha(teclaIzquierda, -1, 0);
            DibujarTeclaFlecha(teclaDerecha, 1, 0);
        }
        else
        {
            DibujarTeclaControl(teclaIzquierda, izquierda);
            DibujarTeclaControl(teclaDerecha, derecha);
        }
        DibujarTextoCentrado("IZQ", teclaIzquierda.Center.X, teclaIzquierda.Bottom + 2, 1, Color.White);
        DibujarTextoCentrado("DER", teclaDerecha.Center.X, teclaDerecha.Bottom + 2, 1, Color.White);

        int ySaltar = tarjeta.Y + 132;
        int yAgacharse = tarjeta.Y + 170;
        int yHabilidad = tarjeta.Y + 208;
        Rectangle teclaSaltar = new Rectangle(tarjeta.X + 20, ySaltar, 48, 30);
        Rectangle teclaAgacharse = new Rectangle(tarjeta.X + 20, yAgacharse, 48, 30);
        if (usarFlechas)
        {
            DibujarTeclaFlecha(teclaSaltar, 0, -1);
            DibujarTeclaFlecha(teclaAgacharse, 0, 1);
        }
        else
        {
            DibujarTeclaControl(teclaSaltar, saltar);
            DibujarTeclaControl(teclaAgacharse, agacharse);
        }
        DrawHudText("SALTAR", tarjeta.X + 80, ySaltar + 8, 1, Color.White);
        DrawHudText("AGACHARSE", tarjeta.X + 80, yAgacharse + 8, 1, Color.White);
        DibujarTeclaControl(new Rectangle(tarjeta.X + 20, yHabilidad, 48, 30), habilidad);
        DrawHudText("HABILIDAD", tarjeta.X + 80, yHabilidad + 8, 1, Color.Gold);
    }

    private void DibujarTeclaControl(Rectangle tecla, string texto)
    {
        _spriteBatch.Draw(pixel, tecla, new Color(218, 172, 54));
        Rectangle interior = new Rectangle(tecla.X + 2, tecla.Y + 2, tecla.Width - 4, tecla.Height - 4);
        _spriteBatch.Draw(pixel, interior, new Color(20, 25, 39));
        DibujarTextoCentrado(texto, tecla.Center.X, tecla.Y + 10, 1, Color.White);
    }

    private void DibujarTeclaFlecha(Rectangle tecla, int direccionX, int direccionY)
    {
        _spriteBatch.Draw(pixel, tecla, new Color(218, 172, 54));
        Rectangle interior = new Rectangle(tecla.X + 2, tecla.Y + 2, tecla.Width - 4, tecla.Height - 4);
        _spriteBatch.Draw(pixel, interior, new Color(20, 25, 39));

        int centroX = tecla.Center.X;
        int centroY = tecla.Center.Y;
        Color color = Color.White;
        if (direccionX < 0)
        {
            _spriteBatch.Draw(pixel, new Rectangle(centroX - 1, centroY - 2, 12, 4), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX - 10, centroY - 2, 5, 4), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX - 6, centroY - 6, 4, 4), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX - 6, centroY + 2, 4, 4), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX - 3, centroY - 4, 4, 8), color);
        }
        else if (direccionX > 0)
        {
            _spriteBatch.Draw(pixel, new Rectangle(centroX - 11, centroY - 2, 12, 4), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX + 5, centroY - 2, 5, 4), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX + 2, centroY - 6, 4, 4), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX + 2, centroY + 2, 4, 4), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX - 1, centroY - 4, 4, 8), color);
        }
        else if (direccionY < 0)
        {
            _spriteBatch.Draw(pixel, new Rectangle(centroX - 2, centroY - 1, 4, 11), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX - 2, centroY - 10, 4, 5), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX - 6, centroY - 6, 4, 5), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX + 2, centroY - 6, 4, 5), color);
        }
        else if (direccionY > 0)
        {
            _spriteBatch.Draw(pixel, new Rectangle(centroX - 2, centroY - 10, 4, 11), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX - 2, centroY + 5, 4, 5), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX - 6, centroY + 1, 4, 5), color);
            _spriteBatch.Draw(pixel, new Rectangle(centroX + 2, centroY + 1, 4, 5), color);
        }
    }
}
