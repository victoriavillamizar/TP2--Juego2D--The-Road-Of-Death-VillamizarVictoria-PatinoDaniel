using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace the_road_of_death;

public class Duende
{
    public Texture2D Texture;
    public Rectangle Source;
    public Vector2 Position;
    public float Scale;
    public float Speed;
    public int Health;
    public bool Active;

    public Duende(Texture2D texture, Rectangle source)
    {
        Texture = texture;
        Source = source;
        Scale = 1f;
        Health = 2;
    }

    public Rectangle GetBounds()
    {
        int width = (int)(Source.Width * Scale);
        int height = (int)(Source.Height * Scale);
        return new Rectangle((int)Position.X, (int)Position.Y, width, height);
    }

    public void Update(float elapsed, Vector2 objetivo1, Vector2 objetivo2)
    {
        if (!Active)
            return;

        float distancia1 = objetivo1.X - Position.X;
        float distancia2 = objetivo2.X - Position.X;
        Vector2 objetivo = System.Math.Abs(distancia1) < System.Math.Abs(distancia2) ? objetivo1 : objetivo2;

        if (objetivo.X > Position.X)
            Position.X += Speed * elapsed;
        else
            Position.X -= Speed * elapsed;

        Position.Y += 0;
    }

    public void TakeDamage()
    {
        Health--;
        if (Health <= 0)
            Active = false;
    }

    public void Draw(SpriteBatch spriteBatch, float cameraOffset)
    {
        if (!Active)
            return;

        Rectangle bounds = GetBounds();
        bounds.X -= (int)cameraOffset;
        spriteBatch.Draw(Texture, bounds, Source, Color.White);
    }
}
