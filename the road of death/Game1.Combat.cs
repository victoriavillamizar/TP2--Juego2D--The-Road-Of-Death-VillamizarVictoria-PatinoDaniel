using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace the_road_of_death;

public partial class Game1
{
    private const int vidaMaximaJefe = 15;
    private const float velocidadHacha = 620f;
    private const float tiempoEntreFramesHacha = 0.08f;
    private const float velocidadBolaFuego = 720f;
    private const float escalaBolaFuego = 0.55f;
    private const float tiempoEntreFramesFuego = 0.07f;
    private static readonly Rectangle fuenteJefe = new Rectangle(44, 12, 208, 220);

    private Texture2D jefeNivel1;
    private Texture2D duendeTexture;
    private readonly Duende[] duendes = new Duende[2];
    private readonly Random aleatorioDuendes = new Random();
    private Enemy jefe;
    private Projectile hachaProyectil;
    private Projectile bolaFuegoProyectil;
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
        jefeNivel1 = Content.Load<Texture2D>("jefe-nivel-1");
        bolaFuego = Content.Load<Texture2D>("bola-de-fuego");
        duendeTexture = Content.Load<Texture2D>("duende");
        jefe = new Enemy(jefeNivel1, fuenteJefe, vidaMaximaJefe);
        hachaProyectil = new Projectile(personaje2);
        bolaFuegoProyectil = new Projectile(bolaFuego);

        for (int i = 0; i < duendes.Length; i++)
        {
            duendes[i] = new Duende(duendeTexture, new Rectangle(0, 0, duendeTexture.Width, duendeTexture.Height))
            {
                Scale = alturaPersonaje / duendeTexture.Height,
                Speed = i == 0 ? 85f : 125f,
                Health = 2,
                Active = true
            };
            ReubicarDuende(i);
        }
    }

    private void InitializeCombat()
    {
        float altoJefe = alturaPersonaje * 1.4f;
        escalaJefe = altoJefe / fuenteJefe.Height;
        float anchoJefe = fuenteJefe.Width * escalaJefe;
        posicionJefe = new Vector2(anchoMundo * 0.82f, suelo - altoJefe);
        posicionJefe.X = MathHelper.Clamp(posicionJefe.X, 0, Math.Max(0, anchoMundo - anchoJefe));
        jefe.Position = posicionJefe;
        jefe.Scale = escalaJefe;
        jefe.Health = jefe.MaximumHealth;
        jefe.Defeated = false;
        vidaJefe = vidaMaximaJefe;

        if (duendes[0] == null)
        {
            duendes[0] = new Duende(duendeTexture, new Rectangle(0, 0, duendeTexture.Width, duendeTexture.Height));
            duendes[1] = new Duende(duendeTexture, new Rectangle(0, 0, duendeTexture.Width, duendeTexture.Height));
        }

        for (int i = 0; i < duendes.Length; i++)
        {
            duendes[i].Scale = alturaPersonaje / duendeTexture.Height;
            duendes[i].Speed = i == 0 ? 85f : 125f;
            duendes[i].Health = 2;
            duendes[i].Active = true;
            ReubicarDuende(i);
        }
    }

    private void ReubicarDuende(int indice)
    {
        float minimo = Math.Max(250f, desplazamientoCamara + 220f);
        float maximo = Math.Max(minimo, anchoMundo - 250f);
        float x = aleatorioDuendes.Next((int)minimo, (int)maximo + 1);
        duendes[indice].Position = new Vector2(x, suelo - duendeTexture.Height * duendes[indice].Scale);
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
        ActualizarDuendes(elapsed);
        ActualizarDanioPersonajes(gameTime);
    }

    private void ActualizarDuendes(float elapsed)
    {
        for (int i = 0; i < duendes.Length; i++)
        {
            if (!duendes[i].Active)
            {
                if (aleatorioDuendes.NextDouble() < 0.002)
                {
                    duendes[i].Health = 2;
                    duendes[i].Active = true;
                    ReubicarDuende(i);
                }
                continue;
            }

            duendes[i].Update(elapsed, posicion, posicion2);

            Rectangle limitesDuende = duendes[i].GetBounds();
            Rectangle limitesPersonaje1 = new Rectangle((int)posicion.X, (int)posicion.Y,
                (int)(frameWidth * escala1), (int)alturaPersonaje);
            Rectangle limitesPersonaje2 = new Rectangle((int)posicion2.X, (int)posicion2.Y,
                (int)(frameWidth * escala2), (int)alturaPersonaje);

            if (invulnerabilidadPersonaje1 <= 0 && limitesDuende.Intersects(limitesPersonaje1))
            {
                vidaPersonaje1 = Math.Max(0, vidaPersonaje1 - 1);
                if (jugador1 != null)
                    jugador1.Health = vidaPersonaje1;
                invulnerabilidadPersonaje1 = 0.8f;
            }
            if (invulnerabilidadPersonaje2 <= 0 && limitesDuende.Intersects(limitesPersonaje2))
            {
                vidaPersonaje2 = Math.Max(0, vidaPersonaje2 - 1);
                if (jugador2 != null)
                    jugador2.Health = vidaPersonaje2;
                invulnerabilidadPersonaje2 = 0.8f;
            }

            if (duendes[i].Position.X < 0)
                duendes[i].Position.X = 0;
            else if (duendes[i].Position.X > anchoMundo - limitesDuende.Width)
                duendes[i].Position.X = anchoMundo - limitesDuende.Width;
        }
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

        if (!jefe.Defeated && limitesHacha.Intersects(jefe.GetBounds()))
        {
            AplicarDanioAlJefe();
            hachaActiva = false;
            return;
        }

        for (int i = 0; i < duendes.Length; i++)
        {
            if (duendes[i].Active && limitesHacha.Intersects(duendes[i].GetBounds()))
            {
                duendes[i].TakeDamage();
                hachaActiva = false;
                break;
            }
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
        hachaProyectil.Launch(posicionHacha, direccionHacha, velocidadHacha, proyectilesSuper2[0], escala2);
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
        bolaFuegoProyectil.Launch(posicionBolaFuego, direccionBolaFuego, velocidadBolaFuego, cuadrosBolaFuego[0], escala1 * escalaBolaFuego);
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

        if (!jefe.Defeated && limitesBola.Intersects(jefe.GetBounds()))
        {
            AplicarDanioAlJefe();
            bolaFuegoActiva = false;
            return;
        }

        for (int i = 0; i < duendes.Length; i++)
        {
            if (duendes[i].Active && limitesBola.Intersects(duendes[i].GetBounds()))
            {
                duendes[i].TakeDamage();
                duendes[i].TakeDamage();
                bolaFuegoActiva = false;
                break;
            }
        }

        if (posicionBolaFuego.X < 0 || posicionBolaFuego.X > anchoMundo)
            bolaFuegoActiva = false;
    }

    private void AplicarDanioAlJefe()
    {
        jefe.TakeDamage();
        vidaJefe = jefe.Health;
        jefeDerrotado = jefe.Defeated;
        if (jefe.Defeated)
            MostrarPantallaFinal(true);
    }

    private Rectangle ObtenerLimitesJefe()
    {
        float anchoJefe = fuenteJefe.Width * escalaJefe;
        float altoJefe = fuenteJefe.Height * escalaJefe;
        return new Rectangle((int)posicionJefe.X, (int)posicionJefe.Y, (int)anchoJefe, (int)altoJefe);
    }

    private void DrawEnemy()
    {
        jefe.Draw(_spriteBatch, pixel, desplazamientoCamara);

        foreach (Duende duende in duendes)
            duende.Draw(_spriteBatch, desplazamientoCamara);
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
