#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Constructor de geometría procedural para <see cref="MeshFactory"/>: cajas biseladas, tornos (lathe),
    /// esferas y perfiles extruidos con UV0, UV1 (Lightmap) y Vertex Colors RGBA.
    /// </summary>
    internal sealed class MeshBuilderUtil
    {
        public readonly List<Vector3> V = new List<Vector3>();
        public readonly List<Vector2> Uv = new List<Vector2>();
        public readonly List<Color> Col = new List<Color>();
        public readonly List<int> Tri = new List<int>();

        public void AddBevelBox(Vector3 center, Vector3 size, float bevel, float uvScale, float dirtH, int subDiv = 2)
        {
            AddBevelBox(center, size, Quaternion.identity, bevel, uvScale, dirtH, subDiv);
        }

        public void AddBevelBox(Vector3 center, Vector3 size, Quaternion rot, float bevel, float uvScale, float dirtH, int subDiv = 2)
        {
            Vector3 hs = size * 0.5f;
            float b = Mathf.Min(bevel, Mathf.Min(hs.x, Mathf.Min(hs.y, hs.z)) * 0.45f);
            AddBoxFace(center, hs, b, subDiv, rot * Vector3.up, rot * Vector3.right, rot * Vector3.forward, hs.y, hs.x, hs.z, uvScale, dirtH);
            AddBoxFace(center, hs, b, subDiv, rot * Vector3.down, rot * Vector3.right, rot * Vector3.back, hs.y, hs.x, hs.z, uvScale, dirtH);
            AddBoxFace(center, hs, b, subDiv, rot * Vector3.right, rot * Vector3.forward, rot * Vector3.up, hs.x, hs.z, hs.y, uvScale, dirtH);
            AddBoxFace(center, hs, b, subDiv, rot * Vector3.left, rot * Vector3.back, rot * Vector3.up, hs.x, hs.z, hs.y, uvScale, dirtH);
            AddBoxFace(center, hs, b, subDiv, rot * Vector3.forward, rot * Vector3.left, rot * Vector3.up, hs.z, hs.x, hs.y, uvScale, dirtH);
            AddBoxFace(center, hs, b, subDiv, rot * Vector3.back, rot * Vector3.right, rot * Vector3.up, hs.z, hs.x, hs.y, uvScale, dirtH);
        }

        public void AddTerrainGrid(int nx, int nz, float width, float depth, System.Func<float, float, float> evalY, float uvScale)
        {
            int start = V.Count;
            int stride = nx + 1;
            for (int iz = 0; iz <= nz; iz++)
            {
                float tz = iz / (float)nz;
                float z = tz * depth;
                for (int ix = 0; ix <= nx; ix++)
                {
                    float tx = ix / (float)nx;
                    float x = (tx - 0.5f) * width;
                    float y = evalY(x, z);
                    V.Add(new Vector3(x, y, z));
                    Uv.Add(new Vector2(x * uvScale, z * uvScale));
                    float ridgeMix = Mathf.Clamp01(y / 14f);
                    Col.Add(new Color(Mathf.Lerp(0.45f, 0.18f, ridgeMix), 0.15f, 0.2f, 0.5f));
                }
            }

            for (int iz = 0; iz < nz; iz++)
            for (int ix = 0; ix < nx; ix++)
            {
                int a = start + iz * stride + ix;
                Tri.Add(a); Tri.Add(a + stride); Tri.Add(a + 1);
                Tri.Add(a + 1); Tri.Add(a + stride); Tri.Add(a + stride + 1);
            }
        }

        private void AddBoxFace(Vector3 c, Vector3 hs, float b, int sub, Vector3 nrm, Vector3 tu, Vector3 tv,
            float sn, float su, float sv, float uvScale, float dirtH)
        {
            int grid = sub + 1;
            var uCoords = BuildAxisStops(su, b, sub);
            var vCoords = BuildAxisStops(sv, b, sub);
            int start = V.Count;

            for (int iv = 0; iv <= grid; iv++)
            {
                bool ev = iv == 0 || iv == grid;
                for (int iu = 0; iu <= grid; iu++)
                {
                    bool eu = iu == 0 || iu == grid;
                    float pull = (eu && ev) ? b * 0.65f : ((eu || ev) ? b * 0.38f : 0f);
                    Vector3 p = c + nrm * (sn - pull) + tu * uCoords[iu] + tv * vCoords[iv];
                    V.Add(p);
                    Uv.Add(new Vector2((uCoords[iu] + su) * uvScale, (vCoords[iv] + sv) * uvScale));
                    float dirt = dirtH > 0.01f ? Mathf.Clamp01(1f - p.y / dirtH) : 0.14f;
                    Col.Add(new Color(dirt, (eu || ev) ? 0.58f : 0.14f, 0.25f, 0.5f));
                }
            }

            int stride = grid + 1;
            for (int iv = 0; iv < grid; iv++)
            for (int iu = 0; iu < grid; iu++)
            {
                int a = start + iv * stride + iu;
                Tri.Add(a); Tri.Add(a + stride); Tri.Add(a + 1);
                Tri.Add(a + 1); Tri.Add(a + stride); Tri.Add(a + stride + 1);
            }
        }

        private static float[] BuildAxisStops(float half, float b, int sub)
        {
            if (sub <= 2) return new[] { -half, -half + b, half - b, half };
            float[] res = new float[sub + 2];
            res[0] = -half;
            res[res.Length - 1] = half;
            float innerStart = -half + b;
            float innerEnd = half - b;
            for (int i = 1; i < res.Length - 1; i++)
            {
                res[i] = Mathf.Lerp(innerStart, innerEnd, (i - 1) / (float)(res.Length - 3));
            }
            return res;
        }

        public void AddLathe(Vector2[] profile, Vector3 offset, Quaternion rot, int seg, float dirtH, float ribAmp = 0f, int ribs = 0)
        {
            int start = V.Count;
            int rows = profile.Length;
            int stride = seg + 1;

            for (int r = 0; r < rows; r++)
            {
                float baseR = profile[r].x;
                float y = profile[r].y;
                float tv = r / (float)Mathf.Max(1, rows - 1);
                for (int s = 0; s <= seg; s++)
                {
                    float ang = (s / (float)seg) * Mathf.PI * 2f;
                    float rad = baseR + (ribs > 0 ? Mathf.Cos(ang * ribs) * ribAmp * (baseR > 0.005f ? 1f : 0f) : 0f);
                    Vector3 p = offset + rot * new Vector3(Mathf.Cos(ang) * rad, y, Mathf.Sin(ang) * rad);
                    V.Add(p);
                    Uv.Add(new Vector2(s / (float)seg, tv));
                    float dirt = dirtH > 0.01f ? Mathf.Clamp01(1f - p.y / dirtH) : 0.12f;
                    Col.Add(new Color(dirt, 0.22f, ribAmp > 0f ? 0.35f : 0.15f, 0.5f));
                }
            }

            for (int r = 0; r < rows - 1; r++)
            for (int s = 0; s < seg; s++)
            {
                int a = start + r * stride + s;
                Tri.Add(a); Tri.Add(a + 1); Tri.Add(a + stride);
                Tri.Add(a + 1); Tri.Add(a + stride + 1); Tri.Add(a + stride);
            }
        }

        public void AddSphere(Vector3 center, Vector3 radii, int stacks, int slices, float dirtH)
        {
            int start = V.Count;
            int stride = slices + 1;
            for (int st = 0; st <= stacks; st++)
            {
                float phi = (st / (float)stacks) * Mathf.PI;
                float sinP = Mathf.Sin(phi);
                float cosP = Mathf.Cos(phi);
                for (int sl = 0; sl <= slices; sl++)
                {
                    float th = (sl / (float)slices) * Mathf.PI * 2f;
                    Vector3 p = center + new Vector3(
                        sinP * Mathf.Cos(th) * radii.x,
                        cosP * radii.y,
                        sinP * Mathf.Sin(th) * radii.z);
                    V.Add(p);
                    Uv.Add(new Vector2(sl / (float)slices, st / (float)stacks));
                    float dirt = dirtH > 0.01f ? Mathf.Clamp01(1f - p.y / dirtH) : 0.15f;
                    Col.Add(new Color(dirt, 0.2f, 0.3f, 0.5f));
                }
            }

            for (int st = 0; st < stacks; st++)
            for (int sl = 0; sl < slices; sl++)
            {
                int a = start + st * stride + sl;
                Tri.Add(a); Tri.Add(a + stride); Tri.Add(a + 1);
                Tri.Add(a + 1); Tri.Add(a + stride); Tri.Add(a + stride + 1);
            }
        }

        public void AddExtrudedProfile(Vector2[] pts, float[] xSlices, float[] tScale, float dirtH, float lenZ, float maxH)
        {
            int count = pts.Length;
            int start = V.Count;
            for (int xs = 0; xs < xSlices.Length; xs++)
            {
                float x = xSlices[xs];
                float ts = tScale[xs];
                for (int i = 0; i < count; i++)
                {
                    float z = pts[i].x;
                    float y = pts[i].y;
                    V.Add(new Vector3(x * (y > maxH * 0.68f ? ts : 1f), y, z));
                    Uv.Add(new Vector2((z + lenZ * 0.5f) / lenZ, y / maxH));
                    Col.Add(new Color(dirtH > 0f ? Mathf.Clamp01(1f - (y - 0.2f) / dirtH) : 0.15f, 0.2f, 0.18f, 0.5f));
                }
            }

            for (int xs = 0; xs < xSlices.Length - 1; xs++)
            {
                int ra = start + xs * count;
                int rb = start + (xs + 1) * count;
                for (int i = 0; i < count; i++)
                {
                    int nx = (i + 1) % count;
                    Tri.Add(ra + i); Tri.Add(rb + i); Tri.Add(ra + nx);
                    Tri.Add(ra + nx); Tri.Add(rb + i); Tri.Add(rb + nx);
                }
            }

            AddCap(start, count, false);
            AddCap(start + (xSlices.Length - 1) * count, count, true);
        }

        private void AddCap(int baseIdx, int count, bool flip)
        {
            Vector3 c = Vector3.zero;
            for (int i = 0; i < count; i++) c += V[baseIdx + i];
            c /= count;
            int ci = V.Count;
            V.Add(c); Uv.Add(new Vector2(0.5f, 0.5f)); Col.Add(new Color(0.25f, 0.2f, 0.1f, 0.5f));
            for (int i = 0; i < count; i++)
            {
                int nx = (i + 1) % count;
                Tri.Add(ci);
                if (flip) { Tri.Add(baseIdx + nx); Tri.Add(baseIdx + i); }
                else { Tri.Add(baseIdx + i); Tri.Add(baseIdx + nx); }
            }
        }

        public Mesh ToMesh(bool generateLightmapUv = true)
        {
            var m = new Mesh();
            if (V.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            m.SetVertices(V);
            m.SetUVs(0, Uv);
            m.SetColors(Col);
            m.SetTriangles(Tri, 0);
            m.RecalculateNormals();
            m.RecalculateTangents();
            m.RecalculateBounds();
            if (generateLightmapUv) Unwrapping.GenerateSecondaryUVSet(m);
            return m;
        }

        public static Mesh PersistMeshAsset(string assetPath, Mesh source)
        {
            string dir = System.IO.Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(dir)) BuildReflect.EnsureDir(dir);
            source.name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
            if (existing != null)
            {
                EditorUtility.CopySerialized(source, existing);
                existing.name = source.name;
                UnityEngine.Object.DestroyImmediate(source);
                EditorUtility.SetDirty(existing);
                return existing;
            }
            AssetDatabase.CreateAsset(source, assetPath);
            EditorUtility.SetDirty(source);
            return source;
        }
    }
}
#endif
