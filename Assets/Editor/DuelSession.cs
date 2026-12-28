using System;
using System.Reflection;
using UnityEngine;

namespace Halfstep;

// Shared setup for tools/*.cs. Mutes the running duel and puts it back on Dispose.
public sealed class DuelSession : IDisposable
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    readonly UnityEngine.Random.State random = UnityEngine.Random.state;
    readonly FieldInfo input = Field("input");
    readonly AudioSource audio;
    readonly bool wasMuted;
    readonly bool choosing, savedEasy;
    public Duel Duel { get; }
    public Action Tick { get; }

    public DuelSession(bool easy = false)
    {
        Duel = Application.isPlaying ? UnityEngine.Object.FindAnyObjectByType<Duel>() : null;
        if (Duel == null || Duel.Rules == null)
            throw new InvalidOperationException("Enter Play mode in SampleScene and wait for the duel.");
        Tick = Method<Action>(Duel, "FixedUpdate");
        audio = Duel.GetComponent<AudioSource>();
        wasMuted = audio.mute;
        audio.mute = true;
        audio.Stop();
        choosing = Duel.Choosing;
        // A saved menu preference must not change the seeded reference runs.
        savedEasy = Duel.tuning.Easy;
        Duel.tuning.Easy = easy;
        if (choosing) Duel.Restart();
    }

    public static FieldInfo Field(string name) => typeof(Duel).GetField(name, Private);

    public static T Method<T>(object target, string name) where T : Delegate =>
        target.GetType().GetMethod(name, Private).CreateDelegate<T>(target);

    // Forgets the player and skips the countdown.
    public void StartRound()
    {
        Duel.ForgetPlayer();
        Duel.Restart();
        Duel.Rules.Tick(Duel.tuning.countdown + 1, default, default, null);
    }

    public void Step(Command command)
    {
        input.SetValue(Duel, command);
        Tick();
    }

    public void Dispose()
    {
        Duel.tuning.Easy = savedEasy;
        Duel.ForgetPlayer();
        Duel.Restart();
        if (choosing) Duel.OpenLoadout();
        audio.Stop();
        audio.mute = wasMuted;
        UnityEngine.Random.state = random;
    }
}
