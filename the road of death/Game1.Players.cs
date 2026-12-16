using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace the_road_of_death;

public partial class Game1
{
    private const int frameWidth = 256;
    private const int frameHeight = 512;
    private const int columnasAnimacion = 8;
    private const int filasAnimacion = 4;
    private const int idleFila = 0;
    private const int correrFila = 0;
    private const int saltoFila = 1;
    private const int agacharFila = 2;
    private const int superFila = 3;
    private const int idleFila2 = 1;
    private const int correrFila2 = 1;
    private const int saltoFila2 = 2;
    private const int agacharFila2 = 3;
    private const int superFila2 = 4;
    private const int frameAgachado = 2;
    private const int frameReposo2 = 0;
    private const float velocidadMovimiento = 3f;

    private Vector2 posicion;
    private Vector2 posicion2;
    private int frameActual1;
    private int frameActual2;
    private int filaAnterior1 = -1;
    private int filaAnterior2 = -1;
    private double temporizador1;
    private double temporizador2;
    private const double tiempoPorFrame = 0.1;
    private bool caminando1;
    private bool caminando2;
    private SpriteEffects efecto1 = SpriteEffects.None;
    private SpriteEffects efecto2 = SpriteEffects.None;
    private int accion1;
    private int accion2;
    private float velocidadY1;
    private float velocidadY2;
    private bool saltando1;
    private bool saltando2;
    private bool agachado1;
    private bool agachado2;
    private bool super1;
    private bool super2;

    private void InitializePlayers()
    {
        posicion = new Vector2(100, 280);
        posicion2 = new Vector2(400, 300);
    }

    private void UpdatePlayers(GameTime gameTime)
    {
        KeyboardState teclado = Keyboard.GetState();
        if (!personaje1Activo)
        {
            caminando1 = false;
            agachado1 = false;
            super1 = false;
            saltando1 = false;
            velocidadY1 = 0;
        }
        if (!personaje2Activo)
        {
            caminando2 = false;
            agachado2 = false;
            super2 = false;
            saltando2 = false;
            velocidadY2 = 0;
        }
        bool avanzarDerecha1 = personaje1Activo && teclado.IsKeyDown(Keys.Right);
        bool avanzarIzquierda1 = personaje1Activo && teclado.IsKeyDown(Keys.Left);
        bool avanzarDerecha2 = personaje2Activo && teclado.IsKeyDown(Keys.D);
        bool avanzarIzquierda2 = personaje2Activo && teclado.IsKeyDown(Keys.A);

        caminando1 = false;
        agachado1 = personaje1Activo && teclado.IsKeyDown(Keys.Down);
        super1 = personaje1Activo && teclado.IsKeyDown(Keys.V);
        bool bloqueoHorizontal1 = agachado1 && !saltando1 && !super1;
        avanzarDerecha1 &= !bloqueoHorizontal1;
        avanzarIzquierda1 &= !bloqueoHorizontal1;

        if (avanzarDerecha1)
        {
            posicion.X += velocidadMovimiento;
            caminando1 = true;
            efecto1 = SpriteEffects.None;
        }
        if (avanzarIzquierda1)
        {
            posicion.X -= velocidadMovimiento;
            caminando1 = true;
            efecto1 = SpriteEffects.FlipHorizontally;
        }
        if (personaje1Activo && teclado.IsKeyDown(Keys.Up) && !saltando1)
        {
            velocidadY1 = -9.5f;
            saltando1 = true;
        }

        posicion.Y += velocidadY1;
        if (saltando1)
        {
            velocidadY1 += 0.42f;
            if (posicion.Y >= suelo - alturaPersonaje)
            {
                posicion.Y = suelo - alturaPersonaje;
                velocidadY1 = 0;
                saltando1 = false;
            }
        }

        if (super1)
            accion1 = superFila;
        else if (saltando1)
            accion1 = saltoFila;
        else if (agachado1)
            accion1 = agacharFila;
        else if (caminando1)
            accion1 = correrFila;
        else
            accion1 = idleFila;

        caminando2 = false;
        agachado2 = personaje2Activo && teclado.IsKeyDown(Keys.S);
        super2 = personaje2Activo && teclado.IsKeyDown(Keys.M);
        bool bloqueoHorizontal2 = agachado2 && !saltando2 && !super2;
        avanzarDerecha2 &= !bloqueoHorizontal2;
        avanzarIzquierda2 &= !bloqueoHorizontal2;

        if (avanzarDerecha1 || avanzarDerecha2)
            inicioOleadaDuendes = true;

        if (avanzarDerecha2)
        {
            posicion2.X += velocidadMovimiento;
            caminando2 = true;
            efecto2 = SpriteEffects.None;
        }
        if (avanzarIzquierda2)
        {
            posicion2.X -= velocidadMovimiento;
            caminando2 = true;
            efecto2 = SpriteEffects.FlipHorizontally;
        }
        if (personaje2Activo && teclado.IsKeyDown(Keys.W) && !saltando2)
        {
            velocidadY2 = -9.5f;
            saltando2 = true;
        }

        posicion2.Y += velocidadY2;
        if (saltando2)
        {
            velocidadY2 += 0.42f;
            if (posicion2.Y >= sueloPersonaje2 - alturaPersonaje)
            {
                posicion2.Y = sueloPersonaje2 - alturaPersonaje;
                velocidadY2 = 0;
                saltando2 = false;
            }
        }

        if (super2)
            accion2 = superFila2;
        else if (saltando2)
            accion2 = saltoFila2;
        else if (agachado2)
            accion2 = agacharFila2;
        else if (caminando2)
            accion2 = correrFila2;
        else
            accion2 = idleFila2;

        ActualizarCamara(avanzarDerecha1 && avanzarDerecha2, avanzarIzquierda1 && avanzarIzquierda2);
        float limiteIzquierdo = desplazamientoCamara;
        float limiteDerecho = Math.Min(anchoMundo, desplazamientoCamara + GraphicsDevice.Viewport.Width);
        posicion.X = MathHelper.Clamp(
            posicion.X,
            limiteIzquierdo,
            Math.Max(limiteIzquierdo, limiteDerecho - frameWidth * escala1));
        if (jugador1 != null)
        {
            jugador1.Position = posicion;
            jugador1.Scale = escala1;
        }
        posicion2.X = MathHelper.Clamp(
            posicion2.X,
            limiteIzquierdo,
            Math.Max(limiteIzquierdo, limiteDerecho - frameWidth * escala2));
        if (jugador2 != null)
        {
            jugador2.Position = posicion2;
            jugador2.Scale = escala2;
        }

        bool congelarAgachado1 = agachado1 && !saltando1 && !super1;
        bool congelarAgachado2 = agachado2 && !saltando2 && !super2;
        bool animar1 = !congelarAgachado1 && (caminando1 || saltando1 || super1);
        bool animar2 = !congelarAgachado2 && (caminando2 || saltando2 || super2);
        int cantidadFrames1 = accion1 == saltoFila
            ? cuadrosSalto1.Length
            : accion1 == agacharFila
                ? cuadrosAgachado1.Length
                : accion1 == superFila ? cuadrosSuper1.Length : columnasAnimacion;
        int cantidadFrames2 = accion2 == agacharFila2
            ? cuadrosAgachado2.Length
            : accion2 == correrFila2
                ? cuadrosCarrera2.Length
                : accion2 == superFila2 ? cuadrosSuper2.Length : columnasAnimacion;
        ActualizarFrame(ref frameActual1, ref filaAnterior1, ref temporizador1, accion1, animar1, cantidadFrames1, gameTime.ElapsedGameTime.TotalSeconds);
        ActualizarFrame(ref frameActual2, ref filaAnterior2, ref temporizador2, accion2, animar2, cantidadFrames2, gameTime.ElapsedGameTime.TotalSeconds);

        if (congelarAgachado1)
            frameActual1 = frameAgachado;

        if (congelarAgachado2)
            frameActual2 = frameAgachado;
    }

    private void ActualizarFrame(ref int frame, ref int filaAnterior, ref double temporizador, int fila, bool animar, int cantidadFrames, double tiempoTranscurrido)
    {
        if (fila != filaAnterior)
        {
            frame = 0;
            temporizador = 0;
            filaAnterior = fila;
        }

        if (!animar)
        {
            frame = 0;
            temporizador = 0;
            return;
        }

        temporizador += tiempoTranscurrido;
        if (temporizador >= tiempoPorFrame)
        {
            temporizador %= tiempoPorFrame;
            frame = (frame + 1) % cantidadFrames;
        }
    }

    private void DrawPlayers()
    {
        bool reposo1 = !caminando1 && !saltando1 && !agachado1 && !super1;
        bool reposo2 = !caminando2 && !saltando2 && !agachado2 && !super2;
        Rectangle cuadro1 = reposo1
            ? cuadroReposo1
            : limitesFrames1[accion1, frameActual1];
        Rectangle cuadro2 = reposo2
            ? ObtenerFrameEstatico(limitesFrames2, frameReposo2)
            : limitesFrames2[accion2, frameActual2];
        Vector2 centro1 = new Vector2(posicion.X - desplazamientoCamara + frameWidth * escala1 / 2f, posicion.Y + alturaPersonaje);
        Vector2 centro2 = new Vector2(posicion2.X - desplazamientoCamara + frameWidth * escala2 / 2f, posicion2.Y + alturaPersonaje);

        if (accion1 == saltoFila)
            cuadro1 = cuadrosSalto1[frameActual1];
        else if (accion1 == agacharFila)
            cuadro1 = cuadrosAgachado1[frameActual1];
        else if (accion1 == superFila)
            cuadro1 = cuadrosSuper1[frameActual1];

        if (accion2 == correrFila2)
            cuadro2 = cuadrosCarrera2[frameActual2];
        else if (accion2 == agacharFila2)
            cuadro2 = cuadrosAgachado2[frameActual2];
        else if (accion2 == superFila2)
            cuadro2 = frameActual2 is 4 or 5
                ? cuadrosSuper2[6]
                : cuadrosSuper2[frameActual2];

        if (reposo2)
            cuadro2 = ObtenerFrameEstatico(limitesFrames2, frameReposo2);

        if (personaje1Activo)
        {
            _spriteBatch.Draw(personaje, centro1, cuadro1, Color.White, 0f,
                new Vector2(cuadro1.Width / 2f, cuadro1.Height), escala1, efecto1, 0f);
        }
        if (personaje2Activo)
        {
            _spriteBatch.Draw(personaje2, centro2, cuadro2, Color.White, 0f,
                new Vector2(cuadro2.Width / 2f, cuadro2.Height), escala2, efecto2, 0f);
        }
    }

    private Rectangle ObtenerFrameEstatico(Rectangle[,] frames, int indice)
    {
        int indiceSeguro = Math.Clamp(indice, 0, frames.Length - 1);
        int columnas = frames.GetLength(1);
        return frames[indiceSeguro / columnas, indiceSeguro % columnas];
    }
}
