using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace the_road_of_death;

public class Enemy
{
    public Texture2D Texture;
    public Rectangle Source;
    public Vector2 Position;
    public float Scale;
    public int Health;
    public int MaximumHealth;
    public bool Defeated;

    public Enemy(Texture2D texture, Rectangle source, int maximumHealth)
    {
        Texture = texture;
        Source = source;
        MaximumHealth = maximumHealth;
        Health = maximumHealth;
    }

    public Rectangle GetBounds()
    {
        int width = (int)(Source.Width * Scale);
        int height = (int)(Source.Height * Scale);
        return new Rectangle((int)(Position.X - width / 2f), (int)(Position.Y - height), width, height);
    }

    public void TakeDamage()
    {
        if (Defeated)
            return;

        Health--;
        if (Health <= 0)
            Defeated = true;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, float cameraOffset)
    {
        if (Defeated)
            return;

        Rectangle bounds = GetBounds();
        bounds.X -= (int)cameraOffset;
        spriteBatch.Draw(Texture, bounds, Source, Color.White);

        Rectangle healthBackground = new Rectangle(bounds.X, bounds.Y - 12, 80, 7);
        int remainingWidth = healthBackground.Width * Health / MaximumHealth;
        spriteBatch.Draw(pixel, healthBackground, Color.DarkGray);
        if (remainingWidth > 0)
            spriteBatch.Draw(pixel, new Rectangle(healthBackground.X, healthBackground.Y, remainingWidth, healthBackground.Height), Color.Red);
    }
}
