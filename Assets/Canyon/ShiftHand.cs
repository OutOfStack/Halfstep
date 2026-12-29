using System.Collections.Generic;
using UnityEngine;

namespace Halfstep;

// The signal is the origin. The wrist hangs over the beam and the talons curl under its rim.
internal sealed class ShiftHand : System.IDisposable
{
    readonly SkinnedMeshRenderer hand;
    readonly Mesh mesh = new() { name = "Pit hand" };
    readonly record struct Ring(Vector3 Center, float Width, float Depth);

    internal ShiftHand(Transform parent, Material surface)
    {
        const int sides = 14;
        List<Vector3> vertices = [];
        List<Vector2> uv = [];
        List<int>[] faces = [[], [], []];
        void Sweep(int slot, params Ring[] rings)
        {
            bool buildTopology = mesh.vertexCount == 0;
            var axis = Vector3.right;
            float distance = 0;
            for (int i = 0; i < rings.Length; i++)
            {
                var (center, width, depth) = rings[i];
                var before = rings[Mathf.Max(0, i - 1)].Center;
                var after = rings[Mathf.Min(i + 1, rings.Length - 1)].Center;
                var normal = (after - before).normalized;
                var across = Vector3.Cross(normal, axis).normalized;
                axis = Vector3.Cross(across, normal);
                distance += Vector3.Distance(before, center);
                for (int j = 0; j <= sides; j++)
                {
                    float a = j * (2 * Mathf.PI / sides);
                    int v = vertices.Count;
                    vertices.Add(center + width * Mathf.Cos(a) * axis + depth * Mathf.Sin(a) * across);
                    if (!buildTopology) continue;
                    uv.Add(new((float)j / sides, distance * 3));
                    if (i == rings.Length - 1 || j == sides) continue;
                    int next = v + sides + 1;
                    faces[slot].AddRange([v, v + 1, next, next, v + 1, next + 1]);
                }
            }
        }

        void Sculpt(float grip)
        {
            // Sinewy forearm, iron restraint and the flattened heel of the palm.
            Sweep(0, new(new(-.64f, 2.8f, .52f), .27f, .29f), new(new(-.15f, 1.15f, -.07f), .2f, .17f),
                new(new(-.048f, .68f, -.17f), .128f, .112f), new(new(-.03f, .52f, -.18f), .136f, .092f),
                new(new(-.02f, .43f, -.18f), .176f, .102f), new(new(-.015f, .28f, -.18f), .213f, .086f),
                new(new(0, .185f, -.185f), .215f, .079f), new(new(0, .128f, -.18f), .164f, .048f),
                new(new(0, .105f, -.18f), 0, 0));
            Sweep(2, new(new(-.046f, .684f, -.17f), .128f, .108f), new(new(-.046f, .673f, -.17f), .155f, .134f),
                new(new(-.04f, .66f, -.17f), .157f, .136f), new(new(-.034f, .59f, -.176f), .149f, .127f),
                new(new(-.03f, .57f, -.178f), .155f, .132f), new(new(-.03f, .564f, -.178f), .126f, .1f));

            for (int i = 0; i < 4; i++)
            {
                float x = (i - 1.5f) * .104f;
                float length = i switch { 0 => .94f, 1 => 1, 2 => .96f, _ => .79f };
                var root = new Vector3(x, .155f + (i == 3 ? .044f : 0), -.19f + x * x);
                var fan = Quaternion.Euler(0, 0, x * Mathf.Lerp(155, 12, grip));
                Vector3 Bend(float degrees) => fan * Quaternion.Euler(-degrees, 0, 0) * Vector3.down * length;
                var a = Bend(Mathf.Lerp(-14 - i * 2, -3, grip));
                var b = Bend(Mathf.Lerp(1, 17, grip));
                var c = Bend(Mathf.Lerp(13, 61, grip));
                var p = root + a * .203f;
                var q = p + b * .151f;
                var tip = q + c * .091f;
                Sweep(0, new(new(x * .36f - .03f, .57f, -.258f), .009f, .008f),
                    new(new(x * .7f, .34f, -.269f + x * x), .016f, .014f),
                    new(root + new Vector3(0, .068f, -.037f), .029f, .028f),
                    new(root, .066f, .077f), new(root + a * .053f, .053f, .059f),
                    new(root + a * .12f, .037f, .044f), new(p - a * .035f, .046f, .046f),
                    new(p, .054f, .055f), new(p + b * .031f, .045f, .043f),
                    new(p + b * .076f, .032f, .036f), new(q - b * .023f, .035f, .036f),
                    new(q, .042f, .045f), new(tip - c * .026f, .03f, .033f), new(tip, .018f, .02f),
                    new(tip + c * .012f, 0, 0));
                var spine = Vector3.Cross(fan * Vector3.right, c).normalized;
                var hook = Bend(Mathf.Lerp(39, 114, grip));
                Sweep(1, new(q + spine * .032f, .011f, .006f),
                    new(q + c * .027f + spine * .036f, .031f, .01f),
                    new(tip + spine * .025f, .025f, .018f), new(tip + c * .05f + spine * .013f, .016f, .012f),
                    new(tip + c * .071f + hook * (i == 2 ? .015f : .07f), 0, 0));
            }

            var thumb = Vector3.Lerp(new(-.494f, .057f, -.08f), new(-.247f, -.055f, -.035f), grip);
            var pad = Vector3.Lerp(new(-.592f, -.039f, .017f), new(-.212f, -.109f, .067f), grip);
            Sweep(0, new(new(-.084f, .441f, -.173f), .073f, .066f),
                new(new(-.181f, .301f, -.142f), .096f, .095f),
                new(Vector3.Lerp(new(-.304f, .18f, -.12f), new(-.25f, .121f, -.11f), grip), .061f, .071f),
                new(thumb, .073f, .063f), new(Vector3.Lerp(thumb, pad, .62f), .046f, .049f), new(pad, 0, 0));
            Sweep(1, new(thumb + Vector3.left * .052f, .032f, .014f),
                new(pad + Vector3.left * .026f, .023f, .02f), new(pad + new Vector3(.026f, 0, .081f), 0, 0));
        }

        Sculpt(0);
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uv);
        mesh.subMeshCount = faces.Length;
        for (int i = 0; i < faces.Length; i++) mesh.SetTriangles(faces[i], i);
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        var rest = mesh.vertices;
        var normals = mesh.normals;
        var bounds = mesh.bounds;
        // A middle key keeps the fingertips on an arc as the joints fold.
        foreach (float grip in new[] { .5f, 1f })
        {
            vertices.Clear();
            Sculpt(grip);
            mesh.SetVertices(vertices);
            mesh.RecalculateNormals();
            var delta = mesh.normals;
            for (int i = 0; i < rest.Length; i++)
            {
                bounds.Encapsulate(vertices[i]);
                vertices[i] -= rest[i];
                delta[i] -= normals[i];
            }
            mesh.AddBlendShapeFrame("Clutch", grip * 100, vertices.ToArray(), delta, null);
        }
        mesh.vertices = rest;
        mesh.normals = normals;
        hand = parent.gameObject.AddComponent<SkinnedMeshRenderer>();
        hand.sharedMesh = mesh;
        hand.localBounds = bounds;
        hand.sharedMaterials = [surface, surface, surface];
        var block = new MaterialPropertyBlock();
        Color[] colors = [new(.27f, .21f, .22f), new(.96f, .78f, .52f), new(.59f, .32f, .15f)];
        for (int i = 0; i < colors.Length; i++)
        {
            block.SetColor("_BaseColor", colors[i]);
            block.SetFloat("_Metallic", i == 2 ? .75f : 0);
            block.SetFloat("_Smoothness", i == 0 ? .29f : .48f);
            hand.SetPropertyBlock(block, i);
        }
    }

    internal void Pose(float grip) => hand.SetBlendShapeWeight(0, Mathf.Clamp01(grip) * 100);

    public void Dispose() => Object.Destroy(mesh);
}
