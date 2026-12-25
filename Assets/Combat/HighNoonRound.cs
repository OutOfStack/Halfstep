using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Numerics;

namespace Halfstep;

// Each side sends one input per fixed tick over an ordered room link. The host also
// sends the part struck by each ray. No collider or floating point hit test has to
// agree across machines for the damage, health and match result to agree.
public sealed class HighNoonRound(bool host, int round, DuelRules rules, Tuning gear, Action<byte[]> send)
{
    public const byte Input = 1, Impact = 2;
    const int MaxPending = 50;
    readonly Queue<Command> local = [], remote = [];
    readonly Queue<(int Tick, int Mine, int Theirs)> impacts = [];
    int tick, mine, theirs;
    Func<bool, Vector3, Part> raycast;

    public Fighter View => local.Count == 0 || rules.Finished || rules.Countdown > 0
        ? rules.Player : rules.Player.Predict(local, dt, gear);
    float dt;

    public bool Submit(Command command, int pingMs)
    {
        if (rules.Finished) return false;
        // Don't run away from a slow peer. Cover the full round trip the guest waits for
        // an impact, plus a few ticks for the slower clock to recover without skipping inputs.
        if (local.Count >= Math.Clamp(pingMs / 20 + 4, 5, MaxPending)) return false;
        if (command.Aim == default) command.Aim = Vector3.UnitZ;
        var packet = new byte[26];
        packet[0] = Input;
        BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(1), round);
        BinaryPrimitives.WriteSingleLittleEndian(packet.AsSpan(5), command.Aim.X);
        BinaryPrimitives.WriteSingleLittleEndian(packet.AsSpan(9), command.Aim.Y);
        BinaryPrimitives.WriteSingleLittleEndian(packet.AsSpan(13), command.Aim.Z);
        BinaryPrimitives.WriteSingleLittleEndian(packet.AsSpan(17), command.Move);
        BinaryPrimitives.WriteSingleLittleEndian(packet.AsSpan(21), command.Lean);
        packet[25] = (byte)((command.Fire ? 1 : 0) | (command.Feint ? 2 : 0) | (command.UseSkill ? 4 : 0) |
            (command.Guard ? 8 : 0) | (command.Dodge == 2 ? 16 : 0));
        local.Enqueue(command);
        send(packet);
        return true;
    }

    public void Receive(ReadOnlySpan<byte> packet)
    {
        if (packet.Length < 5 || BinaryPrimitives.ReadInt32LittleEndian(packet[1..]) != round)
            throw new InvalidDataException("Unexpected round.");
        if (rules.Finished) return; // Inputs already in flight at the final hit.
        if (!host && packet[0] == Impact && packet.Length == 17 && impacts.Count < MaxPending)
        {
            int frame = BinaryPrimitives.ReadInt32LittleEndian(packet[5..]);
            int a = BinaryPrimitives.ReadInt32LittleEndian(packet[9..]);
            int b = BinaryPrimitives.ReadInt32LittleEndian(packet[13..]);
            if (frame <= tick || frame > tick + MaxPending || (uint)(a | b) >= 1 << (3 * DuelRules.PelletCount))
                throw new InvalidDataException("Invalid impact.");
            impacts.Enqueue((frame, b, a));
            return;
        }
        if (packet[0] != Input || packet.Length != 26 || remote.Count >= MaxPending)
            throw new InvalidDataException("Unexpected input.");
        // Both views face +Z. Turning a rival around preserves their own left/right
        // footwork, while their world-space aim rotates half a turn around Y.
        Vector3 aim = new(-BinaryPrimitives.ReadSingleLittleEndian(packet[5..]),
            BinaryPrimitives.ReadSingleLittleEndian(packet[9..]), -BinaryPrimitives.ReadSingleLittleEndian(packet[13..]));
        float move = BinaryPrimitives.ReadSingleLittleEndian(packet[17..]);
        float lean = BinaryPrimitives.ReadSingleLittleEndian(packet[21..]);
        byte flags = packet[25];
        if (!(aim.LengthSquared() is >= .999f and <= 1.001f && aim.Z < -.5f &&
            move is >= -1 and <= 1 && lean is >= -1 and <= 1 && flags < 32))
            throw new InvalidDataException("Invalid aim or movement.");
        remote.Enqueue(new Command
        {
            Aim = aim,
            Move = move,
            Lean = lean,
            Fire = (flags & 1) != 0,
            Feint = (flags & 2) != 0,
            UseSkill = (flags & 4) != 0,
            Guard = (flags & 8) != 0,
            Dodge = (flags & 16) != 0 ? 2 : 0
        });
    }

    public bool Advance(float step, Func<bool, Vector3, Part> trace)
    {
        dt = step;
        if (rules.Finished || local.Count == 0 || remote.Count == 0) return false;
        mine = theirs = 0;
        if (!host && (rules.Player.FiresNextTick(step) || rules.Bot.FiresNextTick(step)))
        {
            if (!impacts.TryDequeue(out var result)) return false;
            if (result.Tick != tick + 1) throw new InvalidDataException("Shot timing mismatch.");
            mine = result.Mine;
            theirs = result.Theirs;
        }
        tick++;
        raycast = trace;
        rules.Tick(step, local.Dequeue(), remote.Dequeue(), Trace);
        if (host && (rules.Player.Fired || rules.Bot.Fired))
        {
            var packet = new byte[17];
            packet[0] = Impact;
            BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(1), round);
            BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(5), tick);
            BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(9), mine);
            BinaryPrimitives.WriteInt32LittleEndian(packet.AsSpan(13), theirs);
            send(packet);
        }
        return true;
    }

    Part Trace(bool player, Vector3 aim)
    {
        var part = raycast(player, aim);
        int shift = 3 * (player ? rules.Player : rules.Bot).RayIndex;
        ref int hits = ref (player ? ref mine : ref theirs);
        if (host) hits |= (int)part << shift;
        return (Part)((hits >> shift) & 7);
    }
}
