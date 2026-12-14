using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace the_road_of_death;

public partial class Game1
{
    private const int vidaMaximaJefe = 5;
    private const float velocidadHacha = 620f;
    private const float tiempoEntreFramesHacha = 0.08f;
    private const float velocidadBolaFuego = 720f;
    private const float escalaBolaFuego = 0.55f;
    private const float tiempoEntreFramesFuego = 0.07f;
    private static readonly Rectangle fuenteJefe = new Rectangle(44, 12, 208, 220);

    private Texture2D jefeNivel1;
    private Vector2 posicionJefe;
    private float escalaJefe;
    private int vidaJefe = vidaMaximaJefe;
    private bool jefeDerrotado;

    private bool hachaActiva;
    private Vector2 posicionHacha;
    private float direccionHacha;
    private int frameHacha;
    private double temporizadorHacha;
    private int ultimoFrameLanzamiento2 = -1;
    private Texture2D bolaFuego;
    private bool bolaFuegoActiva;
    private Vector2 posicionBolaFuego;
    private float direccionBolaFuego;
    private int frameBolaFuego;
    private double temporizadorBolaFuego;
    private int ultimoFrameLanzamiento1 = -1;

    private void LoadCombatContent()
    {
        string rutaJefe = Path.Combine(AppContext.BaseDirectory, "content", "jefe-nivel-1.png");
        using FileStream archivoJefe = File.OpenRead(rutaJefe);
        jefeNivel1 = Texture2D.FromStream(GraphicsDevice, archivoJefe);

        string rutaBolaFuego = Path.Combine(AppContext.BaseDirectory, "content", "bola-de-fuego.png");
        using FileStream archivoBolaFuego = File.OpenRead(rutaBolaFuego);
        bolaFuego = Texture2D.FromStream(GraphicsDevice, archivoBolaFuego);
    }

    private void InitializeCombat()
    {
        float altoJefe = alturaPersonaje * 1.4f;
        escalaJefe = altoJefe / fuenteJefe.Height;
        float anchoJefe = fuenteJefe.Width * escalaJefe;
        posicionJefe = new Vector2(anchoMundo * 0.82f, suelo - altoJefe);
        posicionJefe.X = MathHelper.Clamp(posicionJefe.X, 0, Math.Max(0, anchoMundo - anchoJefe));
    }

    private void UpdateCombat(GameTime gameTime)
    {
        if (super1 && accion1 == superFila)
        {
            if (frameActual1 == 2 && ultimoFrameLanzamiento1 != 2)
                LanzarBolaFuego();

            ultimoFrameLanzamiento1 = frameActual1;
        }
        else
        {
            ultimoFrameLanzamiento1 = -1;
        }

        if (super2 && accion2 == superFila2)
        {
            if (frameActual2 == 4 && ultimoFrameLanzamiento2 != 4)
                LanzarHacha();

            ultimoFrameLanzamiento2 = frameActual2;
        }
        else
        {
            ultimoFrameLanzamiento2 = -1;
        }

        float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
        ActualizarHacha(elapsed);
        ActualizarBolaFuego(elapsed);
        ActualizarDanioPersonajes(gameTime);
    }

    private void ActualizarHacha(float elapsed)
    {
        if (!hachaActiva)
            return;

        posicionHacha.X += direccionHacha * velocidadHacha * elapsed;

        temporizadorHacha += elapsed;
        if (temporizadorHacha >= tiempoEntreFramesHacha)
        {
            temporizadorHacha %= tiempoEntreFramesHacha;
            frameHacha = (frameHacha + 1) % proyectilesSuper2.Length;
        }

        float tamanoHacha = proyectilesSuper2[frameHacha].Width * escala2;
        Rectangle limitesHacha = new Rectangle(
            (int)(posicionHacha.X - tamanoHacha / 2f),
            (int)(posicionHacha.Y - tamanoHacha / 2f),
            (int)tamanoHacha,
            (int)tamanoHacha);

        if (!jefeDerrotado && limitesHacha.Intersects(ObtenerLimitesJefe()))
        {
            AplicarDanioAlJefe();
            hachaActiva = false;
            return;
        }

        if (posicionHacha.X < 0 || posicionHacha.X > anchoMundo)
            hachaActiva = false;
    }

    private void LanzarHacha()
    {
        direccionHacha = efecto2 == SpriteEffects.FlipHorizontally ? -1f : 1f;
        posicionHacha = new Vector2(
            posicion2.X + frameWidth * escala2 / 2f + direccionHacha * 28f * escala2,
            posicion2.Y + alturaPersonaje * 0.4f);
        frameHacha = 0;
        temporizadorHacha = 0;
        hachaActiva = true;
    }

    private void LanzarBolaFuego()
    {
        direccionBolaFuego = efecto1 == SpriteEffects.FlipHorizontally ? -1f : 1f;
        posicionBolaFuego = new Vector2(
            posicion.X + frameWidth * escala1 / 2f + direccionBolaFuego * 26f * escala1,
            posicion.Y + alturaPersonaje * 0.4f);
        frameBolaFuego = 0;
        temporizadorBolaFuego = 0;
        bolaFuegoActiva = true;
    }

    private void ActualizarBolaFuego(float elapsed)
    {
        if (!bolaFuegoActiva)
            return;

        posicionBolaFuego.X += direccionBolaFuego * velocidadBolaFuego * elapsed;
        temporizadorBolaFuego += elapsed;
        if (temporizadorBolaFuego >= tiempoEntreFramesFuego)
        {
            temporizadorBolaFuego %= tiempoEntreFramesFuego;
            frameBolaFuego = (frameBolaFuego + 1) % cuadrosBolaFuego.Length;
        }

        Rectangle cuadro = cuadrosBolaFuego[frameBolaFuego];
        float escala = escala1 * escalaBolaFuego;
        Rectangle limitesBola = new Rectangle(
            (int)(posicionBolaFuego.X - cuadro.Width * escala / 2f),
            (int)(posicionBolaFuego.Y - cuadro.Height * escala / 2f),
            (int)(cuadro.Width * escala),
            (int)(cuadro.Height * escala));

        if (!jefeDerrotado && limitesBola.Intersects(ObtenerLimitesJefe()))
        {
            AplicarDanioAlJefe();
            bolaFuegoActiva = false;
            return;
        }

        if (posicionBolaFuego.X < 0 || posicionBolaFuego.X > anchoMundo)
            bolaFuegoActiva = false;
    }

    private void AplicarDanioAlJefe()
    {
        vidaJefe--;
        if (vidaJefe <= 0)
        {
            jefeDerrotado = true;
            MostrarPantallaFinal(true);
        }
    }

    private Rectangle ObtenerLimitesJefe()
    {
        float anchoJefe = fuenteJefe.Width * escalaJefe;
        float altoJefe = fuenteJefe.Height * escalaJefe;
        return new Rectangle((int)posicionJefe.X, (int)posicionJefe.Y, (int)anchoJefe, (int)altoJefe);
    }

    private void DrawEnemy()
    {
        if (jefeDerrotado)
            return;

        Rectangle limites = ObtenerLimitesJefe();
        Rectangle destino = new Rectangle(limites.X - (int)desplazamientoCamara, limites.Y, limites.Width, limites.Height);
        _spriteBatch.Draw(jefeNivel1, destino, fuenteJefe, Color.White);

        Rectangle fondoBarra = new Rectangle(destino.X, destino.Y - 12, 80, 7);
        int anchoVida = fondoBarra.Width * vidaJefe / vidaMaximaJefe;
        _spriteBatch.Draw(pixel, fondoBarra, Color.DarkGray);
        if (anchoVida > 0)
            _spriteBatch.Draw(pixel, new Rectangle(fondoBarra.X, fondoBarra.Y, anchoVida, fondoBarra.Height), Color.Red);
    }

    private void DrawCombatProjectiles()
    {
        if (hachaActiva)
        {
            Rectangle fuente = proyectilesSuper2[frameHacha];
            int lado = (int)(fuente.Width * escala2);
            Rectangle destino = new Rectangle(
                (int)(posicionHacha.X - desplazamientoCamara - lado / 2f),
                (int)(posicionHacha.Y - lado / 2f),
                lado,
                lado);
            _spriteBatch.Draw(personaje2, destino, fuente, Color.White);
        }

        if (bolaFuegoActiva)
        {
            Rectangle fuente = cuadrosBolaFuego[frameBolaFuego];
            float escala = escala1 * escalaBolaFuego;
            Rectangle destino = new Rectangle(
                (int)(posicionBolaFuego.X - desplazamientoCamara - fuente.Width * escala / 2f),
                (int)(posicionBolaFuego.Y - fuente.Height * escala / 2f),
                (int)(fuente.Width * escala),
                (int)(fuente.Height * escala));
            _spriteBatch.Draw(bolaFuego, destino, fuente, Color.White);
        }
    }
}
