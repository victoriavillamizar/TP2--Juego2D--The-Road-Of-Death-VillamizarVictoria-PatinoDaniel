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
    private const float velocidadEstacaJefe = 500f;
    private const float tiempoEntreFramesEstaca = 0.08f;
    private const float rangoAtaqueJefe = 560f;
    private const float distanciaLateralTeletransporteJefe = 360f;
    private Texture2D jefeNivel1;
    private Texture2D duendeTexture;
    private Texture2D jefeAnimacionCompleta;
    private readonly Duende[] duendes = new Duende[6];
    private readonly double[] momentoAparicionDuende = new double[6];
    private readonly double[] temporizadorDuende = new double[6];
    private bool inicioOleadaDuendes;
    private int ladoAnteriorAparicionDuende;
    private int duendesDerrotados;
    private bool jefeActivo;
    private bool jefeAtacando;
    private double temporizadorTeletransporteJefe;
    private double intervaloTeletransporteJefe;
    private int ladoTeletransporteJefe;
    private int estadoAnimacionJefe = -1;
    private int frameJefe;
    private double temporizadorJefe;
    private int ultimoFrameLanzamientoEstaca = -1;
    private static readonly Rectangle[] framesJefeReposo =
    {
        new Rectangle(108, 44, 208, 220),
        new Rectangle(492, 44, 208, 220),
        new Rectangle(872, 48, 216, 216),
        new Rectangle(1256, 48, 216, 216),
        new Rectangle(1644, 48, 208, 216),
        new Rectangle(2028, 44, 208, 220),
        new Rectangle(2412, 44, 208, 220),
        new Rectangle(2796, 44, 208, 220)
    };
    private static readonly Rectangle[] framesJefeAtaque =
    {
        new Rectangle(108, 332, 208, 220),
        new Rectangle(480, 336, 232, 216),
        new Rectangle(856, 328, 252, 224),
        new Rectangle(1236, 320, 256, 232),
        new Rectangle(1544, 336, 368, 216),
        new Rectangle(1920, 344, 384, 208),
        new Rectangle(2304, 340, 384, 212),
        new Rectangle(2692, 336, 376, 216),
        new Rectangle(3080, 332, 368, 220),
        new Rectangle(3564, 332, 208, 220)
    };
    private static readonly Rectangle[] framesJefeDerrota =
    {
        new Rectangle(108, 620, 208, 220),
        new Rectangle(488, 616, 240, 224),
        new Rectangle(868, 620, 208, 220),
        new Rectangle(1264, 620, 208, 220),
        new Rectangle(1644, 620, 208, 220)
    };
    private readonly Random aleatorioDuendes = new Random();
    private Enemy jefe;
    private Projectile hachaProyectil;
    private Projectile bolaFuegoProyectil;
    private Vector2 posicionJefe;
    private float escalaJefe;
    private int vidaJefe = vidaMaximaJefe;
    private bool jefeDerrotado;
    private bool personaje1Activo = true;
    private bool personaje2Activo = true;

    private bool hachaActiva;
    private Vector2 posicionHacha;
    private float direccionHacha;
    private int frameHacha;
    private double temporizadorHacha;
    private int ultimoFrameLanzamiento2 = -1;
    private Texture2D bolaFuego;
    private Texture2D estacaHoja;
    private Projectile estacaJefe;
    private int frameEstacaJefe;
    private double temporizadorEstacaJefe;
    private bool bolaFuegoActiva;
    private Vector2 posicionBolaFuego;
    private float direccionBolaFuego;
    private int frameBolaFuego;
    private double temporizadorBolaFuego;
    private int ultimoFrameLanzamiento1 = -1;

    private void LoadCombatContent()
    {
        jefeNivel1 = Content.Load<Texture2D>("jefe-nivel-1");
        jefeAnimacionCompleta = Content.Load<Texture2D>("jefeanimacioncompleta");
        bolaFuego = Content.Load<Texture2D>("bola-de-fuego");
        estacaHoja = Content.Load<Texture2D>("estaca_hoja");
        duendeTexture = Content.Load<Texture2D>("animacioncompletaduende");
        jefe = new Enemy(jefeAnimacionCompleta, framesJefeReposo[0], vidaMaximaJefe);
        hachaProyectil = new Projectile(personaje2);
        bolaFuegoProyectil = new Projectile(bolaFuego);
        estacaJefe = new Projectile(estacaHoja);

        for (int i = 0; i < duendes.Length; i++)
        {
            duendes[i] = new Duende(duendeTexture)
            {
                Scale = alturaPersonaje / 341f,
                Speed = 35f + (float)aleatorioDuendes.NextDouble() * 35f,
                Health = 2,
                Active = false
            };
            temporizadorDuende[i] = 0;
        }
    }

    private void InitializeCombat()
    {
        float altoJefe = alturaPersonaje * 1.8f;
        escalaJefe = altoJefe / 288f;
        float anchoJefe = 384f * escalaJefe;
        posicionJefe = new Vector2(anchoMundo * 0.82f, suelo);
        posicionJefe.X = MathHelper.Clamp(posicionJefe.X, anchoJefe / 2f, Math.Max(anchoJefe / 2f, anchoMundo - anchoJefe / 2f));
        jefe.Position = posicionJefe;
        jefe.Scale = escalaJefe;
        jefe.Health = jefe.MaximumHealth;
        jefe.Defeated = false;
        vidaJefe = vidaMaximaJefe;
        duendesDerrotados = 0;
        inicioOleadaDuendes = false;
        ladoAnteriorAparicionDuende = aleatorioDuendes.Next(0, 2) == 0 ? -1 : 1;
        personaje1Activo = true;
        personaje2Activo = true;
        jefeActivo = false;
        jefeAtacando = false;
        temporizadorTeletransporteJefe = 0;
        intervaloTeletransporteJefe = 2.5 + aleatorioDuendes.NextDouble();
        ladoTeletransporteJefe = aleatorioDuendes.Next(0, 2) == 0 ? -1 : 1;
        estadoAnimacionJefe = -1;
        frameJefe = 0;
        temporizadorJefe = 0;
        ultimoFrameLanzamientoEstaca = -1;
        frameEstacaJefe = 0;
        temporizadorEstacaJefe = 0;
        estacaJefe.Active = false;
        jefe.Source = framesJefeReposo[0];
        jefe.Texture = jefeAnimacionCompleta;

        if (duendes[0] == null)
        {
            for (int i = 0; i < duendes.Length; i++)
            {
                duendes[i] = new Duende(duendeTexture);
            }
        }

        for (int i = 0; i < duendes.Length; i++)
        {
            duendes[i].Scale = alturaPersonaje / 341f;
            duendes[i].Speed = 35f + (float)aleatorioDuendes.NextDouble() * 35f;
            duendes[i].Health = 2;
            duendes[i].Active = false;
            duendes[i].Defeated = false;
            duendes[i].Contado = false;
            duendes[i].Position = new Vector2(posicionJefe.X + 20f + i * 18f, suelo);
            temporizadorDuende[i] = 0;
            double intervalo = 0.65 + aleatorioDuendes.NextDouble() * 1.1;
            momentoAparicionDuende[i] = i == 0
                ? 0.3 + aleatorioDuendes.NextDouble() * 0.6
                : momentoAparicionDuende[i - 1] + intervalo;
        }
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
        ActualizarEstacaJefe(elapsed);
        ActualizarDuendes(elapsed);
        ActualizarJefe(elapsed);
        ActualizarDanioPersonajes(gameTime);
        VerificarEstadoPersonajes();
    }

    private void ActualizarDuendes(float elapsed)
    {
        for (int i = 0; i < duendes.Length; i++)
        {
            if (inicioOleadaDuendes && !duendes[i].Active && !duendes[i].Defeated && !jefeActivo)
            {
                temporizadorDuende[i] += elapsed;
                if (temporizadorDuende[i] >= momentoAparicionDuende[i])
                {
                    duendes[i].Active = true;
                    duendes[i].Position = new Vector2(ObtenerXEntradaDuende(), suelo);
                }
            }

            if (duendes[i].Defeated && !duendes[i].Contado)
            {
                duendes[i].Contado = true;
                duendesDerrotados++;
                if (duendesDerrotados >= 6)
                {
                    jefeActivo = true;
                    frameJefe = 8;
                    temporizadorTeletransporteJefe = 0;
                }
            }

            if (!duendes[i].Active)
                continue;

            Vector2 objetivo1 = personaje1Activo ? posicion : new Vector2(-10000, posicion.Y);
            Vector2 objetivo2 = personaje2Activo ? posicion2 : new Vector2(-10000, posicion2.Y);
            duendes[i].Update(elapsed, objetivo1, objetivo2);

            Rectangle limitesDuende = duendes[i].GetBounds();
            Rectangle limitesPersonaje1 = new Rectangle((int)posicion.X, (int)posicion.Y,
                (int)(frameWidth * escala1), (int)alturaPersonaje);
            Rectangle limitesPersonaje2 = new Rectangle((int)posicion2.X, (int)posicion2.Y,
                (int)(frameWidth * escala2), (int)alturaPersonaje);

            if (personaje1Activo && invulnerabilidadPersonaje1 <= 0 && limitesDuende.Intersects(limitesPersonaje1))
            {
                vidaPersonaje1 = Math.Max(0, vidaPersonaje1 - 1);
                if (jugador1 != null)
                    jugador1.Health = vidaPersonaje1;
                invulnerabilidadPersonaje1 = 0.8f;
                if (vidaPersonaje1 == 0)
                    personaje1Activo = false;
            }
            if (personaje2Activo && invulnerabilidadPersonaje2 <= 0 && limitesDuende.Intersects(limitesPersonaje2))
            {
                vidaPersonaje2 = Math.Max(0, vidaPersonaje2 - 1);
                if (jugador2 != null)
                    jugador2.Health = vidaPersonaje2;
                invulnerabilidadPersonaje2 = 0.8f;
                if (vidaPersonaje2 == 0)
                    personaje2Activo = false;
            }

            if (duendes[i].Position.X < 0)
                duendes[i].Position.X = limitesDuende.Width / 2f;
            else if (duendes[i].Position.X > anchoMundo)
                duendes[i].Position.X = anchoMundo - limitesDuende.Width / 2f;
        }
    }

    private float ObtenerXEntradaDuende()
    {
        ladoAnteriorAparicionDuende *= -1;
        float centroJugadores;
        if (personaje1Activo && personaje2Activo)
        {
            centroJugadores = (
                posicion.X + frameWidth * escala1 / 2f +
                posicion2.X + frameWidth * escala2 / 2f) / 2f;
        }
        else if (personaje1Activo)
        {
            centroJugadores = posicion.X + frameWidth * escala1 / 2f;
        }
        else
        {
            centroJugadores = posicion2.X + frameWidth * escala2 / 2f;
        }

        float distancia = Math.Max(280f, GraphicsDevice.Viewport.Width * 0.55f);
        float medioDuende = 90f * alturaPersonaje / 341f;
        float x = centroJugadores + ladoAnteriorAparicionDuende * distancia;
        return MathHelper.Clamp(x, medioDuende, Math.Max(medioDuende, anchoMundo - medioDuende));
    }

    private void ActualizarJefe(float elapsed)
    {
        if (!jefeActivo)
        {
            jefeAtacando = false;
            estadoAnimacionJefe = 0;
            frameJefe = 0;
            temporizadorJefe = 0;
            jefe.Source = framesJefeReposo[0];
            jefe.Position = posicionJefe;
            return;
        }

        temporizadorTeletransporteJefe += elapsed;
        if (temporizadorTeletransporteJefe >= intervaloTeletransporteJefe)
        {
            TeletransportarJefe();
            temporizadorTeletransporteJefe = 0;
            intervaloTeletransporteJefe = 2.5 + aleatorioDuendes.NextDouble() * 1.5;
        }

        float distanciaJugador1 = personaje1Activo
            ? Math.Abs(posicion.X - posicionJefe.X)
            : float.MaxValue;
        float distanciaJugador2 = personaje2Activo
            ? Math.Abs(posicion2.X - posicionJefe.X)
            : float.MaxValue;
        bool atacar = Math.Min(distanciaJugador1, distanciaJugador2) <= rangoAtaqueJefe;
        if (atacar != jefeAtacando)
        {
            jefeAtacando = atacar;
            frameJefe = 0;
            temporizadorJefe = 0;
        }

        int nuevoEstado = jefe.Defeated ? 2 : jefeAtacando ? 1 : 0;
        if (nuevoEstado != estadoAnimacionJefe)
        {
            estadoAnimacionJefe = nuevoEstado;
            frameJefe = 0;
            temporizadorJefe = 0;
        }

        Rectangle[] framesActuales = nuevoEstado switch
        {
            2 => framesJefeDerrota,
            1 => framesJefeAtaque,
            _ => framesJefeReposo
        };
        frameJefe %= framesActuales.Length;
        temporizadorJefe += elapsed;
        if (temporizadorJefe >= 0.10)
        {
            temporizadorJefe %= 0.10;
            frameJefe = (frameJefe + 1) % framesActuales.Length;
        }

        jefe.Source = framesActuales[frameJefe];

        jefe.Position = posicionJefe;

        if (!jefeAtacando || frameJefe != 4)
        {
            ultimoFrameLanzamientoEstaca = -1;
        }
        else if (ultimoFrameLanzamientoEstaca != frameJefe)
        {
            LanzarEstacaJefe();
            ultimoFrameLanzamientoEstaca = frameJefe;
        }
    }

    private void LanzarEstacaJefe()
    {
        float objetivoX;
        if (personaje1Activo && personaje2Activo)
            objetivoX = Math.Abs(posicion.X - posicionJefe.X) < Math.Abs(posicion2.X - posicionJefe.X)
                ? posicion.X
                : posicion2.X;
        else if (personaje1Activo)
            objetivoX = posicion.X;
        else if (personaje2Activo)
            objetivoX = posicion2.X;
        else
            return;

        float direccion = objetivoX < posicionJefe.X ? -1f : 1f;
        float ancho = framesJefeAtaque[0].Width * escalaJefe;
        Vector2 origen = new Vector2(
            posicionJefe.X + direccion * ancho * 0.4f,
            suelo - 75f);
        frameEstacaJefe = 0;
        temporizadorEstacaJefe = 0;
        estacaJefe.Launch(origen, direccion, velocidadEstacaJefe, new Rectangle(0, 0, 128, 96), 0.45f);
    }

    private void ActualizarEstacaJefe(float elapsed)
    {
        if (estacaJefe == null || !estacaJefe.Active)
            return;

        estacaJefe.Update(elapsed);
        temporizadorEstacaJefe += elapsed;
        if (temporizadorEstacaJefe >= tiempoEntreFramesEstaca)
        {
            temporizadorEstacaJefe %= tiempoEntreFramesEstaca;
            frameEstacaJefe = (frameEstacaJefe + 1) % 6;
            estacaJefe.Source = new Rectangle(frameEstacaJefe * 128, 0, 128, 96);
        }

        Rectangle bounds = estacaJefe.GetBounds();
        Rectangle hitboxEstaca = new Rectangle(
            bounds.X + bounds.Width / 8,
            (int)estacaJefe.Position.Y - 9,
            bounds.Width * 3 / 4,
            18);

        if (personaje1Activo &&
            invulnerabilidadPersonaje1 <= 0 &&
            hitboxEstaca.Intersects(ObtenerLimitesJugadorParaEstaca(posicion, escala1, agachado1 && !saltando1 && !super1)))
        {
            AplicarDanioEstaca(true);
            return;
        }

        if (personaje2Activo &&
            invulnerabilidadPersonaje2 <= 0 &&
            hitboxEstaca.Intersects(ObtenerLimitesJugadorParaEstaca(posicion2, escala2, agachado2 && !saltando2 && !super2)))
        {
            AplicarDanioEstaca(false);
            return;
        }

        if (estacaJefe.Position.X < 0 || estacaJefe.Position.X > anchoMundo)
            estacaJefe.Active = false;
    }

    private Rectangle ObtenerLimitesJugadorParaEstaca(Vector2 posicionJugador, float escala, bool agachado)
    {
        int alto = agachado ? (int)(alturaPersonaje * 0.48f) : (int)alturaPersonaje;
        int ancho = (int)(frameWidth * escala);
        int baseY = (int)(posicionJugador.Y + alturaPersonaje);
        return new Rectangle((int)posicionJugador.X, baseY - alto, ancho, alto);
    }

    private void AplicarDanioEstaca(bool jugadorUno)
    {
        if (jugadorUno)
        {
            vidaPersonaje1 = Math.Max(0, vidaPersonaje1 - 1);
            if (jugador1 != null)
                jugador1.Health = vidaPersonaje1;
            invulnerabilidadPersonaje1 = 0.8f;
            if (vidaPersonaje1 == 0)
                personaje1Activo = false;
        }
        else
        {
            vidaPersonaje2 = Math.Max(0, vidaPersonaje2 - 1);
            if (jugador2 != null)
                jugador2.Health = vidaPersonaje2;
            invulnerabilidadPersonaje2 = 0.8f;
            if (vidaPersonaje2 == 0)
                personaje2Activo = false;
        }

        estacaJefe.Active = false;
        VerificarEstadoPersonajes();
    }

    private void TeletransportarJefe()
    {
        float centroJugadores;
        if (personaje1Activo && personaje2Activo)
            centroJugadores = (posicion.X + posicion2.X) / 2f;
        else if (personaje1Activo)
            centroJugadores = posicion.X;
        else if (personaje2Activo)
            centroJugadores = posicion2.X;
        else
            return;

        ladoTeletransporteJefe *= -1;
        float medioAnchoJefe = framesJefeAtaque[0].Width * escalaJefe / 2f;
        float destinoX = centroJugadores + ladoTeletransporteJefe * distanciaLateralTeletransporteJefe;
        posicionJefe.X = MathHelper.Clamp(
            destinoX,
            medioAnchoJefe,
            Math.Max(medioAnchoJefe, anchoMundo - medioAnchoJefe));
        jefe.Position = posicionJefe;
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

        if (jefeActivo && !jefe.Defeated && limitesHacha.Intersects(jefe.GetBounds()))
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

        if (jefeActivo && !jefe.Defeated && limitesBola.Intersects(jefe.GetBounds()))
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
        {
            if (estacaJefe != null)
                estacaJefe.Active = false;
            MostrarPantallaFinal(true);
        }
    }

    private void VerificarEstadoPersonajes()
    {
        if (vidaPersonaje1 <= 0)
        {
            personaje1Activo = false;
            if (jugador1 != null)
                jugador1.Health = 0;
        }

        if (vidaPersonaje2 <= 0)
        {
            personaje2Activo = false;
            if (jugador2 != null)
                jugador2.Health = 0;
        }

        if (!pantallaFinal && vidaPersonaje1 <= 0 && vidaPersonaje2 <= 0)
            MostrarPantallaFinal(false);
    }

    private Rectangle ObtenerLimitesJefe()
    {
        return jefe.GetBounds();
    }

    private void DrawEnemy()
    {
        jefe.Draw(_spriteBatch, pixel, desplazamientoCamara);

        foreach (Duende duende in duendes)
            duende.Draw(_spriteBatch, desplazamientoCamara);
    }

    private void DrawCombatProjectiles()
    {
        if (estacaJefe != null && estacaJefe.Active)
        {
            Rectangle bounds = estacaJefe.GetBounds();
            bounds.X -= (int)desplazamientoCamara;
            SpriteEffects efecto = estacaJefe.Direction < 0
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;
            _spriteBatch.Draw(
                estacaHoja,
                bounds,
                estacaJefe.Source,
                Color.White,
                0f,
                Vector2.Zero,
                efecto,
                0f);
        }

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
