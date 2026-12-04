#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Utilidades procedurales de modelado con biseles reales, densidad de texel en espacio de mundo,
    /// vertex color para AO/suciedad de zócalos, terrenos de altura y cerros en silueta.
    /// </summary>
    public static class MontageMeshUtil
    {
        public const string MeshDir = "Assets/_Project/Scenes/Montage/MONTAGE_01/Meshes";

        public static Mesh PersistMesh(string assetName, Mesh mesh)
        {
            BuildReflect.EnsureDir(MeshDir);
            string path = $"{MeshDir}/{assetName}.asset";
            mesh.name = assetName;
            return MeshBuilderUtil.PersistMeshAsset(path, mesh);
        }

        public static GameObject SpawnMesh(
            Transform parent, string name, Mesh mesh, Material mat,
            Vector3 localPos, Vector3 localEuler, Vector3 localScale,
            bool addBoxCollider = false, bool paintPlinthAO = false)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localEulerAngles = localEuler;
            go.transform.localScale = localScale;
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            if (addBoxCollider) go.AddComponent<BoxCollider>();
            return go;
        }

        /// <summary>
        /// Cubo biselado con UVs en espacio de mundo (m/tile) y vertex AO más oscuro en la base.
        /// </summary>
        public static Mesh BuildBeveledWorldBox(string assetName, Vector3 size, float bevel, float metersPerTile, bool darkenBaseAO = true)
        {
            BuildReflect.EnsureDir(MeshDir);
            string path = $"{MeshDir}/{assetName}.asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;

            float clampedBevel = Mathf.Clamp(bevel, 0.002f, Mathf.Min(size.x, Mathf.Min(size.y, size.z)) * 0.25f);
            var builder = new MeshBuilderUtil();
            builder.AddBevelBox(Vector3.zero, size, clampedBevel, 1f / Mathf.Max(0.2f, metersPerTile), darkenBaseAO ? size.y * 0.45f : 0f, 1);
            Mesh raw = builder.ToMesh(false);
            Vector3[] verts = raw.vertices;
            Vector3[] norms = raw.normals;
            Vector2[] uvs = new Vector2[verts.Length];
            Color[] colors = new Color[verts.Length];

            float invTile = 1f / Mathf.Max(0.2f, metersPerTile);
            float halfY = Mathf.Max(0.05f, size.y * 0.5f);

            for (int i = 0; i < verts.Length; i++)
            {
                Vector3 v = verts[i];
                Vector3 n = norms[i];
                float ax = Mathf.Abs(n.x);
                float ay = Mathf.Abs(n.y);
                float az = Mathf.Abs(n.z);

                if (ay >= ax && ay >= az)
                    uvs[i] = new Vector2(v.x * invTile, v.z * invTile);
                else if (ax >= az)
                    uvs[i] = new Vector2(v.z * invTile, v.y * invTile);
                else
                    uvs[i] = new Vector2(v.x * invTile, v.y * invTile);

                float h01 = Mathf.Clamp01((v.y + halfY) / (halfY * 2f));
                float ao = darkenBaseAO ? Mathf.Lerp(0.62f, 1.0f, Mathf.SmoothStep(0f, 0.45f, h01)) : 1f;
                colors[i] = new Color(ao, ao * 0.98f, ao * 0.95f, 1f);
            }

            raw.uv = uvs;
            raw.colors = colors;
            raw.RecalculateTangents();
            return PersistMesh(assetName, raw);
        }

        /// <summary>
        /// Terreno ondulado de Sonora con corredor plano central para la carretera y relieves laterales suaves.
        /// </summary>
        public static Mesh BuildSonoraTerrainMesh(string assetName, float width, float length, int segX, int segZ, float roadHalfWidth)
        {
            BuildReflect.EnsureDir(MeshDir);
            string path = $"{MeshDir}/{assetName}.asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;

            int vx = segX + 1;
            int vz = segZ + 1;
            var verts = new Vector3[vx * vz];
            var uvs = new Vector2[vx * vz];
            var cols = new Color[vx * vz];
            var tris = new int[segX * segZ * 6];

            for (int z = 0; z < vz; z++)
            {
                float tz = z / (float)segZ;
                float wz = Mathf.Lerp(-length * 0.25f, length * 0.75f, tz);
                for (int x = 0; x < vx; x++)
                {
                    float tx = x / (float)segX;
                    float wx = Mathf.Lerp(-width * 0.5f, width * 0.5f, tx);
                    float distFromRoad = Mathf.Max(0f, Mathf.Abs(wx) - (roadHalfWidth + 1.8f));
                    float flatMask = Mathf.SmoothStep(0f, 12f, distFromRoad);

                    float wave = Mathf.PerlinNoise(wx * 0.032f + 11.4f, wz * 0.028f + 5.7f) * 3.8f
                               + Mathf.PerlinNoise(wx * 0.11f + 3.1f, wz * 0.09f + 17.2f) * 0.75f;
                    float y = -0.04f + wave * flatMask;

                    int idx = z * vx + x;
                    verts[idx] = new Vector3(wx, y, wz);
                    uvs[idx] = new Vector2(wx / 2.2f, wz / 2.2f);
                    float c = Mathf.Lerp(0.76f, 1.0f, Mathf.Clamp01(y / 3.5f + 0.35f));
                    cols[idx] = new Color(c, c * 0.96f, c * 0.90f, 1f);
                }
            }

            int ti = 0;
            for (int z = 0; z < segZ; z++)
            {
                for (int x = 0; x < segX; x++)
                {
                    int a = z * vx + x;
                    int b = a + 1;
                    int c = a + vx;
                    int d = c + 1;
                    tris[ti++] = a; tris[ti++] = c; tris[ti++] = b;
                    tris[ti++] = b; tris[ti++] = c; tris[ti++] = d;
                }
            }

            var mesh = new Mesh { name = assetName, vertices = verts, uv = uvs, colors = cols, triangles = tris };
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return PersistMesh(assetName, mesh);
        }

        /// <summary>
        /// Cerros en silueta de varias crestas para cerrar el horizonte en capas con profundidad atmosférica.
        /// </summary>
        public static Mesh BuildRidgeSilhouetteMesh(string assetName, float spanW, float maxH, float depthZ, int steps, int seed)
        {
            BuildReflect.EnsureDir(MeshDir);
            string path = $"{MeshDir}/{assetName}.asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;

            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            int count = Mathf.Max(8, steps) + 1;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)(count - 1);
                float x = Mathf.Lerp(-spanW * 0.5f, spanW * 0.5f, t);
                float edgeFade = Mathf.Sin(t * Mathf.PI);
                float ridge = (0.35f + 0.65f * Mathf.PerlinNoise(t * 4.5f + seed * 1.7f, seed * 0.61f)) * maxH * (0.25f + 0.75f * edgeFade);
                verts.Add(new Vector3(x, -1.5f, 0f));
                verts.Add(new Vector3(x, ridge, depthZ * 0.1f));
                uvs.Add(new Vector2(x * 0.08f, 0f));
                uvs.Add(new Vector2(x * 0.08f, ridge * 0.1f));
            }

            for (int i = 0; i < count - 1; i++)
            {
                int b0 = i * 2;
                int t0 = b0 + 1;
                int b1 = b0 + 2;
                int t1 = b0 + 3;
                tris.Add(b0); tris.Add(t0); tris.Add(b1);
                tris.Add(b1); tris.Add(t0); tris.Add(t1);
            }

            var mesh = new Mesh { name = assetName };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return PersistMesh(assetName, mesh);
        }

        /// <summary>
        /// Malla torneada por revolución (saguaros, rines, llantas, tazas, torretas).
        /// </summary>
        public static Mesh BuildLatheMesh(string assetName, Vector2[] profile, int radialSegments = 12)
        {
            BuildReflect.EnsureDir(MeshDir);
            string path = $"{MeshDir}/{assetName}.asset";
            Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null) return existing;

            int rings = profile.Length;
            int cols = Mathf.Max(6, radialSegments) + 1;
            var verts = new Vector3[rings * cols];
            var uvs = new Vector2[rings * cols];
            var tris = new int[(rings - 1) * (cols - 1) * 6];

            for (int r = 0; r < rings; r++)
            {
                float radius = Mathf.Max(0.001f, profile[r].x);
                float y = profile[r].y;
                float v = r / (float)Mathf.Max(1, rings - 1);
                for (int c = 0; c < cols; c++)
                {
                    float u = c / (float)(cols - 1);
                    float ang = u * Mathf.PI * 2f;
                    int idx = r * cols + c;
                    verts[idx] = new Vector3(Mathf.Cos(ang) * radius, y, Mathf.Sin(ang) * radius);
                    uvs[idx] = new Vector2(u * 2f, v * 2f);
                }
            }

            int ti = 0;
            for (int r = 0; r < rings - 1; r++)
            {
                for (int c = 0; c < cols - 1; c++)
                {
                    int a = r * cols + c;
                    int b = a + 1;
                    int d = a + cols;
                    int e = d + 1;
                    tris[ti++] = a; tris[ti++] = d; tris[ti++] = b;
                    tris[ti++] = b; tris[ti++] = d; tris[ti++] = e;
                }
            }

            var mesh = new Mesh { name = assetName, vertices = verts, uv = uvs, triangles = tris };
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return PersistMesh(assetName, mesh);
        }
    }
}
#endif
