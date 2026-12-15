using Microsoft.Xna.Framework;

namespace the_road_of_death;

public class SpriteSheetAnimation
{
    public Rectangle[] Frames;
    public double SecondsPerFrame;
    public int CurrentFrame;
    public double Timer;

    public SpriteSheetAnimation(Rectangle[] frames, double secondsPerFrame)
    {
        Frames = frames;
        SecondsPerFrame = secondsPerFrame;
    }

    public Rectangle GetCurrentFrame()
    {
        return Frames[CurrentFrame];
    }

    public void Reset()
    {
        CurrentFrame = 0;
        Timer = 0;
    }

    public void Update(double elapsed)
    {
        Timer += elapsed;
        if (Timer >= SecondsPerFrame)
        {
            Timer %= SecondsPerFrame;
            CurrentFrame = (CurrentFrame + 1) % Frames.Length;
        }
    }
}
