namespace Halfstep;

public static class DuelStrategies
{
    // Fixed aims are a point on the bot's plane: metres to the side and below the player's eye level.
    // "fire" fires whenever the pistol is ready. "wait" fires 480 ms after each rival shot and never dodges.
    // A dodge pattern (1 right, -1 left, 2 duck) dodges 200 ms after each rival glint and fires 480 ms after each rival shot.
    public static (string name, string plan, int[] dodges, float x, float drop)[] All =>
    [
        ("eye level", "fire", null, 0, 0),
        ("upper chest", "fire", null, 0, .30f),
        ("chest line (old start aim)", "fire", null, 0, .55f),
        ("belly", "fire", null, 0, .80f),
        ("hip band", "fire", null, 0, 1.22f),
        ("boot", "fire", null, .19f, 1.58f),
        ("eye level, wait", "wait", null, 0, 0),
        ("chest line, wait", "wait", null, 0, .55f),
        ("eye level, always right + counter", "dodge", [1], 0, 0),
        ("eye level, always duck + counter", "dodge", [2], 0, 0),
        ("eye level, right, left, duck + counter", "dodge", [1, -1, 2], 0, 0),
        ("chest, right, left + counter", "dodge", [1, -1], 0, .55f),
        ("chest, right, left + re-aim", "track", [1, -1], 0, .55f),
        ("chest, right, duck, left + re-aim", "track", [1, 2, -1], 0, .55f),
    ];
}
