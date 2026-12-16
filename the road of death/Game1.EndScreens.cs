using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace the_road_of_death;

public partial class Game1
{
    private bool pantallaFinal;
    private bool ganoPartida;
    private MouseState mouseAnterior;

    private void MostrarPantallaFinal(bool victoria)
    {
        if (pantallaFinal)
            return;

        pantallaFinal = true;
        ganoPartida = victoria;
        pantallaActual = victoria ? GameScreen.Victory : GameScreen.GameOver;
        mouseAnterior = Mouse.GetState();
    }

    private void ActualizarPantallaFinal()
    {
        MouseState mouseActual = Mouse.GetState();
        if (mouseActual.LeftButton == ButtonState.Pressed && mouseAnterior.LeftButton == ButtonState.Released)
        {
            int centroX = GraphicsDevice.Viewport.Width / 2;
            int centroY = GraphicsDevice.Viewport.Height / 2;
            Rectangle botonReintentar = new Rectangle(centroX - 90, centroY + 25, 180, 38);
            Rectangle botonInicio = new Rectangle(centroX - 90, centroY + 73, 180, 38);

            if (botonReintentar.Contains(mouseActual.Position))
            {
                ReiniciarPartida();
            }
            else if (botonInicio.Contains(mouseActual.Position))
            {
                pantallaFinal = false;
                pantallaActual = GameScreen.Menu;
            }
        }

        mouseAnterior = mouseActual;
    }

    private void ReiniciarPartida()
    {
        pantallaFinal = false;
        ganoPartida = false;
        pantallaActual = GameScreen.Playing;

        posicion = new Vector2(100, suelo - alturaPersonaje);
        posicion2 = new Vector2(400, sueloPersonaje2 - alturaPersonaje);
        velocidadY1 = 0;
        velocidadY2 = 0;
        saltando1 = false;
        saltando2 = false;
        caminando1 = false;
        caminando2 = false;
        agachado1 = false;
        agachado2 = false;
        super1 = false;
        super2 = false;
        frameActual1 = 0;
        frameActual2 = 0;
        filaAnterior1 = -1;
        filaAnterior2 = -1;
        temporizador1 = 0;
        temporizador2 = 0;
        efecto1 = SpriteEffects.None;
        efecto2 = SpriteEffects.None;

        vidaPersonaje1 = 6;
        vidaPersonaje2 = 6;
        if (jugador1 != null)
            jugador1.Health = 6;
        if (jugador2 != null)
            jugador2.Health = 6;
        invulnerabilidadPersonaje1 = 0;
        invulnerabilidadPersonaje2 = 0;
        personaje1Activo = true;
        personaje2Activo = true;
        vidaJefe = vidaMaximaJefe;
        jefeDerrotado = false;
        if (jefe != null)
        {
            jefe.Health = jefe.MaximumHealth;
            jefe.Defeated = false;
        }
        hachaActiva = false;
        bolaFuegoActiva = false;
        ultimoFrameLanzamiento1 = -1;
        ultimoFrameLanzamiento2 = -1;
        desplazamientoCamara = 0;
        InitializeCombat();
        ActualizarCamara();
    }

    private void DrawPantallaFinal()
    {
        int ancho = GraphicsDevice.Viewport.Width;
        int alto = GraphicsDevice.Viewport.Height;
        int centroX = ancho / 2;
        int centroY = alto / 2;
        Rectangle botonReintentar = new Rectangle(centroX - 90, centroY + 25, 180, 38);
        Rectangle botonInicio = new Rectangle(centroX - 90, centroY + 73, 180, 38);
        MouseState mouse = Mouse.GetState();
        string titulo = ganoPartida ? "VICTORY" : "GAME OVER";
        Color colorTitulo = ganoPartida ? Color.Gold : Color.OrangeRed;

        _spriteBatch.Begin();
        _spriteBatch.Draw(pixel, new Rectangle(0, 0, ancho, alto), Color.Black * 0.72f);
        DibujarTextoCentrado(titulo, centroX, centroY - 70, 5, colorTitulo);
        DibujarBotonFinal(botonReintentar, "VOLVER A JUGAR", mouse.Position);
        DibujarBotonFinal(botonInicio, "INICIO", mouse.Position);
        _spriteBatch.End();
    }

    private void DibujarBotonFinal(Rectangle boton, string texto, Point raton)
    {
        Color borde = boton.Contains(raton) ? new Color(92, 70, 20) : new Color(70, 52, 12);
        Color fondo = boton.Contains(raton) ? new Color(218, 172, 54) : new Color(190, 145, 38);

        _spriteBatch.Draw(pixel, new Rectangle(boton.X + 3, boton.Y, boton.Width - 6, boton.Height), borde);
        _spriteBatch.Draw(pixel, new Rectangle(boton.X, boton.Y + 3, boton.Width, boton.Height - 6), borde);
        _spriteBatch.Draw(pixel, new Rectangle(boton.X + 5, boton.Y + 2, boton.Width - 10, boton.Height - 4), fondo);
        _spriteBatch.Draw(pixel, new Rectangle(boton.X + 2, boton.Y + 5, boton.Width - 4, boton.Height - 10), fondo);
        DibujarTextoCentrado(texto, boton.Center.X, boton.Center.Y - 7, 2, new Color(38, 29, 12));
    }

    private void DibujarTextoCentrado(string texto, int centroX, int y, int escala, Color color)
    {
        int anchoTexto = texto.Length * 6 * escala - escala;
        DrawHudText(texto, centroX - anchoTexto / 2, y, escala, color);
    }
}
