using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace the_road_of_death;

public partial class Game1
{
    private float desplazamientoCamara;
    private float anchoMundo;

    private void ActualizarSueloAlCambiarViewport()
    {
        int alturaActual = GraphicsDevice.Viewport.Height;
        if (alturaViewportAnterior == 0)
        {
            alturaViewportAnterior = alturaActual;
            return;
        }

        if (alturaActual == alturaViewportAnterior)
            return;

        float sueloAnterior = alturaViewportAnterior * proporcionSuelo;
        float deltaSuelo = suelo - sueloAnterior;
        float sueloAnterior2 = sueloAnterior + 2f * alturaViewportAnterior / 480f;
        float deltaSuelo2 = sueloPersonaje2 - sueloAnterior2;

        posicion.Y = saltando1 ? posicion.Y + deltaSuelo : suelo - alturaPersonaje;
        posicion2.Y = saltando2 ? posicion2.Y + deltaSuelo2 : sueloPersonaje2 - alturaPersonaje;

        foreach (Duende duende in duendes)
        {
            if (duende != null)
                duende.Position.Y += deltaSuelo;
        }

        posicionJefe.Y = suelo;
        if (jefe != null)
            jefe.Position = posicionJefe;
        if (estacaJefe != null && estacaJefe.Active)
            estacaJefe.Position.Y += deltaSuelo;

        alturaViewportAnterior = alturaActual;
    }

    private void ActualizarCamara(bool ambosAvanzanDerecha = false, bool ambosAvanzanIzquierda = false)
    {
        int anchoPantalla = GraphicsDevice.Viewport.Width;
        int altoPantalla = GraphicsDevice.Viewport.Height;
        float escalaFondo = altoPantalla / (float)fondo.Height;
        anchoMundo = fondo.Width * escalaFondo;

        float centroPersonajes = (
            posicion.X + frameWidth * escala1 / 2f +
            posicion2.X + frameWidth * escala2 / 2f) / 2f;
        float maximoCamara = Math.Max(0f, anchoMundo - anchoPantalla);
        float objetivoCamara = MathHelper.Clamp(
            centroPersonajes - anchoPantalla / 2f,
            0f,
            maximoCamara);

        if (ambosAvanzanDerecha && objetivoCamara > desplazamientoCamara)
        {
            desplazamientoCamara = Math.Min(desplazamientoCamara + velocidadMovimiento, objetivoCamara);
        }
        else if (ambosAvanzanIzquierda && objetivoCamara < desplazamientoCamara)
        {
            desplazamientoCamara = Math.Max(desplazamientoCamara - velocidadMovimiento, objetivoCamara);
        }
    }

    private void DrawScene()
    {
        ActualizarCamara();
        int altoPantalla = GraphicsDevice.Viewport.Height;
        int anchoFondo = (int)Math.Ceiling(anchoMundo);

        _spriteBatch.Begin();
        _spriteBatch.Draw(
            fondo,
            new Rectangle(-(int)desplazamientoCamara, 0, anchoFondo, altoPantalla),
            Color.White);
        DrawEnemy();
        DrawPlayers();
        DrawCombatProjectiles();
        DrawHud();
        _spriteBatch.End();
    }
}
