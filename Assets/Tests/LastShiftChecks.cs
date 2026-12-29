using NUnit.Framework;

namespace Halfstep;

public class LastShiftChecks
{
    [TestCase(true)]
    [TestCase(false)]
    public void OnlyANewShotAfterTheWarningCanChangeTheEnding(bool shoot)
    {
        var shift = new LastShift(4);
        shift.Advance(LastShift.Warning - .25f, true);
        Assert.That(shift.Resolved, Is.False);
        shift.Advance(.25f, true);
        Assert.That(shift.Listening, Is.True);
        shift.Advance(.01f, shoot);
        Assert.That(shift.Fired, Is.EqualTo(shoot));
        Assert.That(shift.Resolved, Is.EqualTo(shoot));
        if (!shoot) shift.Advance(4, false);
        Assert.That(shift.Resolved && !shift.Finished, Is.True);
        shift.Advance(4, !shoot);
        Assert.That(shift.Finished, Is.True);
        Assert.That(shift.Fired, Is.EqualTo(shoot));
    }
}
