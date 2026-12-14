using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace the_road_of_death;

public partial class Game1
{
    private Texture2D personaje;
    private Texture2D personaje2;
    private Texture2D fondo;
    private Texture2D _fondoInterfaz;
    private Texture2D pixel;
    private Rectangle[] botones;
    private readonly Rectangle[] cuadrosSalto1 =
    {
        new Rectangle(80, 760, 208, 244),
        new Rectangle(420, 704, 200, 288),
        new Rectangle(724, 664, 204, 284),
        new Rectangle(1044, 624, 208, 288),
        new Rectangle(1396, 684, 200, 304),
        new Rectangle(1736, 768, 196, 232)
    };
    private readonly Rectangle[] cuadrosAgachado1 =
    {
        new Rectangle(76, 1164, 192, 296),
        new Rectangle(404, 1212, 196, 244),
        new Rectangle(728, 1232, 192, 224),
        new Rectangle(1064, 1252, 180, 208),
        new Rectangle(1388, 1196, 188, 260),
        new Rectangle(1720, 1164, 180, 296)
    };
    private readonly Rectangle[] cuadrosAgachado2 =
    {
        new Rectangle(60, 1060, 140, 228),
        new Rectangle(296, 1096, 168, 192),
        new Rectangle(568, 1128, 200, 160),
        new Rectangle(880, 1112, 176, 176),
        new Rectangle(1200, 1060, 156, 236)
    };
    private readonly Rectangle[] cuadrosCarrera2 =
    {
        new Rectangle(64, 384, 152, 228),
        new Rectangle(260, 360, 188, 268),
        new Rectangle(492, 380, 212, 224),
        new Rectangle(772, 384, 184, 228),
        new Rectangle(1048, 384, 156, 236),
        new Rectangle(1280, 372, 176, 260),
        new Rectangle(1536, 384, 200, 232),
        new Rectangle(1804, 388, 200, 228)
    };
    private readonly Rectangle cuadroReposo1 = new Rectangle(1716, 1628, 176, 276);
    private readonly Rectangle[] cuadrosSuper1 =
    {
        new Rectangle(64, 1628, 208, 276),
        new Rectangle(396, 1632, 204, 272),
        new Rectangle(680, 1632, 212, 272),
        new Rectangle(1412, 1632, 212, 272),
        new Rectangle(1716, 1628, 176, 276)
    };
    private readonly Rectangle[] cuadrosSuper2 =
    {
        new Rectangle(36, 1392, 164, 212),
        new Rectangle(288, 1376, 172, 228),
        new Rectangle(516, 1376, 196, 228),
        new Rectangle(772, 1388, 248, 220),
        new Rectangle(1088, 1396, 80, 80),
        new Rectangle(1420, 1424, 80, 84),
        new Rectangle(1576, 1384, 180, 220),
        new Rectangle(1856, 1388, 148, 220)
    };
    private readonly Rectangle[] proyectilesSuper2 =
    {
        new Rectangle(1088, 1396, 80, 80),
        new Rectangle(1420, 1424, 80, 84)
    };
    private readonly Rectangle[] cuadrosBolaFuego =
    {
        new Rectangle(896, 764, 384, 252),
        new Rectangle(752, 1256, 532, 288)
    };

    private const float alturaPersonaje = 106f;
    private const float suelo = 372f;
    private const float sueloPersonaje2 = 374f;
    private float escala1;
    private float escala2;
    private Rectangle[,] limitesFrames1;
    private Rectangle[,] limitesFrames2;

    private void LoadGameContent()
    {
        string ruta = Path.Combine(AppContext.BaseDirectory, "content", "animacioncompletapj1.png");
        using (FileStream archivo = File.OpenRead(ruta))
        {
            personaje = Texture2D.FromStream(GraphicsDevice, archivo);
        }

        string ruta2 = Path.Combine(AppContext.BaseDirectory, "content", "animacioncompletapj2.png");
        using (FileStream archivo2 = File.OpenRead(ruta2))
        {
            personaje2 = Texture2D.FromStream(GraphicsDevice, archivo2);
        }

        limitesFrames1 = ObtenerLimitesFrames(personaje);
        limitesFrames2 = ObtenerLimitesFramesPersonaje2(personaje2);
        escala1 = alturaPersonaje / Math.Max(
            ObtenerAlturaMaxima(limitesFrames1),
            Math.Max(
                Math.Max(ObtenerAlturaMaxima(cuadrosSalto1), ObtenerAlturaMaxima(cuadrosAgachado1)),
                Math.Max(cuadroReposo1.Height, ObtenerAlturaMaxima(cuadrosSuper1))));
        escala2 = alturaPersonaje / Math.Max(
            ObtenerAlturaMaxima(limitesFrames2),
            Math.Max(
                Math.Max(ObtenerAlturaMaxima(cuadrosAgachado2), ObtenerAlturaMaxima(cuadrosCarrera2)),
                ObtenerAlturaMaxima(cuadrosSuper2)));
        posicion.Y = suelo - alturaPersonaje;
        posicion2.Y = sueloPersonaje2 - alturaPersonaje;;

        string rutaFondo = Path.Combine(AppContext.BaseDirectory, "content", "fondo.png");
        using (FileStream archivoFondo = File.OpenRead(rutaFondo))
        {
            fondo = Texture2D.FromStream(GraphicsDevice, archivoFondo);
        }

        string rutaFondoInterfaz = Path.Combine(AppContext.BaseDirectory, "content", "fondointerfaz.png");
        using (FileStream archivoFondoInterfaz = File.OpenRead(rutaFondoInterfaz))
        {
            _fondoInterfaz = Texture2D.FromStream(GraphicsDevice, archivoFondoInterfaz);
        }

        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData(new[] { Color.White });
        LoadHudContent();

        int ancho = 300;
        int alto = 60;
        int x = GraphicsDevice.Viewport.Width / 2 - ancho / 2;
        int centroY = GraphicsDevice.Viewport.Height / 2;
        botones = new Rectangle[]
        {
            new Rectangle(x, centroY - 40, ancho, alto),
            new Rectangle(x, centroY + 40, ancho, alto)
        };

        LoadCombatContent();
        ActualizarCamara();
        InitializeCombat();
    }

    private Rectangle[,] ObtenerLimitesFrames(Texture2D textura)
    {
        int[] inicioBandas = { 224, 608, 1152, 1600 };
        int[] alturaBandas = { 352, 416, 320, 320 };
        Color[] pixeles = new Color[textura.Width * textura.Height];
        textura.GetData(pixeles);
        Rectangle[,] limites = new Rectangle[filasAnimacion, columnasAnimacion];

        for (int fila = 0; fila < filasAnimacion; fila++)
        {
            for (int columna = 0; columna < columnasAnimacion; columna++)
            {
                int inicioX = columna * frameWidth;
                int inicioY = inicioBandas[fila];
                int minX = frameWidth, minY = alturaBandas[fila], maxX = -1, maxY = -1;

                for (int y = 0; y < alturaBandas[fila]; y++)
                {
                    for (int x = 0; x < frameWidth; x++)
                    {
                        if (pixeles[(inicioY + y) * textura.Width + inicioX + x].A > 10)
                        {
                            if (x < minX) minX = x;
                            if (x > maxX) maxX = x;
                            if (y < minY) minY = y;
                            if (y > maxY) maxY = y;
                        }
                    }
                }

                limites[fila, columna] = maxX < 0
                    ? Rectangle.Empty
                    : new Rectangle(inicioX + minX, inicioY + minY, maxX - minX + 1, maxY - minY + 1);
            }

            int primerFrameVisible = 0;
            while (primerFrameVisible < columnasAnimacion && limites[fila, primerFrameVisible].IsEmpty)
                primerFrameVisible++;

            if (primerFrameVisible == columnasAnimacion)
                continue;

            for (int columna = 0; columna < columnasAnimacion; columna++)
            {
                if (limites[fila, columna].IsEmpty)
                    limites[fila, columna] = limites[fila, primerFrameVisible];
            }

        }

        return limites;
    }

    private Rectangle[,] ObtenerLimitesFramesPersonaje2(Texture2D textura)
    {
        int[] inicioBandas = { 64, 352, 672, 1056, 1376 };
        int[] alturaBandas = { 256, 288, 320, 256, 256 };
        Color[] pixeles = new Color[textura.Width * textura.Height];
        textura.GetData(pixeles);
        Rectangle[,] limites = new Rectangle[inicioBandas.Length, columnasAnimacion];

        for (int fila = 0; fila < inicioBandas.Length; fila++)
        {
            for (int columna = 0; columna < columnasAnimacion; columna++)
            {
                int inicioX = columna * frameWidth;
                int minX = frameWidth, minY = alturaBandas[fila], maxX = -1, maxY = -1;

                for (int y = 0; y < alturaBandas[fila]; y++)
                {
                    for (int x = 0; x < frameWidth; x++)
                    {
                        int texturaX = inicioX + x;
                        int texturaY = inicioBandas[fila] + y;
                        if (pixeles[texturaY * textura.Width + texturaX].A > 10)
                        {
                            if (x < minX) minX = x;
                            if (x > maxX) maxX = x;
                            if (y < minY) minY = y;
                            if (y > maxY) maxY = y;
                        }
                    }
                }

                limites[fila, columna] = maxX < 0
                    ? Rectangle.Empty
                    : new Rectangle(inicioX + minX, inicioBandas[fila] + minY, maxX - minX + 1, maxY - minY + 1);
            }

            int primerFrameVisible = 0;
            while (primerFrameVisible < columnasAnimacion && limites[fila, primerFrameVisible].IsEmpty)
                primerFrameVisible++;

            if (primerFrameVisible == columnasAnimacion)
                continue;

            for (int columna = 0; columna < columnasAnimacion; columna++)
            {
                if (limites[fila, columna].IsEmpty)
                    limites[fila, columna] = limites[fila, primerFrameVisible];
            }
        }

        return limites;
    }

    private float ObtenerAlturaMaxima(Rectangle[,] limites)
    {
        int alturaMaxima = 0;
        foreach (Rectangle limite in limites)
        {
            if (!limite.IsEmpty && limite.Height > alturaMaxima)
                alturaMaxima = limite.Height;
        }

        return alturaMaxima;
    }

    private float ObtenerAlturaMaxima(Rectangle[] limites)
    {
        int alturaMaxima = 0;
        foreach (Rectangle limite in limites)
        {
            if (limite.Height > alturaMaxima)
                alturaMaxima = limite.Height;
        }

        return alturaMaxima;
    }
}
