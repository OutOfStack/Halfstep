namespace Halfstep;

// The ordinary opening round is over. No combat ticks or damage during the stalled ride.
public sealed class LastShift(float listenTime)
{
    public const float Brake = 2.2f, Warning = Brake + 3;
    public float Time { get; private set; }
    public bool Fired { get; private set; }
    public bool Resolved { get; private set; }
    public bool Listening => !Resolved && Time >= Warning;
    public float After { get; private set; }
    public bool Finished => Resolved && After >= (Fired ? 1.65f : 3.3f);

    public void Advance(float dt, bool trigger)
    {
        if (Finished) return;
        if (Resolved)
        {
            After += dt;
            return;
        }
        // A click belongs to the frame the player saw, before the next clock step.
        Fired = trigger && Listening;
        Time += dt;
        Resolved = Fired || Time >= Warning + listenTime;
    }
}
