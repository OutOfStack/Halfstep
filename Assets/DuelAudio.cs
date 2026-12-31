using System;
using UnityEngine;

namespace Halfstep;

[RequireComponent(typeof(AudioSource))]
public sealed class DuelAudio : MonoBehaviour
{
    AudioSource source;
    AudioClip lamp, draw, latch, warning, shot, longspur, rattler, eject, seat, quick, impact, block, ricochet, win, loss;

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
        // A short crack over a falling bass note, then two softer canyon reflections.
        float low = 0, mid = 0;
        longspur = Clip("Longspur", .83f, t =>
        {
            float noise = (float)random.NextDouble() * 2 - 1;
            low += .055f * (noise - low);
            mid += .32f * (noise - mid);
            float boom = MathF.Sin(2 * MathF.PI * (58 * t - 1.7f * MathF.Exp(-53 * t)));
            return .51f * noise * MathF.Exp(-85 * t) + .64f * boom * MathF.Exp(-17 * t)
                + 1.45f * low * MathF.Exp(-6 * t) + .55f * mid * MathF.Exp(-22 * t)
                + .25f * Ring(1730, t, 39) + mid * (Echo(t - .105f) + .55f * Echo(t - .229f));
        });
        rattler = Clip("Rattler", .92f, t =>
        {
            float noise = (float)random.NextDouble() * 2 - 1;
            low += .095f * (noise - low);
            mid += .44f * (noise - mid);
            float punch = MathF.Sin(2 * MathF.PI * (47 * t - 2.2f * MathF.Exp(-43 * t)));
            return .68f * mid * MathF.Exp(-19 * t) + 1.32f * low * MathF.Exp(-7 * t)
                + .51f * punch * MathF.Exp(-19 * t) + .4f * noise * MathF.Exp(-48 * t)
                + mid * (Echo(t - .042f) + Echo(t - .132f) + .62f * Echo(t - .25f));
        });
        quick = Clip("Quick hands", .31f, t => Ring(765, t, 26) + Ring(1190, t - .055f, 20));
        eject = Clip("Release", .28f, t =>
            Ring(605, t, 37) + Ring(1900, t - .019f, 27) + .5f * Ring(2530, t - .042f, 21));
        seat = Clip("Lock", .23f, t =>
            Ring(242, t, 32) + Ring(935, t, 45) + Ring(1510, t - .029f, 40));
        impact = Clip("Plate", .38f, t => Ring(880, t, 20) + Ring(2317, t, 16) + Ring(217, t, 28), .04f);
        block = Clip("Shield", .6f, t => Ring(310, t, 9) + Ring(416, t, 7) + Ring(1240, t, 18), .04f);
        ricochet = Clip("Miss", .34f, t => .6f * MathF.Exp(-11 * t) *
            MathF.Sin(2 * MathF.PI * (2200 - 2700 * t) * t), .04f);
        win = Clip("Win", .85f, t => Ring(440, t, 7) + Ring(554, t - .13f, 7) + Ring(660, t - .26f, 6));
        loss = Clip("Loss", .85f, t => Ring(330, t, 7) + Ring(247, t - .13f, 7) + Ring(165, t - .26f, 6));
    }

    static float Echo(float t) => t > 0 ? .43f * MathF.Exp(-10 * t) * MathF.Min(1, t * 170) : 0;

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

    public void Reload(bool player, bool closing) => Play(closing ? seat : eject, player ? .52f : .32f);

    public void QuickHands(bool player) => Play(quick, player ? .48f : .32f);

    AudioClip strain;

    internal void Strain(float volume)
    {
        if (!strain)
        {
            var noise = new System.Random(251);
            float rasp = 0;
            strain = Clip("Shaft strain", 1.46f, t =>
            {
                rasp += .064f * (noise.NextSingle() * 2 - 1 - rasp);
                float pressure = MathF.Sin(t * MathF.PI / 1.46f);
                float buckle = MathF.Sin(2 * MathF.PI * t * (62 - 14 * t) + 1.3f * MathF.Sin(43 * t));
                return pressure * (rasp * 1.45f + .44f * buckle) + .62f * Ring(98, t, 7) + Ring(133, t - .23f, 6);
            });
        }
        Play(strain, volume);
    }

    internal void Fire(bool player, Weapon gun) =>
        Play(gun switch { Weapon.Revolver => longspur, Weapon.Shotgun => rattler, _ => shot }, player ? .68f : .48f);

    internal void Impact(Part hit) =>
        Play(hit switch { Part.Miss => ricochet, Part.Shield => block, _ => impact },
            hit == Part.Miss ? .21f : .31f);
}
