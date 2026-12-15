using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace the_road_of_death;

public partial class Game1
{
    private int vidaPersonaje1 = 6;
    private int vidaPersonaje2 = 6;
    private float invulnerabilidadPersonaje1;
    private float invulnerabilidadPersonaje2;
    private Texture2D formaCorazon;

    private static readonly Dictionary<char, string[]> letrasHud = new()
    {
        ['A'] = new[] { "01110", "10001", "10001", "11111", "10001", "10001", "10001" },
        ['B'] = new[] { "11110", "10001", "10001", "11110", "10001", "10001", "11110" },
        ['C'] = new[] { "01111", "10000", "10000", "10000", "10000", "10000", "01111" },
        ['D'] = new[] { "11110", "10001", "10001", "10001", "10001", "10001", "11110" },
        ['E'] = new[] { "11111", "10000", "10000", "11110", "10000", "10000", "11111" },
        ['G'] = new[] { "01111", "10000", "10000", "10111", "10001", "10001", "01110" },
        ['H'] = new[] { "10001", "10001", "10001", "11111", "10001", "10001", "10001" },
        ['I'] = new[] { "11111", "00100", "00100", "00100", "00100", "00100", "11111" },
        ['J'] = new[] { "00111", "00010", "00010", "00010", "10010", "10010", "01100" },
        ['K'] = new[] { "10001", "10010", "10100", "11000", "10100", "10010", "10001" },
        ['L'] = new[] { "10000", "10000", "10000", "10000", "10000", "10000", "11111" },
        ['M'] = new[] { "10001", "11011", "10101", "10101", "10001", "10001", "10001" },
        ['N'] = new[] { "10001", "11001", "11001", "10101", "10011", "10011", "10001" },
        ['O'] = new[] { "01110", "10001", "10001", "10001", "10001", "10001", "01110" },
        ['P'] = new[] { "11110", "10001", "10001", "11110", "10000", "10000", "10000" },
        ['R'] = new[] { "11110", "10001", "10001", "11110", "10100", "10010", "10001" },
        ['S'] = new[] { "01111", "10000", "10000", "01110", "00001", "00001", "11110" },
        ['T'] = new[] { "11111", "00100", "00100", "00100", "00100", "00100", "00100" },
        ['U'] = new[] { "10001", "10001", "10001", "10001", "10001", "10001", "01110" },
        ['V'] = new[] { "10001", "10001", "10001", "10001", "10001", "01010", "00100" },
        ['W'] = new[] { "10001", "10001", "10001", "10101", "10101", "11011", "10001" },
        ['Y'] = new[] { "10001", "10001", "01010", "00100", "00100", "00100", "00100" },
        ['F'] = new[] { "11111", "10000", "10000", "11110", "10000", "10000", "10000" },
        ['Q'] = new[] { "01110", "10001", "10001", "10001", "10101", "10010", "01101" }
    };

    private void LoadHudContent()
    {
        string[] mascara =
        {
            ".##...##.",
            "####.####",
            "#########",
            "#########",
            ".#######.",
            "..#####..",
            "...###...",
            "....#...."
        };
        formaCorazon = new Texture2D(GraphicsDevice, 9, 8);
        Color[] pixeles = new Color[9 * 8];
        for (int y = 0; y < mascara.Length; y++)
        {
            for (int x = 0; x < mascara[y].Length; x++)
                pixeles[y * 9 + x] = mascara[y][x] == '#' ? Color.White : Color.Transparent;
        }
        formaCorazon.SetData(pixeles);
    }

    private void ActualizarDanioPersonajes(GameTime gameTime)
    {
        float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
        invulnerabilidadPersonaje1 = Math.Max(0, invulnerabilidadPersonaje1 - elapsed);
        invulnerabilidadPersonaje2 = Math.Max(0, invulnerabilidadPersonaje2 - elapsed);

        if (jefeDerrotado)
            return;

        Rectangle limitesJefe = ObtenerLimitesJefe();
        Rectangle limitesPersonaje1 = new Rectangle(
            (int)posicion.X,
            (int)posicion.Y,
            (int)(frameWidth * escala1),
            (int)alturaPersonaje);
        Rectangle limitesPersonaje2 = new Rectangle(
            (int)posicion2.X,
            (int)posicion2.Y,
            (int)(frameWidth * escala2),
            (int)alturaPersonaje);

        if (invulnerabilidadPersonaje1 <= 0 && limitesPersonaje1.Intersects(limitesJefe))
        {
            vidaPersonaje1 = Math.Max(0, vidaPersonaje1 - 1);
            if (jugador1 != null)
                jugador1.Health = vidaPersonaje1;
            invulnerabilidadPersonaje1 = 0.8f;
        }
        if (invulnerabilidadPersonaje2 <= 0 && limitesPersonaje2.Intersects(limitesJefe))
        {
            vidaPersonaje2 = Math.Max(0, vidaPersonaje2 - 1);
            if (jugador2 != null)
                jugador2.Health = vidaPersonaje2;
            invulnerabilidadPersonaje2 = 0.8f;
        }

        if (vidaPersonaje1 == 0 || vidaPersonaje2 == 0)
            MostrarPantallaFinal(false);
    }

    private void DrawHud()
    {
        _spriteBatch.Draw(pixel, new Rectangle(8, 8, 150, 112), Color.Black * 0.65f);
        DrawHudText(jugador1?.Name ?? "KHALEESI", 16, 15, 2, Color.White);
        DrawHearts(16, 34, jugador1?.Health ?? vidaPersonaje1);
        DrawHudText("IRONSIDE", 16, 66, 2, Color.White);
        DrawHearts(16, 85, jugador2?.Health ?? vidaPersonaje2);
    }

    private void DrawHudText(string texto, int x, int y, int escala, Color color)
    {
        int cursorX = x;
        foreach (char letra in texto)
        {
            if (letrasHud.TryGetValue(letra, out string[] patron))
            {
                for (int fila = 0; fila < patron.Length; fila++)
                {
                    for (int columna = 0; columna < patron[fila].Length; columna++)
                    {
                        if (patron[fila][columna] == '1')
                        {
                            _spriteBatch.Draw(pixel, new Rectangle(
                                cursorX + columna * escala,
                                y + fila * escala,
                                escala,
                                escala), color);
                        }
                    }
                }
            }
            cursorX += 6 * escala;
        }
    }

    private void DrawHearts(int x, int y, int vidaEnMediosCorazones)
    {
        const int escala = 3;
        const int ancho = 9 * escala;
        const int alto = 8 * escala;
        const int separacion = 7;

        for (int corazon = 0; corazon < 3; corazon++)
        {
            int vidaRestante = vidaEnMediosCorazones - corazon * 2;
            Rectangle destino = new Rectangle(x + corazon * (ancho + separacion), y, ancho, alto);
            _spriteBatch.Draw(formaCorazon, destino, Color.DarkRed);

            if (vidaRestante >= 2)
            {
                _spriteBatch.Draw(formaCorazon, destino, Color.Red);
            }
            else if (vidaRestante == 1)
            {
                _spriteBatch.Draw(formaCorazon, destino, new Rectangle(0, 0, 4, 8), Color.Red);
            }
        }
    }
}
