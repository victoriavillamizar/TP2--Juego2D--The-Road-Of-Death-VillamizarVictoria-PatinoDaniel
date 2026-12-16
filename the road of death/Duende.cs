using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace the_road_of_death;

public class Duende
{
    public Texture2D Texture;
    public Vector2 Position;
    public float Scale;
    public float Speed;
    public int Health;
    public bool Active;
    public bool Defeated;
    public bool Contado;
    public bool FacingLeft;

    private readonly Rectangle[] framesCorrer =
    {
        new Rectangle(68, 98, 186, 212),
        new Rectangle(384, 102, 166, 208),
        new Rectangle(670, 102, 162, 208),
        new Rectangle(942, 102, 184, 204),
        new Rectangle(1258, 102, 184, 208)
    };
    private readonly Rectangle[] framesAtacar =
    {
        new Rectangle(80, 396, 175, 242),
        new Rectangle(344, 352, 178, 286),
        new Rectangle(588, 414, 178, 220),
        new Rectangle(822, 456, 172, 182),
        new Rectangle(1050, 426, 236, 214),
        new Rectangle(1322, 434, 192, 210),
        new Rectangle(1570, 446, 176, 200),
        new Rectangle(1814, 446, 182, 200)
    };
    private readonly Rectangle[] framesMorir =
    {
        new Rectangle(88, 1084, 168, 200),
        new Rectangle(382, 1100, 168, 184),
        new Rectangle(642, 1122, 200, 152),
        new Rectangle(920, 1160, 242, 110),
        new Rectangle(1258, 1184, 276, 76)
    };
    private int frameActual;
    private double temporizador;
    private double temporizadorMuerte;
    private readonly double tiempoPorFrame = 0.10;
    private bool atacando;
    private bool muriendo;

    public Duende(Texture2D texture)
    {
        Texture = texture;
        Scale = 1f;
        Health = 2;
        Active = true;
        Defeated = false;
    }

    public Rectangle GetBounds()
    {
        Rectangle source = GetCurrentFrame();
        int width = (int)(source.Width * Scale);
        int height = (int)(source.Height * Scale);
        return new Rectangle((int)(Position.X - width / 2f), (int)(Position.Y - height), width, height);
    }

    public void Update(float elapsed, Vector2 objetivo1, Vector2 objetivo2)
    {
        if (muriendo)
        {
            temporizadorMuerte += elapsed;
            ActualizarFrames(framesMorir, elapsed, false);
            if (temporizadorMuerte >= tiempoPorFrame * framesMorir.Length)
            {
                muriendo = false;
                Active = false;
                Defeated = true;
            }
            return;
        }

        if (!Active)
            return;

        float distancia1 = objetivo1.X - Position.X;
        float distancia2 = objetivo2.X - Position.X;
        Vector2 objetivo = System.Math.Abs(distancia1) < System.Math.Abs(distancia2) ? objetivo1 : objetivo2;
        FacingLeft = objetivo.X < Position.X;
        float distanciaObjetivo = System.Math.Abs(objetivo.X - Position.X);
        bool nuevoAtacando = distanciaObjetivo < 90f;
        if (nuevoAtacando != atacando)
        {
            atacando = nuevoAtacando;
            frameActual = 0;
            temporizador = 0;
        }

        if (!atacando)
        {
            if (objetivo.X > Position.X)
                Position.X += Speed * elapsed;
            else
                Position.X -= Speed * elapsed;
            ActualizarFrames(framesCorrer, elapsed, true);
        }
        else
        {
            ActualizarFrames(framesAtacar, elapsed, true);
        }
    }

    private void ActualizarFrames(Rectangle[] frames, float elapsed, bool repetir)
    {
        temporizador += elapsed;
        if (temporizador >= tiempoPorFrame)
        {
            temporizador %= tiempoPorFrame;
            if (repetir)
                frameActual = (frameActual + 1) % frames.Length;
            else
                frameActual = System.Math.Min(frameActual + 1, frames.Length - 1);
        }
    }

    public void TakeDamage()
    {
        if (Defeated || muriendo)
            return;

        Health--;
        if (Health <= 0)
        {
            muriendo = true;
            frameActual = 0;
            temporizador = 0;
            temporizadorMuerte = 0;
        }
    }

    private Rectangle GetCurrentFrame()
    {
        if (muriendo)
            return framesMorir[System.Math.Min(frameActual, framesMorir.Length - 1)];
        if (atacando)
            return framesAtacar[System.Math.Min(frameActual, framesAtacar.Length - 1)];
        return framesCorrer[System.Math.Min(frameActual, framesCorrer.Length - 1)];
    }

    public void Draw(SpriteBatch spriteBatch, float cameraOffset)
    {
        if (!Active && !muriendo)
            return;

        Rectangle bounds = GetBounds();
        bounds.X -= (int)cameraOffset;
        SpriteEffects efecto = FacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        spriteBatch.Draw(Texture, bounds, GetCurrentFrame(), Color.White, 0f, Vector2.Zero, efecto, 0f);
    }
}
