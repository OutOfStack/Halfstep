namespace Halfstep;

// P30: only shots fired in this round reveal the player's cadence.
public sealed class FireRead
{
    float lastShot = float.NegativeInfinity;
    public float Strength { get; private set; }

    public void Reset()
    {
        lastShot = float.NegativeInfinity;
        Strength = 0;
    }

    public void Record(float roundTime, float fastInterval, float slowInterval)
    {
        // Keep accumulated float error in the round clock from shifting a dodge by a tick.
        float interval = System.MathF.Round(roundTime - lastShot, 3);
        lastShot = roundTime;
        Strength = slowInterval > fastInterval
            ? System.Math.Clamp((slowInterval - interval) / (slowInterval - fastInterval), 0, 1)
            : 0;
    }
}
