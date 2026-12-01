#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.Chapter1.Editor
{
    /// <summary>
    /// Generador nativo de mallas Unity (.asset) estructuradas y multi-material para el Prólogo «El Accidente».
    /// Trabaja directamente en el sistema de coordenadas izquierdo de Unity con verificación matemática
    /// por triángulo (Dot(Cross(p1-p0, p2-p0), normal) > 0), eliminando por completo las caras invertidas,
    /// el z-fighting y los bloques monocromáticos sin estructura.
    /// </summary>
    public static class PrologueMeshCraft
    {
        public const string ModelsDir = "Assets/Scenes/Chapter1/Models";

        public class NativeMeshBuilder
        {
            private readonly List<Vector3> verts = new List<Vector3>();
            private readonly List<Vector3> normals = new List<Vector3>();
            private readonly List<Vector2> uvs = new List<Vector2>();
            private readonly List<List<int>> submeshTris = new List<List<int>>();

            private void EnsureSubmesh(int slot)
            {
                while (submeshTris.Count <= slot)
                    submeshTris.Add(new List<int>());
            }

            private int AddVert(Vector3 p, Vector3 n, Vector2 uv)
            {
                verts.Add(p);
                normals.Add(n.sqrMagnitude > 0.0001f ? n.normalized : Vector3.up);
                uvs.Add(uv);
                return verts.Count - 1;
            }

            /// <summary>
            /// Agrega un triángulo verificando estrictamente que el devanado CW en Unity
            /// apunte en la dirección de expectedOutwardNormal.
            /// </summary>
            private void AddTri(int slot, int a, int b, int c, Vector3 expectedOutwardNormal)
            {
                EnsureSubmesh(slot);
                Vector3 cross = Vector3.Cross(verts[b] - verts[a], verts[c] - verts[a]);
                if (Vector3.Dot(cross, expectedOutwardNormal) < 0f)
                {
                    int tmp = b;
                    b = c;
                    c = tmp;
                }
                submeshTris[slot].Add(a);
                submeshTris[slot].Add(b);
                submeshTris[slot].Add(c);
            }

            private void AddQuad(int slot, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 outwardNormal, Vector2 uv0, Vector2 uv1, Vector2 uv2, Vector2 uv3)
            {
                int i0 = AddVert(p0, outwardNormal, uv0);
                int i1 = AddVert(p1, outwardNormal, uv1);
                int i2 = AddVert(p2, outwardNormal, uv2);
                int i3 = AddVert(p3, outwardNormal, uv3);
                AddTri(slot, i0, i1, i2, outwardNormal);
                AddTri(slot, i0, i2, i3, outwardNormal);
            }

            public void Box(int slot, Vector3 center, Vector3 size, float uMax = 1f, float vMax = 1f)
            {
                OrientedBox(slot, center, size, Quaternion.identity, uMax, vMax);
            }

            public void OrientedBox(int slot, Vector3 center, Vector3 size, Quaternion rot, float uMax = 1f, float vMax = 1f)
            {
                Vector3 h = size * 0.5f;
                Vector3 lbf = center + rot * new Vector3(-h.x, -h.y, -h.z);
                Vector3 rbf = center + rot * new Vector3( h.x, -h.y, -h.z);
                Vector3 rtf = center + rot * new Vector3( h.x,  h.y, -h.z);
                Vector3 ltf = center + rot * new Vector3(-h.x,  h.y, -h.z);
                Vector3 lbk = center + rot * new Vector3(-h.x, -h.y,  h.z);
                Vector3 rbk = center + rot * new Vector3( h.x, -h.y,  h.z);
                Vector3 rtk = center + rot * new Vector3( h.x,  h.y,  h.z);
                Vector3 ltk = center + rot * new Vector3(-h.x,  h.y,  h.z);

                Vector2 uv00 = new Vector2(0f, 0f);
                Vector2 uv10 = new Vector2(uMax, 0f);
                Vector2 uv11 = new Vector2(uMax, vMax);
                Vector2 uv01 = new Vector2(0f, vMax);

                // -Z (Frente en Unity)
                AddQuad(slot, lbf, ltf, rtf, rbf, rot * Vector3.back, uv00, uv01, uv11, uv10);
                // +Z (Atrás en Unity)
                AddQuad(slot, rbk, rtk, ltk, lbk, rot * Vector3.forward, uv00, uv01, uv11, uv10);
                // +Y (Arriba)
                AddQuad(slot, ltf, ltk, rtk, rtf, rot * Vector3.up, uv00, uv01, uv11, uv10);
                // -Y (Abajo)
                AddQuad(slot, lbk, lbf, rbf, rbk, rot * Vector3.down, uv00, uv01, uv11, uv10);
                // +X (Derecha)
                AddQuad(slot, rbf, rtf, rtk, rbk, rot * Vector3.right, uv00, uv01, uv11, uv10);
                // -X (Izquierda)
                AddQuad(slot, lbk, ltk, ltf, lbf, rot * Vector3.left, uv00, uv01, uv11, uv10);
            }

            public void TaperedCylinder(int slot, Vector3 baseCenter, float rBot, float rTop, float height, int segs, Quaternion rot, float uMax = 1f, float vMax = 1f)
            {
                Vector3 upDir = rot * Vector3.up;
                Vector3 downDir = -upDir;

                for (int i = 0; i < segs; i++)
                {
                    float a0 = (float)i / segs * Mathf.PI * 2f;
                    float a1 = (float)(i + 1) / segs * Mathf.PI * 2f;
                    float aMid = (a0 + a1) * 0.5f;

                    Vector3 dir0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0));
                    Vector3 dir1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1));
                    Vector3 b0 = baseCenter + rot * (dir0 * rBot);
                    Vector3 b1 = baseCenter + rot * (dir1 * rBot);
                    Vector3 t1 = baseCenter + rot * (dir1 * rTop + new Vector3(0f, height, 0f));
                    Vector3 t0 = baseCenter + rot * (dir0 * rTop + new Vector3(0f, height, 0f));

                    Vector3 sideNormal = rot * new Vector3(Mathf.Cos(aMid), (rBot - rTop) / Mathf.Max(0.01f, height) * 0.35f, Mathf.Sin(aMid)).normalized;
                    float u0 = (float)i / segs * uMax;
                    float u1 = (float)(i + 1) / segs * uMax;
                    AddQuad(slot, b0, t0, t1, b1, sideNormal, new Vector2(u0, 0f), new Vector2(u0, vMax), new Vector2(u1, vMax), new Vector2(u1, 0f));

                    // Tapas superior e inferior con normales propias para bordes nítidos
                    if (rTop > 0.0005f)
                    {
                        Vector3 cTop = baseCenter + rot * new Vector3(0f, height, 0f);
                        int ic = AddVert(cTop, upDir, new Vector2(0.5f, 0.5f));
                        int it0 = AddVert(t0, upDir, new Vector2(0.5f + dir0.x * 0.5f, 0.5f + dir0.z * 0.5f));
                        int it1 = AddVert(t1, upDir, new Vector2(0.5f + dir1.x * 0.5f, 0.5f + dir1.z * 0.5f));
                        AddTri(slot, ic, it1, it0, upDir);
                    }

                    if (rBot > 0.0005f)
                    {
                        Vector3 cBot = baseCenter;
                        int icb = AddVert(cBot, downDir, new Vector2(0.5f, 0.5f));
                        int ib0 = AddVert(b0, downDir, new Vector2(0.5f + dir0.x * 0.5f, 0.5f + dir0.z * 0.5f));
                        int ib1 = AddVert(b1, downDir, new Vector2(0.5f + dir1.x * 0.5f, 0.5f + dir1.z * 0.5f));
                        AddTri(slot, icb, ib0, ib1, downDir);
                    }
                }
            }

            public void LimbSegment(int slot, Vector3 start, Vector3 end, float rStart, float rEnd, int segs = 8)
            {
                Vector3 dir = end - start;
                float len = dir.magnitude;
                if (len < 0.001f) return;
                Quaternion rot = Quaternion.FromToRotation(Vector3.up, dir.normalized);
                TaperedCylinder(slot, start, rStart, rEnd, len, segs, rot);
            }

            public void Ellipsoid(int slot, Vector3 center, Vector3 radii, int latSegs = 6, int lonSegs = 10)
            {
                for (int lat = 0; lat < latSegs; lat++)
                {
                    float phi0 = Mathf.PI * lat / latSegs;
                    float phi1 = Mathf.PI * (lat + 1) / latSegs;
                    float y0 = Mathf.Cos(phi0);
                    float y1 = Mathf.Cos(phi1);
                    float s0 = Mathf.Sin(phi0);
                    float s1 = Mathf.Sin(phi1);

                    for (int lon = 0; lon < lonSegs; lon++)
                    {
                        float t0 = (float)lon / lonSegs * Mathf.PI * 2f;
                        float t1 = (float)(lon + 1) / lonSegs * Mathf.PI * 2f;

                        Vector3 p00 = center + new Vector3(s0 * Mathf.Cos(t0) * radii.x, y0 * radii.y, s0 * Mathf.Sin(t0) * radii.z);
                        Vector3 p01 = center + new Vector3(s0 * Mathf.Cos(t1) * radii.x, y0 * radii.y, s0 * Mathf.Sin(t1) * radii.z);
                        Vector3 p10 = center + new Vector3(s1 * Mathf.Cos(t0) * radii.x, y1 * radii.y, s1 * Mathf.Sin(t0) * radii.z);
                        Vector3 p11 = center + new Vector3(s1 * Mathf.Cos(t1) * radii.x, y1 * radii.y, s1 * Mathf.Sin(t1) * radii.z);

                        Vector3 n00 = new Vector3(s0 * Mathf.Cos(t0) / Mathf.Max(0.01f, radii.x), y0 / Mathf.Max(0.01f, radii.y), s0 * Mathf.Sin(t0) / Mathf.Max(0.01f, radii.z)).normalized;
                        Vector3 n01 = new Vector3(s0 * Mathf.Cos(t1) / Mathf.Max(0.01f, radii.x), y0 / Mathf.Max(0.01f, radii.y), s0 * Mathf.Sin(t1) / Mathf.Max(0.01f, radii.z)).normalized;
                        Vector3 n10 = new Vector3(s1 * Mathf.Cos(t0) / Mathf.Max(0.01f, radii.x), y1 / Mathf.Max(0.01f, radii.y), s1 * Mathf.Sin(t0) / Mathf.Max(0.01f, radii.z)).normalized;
                        Vector3 n11 = new Vector3(s1 * Mathf.Cos(t1) / Mathf.Max(0.01f, radii.x), y1 / Mathf.Max(0.01f, radii.y), s1 * Mathf.Sin(t1) / Mathf.Max(0.01f, radii.z)).normalized;

                        float u0 = (float)lon / lonSegs;
                        float u1 = (float)(lon + 1) / lonSegs;
                        float v0 = 1f - (float)lat / latSegs;
                        float v1 = 1f - (float)(lat + 1) / latSegs;

                        if (lat == 0)
                        {
                            Vector3 nAvg = ((p00 + p10 + p11) / 3f - center).normalized;
                            int ia = AddVert(p00, n00, new Vector2((u0 + u1) * 0.5f, v0));
                            int ib = AddVert(p10, n10, new Vector2(u0, v1));
                            int ic = AddVert(p11, n11, new Vector2(u1, v1));
                            AddTri(slot, ia, ic, ib, nAvg);
                        }
                        else if (lat == latSegs - 1)
                        {
                            Vector3 nAvg = ((p00 + p01 + p10) / 3f - center).normalized;
                            int ia = AddVert(p00, n00, new Vector2(u0, v0));
                            int ib = AddVert(p01, n01, new Vector2(u1, v0));
                            int ic = AddVert(p10, n10, new Vector2((u0 + u1) * 0.5f, v1));
                            AddTri(slot, ia, ib, ic, nAvg);
                        }
                        else
                        {
                            Vector3 nAvg = ((p00 + p01 + p10 + p11) * 0.25f - center).normalized;
                            int i00 = AddVert(p00, n00, new Vector2(u0, v0));
                            int i01 = AddVert(p01, n01, new Vector2(u1, v0));
                            int i10 = AddVert(p10, n10, new Vector2(u0, v1));
                            int i11 = AddVert(p11, n11, new Vector2(u1, v1));
                            AddTri(slot, i00, i01, i11, nAvg);
                            AddTri(slot, i00, i11, i10, nAvg);
                        }
                    }
                }
            }

            public void SaveAsset(string assetPath, string meshName)
            {
                Mesh mesh = new Mesh();
                mesh.name = meshName;
                if (verts.Count > 65000)
                    mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

                mesh.SetVertices(verts);
                mesh.SetNormals(normals);
                mesh.SetUVs(0, uvs);
                mesh.subMeshCount = Mathf.Max(1, submeshTris.Count);
                for (int s = 0; s < submeshTris.Count; s++)
                {
                    mesh.SetTriangles(submeshTris[s], s, true);
                }
                mesh.RecalculateBounds();
                mesh.RecalculateTangents();

                if (File.Exists(assetPath)) AssetDatabase.DeleteAsset(assetPath);
                AssetDatabase.CreateAsset(mesh, assetPath);
            }
        }

        public static void GenerateAllModels()
        {
            if (!Directory.Exists(ModelsDir)) Directory.CreateDirectory(ModelsDir);

            // Limpiar archivos .obj heredados para evitar referencias invertidas obsoletas
            foreach (string oldObj in Directory.GetFiles(ModelsDir, "*.obj"))
            {
                AssetDatabase.DeleteAsset(oldObj.Replace("\\", "/"));
            }

            // 1. Muebles y props arquitectónicos estructurados
            SaveMesh("Prop_DiningTable.asset", BuildDiningTable);
            SaveMesh("Prop_WoodenChair.asset", BuildWoodenChair);
            SaveMesh("Prop_Sofa.asset", BuildSofa);
            SaveMesh("Prop_CoffeeTable.asset", BuildCoffeeTable);
            SaveMesh("Prop_TVStand.asset", BuildTVStand);
            SaveMesh("Prop_TVRetro.asset", BuildTVRetro);
            SaveMesh("Prop_KitchenCounter.asset", BuildKitchenCounter);
            SaveMesh("Prop_FridgeRetro.asset", BuildFridgeRetro);
            SaveMesh("Prop_PhotoFrame.asset", BuildPhotoFrame);
            SaveMesh("Prop_Backpack.asset", BuildBackpack);
            SaveMesh("Prop_PocketMirror.asset", BuildPocketMirror);
            SaveMesh("Prop_Camcorder.asset", BuildCamcorder);
            SaveMesh("Prop_ClayPot.asset", BuildClayPot);
            SaveMesh("Prop_DoorFrame.asset", BuildDoorFrame);
            SaveMesh("Prop_DoorLeaf.asset", BuildDoorLeaf);
            SaveMesh("Prop_WindowFrame.asset", BuildWindowFrame);
            SaveMesh("Prop_PendantLamp.asset", BuildPendantLamp);
            SaveMesh("Prop_NeighborHouse.asset", BuildNeighborHouse);

            // 2. Autobús escolar y gasolinera multi-material
            SaveMesh("SchoolBus_Intact.asset", BuildSchoolBusIntact);
            SaveMesh("SchoolBus_Wrecked.asset", BuildSchoolBusWrecked);
            SaveMesh("Prop_BusSeat.asset", BuildBusSeat);
            SaveMesh("Prop_BusWheel.asset", BuildBusWheel);
            SaveMesh("Prop_GlassShard.asset", BuildGlassShard);
            SaveMesh("GasStation_Sonora.asset", BuildGasStation);
            SaveMesh("Prop_FuelPump.asset", BuildFuelPump);

            // 3. Estatua monumental del Danzante Yaqui (multi-material)
            SaveMesh("DanzanteYaqui_Statue.asset", BuildDanzanteYaquiStatue);
            SaveMesh("DanzanteYaqui_Eyes.asset", BuildDanzanteYaquiEyes);

            // 4. Piezas anatómicas modulares para personajes articulados con huesos reales
            SaveMesh("Part_Pelvis.asset", b => { b.Box(0, new Vector3(0, 0.04f, 0), new Vector3(0.28f, 0.13f, 0.18f)); });
            SaveMesh("Part_Skirt.asset", b => { b.TaperedCylinder(0, new Vector3(0, -0.20f, 0), 0.22f, 0.145f, 0.28f, 12, Quaternion.identity); });
            SaveMesh("Part_TorsoChild.asset", BuildPartTorsoChild);
            SaveMesh("Part_TorsoMama.asset", BuildPartTorsoMama);
            SaveMesh("Part_HeadBase.asset", BuildPartHeadBase);
            SaveMesh("Part_Braids.asset", BuildPartBraids);
            SaveMesh("Part_Cap.asset", BuildPartCap);
            SaveMesh("Part_Glasses.asset", BuildPartGlasses);
            SaveMesh("Part_BackpackWear.asset", BuildPartBackpackWear);
            SaveMesh("Part_ArmUpper.asset", BuildPartArmUpper);
            SaveMesh("Part_ForearmHand.asset", BuildPartForearmHand);
            SaveMesh("Part_Thigh.asset", BuildPartThigh);
            SaveMesh("Part_Shin.asset", BuildPartShin);
            SaveMesh("Part_Shoe.asset", BuildPartShoe);

            // 5. Entorno de Sonora y cierre de horizonte 360°
            SaveMesh("Prop_Sahuaro.asset", BuildSahuaro);
            SaveMesh("Prop_MezquiteTree.asset", BuildMezquiteTree);
            SaveMesh("Prop_DesertBush.asset", BuildDesertBush);
            SaveMesh("Prop_DesertRock.asset", BuildDesertRock);
            SaveMesh("Prop_FuelDrum.asset", BuildFuelDrum);
            SaveMesh("Prop_UtilityPole.asset", BuildUtilityPole);
            SaveMesh("Prop_FenceSegment.asset", BuildFenceSegment);
            SaveMesh("Prop_MesaHill.asset", BuildMesaHill);
            SaveMesh("Prop_MountainRidge.asset", BuildMountainRidge);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MUUKIA Prologue] Mallas nativas estructuradas generadas sin caras invertidas en " + ModelsDir);
        }

        private static void SaveMesh(string fileName, Action<NativeMeshBuilder> draw)
        {
            NativeMeshBuilder b = new NativeMeshBuilder();
            draw(b);
            b.SaveAsset(Path.Combine(ModelsDir, fileName).Replace("\\", "/"), Path.GetFileNameWithoutExtension(fileName));
        }

        #region MUEBLES Y ARQUITECTURA DE CASA

        private static void BuildDiningTable(NativeMeshBuilder b)
        {
            // Slot 0: Madera, Slot 1: Camino de tela crema, Slot 2: Herrajes
            b.Box(0, new Vector3(0, 0.76f, 0), new Vector3(1.74f, 0.06f, 1.08f));
            b.Box(0, new Vector3(0, 0.69f, 0), new Vector3(1.56f, 0.08f, 0.90f));
            b.Box(1, new Vector3(0, 0.793f, 0), new Vector3(1.58f, 0.01f, 0.34f));

            float[] xs = { -0.73f, 0.73f };
            float[] zs = { -0.41f, 0.41f };
            foreach (float x in xs)
                foreach (float z in zs)
                {
                    b.TaperedCylinder(0, new Vector3(x, 0.04f, z), 0.032f, 0.046f, 0.64f, 8, Quaternion.identity);
                    b.Box(2, new Vector3(x, 0.02f, z), new Vector3(0.07f, 0.04f, 0.07f));
                }
        }

        private static void BuildWoodenChair(NativeMeshBuilder b)
        {
            // Slot 0: Madera, Slot 1: Cojín tapizado
            b.Box(0, new Vector3(0, 0.44f, 0), new Vector3(0.45f, 0.04f, 0.44f));
            b.Box(1, new Vector3(0, 0.475f, 0.01f), new Vector3(0.41f, 0.035f, 0.39f));

            float[] px = { -0.18f, 0.18f };
            float[] pz = { -0.17f, 0.17f };
            foreach (float x in px)
                foreach (float z in pz)
                    b.TaperedCylinder(0, new Vector3(x, 0, z), 0.020f, 0.025f, 0.43f, 6, Quaternion.identity);

            b.Box(0, new Vector3(0, 0.16f, -0.17f), new Vector3(0.36f, 0.028f, 0.028f));
            b.Box(0, new Vector3(0, 0.16f, 0.17f), new Vector3(0.36f, 0.028f, 0.028f));

            // Respaldo con barrotes verticales
            b.TaperedCylinder(0, new Vector3(-0.18f, 0.44f, -0.18f), 0.022f, 0.020f, 0.50f, 6, Quaternion.identity);
            b.TaperedCylinder(0, new Vector3(0.18f, 0.44f, -0.18f), 0.022f, 0.020f, 0.50f, 6, Quaternion.identity);
            b.Box(0, new Vector3(0, 0.91f, -0.18f), new Vector3(0.42f, 0.07f, 0.035f));
            b.Box(0, new Vector3(-0.08f, 0.68f, -0.18f), new Vector3(0.04f, 0.40f, 0.022f));
            b.Box(0, new Vector3(0f, 0.68f, -0.18f), new Vector3(0.04f, 0.40f, 0.022f));
            b.Box(0, new Vector3(0.08f, 0.68f, -0.18f), new Vector3(0.04f, 0.40f, 0.022f));
        }

        private static void BuildSofa(NativeMeshBuilder b)
        {
            // Slot 0: Base y patas madera, Slot 1: Tapicería tejida, Slot 2: Cojín crema
            b.Box(0, new Vector3(0, 0.14f, 0), new Vector3(2.14f, 0.12f, 0.86f));
            float[] lx = { -0.98f, 0.98f };
            float[] lz = { -0.36f, 0.36f };
            foreach (float x in lx)
                foreach (float z in lz)
                    b.TaperedCylinder(0, new Vector3(x, 0, z), 0.030f, 0.042f, 0.09f, 6, Quaternion.identity);

            // 3 Cojines de asiento
            b.Box(1, new Vector3(-0.62f, 0.29f, 0.04f), new Vector3(0.60f, 0.18f, 0.72f));
            b.Box(1, new Vector3(0.00f, 0.29f, 0.04f), new Vector3(0.60f, 0.18f, 0.72f));
            b.Box(1, new Vector3(0.62f, 0.29f, 0.04f), new Vector3(0.60f, 0.18f, 0.72f));

            // Respaldo y 3 cojines traseros
            b.Box(0, new Vector3(0, 0.56f, -0.35f), new Vector3(2.14f, 0.72f, 0.14f));
            b.OrientedBox(1, new Vector3(-0.62f, 0.60f, -0.22f), new Vector3(0.58f, 0.48f, 0.16f), Quaternion.Euler(-8f, 0, 0));
            b.OrientedBox(1, new Vector3(0.00f, 0.60f, -0.22f), new Vector3(0.58f, 0.48f, 0.16f), Quaternion.Euler(-8f, 0, 0));
            b.OrientedBox(1, new Vector3(0.62f, 0.60f, -0.22f), new Vector3(0.58f, 0.48f, 0.16f), Quaternion.Euler(-8f, 0, 0));

            // Descansabrazos
            b.Box(1, new Vector3(-1.00f, 0.44f, 0.02f), new Vector3(0.18f, 0.46f, 0.84f));
            b.Box(1, new Vector3(1.00f, 0.44f, 0.02f), new Vector3(0.18f, 0.46f, 0.84f));

            // Cojín decorativo inclinado
            b.OrientedBox(2, new Vector3(-0.75f, 0.50f, -0.05f), new Vector3(0.32f, 0.30f, 0.11f), Quaternion.Euler(-14f, 22f, 10f));
        }

        private static void BuildCoffeeTable(NativeMeshBuilder b)
        {
            // Slot 0: Madera, Slot 1: Herrajes metal oscuro
            b.Box(0, new Vector3(0, 0.40f, 0), new Vector3(1.06f, 0.05f, 0.62f));
            b.Box(0, new Vector3(0, 0.16f, 0), new Vector3(0.92f, 0.03f, 0.48f));
            float[] px = { -0.46f, 0.46f };
            float[] pz = { -0.24f, 0.24f };
            foreach (float x in px)
                foreach (float z in pz)
                {
                    b.Box(0, new Vector3(x, 0.20f, z), new Vector3(0.05f, 0.38f, 0.05f));
                    b.Box(1, new Vector3(x, 0.02f, z), new Vector3(0.06f, 0.04f, 0.06f));
                }
        }

        private static void BuildTVStand(NativeMeshBuilder b)
        {
            // Mueble credenza sólido en y=0..0.54 para apoyar el televisor
            b.Box(0, new Vector3(0, 0.52f, 0), new Vector3(1.18f, 0.05f, 0.58f));
            b.Box(0, new Vector3(0, 0.28f, 0), new Vector3(1.10f, 0.44f, 0.52f));
            b.Box(0, new Vector3(-0.27f, 0.29f, 0.265f), new Vector3(0.48f, 0.36f, 0.02f));
            b.Box(0, new Vector3(0.27f, 0.29f, 0.265f), new Vector3(0.48f, 0.36f, 0.02f));
            b.Box(1, new Vector3(-0.08f, 0.30f, 0.285f), new Vector3(0.025f, 0.08f, 0.02f));
            b.Box(1, new Vector3(0.08f, 0.30f, 0.285f), new Vector3(0.025f, 0.08f, 0.02f));
            b.Box(0, new Vector3(-0.48f, 0.04f, -0.20f), new Vector3(0.08f, 0.08f, 0.08f));
            b.Box(0, new Vector3(0.48f, 0.04f, -0.20f), new Vector3(0.08f, 0.08f, 0.08f));
            b.Box(0, new Vector3(-0.48f, 0.04f, 0.20f), new Vector3(0.08f, 0.08f, 0.08f));
            b.Box(0, new Vector3(0.48f, 0.04f, 0.20f), new Vector3(0.08f, 0.08f, 0.08f));
        }

        private static void BuildTVRetro(NativeMeshBuilder b)
        {
            // Slot 0: Gabinete madera, Slot 1: Pantalla CRT, Slot 2: Metal oscuro/antenas, Slot 3: Perillas cromo
            b.Box(0, new Vector3(0, 0.29f, 0), new Vector3(0.76f, 0.52f, 0.42f));
            b.Box(0, new Vector3(0, 0.29f, -0.23f), new Vector3(0.50f, 0.36f, 0.12f));
            // Marco frontal del tubo y pantalla empotrada
            b.Box(2, new Vector3(-0.07f, 0.30f, 0.21f), new Vector3(0.52f, 0.42f, 0.03f));
            b.Box(1, new Vector3(-0.07f, 0.30f, 0.228f), new Vector3(0.46f, 0.36f, 0.02f));
            // Panel lateral de perillas y bocina
            b.Box(2, new Vector3(0.28f, 0.29f, 0.215f), new Vector3(0.14f, 0.42f, 0.02f));
            b.TaperedCylinder(3, new Vector3(0.28f, 0.40f, 0.22f), 0.028f, 0.024f, 0.035f, 8, Quaternion.Euler(90f, 0, 0));
            b.TaperedCylinder(3, new Vector3(0.28f, 0.31f, 0.22f), 0.028f, 0.024f, 0.035f, 8, Quaternion.Euler(90f, 0, 0));
            // Patitas y antenas conejo
            b.Box(2, new Vector3(-0.28f, 0.015f, 0.14f), new Vector3(0.08f, 0.03f, 0.08f));
            b.Box(2, new Vector3(0.28f, 0.015f, 0.14f), new Vector3(0.08f, 0.03f, 0.08f));
            b.LimbSegment(2, new Vector3(-0.04f, 0.55f, 0), new Vector3(-0.24f, 0.86f, -0.05f), 0.010f, 0.005f, 6);
            b.LimbSegment(2, new Vector3(0.04f, 0.55f, 0), new Vector3(0.24f, 0.86f, -0.05f), 0.010f, 0.005f, 6);
        }

        private static void BuildKitchenCounter(NativeMeshBuilder b)
        {
            // Slot 0: Estuco, Slot 1: Madera puertas, Slot 2: Azulejo cubierta, Slot 3: Cromo tarja y llave
            b.Box(0, new Vector3(0, 0.42f, 0), new Vector3(2.58f, 0.84f, 0.70f));
            b.Box(2, new Vector3(0, 0.87f, 0.02f), new Vector3(2.66f, 0.06f, 0.76f));
            b.Box(2, new Vector3(0, 0.96f, -0.34f), new Vector3(2.66f, 0.14f, 0.04f));

            // 4 Puertas de madera frontales con jaladeras
            for (int i = 0; i < 4; i++)
            {
                float dx = -0.92f + i * 0.61f;
                b.Box(1, new Vector3(dx, 0.42f, 0.36f), new Vector3(0.55f, 0.68f, 0.03f));
                b.Box(3, new Vector3(dx + 0.18f, 0.46f, 0.385f), new Vector3(0.02f, 0.10f, 0.02f));
            }

            // Tarja metálica y grifo cuello de ganso
            b.Box(3, new Vector3(0.58f, 0.905f, 0.04f), new Vector3(0.62f, 0.02f, 0.44f));
            b.LimbSegment(3, new Vector3(0.58f, 0.91f, -0.14f), new Vector3(0.58f, 1.14f, -0.14f), 0.020f, 0.016f, 6);
            b.LimbSegment(3, new Vector3(0.58f, 1.14f, -0.14f), new Vector3(0.58f, 1.07f, -0.02f), 0.015f, 0.013f, 6);
        }

        private static void BuildFridgeRetro(NativeMeshBuilder b)
        {
            // Slot 0: Cuerpo blanco crema, Slot 1: Manijas cromadas, Slot 2: Empaque goma oscuro
            b.Box(0, new Vector3(0, 0.84f, 0), new Vector3(0.78f, 1.66f, 0.70f));
            b.Box(0, new Vector3(0, 1.69f, 0), new Vector3(0.72f, 0.05f, 0.64f));
            b.Box(2, new Vector3(0, 1.18f, 0.02f), new Vector3(0.79f, 0.03f, 0.70f));
            b.Box(0, new Vector3(0, 1.43f, 0.36f), new Vector3(0.74f, 0.44f, 0.04f));
            b.Box(0, new Vector3(0, 0.62f, 0.36f), new Vector3(0.74f, 1.06f, 0.04f));
            b.Box(1, new Vector3(-0.27f, 1.38f, 0.405f), new Vector3(0.035f, 0.24f, 0.035f));
            b.Box(1, new Vector3(-0.27f, 0.86f, 0.405f), new Vector3(0.035f, 0.34f, 0.035f));
        }

        private static void BuildDoorFrame(NativeMeshBuilder b)
        {
            // Marco fijo de puerta alrededor del vano (-0.57 .. +0.57), Slot 0: Madera, Slot 1: Herrajes bisagra
            b.Box(0, new Vector3(-0.62f, 1.12f, 0), new Vector3(0.09f, 2.24f, 0.24f));
            b.Box(0, new Vector3( 0.62f, 1.12f, 0), new Vector3(0.09f, 2.24f, 0.24f));
            b.Box(0, new Vector3(0f, 2.20f, 0), new Vector3(1.33f, 0.10f, 0.24f));
            b.TaperedCylinder(1, new Vector3(-0.57f, 0.38f, -0.03f), 0.016f, 0.016f, 0.14f, 8, Quaternion.identity);
            b.TaperedCylinder(1, new Vector3(-0.57f, 1.72f, -0.03f), 0.016f, 0.016f, 0.14f, 8, Quaternion.identity);
        }

        private static void BuildDoorLeaf(NativeMeshBuilder b)
        {
            // Hoja articulada cuyo origen (x=0) está ESTRICTAMENTE en el eje vertical de bisagras (extendiéndose 0..+1.14m en X)
            // Slot 0: Madera puerta, Slot 1: Latón perilla/bisagras, Slot 2: Vidrio superior esmerilado
            const float cx = 0.57f;
            b.Box(0, new Vector3(cx, 1.10f, 0f), new Vector3(1.14f, 2.12f, 0.08f));
            b.Box(0, new Vector3(cx - 0.24f, 0.56f, 0f), new Vector3(0.38f, 0.68f, 0.11f));
            b.Box(0, new Vector3(cx + 0.24f, 0.56f, 0f), new Vector3(0.38f, 0.68f, 0.11f));
            b.Box(2, new Vector3(cx, 1.56f, 0f), new Vector3(0.74f, 0.58f, 0.04f));
            b.Box(0, new Vector3(cx, 1.56f, 0f), new Vector3(0.05f, 0.58f, 0.09f));
            b.Box(0, new Vector3(cx, 1.56f, 0f), new Vector3(0.74f, 0.05f, 0.09f));

            // Perno bisagras en el borde izquierdo (x=0.01) y perilla de latón en el borde derecho (x=1.02)
            b.Box(1, new Vector3(0.025f, 0.45f, -0.035f), new Vector3(0.05f, 0.10f, 0.025f));
            b.Box(1, new Vector3(0.025f, 1.79f, -0.035f), new Vector3(0.05f, 0.10f, 0.025f));
            b.TaperedCylinder(1, new Vector3(1.02f, 1.02f, -0.09f), 0.022f, 0.022f, 0.18f, 8, Quaternion.Euler(90f, 0, 0));
            b.Ellipsoid(1, new Vector3(1.02f, 1.02f, 0.105f), new Vector3(0.036f, 0.036f, 0.032f), 4, 8);
            b.Ellipsoid(1, new Vector3(1.02f, 1.02f, -0.105f), new Vector3(0.036f, 0.036f, 0.032f), 4, 8);
        }

        private static void BuildWindowFrame(NativeMeshBuilder b)
        {
            // Slot 0: Marco de madera + peana, Slot 1: Cortinas, Slot 2: Cristal transparente
            b.Box(0, new Vector3(-1.02f, 0f, 0f), new Vector3(0.09f, 1.44f, 0.26f));
            b.Box(0, new Vector3(1.02f, 0f, 0f), new Vector3(0.09f, 1.44f, 0.26f));
            b.Box(0, new Vector3(0f, 0.71f, 0f), new Vector3(2.12f, 0.09f, 0.26f));
            b.Box(0, new Vector3(0f, -0.71f, 0.02f), new Vector3(2.16f, 0.09f, 0.32f));
            // Cruces del ventanal
            b.Box(0, new Vector3(0f, 0f, 0f), new Vector3(0.05f, 1.34f, 0.07f));
            b.Box(0, new Vector3(0f, 0.08f, 0f), new Vector3(1.96f, 0.05f, 0.07f));
            // Cristal transparente
            b.Box(2, new Vector3(0f, 0f, 0f), new Vector3(1.96f, 1.34f, 0.02f));
            // Cortinero y cortinas laterales recogidas
            b.TaperedCylinder(0, new Vector3(-1.18f, 0.84f, 0.14f), 0.020f, 0.020f, 2.36f, 8, Quaternion.Euler(0, 0, -90f));
            b.TaperedCylinder(1, new Vector3(-0.84f, -0.74f, 0.14f), 0.15f, 0.11f, 1.56f, 8, Quaternion.identity);
            b.TaperedCylinder(1, new Vector3(0.84f, -0.74f, 0.14f), 0.15f, 0.11f, 1.56f, 8, Quaternion.identity);
        }

        private static void BuildPendantLamp(NativeMeshBuilder b)
        {
            // Slot 0: Metal oscuro cable, Slot 1: Pantalla latón, Slot 2: Foco cálido
            b.TaperedCylinder(0, new Vector3(0, 0.34f, 0), 0.07f, 0.08f, 0.05f, 8, Quaternion.identity);
            b.TaperedCylinder(0, new Vector3(0, 0.08f, 0), 0.012f, 0.012f, 0.28f, 6, Quaternion.identity);
            b.TaperedCylinder(1, new Vector3(0, -0.06f, 0), 0.24f, 0.07f, 0.15f, 12, Quaternion.identity);
            b.Ellipsoid(2, new Vector3(0, -0.05f, 0), new Vector3(0.055f, 0.07f, 0.055f), 4, 8);
        }

        private static void BuildPhotoFrame(NativeMeshBuilder b)
        {
            // Slot 0: Marco madera, Slot 1: Retrato familiar
            b.OrientedBox(0, new Vector3(0, 0.14f, 0), new Vector3(0.24f, 0.28f, 0.025f), Quaternion.Euler(-12f, 0, 0));
            b.OrientedBox(1, new Vector3(0, 0.14f, 0.015f), new Vector3(0.19f, 0.23f, 0.008f), Quaternion.Euler(-12f, 0, 0));
            b.OrientedBox(0, new Vector3(0, 0.09f, -0.07f), new Vector3(0.04f, 0.18f, 0.02f), Quaternion.Euler(28f, 0, 0));
        }

        private static void BuildBackpack(NativeMeshBuilder b)
        {
            // Slot 0: Tela mochila, Slot 1: Base/correas oscuras, Slot 2: Hebillas latón
            b.Box(0, new Vector3(0, 0.22f, 0), new Vector3(0.32f, 0.38f, 0.18f));
            b.Box(1, new Vector3(0, 0.025f, 0), new Vector3(0.33f, 0.05f, 0.19f));
            b.Ellipsoid(0, new Vector3(0, 0.40f, 0), new Vector3(0.155f, 0.075f, 0.09f), 4, 10);
            b.Box(0, new Vector3(0, 0.14f, 0.115f), new Vector3(0.24f, 0.22f, 0.06f));
            b.Box(2, new Vector3(0, 0.24f, 0.148f), new Vector3(0.20f, 0.018f, 0.015f));
            b.Box(1, new Vector3(-0.10f, 0.22f, -0.105f), new Vector3(0.05f, 0.32f, 0.03f));
            b.Box(1, new Vector3(0.10f, 0.22f, -0.105f), new Vector3(0.05f, 0.32f, 0.03f));
            b.Box(2, new Vector3(-0.10f, 0.13f, -0.122f), new Vector3(0.04f, 0.025f, 0.015f));
            b.Box(2, new Vector3(0.10f, 0.13f, -0.122f), new Vector3(0.04f, 0.025f, 0.015f));
        }

        private static void BuildPocketMirror(NativeMeshBuilder b)
        {
            // Slot 0: Carcasa cromo, Slot 1: Espejo brillante
            b.TaperedCylinder(0, Vector3.zero, 0.065f, 0.065f, 0.014f, 12, Quaternion.identity);
            b.TaperedCylinder(1, new Vector3(0, 0.013f, 0), 0.056f, 0.056f, 0.004f, 12, Quaternion.identity);
            b.TaperedCylinder(0, new Vector3(0, 0.014f, -0.060f), 0.062f, 0.062f, 0.010f, 12, Quaternion.Euler(-70f, 0, 0));
        }

        private static void BuildCamcorder(NativeMeshBuilder b)
        {
            // Slot 0: Cuerpo negro/grafito, Slot 1: Pantalla LCD/lente, Slot 2: Aros cromo, Slot 3: LED REC rojo
            // Cuerpo principal compacto MiniDV/VHS-C de mano
            b.Box(0, new Vector3(0f, 0.038f, 0f), new Vector3(0.068f, 0.072f, 0.145f));
            // Asa/correa lateral superior derecha
            b.Box(0, new Vector3(0.044f, 0.040f, 0f), new Vector3(0.016f, 0.032f, 0.10f));
            // Empuñadura superior de grabación
            b.Box(0, new Vector3(0f, 0.088f, -0.005f), new Vector3(0.038f, 0.022f, 0.095f));
            // Barril frontal del lente
            b.TaperedCylinder(2, new Vector3(0f, 0.042f, 0.068f), 0.029f, 0.031f, 0.036f, 12, Quaternion.Euler(90f, 0f, 0f));
            b.TaperedCylinder(1, new Vector3(0f, 0.042f, 0.102f), 0.023f, 0.023f, 0.006f, 12, Quaternion.Euler(90f, 0f, 0f));
            // Visor trasero oculares
            b.Box(0, new Vector3(0f, 0.064f, -0.086f), new Vector3(0.032f, 0.028f, 0.034f));
            // Pantalla lateral abatible abierta
            b.Box(0, new Vector3(-0.062f, 0.042f, 0.015f), new Vector3(0.056f, 0.044f, 0.010f));
            b.Box(1, new Vector3(-0.062f, 0.042f, 0.009f), new Vector3(0.048f, 0.036f, 0.004f));
            // Luz roja de grabación y botón lateral cromo
            b.Box(3, new Vector3(0f, 0.074f, 0.070f), new Vector3(0.012f, 0.010f, 0.008f));
            b.Box(2, new Vector3(0.036f, 0.052f, -0.045f), new Vector3(0.008f, 0.016f, 0.016f));
        }

        private static void BuildClayPot(NativeMeshBuilder b)
        {
            // Slot 0: Barro, Slot 1: Manta crema superior
            b.TaperedCylinder(0, new Vector3(0, 0.00f, 0), 0.11f, 0.19f, 0.15f, 12, Quaternion.identity);
            b.TaperedCylinder(0, new Vector3(0, 0.15f, 0), 0.19f, 0.12f, 0.15f, 12, Quaternion.identity);
            b.TaperedCylinder(0, new Vector3(0, 0.30f, 0), 0.12f, 0.145f, 0.05f, 12, Quaternion.identity);
            b.TaperedCylinder(1, new Vector3(0, 0.34f, 0), 0.148f, 0.09f, 0.025f, 10, Quaternion.identity);
        }

        private static void BuildNeighborHouse(NativeMeshBuilder b)
        {
            // Slot 0: Adobe, Slot 1: Madera techo/vigas/puerta, Slot 2: Ventanas oscuras
            b.Box(0, new Vector3(0, 1.85f, 0), new Vector3(8.2f, 3.7f, 6.4f), 2, 1);
            b.Box(1, new Vector3(0, 3.85f, 0), new Vector3(8.8f, 0.30f, 7.0f), 2, 1);
            b.Box(1, new Vector3(0, 2.75f, 3.75f), new Vector3(5.6f, 0.14f, 1.4f));
            b.TaperedCylinder(1, new Vector3(-2.4f, 0, 4.2f), 0.10f, 0.09f, 2.75f, 6, Quaternion.identity);
            b.TaperedCylinder(1, new Vector3(2.4f, 0, 4.2f), 0.10f, 0.09f, 2.75f, 6, Quaternion.identity);
            b.Box(1, new Vector3(-1.4f, 1.1f, 3.22f), new Vector3(1.1f, 2.2f, 0.08f));
            b.Box(2, new Vector3(1.4f, 1.7f, 3.22f), new Vector3(1.6f, 1.1f, 0.08f));
        }

        #endregion

        #region AUTOBÚS ESCOLAR Y GASOLINERA

        private static void BuildSchoolBusIntact(NativeMeshBuilder b)
        {
            // Slot 0: Amarillo, Slot 1: Hule/Negro, Slot 2: Cromo, Slot 3: Faros, Slot 4: Calaveras, Slot 5: Cristales
            // Chasis inferior
            b.Box(1, new Vector3(0, 0.64f, 0.0f), new Vector3(2.46f, 0.14f, 9.50f));
            // Defensa trasera y delantera cromadas
            b.Box(2, new Vector3(0, 0.56f, 4.86f), new Vector3(2.50f, 0.22f, 0.14f));
            b.Box(2, new Vector3(0, 0.56f, -4.78f), new Vector3(2.50f, 0.22f, 0.14f));

            // Faldones laterales y franjas negras
            b.Box(0, new Vector3(-1.21f, 1.06f, -0.55f), new Vector3(0.08f, 0.72f, 8.30f));
            b.Box(0, new Vector3( 1.21f, 1.06f, -0.55f), new Vector3(0.08f, 0.72f, 8.30f));
            b.Box(1, new Vector3(-1.26f, 1.38f, -0.55f), new Vector3(0.03f, 0.08f, 8.20f));
            b.Box(1, new Vector3( 1.26f, 1.38f, -0.55f), new Vector3(0.03f, 0.08f, 8.20f));

            // Pilares entre ventanas (y=1.42..2.22)
            for (int i = 0; i < 8; i++)
            {
                float pz = -4.55f + i * 1.14f;
                b.Box(0, new Vector3(-1.21f, 1.82f, pz), new Vector3(0.08f, 0.80f, 0.14f));
                b.Box(0, new Vector3( 1.21f, 1.82f, pz), new Vector3(0.08f, 0.80f, 0.14f));
            }
            // Cristales laterales entre pilares
            for (int i = 0; i < 7; i++)
            {
                float gz = -3.98f + i * 1.14f;
                b.Box(5, new Vector3(-1.21f, 1.82f, gz), new Vector3(0.03f, 0.72f, 0.96f));
                b.Box(5, new Vector3( 1.21f, 1.82f, gz), new Vector3(0.03f, 0.72f, 0.96f));
            }

            // Cenefa superior y techo redondeado por niveles (sin solapamientos)
            b.Box(0, new Vector3(-1.21f, 2.34f, -0.55f), new Vector3(0.08f, 0.24f, 8.30f));
            b.Box(0, new Vector3( 1.21f, 2.34f, -0.55f), new Vector3(0.08f, 0.24f, 8.30f));
            b.Box(0, new Vector3(0, 2.50f, -0.55f), new Vector3(2.44f, 0.10f, 8.30f));
            b.Box(0, new Vector3(0, 2.58f, -0.55f), new Vector3(2.12f, 0.07f, 8.05f));

            // Parte trasera + puerta de emergencia + calaveras rojas
            b.Box(0, new Vector3(0, 1.56f, -4.68f), new Vector3(2.44f, 1.72f, 0.10f));
            b.Box(1, new Vector3(0, 1.48f, -4.74f), new Vector3(0.88f, 1.46f, 0.03f));
            b.Box(5, new Vector3(0, 1.84f, -4.75f), new Vector3(0.62f, 0.42f, 0.02f));
            b.Box(4, new Vector3(-0.92f, 1.00f, -4.74f), new Vector3(0.24f, 0.12f, 0.03f));
            b.Box(4, new Vector3( 0.92f, 1.00f, -4.74f), new Vector3(0.24f, 0.12f, 0.03f));

            // Trompa delantera, parrilla cromada, faros, parabrisas y espejos
            b.Box(0, new Vector3(0, 1.15f, 4.18f), new Vector3(2.18f, 0.88f, 1.25f));
            b.Box(2, new Vector3(0, 1.12f, 4.82f), new Vector3(1.18f, 0.56f, 0.04f));
            b.TaperedCylinder(3, new Vector3(-0.82f, 1.05f, 4.80f), 0.12f, 0.12f, 0.04f, 10, Quaternion.Euler(90f, 0, 0));
            b.TaperedCylinder(3, new Vector3( 0.82f, 1.05f, 4.80f), 0.12f, 0.12f, 0.04f, 10, Quaternion.Euler(90f, 0, 0));
            b.Box(0, new Vector3(-1.14f, 1.92f, 3.60f), new Vector3(0.14f, 0.72f, 0.14f));
            b.Box(0, new Vector3( 1.14f, 1.92f, 3.60f), new Vector3(0.14f, 0.72f, 0.14f));
            b.Box(0, new Vector3(0, 2.40f, 3.60f), new Vector3(2.42f, 0.30f, 0.20f));
            b.Box(5, new Vector3(0, 1.92f, 3.60f), new Vector3(2.12f, 0.66f, 0.04f));

            // Tablero y volante del conductor
            b.Box(1, new Vector3(-0.55f, 1.32f, 3.55f), new Vector3(0.95f, 0.32f, 0.36f));
            b.TaperedCylinder(1, new Vector3(-0.62f, 1.48f, 3.35f), 0.21f, 0.21f, 0.04f, 12, Quaternion.Euler(65f, 0, 0));

            // Pasamanos cromados interiores en el pasillo
            b.TaperedCylinder(2, new Vector3(-0.28f, 0.72f, 3.0f), 0.022f, 0.022f, 1.65f, 6, Quaternion.identity);
            b.TaperedCylinder(2, new Vector3( 0.28f, 0.72f, 3.0f), 0.022f, 0.022f, 1.65f, 6, Quaternion.identity);
        }

        private static void BuildSchoolBusWrecked(NativeMeshBuilder b)
        {
            // Mismo nivel de detalle pero con impacto frontal, chasis inclinado y vano trasero abierto
            b.Box(1, new Vector3(0, 0.64f, 0.0f), new Vector3(2.46f, 0.14f, 9.40f));
            b.Box(2, new Vector3(0, 0.56f, -4.76f), new Vector3(2.46f, 0.20f, 0.12f));

            b.Box(0, new Vector3(-1.21f, 1.06f, -0.55f), new Vector3(0.08f, 0.72f, 8.20f));
            b.Box(0, new Vector3( 1.21f, 1.06f, -0.55f), new Vector3(0.08f, 0.72f, 8.20f));

            for (int i = 0; i < 8; i++)
            {
                float pz = -4.55f + i * 1.14f;
                b.OrientedBox(0, new Vector3(-1.21f, 1.82f, pz), new Vector3(0.08f, 0.80f, 0.14f), Quaternion.Euler(0, 0, i == 6 ? -8f : 0));
                b.OrientedBox(0, new Vector3( 1.21f, 1.82f, pz), new Vector3(0.08f, 0.80f, 0.14f), Quaternion.Euler(0, 0, i == 7 ? 7f : 0));
            }

            // Algunas ventanillas traseras aún intactas (slot 5) y otras rotas
            for (int i = 0; i < 3; i++)
            {
                float gz = -3.98f + i * 1.14f;
                b.Box(5, new Vector3(-1.21f, 1.82f, gz), new Vector3(0.03f, 0.72f, 0.96f));
                b.Box(5, new Vector3( 1.21f, 1.82f, gz), new Vector3(0.03f, 0.72f, 0.96f));
            }

            // Cenefa y techo abollado (sin superposición)
            b.Box(0, new Vector3(-1.21f, 2.34f, -0.55f), new Vector3(0.08f, 0.24f, 8.20f));
            b.Box(0, new Vector3( 1.21f, 2.34f, -0.55f), new Vector3(0.08f, 0.24f, 8.20f));
            b.Box(0, new Vector3(0, 2.49f, -0.55f), new Vector3(2.44f, 0.10f, 8.20f));
            b.OrientedBox(0, new Vector3(0.04f, 2.58f, 2.1f), new Vector3(2.08f, 0.08f, 3.0f), Quaternion.Euler(-4f, 0, 3.5f));

            // Paneles traseros dejando libre el pasillo central (x = -0.50 .. +0.50)
            b.Box(0, new Vector3(-0.88f, 1.56f, -4.68f), new Vector3(0.72f, 1.72f, 0.10f));
            b.Box(0, new Vector3( 0.88f, 1.56f, -4.68f), new Vector3(0.72f, 1.72f, 0.10f));
            b.Box(0, new Vector3(0, 2.32f, -4.68f), new Vector3(1.06f, 0.20f, 0.10f));
            b.Box(4, new Vector3(-0.92f, 1.00f, -4.74f), new Vector3(0.24f, 0.12f, 0.03f));
            b.Box(4, new Vector3( 0.92f, 1.00f, -4.74f), new Vector3(0.24f, 0.12f, 0.03f));

            // Trompa aplastada tras el choque contra la estatua/poste y faro derecho aún entero (slot 3)
            b.OrientedBox(0, new Vector3(0.08f, 1.12f, 4.02f), new Vector3(2.14f, 0.84f, 1.10f), Quaternion.Euler(11f, -8f, -4f));
            b.OrientedBox(2, new Vector3(0.06f, 0.54f, 4.62f), new Vector3(2.38f, 0.22f, 0.16f), Quaternion.Euler(4f, -11f, -5f));
            b.TaperedCylinder(3, new Vector3(0.78f, 0.98f, 4.56f), 0.12f, 0.12f, 0.04f, 10, Quaternion.Euler(96f, -8f, 0));
            b.Box(1, new Vector3(-0.55f, 1.32f, 3.50f), new Vector3(0.95f, 0.30f, 0.34f));
        }

        private static void BuildBusSeat(NativeMeshBuilder b)
        {
            // Slot 0: Vinil verde acolchado, Slot 1: Tubos cromo
            b.Box(0, new Vector3(0, 0.35f, 0), new Vector3(0.84f, 0.13f, 0.48f));
            b.OrientedBox(0, new Vector3(0, 0.72f, -0.20f), new Vector3(0.84f, 0.62f, 0.12f), Quaternion.Euler(-8f, 0, 0));
            b.Box(1, new Vector3(0, 1.04f, -0.25f), new Vector3(0.82f, 0.035f, 0.035f));
            b.TaperedCylinder(1, new Vector3(-0.34f, 0, 0), 0.035f, 0.035f, 0.29f, 6, Quaternion.identity);
            b.TaperedCylinder(1, new Vector3( 0.34f, 0, 0), 0.035f, 0.035f, 0.29f, 6, Quaternion.identity);
        }

        private static void BuildBusWheel(NativeMeshBuilder b)
        {
            // Slot 0: Caucho neumático, Slot 1: Rin cromado
            b.TaperedCylinder(0, new Vector3(-0.14f, 0, 0), 0.46f, 0.46f, 0.28f, 14, Quaternion.Euler(0, 0, -90f));
            b.TaperedCylinder(1, new Vector3(-0.155f, 0, 0), 0.25f, 0.25f, 0.31f, 10, Quaternion.Euler(0, 0, -90f));
        }

        private static void BuildGlassShard(NativeMeshBuilder b)
        {
            b.OrientedBox(0, Vector3.zero, new Vector3(0.18f, 0.01f, 0.14f), Quaternion.Euler(2f, 25f, 0));
            b.OrientedBox(0, new Vector3(0.08f, 0.005f, 0.05f), new Vector3(0.11f, 0.01f, 0.07f), Quaternion.Euler(0, -35f, 4f));
        }

        private static void BuildGasStation(NativeMeshBuilder b)
        {
            // Slot 0: Estuco/rojo gasolinera, Slot 1: Metal oscuro, Slot 2: Cromo, Slot 3: Fluorescente
            b.Box(0, new Vector3(0, 0.06f, 0.6f), new Vector3(14.5f, 0.12f, 11.5f));
            b.Box(0, new Vector3(0, 1.75f, -2.6f), new Vector3(7.0f, 3.3f, 3.4f));
            b.Box(1, new Vector3(0, 3.54f, -2.5f), new Vector3(7.4f, 0.28f, 3.8f));
            b.Box(3, new Vector3(0, 1.65f, -0.88f), new Vector3(2.2f, 1.1f, 0.08f));
            b.Box(2, new Vector3(0, 1.08f, -0.74f), new Vector3(2.4f, 0.10f, 0.30f));

            // Techumbre + fascia + tubos fluorescentes abajo
            b.Box(0, new Vector3(0, 4.35f, 1.6f), new Vector3(10.2f, 0.50f, 5.4f));
            b.Box(1, new Vector3(0, 4.68f, 1.6f), new Vector3(10.5f, 0.16f, 5.7f));
            b.Box(3, new Vector3(-1.4f, 4.08f, 1.6f), new Vector3(1.8f, 0.05f, 0.22f));
            b.Box(3, new Vector3( 1.4f, 4.08f, 1.6f), new Vector3(1.8f, 0.05f, 0.22f));

            // Pedestales + columnas de acero (rangos separados sin z-fighting)
            b.Box(2, new Vector3(-3.6f, 0.47f, 1.6f), new Vector3(0.65f, 0.70f, 0.65f));
            b.Box(2, new Vector3( 3.6f, 0.47f, 1.6f), new Vector3(0.65f, 0.70f, 0.65f));
            b.TaperedCylinder(1, new Vector3(-3.6f, 0.82f, 1.6f), 0.20f, 0.18f, 3.28f, 10, Quaternion.identity);
            b.TaperedCylinder(1, new Vector3( 3.6f, 0.82f, 1.6f), 0.20f, 0.18f, 3.28f, 10, Quaternion.identity);

            b.Box(2, new Vector3(0, 0.21f, 1.6f), new Vector3(5.0f, 0.18f, 1.35f));

            // Letrero de carretera iluminado
            b.TaperedCylinder(1, new Vector3(-6.2f, 0.12f, 3.6f), 0.13f, 0.10f, 5.1f, 8, Quaternion.identity);
            b.Box(1, new Vector3(-6.2f, 4.7f, 3.6f), new Vector3(2.86f, 1.36f, 0.22f));
            b.Box(3, new Vector3(-6.2f, 4.7f, 3.6f), new Vector3(2.60f, 1.10f, 0.25f));
        }

        private static void BuildFuelPump(NativeMeshBuilder b)
        {
            // Slot 0: Pintura, Slot 1: Goma/Manguera, Slot 2: Cromo, Slot 3: Medidor oscuro
            b.Box(1, new Vector3(0, 0.08f, 0), new Vector3(0.76f, 0.16f, 0.56f));
            b.Box(0, new Vector3(0, 0.82f, 0), new Vector3(0.62f, 1.32f, 0.44f));
            b.Box(2, new Vector3(0, 1.54f, 0), new Vector3(0.68f, 0.18f, 0.50f));
            b.Box(3, new Vector3(0, 1.12f, 0.23f), new Vector3(0.46f, 0.34f, 0.03f));
            b.LimbSegment(1, new Vector3(0.32f, 1.20f, 0f), new Vector3(0.46f, 0.75f, 0.06f), 0.024f, 0.024f, 6);
            b.LimbSegment(1, new Vector3(0.46f, 0.75f, 0.06f), new Vector3(0.34f, 0.92f, 0.10f), 0.024f, 0.024f, 6);
        }

        #endregion

        #region ESTATUA MONUMENTAL DEL DANZANTE YAQUI

        private static void BuildDanzanteYaquiStatue(NativeMeshBuilder b)
        {
            // Slot 0: Piedra/bronce oscuro, Slot 1: Hueso máscara de venado y astas, Slot 2: Cinta roja, Slot 3: Tenábaris/coyoles hueso claro
            b.Box(0, new Vector3(0, 0.20f, 0), new Vector3(2.60f, 0.40f, 2.60f));
            b.Box(0, new Vector3(0, 0.72f, 0), new Vector3(2.05f, 0.65f, 2.05f));
            b.Box(0, new Vector3(0, 1.12f, 0), new Vector3(2.25f, 0.16f, 2.25f));

            float baseY = 1.20f;

            // Piernas con rodillas esféricas
            b.Box(0, new Vector3(-0.28f, baseY + 0.05f, 0.18f), new Vector3(0.16f, 0.10f, 0.30f));
            b.LimbSegment(0, new Vector3(-0.28f, baseY + 0.10f, 0.14f), new Vector3(-0.26f, baseY + 0.62f, 0.24f), 0.085f, 0.105f, 10);
            b.Ellipsoid(0, new Vector3(-0.26f, baseY + 0.62f, 0.24f), new Vector3(0.11f, 0.11f, 0.11f), 4, 8);
            b.LimbSegment(0, new Vector3(-0.26f, baseY + 0.62f, 0.24f), new Vector3(-0.22f, baseY + 1.10f, 0.02f), 0.105f, 0.125f, 10);

            b.Box(0, new Vector3(0.28f, baseY + 0.05f, -0.14f), new Vector3(0.16f, 0.10f, 0.30f));
            b.LimbSegment(0, new Vector3(0.28f, baseY + 0.10f, -0.18f), new Vector3(0.26f, baseY + 0.62f, -0.04f), 0.085f, 0.105f, 10);
            b.Ellipsoid(0, new Vector3(0.26f, baseY + 0.62f, -0.04f), new Vector3(0.11f, 0.11f, 0.11f), 4, 8);
            b.LimbSegment(0, new Vector3(0.26f, baseY + 0.62f, -0.04f), new Vector3(0.22f, baseY + 1.10f, 0.02f), 0.105f, 0.125f, 10);

            // Tenábaris esculpidos
            for (int r = 0; r < 5; r++)
            {
                float ry = baseY + 0.16f + r * 0.08f;
                b.TaperedCylinder(3, new Vector3(-0.27f, ry, 0.17f), 0.115f, 0.115f, 0.055f, 10, Quaternion.Euler(10f, 0f, 0f));
                b.TaperedCylinder(3, new Vector3( 0.27f, ry, -0.12f), 0.115f, 0.115f, 0.055f, 10, Quaternion.Euler(14f, 0f, 0f));
            }

            // Rebozo, faja roja y coyoles
            b.TaperedCylinder(0, new Vector3(0, baseY + 0.88f, 0.02f), 0.36f, 0.27f, 0.34f, 12, Quaternion.identity);
            b.TaperedCylinder(2, new Vector3(0, baseY + 1.20f, 0.02f), 0.29f, 0.28f, 0.10f, 12, Quaternion.identity);
            for (int c = 0; c < 10; c++)
            {
                float ca = c / 10f * Mathf.PI * 2f;
                b.TaperedCylinder(3, new Vector3(Mathf.Sin(ca) * 0.29f, baseY + 1.14f, 0.02f + Mathf.Cos(ca) * 0.29f), 0.025f, 0.012f, 0.08f, 6, Quaternion.identity);
            }

            // Torso y hombros redondeados
            b.LimbSegment(0, new Vector3(0, baseY + 1.26f, 0.02f), new Vector3(0, baseY + 1.98f, 0.10f), 0.24f, 0.28f, 12);
            b.Ellipsoid(0, new Vector3(0, baseY + 1.90f, 0.10f), new Vector3(0.36f, 0.14f, 0.18f), 5, 10);

            // Brazos y sonajas/ayales
            b.Ellipsoid(0, new Vector3(-0.34f, baseY + 1.90f, 0.10f), new Vector3(0.10f, 0.10f, 0.10f), 4, 8);
            b.LimbSegment(0, new Vector3(-0.34f, baseY + 1.90f, 0.10f), new Vector3(-0.48f, baseY + 1.56f, 0.28f), 0.08f, 0.07f, 8);
            b.Ellipsoid(0, new Vector3(-0.48f, baseY + 1.56f, 0.28f), new Vector3(0.08f, 0.08f, 0.08f), 4, 8);
            b.LimbSegment(0, new Vector3(-0.48f, baseY + 1.56f, 0.28f), new Vector3(-0.36f, baseY + 1.68f, 0.56f), 0.07f, 0.055f, 8);

            b.Ellipsoid(0, new Vector3(0.34f, baseY + 1.90f, 0.10f), new Vector3(0.10f, 0.10f, 0.10f), 4, 8);
            b.LimbSegment(0, new Vector3(0.34f, baseY + 1.90f, 0.10f), new Vector3(0.48f, baseY + 1.56f, 0.28f), 0.08f, 0.07f, 8);
            b.Ellipsoid(0, new Vector3(0.48f, baseY + 1.56f, 0.28f), new Vector3(0.08f, 0.08f, 0.08f), 4, 8);
            b.LimbSegment(0, new Vector3(0.48f, baseY + 1.56f, 0.28f), new Vector3(0.36f, baseY + 1.68f, 0.56f), 0.07f, 0.055f, 8);

            b.Ellipsoid(3, new Vector3(-0.36f, baseY + 1.72f, 0.64f), new Vector3(0.085f, 0.085f, 0.105f), 4, 8);
            b.Ellipsoid(3, new Vector3( 0.36f, baseY + 1.72f, 0.64f), new Vector3(0.085f, 0.085f, 0.105f), 4, 8);

            // Cuello, cabeza y pañoleta roja
            b.LimbSegment(0, new Vector3(0, baseY + 1.98f, 0.10f), new Vector3(0, baseY + 2.16f, 0.13f), 0.09f, 0.08f, 8);
            b.Ellipsoid(0, new Vector3(0, baseY + 2.26f, 0.14f), new Vector3(0.14f, 0.16f, 0.15f), 5, 10);
            b.TaperedCylinder(2, new Vector3(0, baseY + 2.26f, 0.14f), 0.155f, 0.155f, 0.11f, 10, Quaternion.identity);

            // Cráneo de venado y astas en hueso claro
            b.Ellipsoid(1, new Vector3(0, baseY + 2.48f, 0.20f), new Vector3(0.12f, 0.11f, 0.17f), 5, 10);
            b.OrientedBox(1, new Vector3(0, baseY + 2.44f, 0.42f), new Vector3(0.12f, 0.10f, 0.22f), Quaternion.Euler(14f, 0f, 0f));
            b.OrientedBox(1, new Vector3(-0.15f, baseY + 2.58f, 0.12f), new Vector3(0.05f, 0.18f, 0.08f), Quaternion.Euler(-15f, 0f, 32f));
            b.OrientedBox(1, new Vector3( 0.15f, baseY + 2.58f, 0.12f), new Vector3(0.05f, 0.18f, 0.08f), Quaternion.Euler(-15f, 0f, -32f));

            b.LimbSegment(1, new Vector3(-0.08f, baseY + 2.58f, 0.14f), new Vector3(-0.24f, baseY + 2.86f, 0.10f), 0.032f, 0.022f, 7);
            b.LimbSegment(1, new Vector3(-0.24f, baseY + 2.86f, 0.10f), new Vector3(-0.34f, baseY + 3.16f, 0.22f), 0.022f, 0.012f, 6);
            b.LimbSegment(1, new Vector3(-0.20f, baseY + 2.78f, 0.12f), new Vector3(-0.14f, baseY + 3.04f, 0.28f), 0.018f, 0.010f, 6);
            b.LimbSegment(1, new Vector3(-0.27f, baseY + 2.96f, 0.15f), new Vector3(-0.42f, baseY + 3.08f, 0.06f), 0.016f, 0.008f, 6);

            b.LimbSegment(1, new Vector3(0.08f, baseY + 2.58f, 0.14f), new Vector3(0.24f, baseY + 2.86f, 0.10f), 0.032f, 0.022f, 7);
            b.LimbSegment(1, new Vector3(0.24f, baseY + 2.86f, 0.10f), new Vector3(0.34f, baseY + 3.16f, 0.22f), 0.022f, 0.012f, 6);
            b.LimbSegment(1, new Vector3(0.20f, baseY + 2.78f, 0.12f), new Vector3(0.14f, baseY + 3.04f, 0.28f), 0.018f, 0.010f, 6);
            b.LimbSegment(1, new Vector3(0.27f, baseY + 2.96f, 0.15f), new Vector3(0.42f, baseY + 3.08f, 0.06f), 0.016f, 0.008f, 6);
        }

        private static void BuildDanzanteYaquiEyes(NativeMeshBuilder b)
        {
            float baseY = 1.20f;
            b.Ellipsoid(0, new Vector3(-0.055f, baseY + 2.24f, 0.282f), new Vector3(0.018f, 0.011f, 0.014f), 4, 6);
            b.Ellipsoid(0, new Vector3( 0.055f, baseY + 2.24f, 0.282f), new Vector3(0.018f, 0.011f, 0.014f), 4, 6);
        }

        #endregion

        #region PIEZAS ANATÓMICAS PARA PERSONAJES ARTICULADOS

        private static void BuildPartTorsoChild(NativeMeshBuilder b)
        {
            // Slot 0: Suéter/playera, Slot 1: Cuello camisa crema
            b.LimbSegment(0, new Vector3(0, 0f, 0), new Vector3(0, 0.40f, 0), 0.125f, 0.148f, 10);
            b.Ellipsoid(0, new Vector3(0, 0.35f, 0), new Vector3(0.185f, 0.065f, 0.095f), 4, 8);
            b.TaperedCylinder(1, new Vector3(0, 0.39f, 0), 0.072f, 0.064f, 0.045f, 8, Quaternion.identity);
        }

        private static void BuildPartTorsoMama(NativeMeshBuilder b)
        {
            // Slot 0: Vestido/blusa, Slot 1: Delantal crema
            b.LimbSegment(0, new Vector3(0, 0f, 0), new Vector3(0, 0.44f, 0), 0.135f, 0.165f, 10);
            b.Ellipsoid(0, new Vector3(0, 0.39f, 0), new Vector3(0.205f, 0.072f, 0.11f), 4, 8);
            b.Box(1, new Vector3(0, 0.16f, 0.12f), new Vector3(0.20f, 0.30f, 0.03f));
        }

        private static void BuildPartHeadBase(NativeMeshBuilder b)
        {
            // Pivot en la base del cuello (0,0,0) -> cabeza centrada en y=0.17
            // Slot 0: Piel cálida, Slot 1: Cabello, Slot 2: Ojos oscuros
            b.TaperedCylinder(0, new Vector3(0, 0f, 0), 0.048f, 0.044f, 0.09f, 8, Quaternion.identity);
            b.Ellipsoid(0, new Vector3(0, 0.17f, 0), new Vector3(0.105f, 0.122f, 0.112f), 6, 10);
            // Nariz sutil y orejas para silueta humana clara
            b.Box(0, new Vector3(0, 0.165f, 0.110f), new Vector3(0.026f, 0.036f, 0.025f));
            b.Ellipsoid(0, new Vector3(-0.105f, 0.17f, 0), new Vector3(0.018f, 0.030f, 0.022f), 3, 6);
            b.Ellipsoid(0, new Vector3( 0.105f, 0.17f, 0), new Vector3(0.018f, 0.030f, 0.022f), 3, 6);

            // Casquete de cabello en nuca y coronilla
            b.Ellipsoid(1, new Vector3(0, 0.205f, -0.022f), new Vector3(0.112f, 0.102f, 0.114f), 5, 10);
            // Ojos expresivos al frente (+Z)
            b.Ellipsoid(2, new Vector3(-0.042f, 0.185f, 0.100f), new Vector3(0.015f, 0.013f, 0.012f), 3, 6);
            b.Ellipsoid(2, new Vector3( 0.042f, 0.185f, 0.100f), new Vector3(0.015f, 0.013f, 0.012f), 3, 6);
        }

        private static void BuildPartBraids(NativeMeshBuilder b)
        {
            // Slot 0: Cabello trenzas, Slot 1: Ligas
            b.LimbSegment(0, new Vector3(-0.10f, 0.18f, -0.05f), new Vector3(-0.135f, -0.05f, -0.07f), 0.034f, 0.020f, 6);
            b.LimbSegment(0, new Vector3( 0.10f, 0.18f, -0.05f), new Vector3( 0.135f, -0.05f, -0.07f), 0.034f, 0.020f, 6);
            b.Ellipsoid(1, new Vector3(-0.130f, -0.02f, -0.068f), new Vector3(0.026f, 0.018f, 0.026f), 3, 6);
            b.Ellipsoid(1, new Vector3( 0.130f, -0.02f, -0.068f), new Vector3(0.026f, 0.018f, 0.026f), 3, 6);
        }

        private static void BuildPartCap(NativeMeshBuilder b)
        {
            b.TaperedCylinder(0, new Vector3(0, 0.24f, 0), 0.116f, 0.095f, 0.078f, 10, Quaternion.identity);
            b.Box(0, new Vector3(0, 0.24f, 0.12f), new Vector3(0.18f, 0.022f, 0.12f));
        }

        private static void BuildPartGlasses(NativeMeshBuilder b)
        {
            b.Box(0, new Vector3(-0.044f, 0.185f, 0.115f), new Vector3(0.055f, 0.040f, 0.016f));
            b.Box(0, new Vector3( 0.044f, 0.185f, 0.115f), new Vector3(0.055f, 0.040f, 0.016f));
            b.Box(0, new Vector3(0f, 0.188f, 0.115f), new Vector3(0.034f, 0.012f, 0.014f));
        }

        private static void BuildPartBackpackWear(NativeMeshBuilder b)
        {
            b.Box(0, new Vector3(0, 0.21f, -0.15f), new Vector3(0.22f, 0.27f, 0.11f));
            b.Box(1, new Vector3(0, 0.27f, -0.208f), new Vector3(0.16f, 0.025f, 0.015f));
        }

        private static void BuildPartArmUpper(NativeMeshBuilder b)
        {
            // Pivot en hombro (0,0,0) colgando hacia -Y hasta y=-0.21
            b.Ellipsoid(0, Vector3.zero, new Vector3(0.054f, 0.054f, 0.054f), 4, 6);
            b.LimbSegment(0, Vector3.zero, new Vector3(0, -0.21f, 0), 0.050f, 0.042f, 7);
        }

        private static void BuildPartForearmHand(NativeMeshBuilder b)
        {
            // Pivot en codo (0,0,0) colgando hacia -Y hasta y=-0.22; Slot 0: manga/piel, Slot 1: mano piel
            b.Ellipsoid(0, Vector3.zero, new Vector3(0.043f, 0.043f, 0.043f), 4, 6);
            b.LimbSegment(0, Vector3.zero, new Vector3(0, -0.17f, 0), 0.041f, 0.034f, 7);
            b.Ellipsoid(1, new Vector3(0, -0.20f, 0.01f), new Vector3(0.034f, 0.045f, 0.028f), 4, 6);
        }

        private static void BuildPartThigh(NativeMeshBuilder b)
        {
            // Pivot en cadera (0,0,0) bajando hasta rodilla y=-0.26
            b.Ellipsoid(0, Vector3.zero, new Vector3(0.070f, 0.070f, 0.070f), 4, 6);
            b.LimbSegment(0, Vector3.zero, new Vector3(0, -0.26f, 0), 0.068f, 0.056f, 8);
        }

        private static void BuildPartShin(NativeMeshBuilder b)
        {
            // Pivot en rodilla (0,0,0) bajando hasta tobillo y=-0.26
            b.Ellipsoid(0, Vector3.zero, new Vector3(0.056f, 0.056f, 0.056f), 4, 6);
            b.LimbSegment(0, Vector3.zero, new Vector3(0, -0.26f, 0), 0.055f, 0.044f, 8);
        }

        private static void BuildPartShoe(NativeMeshBuilder b)
        {
            // Slot 0: Zapato oscuro, Slot 1: Suela crema
            b.Box(0, new Vector3(0, -0.025f, 0.035f), new Vector3(0.095f, 0.060f, 0.165f));
            b.Box(1, new Vector3(0, -0.058f, 0.035f), new Vector3(0.100f, 0.018f, 0.172f));
        }

        #endregion

        #region FLORA, POSTES Y CIERRE DE HORIZONTE

        private static void BuildSahuaro(NativeMeshBuilder b)
        {
            b.TaperedCylinder(0, Vector3.zero, 0.24f, 0.21f, 4.3f, 9, Quaternion.identity);
            b.Ellipsoid(0, new Vector3(0, 4.3f, 0), new Vector3(0.21f, 0.20f, 0.21f), 4, 9);

            b.LimbSegment(0, new Vector3(-0.18f, 2.0f, 0), new Vector3(-0.78f, 2.15f, 0), 0.15f, 0.14f, 8);
            b.Ellipsoid(0, new Vector3(-0.78f, 2.15f, 0), new Vector3(0.14f, 0.14f, 0.14f), 4, 8);
            b.LimbSegment(0, new Vector3(-0.78f, 2.15f, 0), new Vector3(-0.80f, 3.65f, 0), 0.14f, 0.11f, 8);
            b.Ellipsoid(0, new Vector3(-0.80f, 3.65f, 0), new Vector3(0.11f, 0.11f, 0.11f), 4, 8);

            b.LimbSegment(0, new Vector3(0.18f, 2.5f, 0), new Vector3(0.72f, 2.65f, 0), 0.14f, 0.13f, 8);
            b.Ellipsoid(0, new Vector3(0.72f, 2.65f, 0), new Vector3(0.13f, 0.13f, 0.13f), 4, 8);
            b.LimbSegment(0, new Vector3(0.72f, 2.65f, 0), new Vector3(0.74f, 3.90f, 0), 0.13f, 0.10f, 8);
            b.Ellipsoid(0, new Vector3(0.74f, 3.90f, 0), new Vector3(0.10f, 0.10f, 0.10f), 4, 8);
        }

        private static void BuildMezquiteTree(NativeMeshBuilder b)
        {
            // Slot 0: Tronco/ramas madera, Slot 1: Follaje verde
            b.TaperedCylinder(0, Vector3.zero, 0.22f, 0.14f, 1.6f, 7, Quaternion.identity);
            b.LimbSegment(0, new Vector3(0, 1.4f, 0), new Vector3(-0.9f, 2.6f, 0.4f), 0.12f, 0.06f, 6);
            b.LimbSegment(0, new Vector3(0, 1.4f, 0), new Vector3( 0.8f, 2.7f, -0.3f), 0.12f, 0.06f, 6);
            b.LimbSegment(0, new Vector3(0, 1.5f, 0), new Vector3( 0.1f, 2.8f, 0.7f), 0.10f, 0.05f, 6);
            b.Ellipsoid(1, new Vector3(-0.9f, 2.8f, 0.4f), new Vector3(1.1f, 0.55f, 1.0f), 4, 8);
            b.Ellipsoid(1, new Vector3( 0.8f, 2.9f, -0.3f), new Vector3(1.0f, 0.50f, 1.0f), 4, 8);
            b.Ellipsoid(1, new Vector3( 0.1f, 3.1f, 0.5f), new Vector3(1.2f, 0.50f, 1.1f), 4, 8);
        }

        private static void BuildDesertBush(NativeMeshBuilder b)
        {
            // Arbusto desértico multi-brote para agrupar alrededor de sahuaros y rocas
            b.Ellipsoid(0, new Vector3(0f, 0.28f, 0f), new Vector3(0.55f, 0.34f, 0.50f), 4, 7);
            b.Ellipsoid(0, new Vector3(-0.34f, 0.20f, 0.22f), new Vector3(0.36f, 0.24f, 0.34f), 3, 6);
            b.Ellipsoid(0, new Vector3( 0.32f, 0.22f, -0.20f), new Vector3(0.38f, 0.26f, 0.35f), 3, 6);
        }

        private static void BuildFuelDrum(NativeMeshBuilder b)
        {
            // Slot 0: Tambor metálico pintado, Slot 1: Aros refuerzo acero
            b.TaperedCylinder(0, Vector3.zero, 0.29f, 0.29f, 0.88f, 12, Quaternion.identity);
            b.TaperedCylinder(1, new Vector3(0, 0.26f, 0), 0.305f, 0.305f, 0.04f, 12, Quaternion.identity);
            b.TaperedCylinder(1, new Vector3(0, 0.58f, 0), 0.305f, 0.305f, 0.04f, 12, Quaternion.identity);
            b.TaperedCylinder(1, new Vector3(0, 0.85f, 0), 0.305f, 0.305f, 0.03f, 12, Quaternion.identity);
        }

        private static void BuildDesertRock(NativeMeshBuilder b)
        {
            b.Ellipsoid(0, new Vector3(0, 0.35f, 0), new Vector3(0.85f, 0.48f, 0.65f), 4, 7);
            b.Ellipsoid(0, new Vector3(0.45f, 0.22f, 0.32f), new Vector3(0.55f, 0.34f, 0.48f), 3, 6);
        }

        private static void BuildUtilityPole(NativeMeshBuilder b)
        {
            // Slot 0: Madera, Slot 1: Aisladores cromo
            b.TaperedCylinder(0, Vector3.zero, 0.14f, 0.09f, 7.2f, 7, Quaternion.identity);
            b.Box(0, new Vector3(0, 6.7f, 0), new Vector3(2.2f, 0.14f, 0.14f));
            b.TaperedCylinder(1, new Vector3(-0.85f, 6.77f, 0), 0.04f, 0.03f, 0.14f, 6, Quaternion.identity);
            b.TaperedCylinder(1, new Vector3( 0.85f, 6.77f, 0), 0.04f, 0.03f, 0.14f, 6, Quaternion.identity);
        }

        private static void BuildFenceSegment(NativeMeshBuilder b)
        {
            b.TaperedCylinder(0, new Vector3(-2.0f, 0, 0), 0.06f, 0.05f, 1.25f, 6, Quaternion.identity);
            b.TaperedCylinder(0, new Vector3( 2.0f, 0, 0), 0.06f, 0.05f, 1.25f, 6, Quaternion.identity);
            b.Box(0, new Vector3(0, 0.95f, 0), new Vector3(4.0f, 0.04f, 0.03f));
            b.Box(0, new Vector3(0, 0.55f, 0), new Vector3(4.0f, 0.04f, 0.03f));
        }

        private static void BuildMesaHill(NativeMeshBuilder b)
        {
            b.TaperedCylinder(0, Vector3.zero, 28f, 12f, 16f, 9, Quaternion.identity, 3, 2);
            b.TaperedCylinder(0, new Vector3(8f, 0, 5f), 18f, 7f, 11f, 7, Quaternion.identity, 2, 2);
        }

        private static void BuildMountainRidge(NativeMeshBuilder b)
        {
            b.TaperedCylinder(0, new Vector3(-45f, 0, 0), 42f, 10f, 34f, 8, Quaternion.identity, 3, 2);
            b.TaperedCylinder(0, new Vector3(0f, 0, -5f), 50f, 14f, 44f, 9, Quaternion.identity, 3, 2);
            b.TaperedCylinder(0, new Vector3(48f, 0, 4f), 40f, 11f, 30f, 8, Quaternion.identity, 3, 2);
        }

        #endregion
    }
}
#endif
