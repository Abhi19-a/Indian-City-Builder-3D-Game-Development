// LowPolyMeshBuilder.cs - Editor helper that builds flat-shaded low-poly meshes in code.
// Used by PrototypeSceneBuilder to make placeholder trees until real Blender models exist.

using System.Collections.Generic;
using UnityEngine;

namespace IndianCityBuilder.EditorTools
{
    internal sealed class LowPolyMeshBuilder
    {
        private readonly List<Vector3> _verts = new List<Vector3>();
        private readonly List<List<int>> _subMeshes = new List<List<int>>();

        public LowPolyMeshBuilder(int subMeshCount)
        {
            for (int i = 0; i < subMeshCount; i++) _subMeshes.Add(new List<int>());
        }

        /// <summary>Adds a triangle facing away from <paramref name="inside"/>.</summary>
        public void TriOut(int sub, Vector3 a, Vector3 b, Vector3 c, Vector3 inside)
        {
            Vector3 n = Vector3.Cross(b - a, c - a);
            Vector3 centroid = (a + b + c) / 3f;
            if (Vector3.Dot(n, centroid - inside) < 0f) (b, c) = (c, b);
            AddTri(sub, a, b, c);
        }

        /// <summary>Adds a triangle visible from both sides (for thin leaves).</summary>
        public void TriDouble(int sub, Vector3 a, Vector3 b, Vector3 c)
        {
            AddTri(sub, a, b, c);
            AddTri(sub, a, c, b);
        }

        private void AddTri(int sub, Vector3 a, Vector3 b, Vector3 c)
        {
            int i = _verts.Count;
            _verts.Add(a); _verts.Add(b); _verts.Add(c);
            var list = _subMeshes[sub];
            list.Add(i); list.Add(i + 1); list.Add(i + 2);
        }

        /// <summary>A tube following <paramref name="centers"/> with a radius per ring. Top is capped.</summary>
        public void Tube(int sub, IList<Vector3> centers, IList<float> radii, int sides, float twistDeg = 0f)
        {
            int rings = centers.Count;
            var ring = new Vector3[rings, sides];
            for (int k = 0; k < rings; k++)
            {
                for (int j = 0; j < sides; j++)
                {
                    float a = (j * 360f / sides + k * twistDeg) * Mathf.Deg2Rad;
                    ring[k, j] = centers[k] + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radii[k];
                }
            }

            for (int k = 0; k < rings - 1; k++)
            {
                Vector3 inside = (centers[k] + centers[k + 1]) * 0.5f;
                for (int j = 0; j < sides; j++)
                {
                    int jn = (j + 1) % sides;
                    TriOut(sub, ring[k, j], ring[k + 1, j], ring[k + 1, jn], inside);
                    TriOut(sub, ring[k, j], ring[k + 1, jn], ring[k, jn], inside);
                }
            }

            Vector3 top = centers[rings - 1];
            Vector3 below = top - Vector3.up;
            for (int j = 0; j < sides; j++)
                TriOut(sub, top, ring[rings - 1, j], ring[rings - 1, (j + 1) % sides], below);
        }

        /// <summary>A straight tapered stick from <paramref name="from"/> to <paramref name="to"/>.</summary>
        public void Stick(int sub, Vector3 from, Vector3 to, float r0, float r1, int sides)
        {
            Vector3 axis = (to - from).normalized;
            Vector3 side = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            Vector3 side2 = Vector3.Cross(axis, side);
            var bottom = new Vector3[sides];
            var top = new Vector3[sides];
            for (int j = 0; j < sides; j++)
            {
                float a = j * Mathf.PI * 2f / sides;
                Vector3 dir = side * Mathf.Cos(a) + side2 * Mathf.Sin(a);
                bottom[j] = from + dir * r0;
                top[j] = to + dir * r1;
            }
            Vector3 inside = (from + to) * 0.5f;
            for (int j = 0; j < sides; j++)
            {
                int jn = (j + 1) % sides;
                TriOut(sub, bottom[j], top[j], top[jn], inside);
                TriOut(sub, bottom[j], top[jn], bottom[jn], inside);
                TriOut(sub, to, top[j], top[jn], inside);
            }
        }

        /// <summary>A lumpy low-poly blob (icosahedron, optionally subdivided once).</summary>
        public void Blob(int sub, Vector3 center, float radius, Vector3 scale, int subdivisions, float jitter, System.Random rng)
        {
            float t = (1f + Mathf.Sqrt(5f)) / 2f;
            var v = new List<Vector3>
            {
                new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
                new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
                new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1),
            };
            for (int i = 0; i < v.Count; i++) v[i] = v[i].normalized;
            var f = new List<int>
            {
                0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11, 1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8,
                3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9, 4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1,
            };

            for (int s = 0; s < subdivisions; s++)
            {
                var cache = new Dictionary<long, int>();
                var nf = new List<int>();
                int Mid(int a, int b)
                {
                    long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                    if (cache.TryGetValue(key, out int idx)) return idx;
                    v.Add(((v[a] + v[b]) * 0.5f).normalized);
                    cache[key] = v.Count - 1;
                    return v.Count - 1;
                }
                for (int i = 0; i < f.Count; i += 3)
                {
                    int a = f[i], b = f[i + 1], c = f[i + 2];
                    int ab = Mid(a, b), bc = Mid(b, c), ca = Mid(c, a);
                    nf.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
                }
                f = nf;
            }

            var p = new Vector3[v.Count];
            for (int i = 0; i < v.Count; i++)
            {
                float r = radius * (1f + ((float)rng.NextDouble() * 2f - 1f) * jitter);
                p[i] = center + Vector3.Scale(v[i] * r, scale);
            }
            for (int i = 0; i < f.Count; i += 3)
                TriOut(sub, p[f[i]], p[f[i + 1]], p[f[i + 2]], center);
        }

        /// <summary>A drooping palm frond (double-sided, folded along the spine).</summary>
        public void Frond(int sub, Vector3 basePos, float yawDeg, float length, float width, float droop)
        {
            Vector3 dir = Quaternion.Euler(0f, yawDeg, 0f) * Vector3.forward;
            Vector3 side = Vector3.Cross(Vector3.up, dir).normalized * width;
            Vector3 mid = basePos + dir * (length * 0.45f) + Vector3.up * (droop * 0.25f);
            Vector3 spine = mid + Vector3.up * 0.08f;
            Vector3 tip = basePos + dir * length - Vector3.up * droop;
            TriDouble(sub, basePos, spine, mid + side);
            TriDouble(sub, spine, tip, mid + side);
            TriDouble(sub, basePos, mid - side, spine);
            TriDouble(sub, spine, mid - side, tip);
        }

        public Mesh ToMesh(string name)
        {
            var mesh = new Mesh { name = name };
            if (_verts.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(_verts);
            mesh.subMeshCount = _subMeshes.Count;
            for (int i = 0; i < _subMeshes.Count; i++) mesh.SetTriangles(_subMeshes[i], i);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
