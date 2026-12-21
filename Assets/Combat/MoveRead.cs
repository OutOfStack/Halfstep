namespace Halfstep;

// P20: the bot's read of free movement. A situation is the part of the line the player stands on at the
// bot's lock (left, center or right) plus the player's previous response. For each situation the read
// remembers the last response: a shift left or right (and how far, between the lock and the shot), a duck,
// or standing still. After the same response `after` times in a row there, it predicts it next time.
public sealed class MoveRead
{
    public const int Duck = 2; // Responses: -1 left, 0 still, 1 right, 2 duck.
    const int None = 3;
    readonly (int kind, float shift, int streak)[] memory = new (int, float, int)[3 * 5];
    int previous = None;

    static int Key(float step, int previous) => (step < -.5f ? 0 : step > .5f ? 2 : 1) * 5 + previous + 1;

    public void Reset()
    {
        System.Array.Clear(memory);
        previous = None;
    }

    // Positions are in step lengths, -1 to 1.
    public void Record(float stepAtLock, float stepAtShot, bool ducked)
    {
        float moved = stepAtShot - stepAtLock;
        int kind = ducked ? Duck : System.Math.Abs(moved) < .1f ? 0 : System.Math.Sign(moved);
        int key = Key(stepAtLock, previous);
        var last = memory[key];
        memory[key] = (kind, moved, last.streak > 0 && last.kind == kind ? last.streak + 1 : 1);
        previous = kind;
    }

    // Where to aim, in step lengths, for a player standing at step, and whether to aim at a ducked head.
    // 0 for `after` turns the read off.
    public (float step, bool duck) Predict(float step, int after)
    {
        var m = memory[Key(step, previous)];
        if (after <= 0 || m.streak < after) return (step, false);
        return m.kind == Duck ? (step, true) : (System.Math.Clamp(step + (m.kind == 0 ? 0 : m.shift), -1, 1), false);
    }
}
