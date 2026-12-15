using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace the_road_of_death;

public enum PlayerIndexType
{
    One,
    Two
}

public class Player
{
    public PlayerIndexType Index { get; }
    public string Name { get; }
    public Vector2 Position;
    public Texture2D SpriteSheet;
    public float Scale;
    public SpriteEffects FlipEffect;
    public int Health { get; set; } = 6;

    public Player(PlayerIndexType index, string name, Texture2D spriteSheet)
    {
        Index = index;
        Name = name;
        SpriteSheet = spriteSheet;
        FlipEffect = SpriteEffects.None;
    }

    public Rectangle GetBounds(float frameWidth, float height)
    {
        return new Rectangle(
            (int)Position.X,
            (int)Position.Y,
            (int)(frameWidth * Scale),
            (int)height);
    }
}
