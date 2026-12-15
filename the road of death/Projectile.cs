using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace the_road_of_death;

public class Projectile
{
    public Texture2D Texture;
    public Vector2 Position;
    public Rectangle Source;
    public float Direction;
    public float Speed;
    public float Scale;
    public bool Active;

    public Projectile(Texture2D texture)
    {
        Texture = texture;
    }

    public void Launch(Vector2 origin, float direction, float speed, Rectangle source, float scale)
    {
        Position = origin;
        Direction = direction;
        Speed = speed;
        Source = source;
        Scale = scale;
        Active = true;
    }

    public void Update(float elapsed)
    {
        Position.X += Direction * Speed * elapsed;
    }

    public Rectangle GetBounds()
    {
        int width = (int)(Source.Width * Scale);
        int height = (int)(Source.Height * Scale);
        return new Rectangle((int)(Position.X - width / 2f), (int)(Position.Y - height / 2f), width, height);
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
