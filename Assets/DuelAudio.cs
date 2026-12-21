using System;
using UnityEngine;

namespace Halfstep;

[RequireComponent(typeof(AudioSource))]
public sealed class DuelAudio : MonoBehaviour
{
    AudioSource source;
    AudioClip lamp, draw, latch, warning, shot, impact, block, ricochet, win, loss;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        lamp = Clip("Lamp", .18f, t => Ring(330, t, 22));
        draw = Clip("Draw", .35f, t => Ring(660, t, 12) + Ring(990, t, 15));
        latch = Clip("Latch", .13f, t => Ring(470, t, 38) + Ring(720, t - .035f, 42));
        warning = Clip("Commit", .19f, t => Ring(1240, t, 24) + Ring(1860, t - .04f, 23));

        var random = new System.Random(43);
        float rumble = 0;
        shot = Clip("Pistol", .44f, t =>
        {
            float noise = (float)random.NextDouble() * 2 - 1;
            rumble += .13f * (noise - rumble);
            float thump = MathF.Sin(2 * MathF.PI * (83 * t - MathF.Exp(-92 * t)));
            return .6f * noise * MathF.Exp(-55 * t) + 1.15f * rumble * MathF.Exp(-11 * t)
                + .55f * thump * MathF.Exp(-25 * t);
        });
        impact = Clip("Plate", .38f, t => Ring(880, t, 20) + Ring(2317, t, 16) + Ring(217, t, 28), .04f);
        block = Clip("Shield", .6f, t => Ring(310, t, 9) + Ring(416, t, 7) + Ring(1240, t, 18), .04f);
        ricochet = Clip("Miss", .34f, t => .6f * MathF.Exp(-11 * t) *
            MathF.Sin(2 * MathF.PI * (2200 - 2700 * t) * t), .04f);
        win = Clip("Win", .85f, t => Ring(440, t, 7) + Ring(554, t - .13f, 7) + Ring(660, t - .26f, 6));
        loss = Clip("Loss", .85f, t => Ring(330, t, 7) + Ring(247, t - .13f, 7) + Ring(165, t - .26f, 6));
    }

    static float Ring(float hz, float t, float decay)
    {
        if (t <= 0) return 0;
        float phase = 2 * MathF.PI * hz * t;
        return (.5f * MathF.Sin(phase) + .17f * MathF.Sin(phase * 2.71f))
            * MathF.Exp(-decay * t) * MathF.Min(1, t * 200);
    }

    static AudioClip Clip(string name, float length, Func<float, float> wave, float delay = 0)
    {
        const int rate = 24000;
        int start = (int)(rate * delay);
        var samples = new float[start + (int)(rate * length)];
        for (int i = start; i < samples.Length; i++)
        {
            int edge = Math.Min(i - start, samples.Length - 1 - i);
            // Leave headroom for simultaneous shots and fade the edges over 5 ms.
            samples[i] = .62f * wave((float)(i - start) / rate) * MathF.Min(1, edge / (rate * .005f));
        }
        var clip = AudioClip.Create(name, samples.Length, 1, rate, false);
        if (!clip.SetData(samples, 0)) Debug.LogError($"Could not create {name} cue.");
        return clip;
    }

    void Play(AudioClip clip, float volume)
    {
        // A muted source still queues thousands of voices in accelerated tests.
        if (!source.mute) source.PlayOneShot(clip, volume);
    }

    public void Lamp(bool go) => Play(go ? draw : lamp, .36f);
    public void Commit(bool player) => Play(player ? latch : warning, player ? .32f : .52f);
    public void End(bool won) => Play(won ? win : loss, .38f);

    public void Fire(bool player, Part hit)
    {
        Play(shot, player ? .68f : .48f);
        Play(hit switch { Part.Miss => ricochet, Part.Shield => block, _ => impact },
            hit == Part.Miss ? .21f : .31f);
    }
}
