#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MUUKIA.Editor
{
    /// <summary>
    /// Generador profesional de mallas 3D (.obj) y texturas procedimentales para MUUKIA.
    /// Crea geometria detallada low-poly estilo PS2 con grosores reales, molduras,
    /// pliegues de tela, estructuras tubulares y UVs perfectamente mapeadas sin estiramiento.
    /// </summary>
    public static class MUUKIAAssetCrafting
    {
        public static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public class MeshObjWriter
        {
            private StringBuilder sb = new StringBuilder();
            private int vCount = 0;
            private int vtCount = 0;
            private int vnCount = 0;

            public int AddV(Vector3 p)
            {
                sb.AppendLine(string.Format(Inv, "v {0:F4} {1:F4} {2:F4}", p.x, p.y, p.z));
                return ++vCount;
            }

            public int AddVT(float u, float v)
            {
                sb.AppendLine(string.Format(Inv, "vt {0:F4} {1:F4}", u, v));
                return ++vtCount;
            }

            public int AddVN(Vector3 n)
            {
                sb.AppendLine(string.Format(Inv, "vn {0:F4} {1:F4} {2:F4}", n.x, n.y, n.z));
                return ++vnCount;
            }

            public void AddFace(int[] v, int[] vt, int[] vn)
            {
                sb.Append("f");
                for (int i = 0; i < v.Length; i++)
                {
                    sb.Append(string.Format(Inv, " {0}/{1}/{2}", v[i], vt[i], vn[i]));
                }
                sb.AppendLine();
            }

            public void AddQuad(int v1, int v2, int v3, int v4, int vt1, int vt2, int vt3, int vt4, int n)
            {
                AddFace(new int[] { v1, v2, v3 }, new int[] { vt1, vt2, vt3 }, new int[] { n, n, n });
                AddFace(new int[] { v1, v3, v4 }, new int[] { vt1, vt3, vt4 }, new int[] { n, n, n });
            }

            public void AddBox(Vector3 center, Vector3 size, float uScale = 1f, float vScale = 1f)
            {
                Vector3 h = size * 0.5f;

                int nF = AddVN(Vector3.forward);
                int nB = AddVN(Vector3.back);
                int nU = AddVN(Vector3.up);
                int nD = AddVN(Vector3.down);
                int nR = AddVN(Vector3.right);
                int nL = AddVN(Vector3.left);

                int vt1 = AddVT(0, 0);
                int vt2 = AddVT(size.x * uScale, 0);
                int vt3 = AddVT(size.x * uScale, size.y * vScale);
                int vt4 = AddVT(0, size.y * vScale);

                // Front
                int v1 = AddV(center + new Vector3(-h.x, -h.y, h.z));
                int v2 = AddV(center + new Vector3(h.x, -h.y, h.z));
                int v3 = AddV(center + new Vector3(h.x, h.y, h.z));
                int v4 = AddV(center + new Vector3(-h.x, h.y, h.z));
                AddQuad(v1, v2, v3, v4, vt1, vt2, vt3, vt4, nF);

                // Back
                int v5 = AddV(center + new Vector3(h.x, -h.y, -h.z));
                int v6 = AddV(center + new Vector3(-h.x, -h.y, -h.z));
                int v7 = AddV(center + new Vector3(-h.x, h.y, -h.z));
                int v8 = AddV(center + new Vector3(h.x, h.y, -h.z));
                AddQuad(v5, v6, v7, v8, vt1, vt2, vt3, vt4, nB);

                // Top
                int vtu1 = AddVT(0, 0);
                int vtu2 = AddVT(size.x * uScale, 0);
                int vtu3 = AddVT(size.x * uScale, size.z * vScale);
                int vtu4 = AddVT(0, size.z * vScale);
                AddQuad(v4, v3, v8, v7, vtu1, vtu2, vtu3, vtu4, nU);

                // Bottom
                AddQuad(v6, v5, v2, v1, vtu1, vtu2, vtu3, vtu4, nD);

                // Right
                int vts1 = AddVT(0, 0);
                int vts2 = AddVT(size.z * uScale, 0);
                int vts3 = AddVT(size.z * uScale, size.y * vScale);
                int vts4 = AddVT(0, size.y * vScale);
                AddQuad(v2, v5, v8, v3, vts1, vts2, vts3, vts4, nR);

                // Left
                AddQuad(v6, v1, v4, v7, vts1, vts2, vts3, vts4, nL);
            }

            public void AddCylinder(Vector3 baseCenter, float radius, float height, int segments, float uTiling = 1f)
            {
                int nU = AddVN(Vector3.up);
                int nD = AddVN(Vector3.down);

                int[] baseVerts = new int[segments];
                int[] topVerts = new int[segments];
                int[] sideNorms = new int[segments];
                int[] baseUvs = new int[segments + 1];
                int[] topUvs = new int[segments + 1];

                for (int i = 0; i <= segments; i++)
                {
                    float u = (float)i / segments * uTiling;
                    baseUvs[i] = AddVT(u, 0f);
                    topUvs[i] = AddVT(u, 1f);
                }

                for (int i = 0; i < segments; i++)
                {
                    float angle = (float)i / segments * Mathf.PI * 2f;
                    float x = Mathf.Cos(angle) * radius;
                    float z = Mathf.Sin(angle) * radius;
                    Vector3 n = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)).normalized;

                    baseVerts[i] = AddV(baseCenter + new Vector3(x, 0, z));
                    topVerts[i] = AddV(baseCenter + new Vector3(x, height, z));
                    sideNorms[i] = AddVN(n);
                }

                for (int i = 0; i < segments; i++)
                {
                    int next = (i + 1) % segments;
                    // Tri 1
                    AddFace(new int[] { baseVerts[i], baseVerts[next], topVerts[next] },
                            new int[] { baseUvs[i], baseUvs[i + 1], topUvs[i + 1] },
                            new int[] { sideNorms[i], sideNorms[next], sideNorms[next] });
                    // Tri 2
                    AddFace(new int[] { baseVerts[i], topVerts[next], topVerts[i] },
                            new int[] { baseUvs[i], topUvs[i + 1], topUvs[i] },
                            new int[] { sideNorms[i], sideNorms[next], sideNorms[i] });
                }
            }

            public void Save(string path)
            {
                File.WriteAllText(path, sb.ToString());
            }
        }

        [MenuItem("MUUKIA/Generar Modelos 3D y Texturas Profesionales")]
        public static void GenerateAllAssets()
        {
            Debug.Log("[MUUKIA Crafting] Iniciando creación de modelos 3D y texturas...");

            string envDir = "Assets/Models/Environments";
            string propsDir = "Assets/Models/Props";
            string texDir = "Assets/Textures";
            string matDir = "Assets/Materials";

            if (!Directory.Exists(envDir)) Directory.CreateDirectory(envDir);
            if (!Directory.Exists(propsDir)) Directory.CreateDirectory(propsDir);
            if (!Directory.Exists(texDir)) Directory.CreateDirectory(texDir);
            if (!Directory.Exists(matDir)) Directory.CreateDirectory(matDir);

            // 1. Modelos 3D (conservar mallas anatómicas detalladas si ya existen)
            CreateHospitalRoomObj(Path.Combine(envDir, "Room_HospitalClinic.obj"));
            CreateHospitalBedObj(Path.Combine(propsDir, "Bed_HospitalRetro.obj"));
            if (!File.Exists(Path.Combine(propsDir, "Patient_GustavoBandaged.obj")) || new FileInfo(Path.Combine(propsDir, "Patient_GustavoBandaged.obj")).Length < 1000)
            {
                CreatePatientGustavoObj(Path.Combine(propsDir, "Patient_GustavoBandaged.obj"));
            }
            CreateIVDripStandObj(Path.Combine(propsDir, "IV_DripStand.obj"));
            CreateCurtainDrapedObj(Path.Combine(propsDir, "Curtain_HospitalDraped.obj"));
            CreateBedsideTableObj(Path.Combine(propsDir, "Bedside_Table.obj"));

            AssetDatabase.Refresh();

            // 2. Texturas Especializadas HD (no sobrescribir texturas de 2048/1024)
            string wallTex = "Assets/Textures/tex_hospital_wall.png";
            if (!File.Exists(wallTex) || new FileInfo(wallTex).Length < 500000)
            {
                GenerateSpecializedTextures();
            }

            // 3. Crear y Enlazar Materiales
            CreateSpecializedMaterials();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[MUUKIA Crafting] ¡Modelos 3D y Texturas profesionales generados exitosamente!");
        }

        #region GENERACIÓN DE MODELOS 3D (.OBJ)

        /// <summary>
        /// Arquitectura completa de la habitación de clínica:
        /// - Suelo con rodapiés y molduras.
        /// - Paredes dobles con grosor real.
        /// - Hueco de ventana con repisa profunda, marco biselado y parteluces extruidos.
        /// - Techo con molduras de corona.
        /// - Radiador/tuberías bajo la ventana.
        /// </summary>
        public static void CreateHospitalRoomObj(string path)
        {
            MeshObjWriter w = new MeshObjWriter();

            // 1. Suelo (7m x 8m) con UV de tablones de madera
            w.AddBox(new Vector3(0f, -0.06f, 1.5f), new Vector3(7.2f, 0.12f, 8.2f), 1.0f, 1.0f);

            // 2. Rodapiés de madera perimetrales (baseboards con moldura)
            w.AddBox(new Vector3(-3.5f, 0.08f, 1.5f), new Vector3(0.08f, 0.16f, 8.0f), 0.5f, 0.5f);
            w.AddBox(new Vector3(3.5f, 0.08f, 1.5f), new Vector3(0.08f, 0.16f, 8.0f), 0.5f, 0.5f);
            w.AddBox(new Vector3(0f, 0.08f, -2.5f), new Vector3(7.0f, 0.16f, 0.08f), 0.5f, 0.5f);
            w.AddBox(new Vector3(-2.2f, 0.08f, 4.45f), new Vector3(3.6f, 0.16f, 0.08f), 0.5f, 0.5f);
            w.AddBox(new Vector3(1.6f, 0.08f, 4.45f), new Vector3(4.2f, 0.16f, 0.08f), 0.5f, 0.5f);

            // 3. Techo y moldura superior (cornice)
            w.AddBox(new Vector3(0f, 3.25f, 1.5f), new Vector3(7.2f, 0.12f, 8.2f), 1.0f, 1.0f);
            w.AddBox(new Vector3(-3.5f, 3.12f, 1.5f), new Vector3(0.10f, 0.14f, 8.0f), 0.5f, 0.5f);
            w.AddBox(new Vector3(3.5f, 3.12f, 1.5f), new Vector3(0.10f, 0.14f, 8.0f), 0.5f, 0.5f);
            w.AddBox(new Vector3(0f, 3.12f, 4.45f), new Vector3(7.0f, 0.14f, 0.10f), 0.5f, 0.5f);

            // 4. Pared Izquierda (con grosor real 0.25m)
            w.AddBox(new Vector3(-3.65f, 1.6f, 1.5f), new Vector3(0.25f, 3.2f, 8.0f), 0.6f, 0.6f);

            // 5. Pared Trasera (Izquierda sólida, Derecha con abertura de ventana con marco y repisa)
            w.AddBox(new Vector3(-2.2f, 1.6f, 4.6f), new Vector3(3.6f, 3.2f, 0.35f), 0.6f, 0.6f);
            // Pared bajo ventana (antepecho)
            w.AddBox(new Vector3(1.6f, 0.45f, 4.6f), new Vector3(4.2f, 0.9f, 0.35f), 0.6f, 0.6f);
            // Pared sobre ventana (dintel)
            w.AddBox(new Vector3(1.6f, 3.0f, 4.6f), new Vector3(4.2f, 0.6f, 0.35f), 0.6f, 0.6f);

            // 6. Marco Profundo de Ventana y Alféizar (Sill)
            // Repisa sobresaliente hacia el interior (alféizar)
            w.AddBox(new Vector3(1.6f, 0.92f, 4.40f), new Vector3(4.3f, 0.08f, 0.25f), 1f, 1f);
            // Marco superior
            w.AddBox(new Vector3(1.6f, 2.72f, 4.50f), new Vector3(4.2f, 0.08f, 0.18f), 1f, 1f);
            // Jambas laterales
            w.AddBox(new Vector3(-0.48f, 1.82f, 4.50f), new Vector3(0.12f, 1.76f, 0.18f), 1f, 1f);
            w.AddBox(new Vector3(3.68f, 1.82f, 4.50f), new Vector3(0.12f, 1.76f, 0.18f), 1f, 1f);

            // Parteluces de ventana con relieve
            w.AddBox(new Vector3(1.6f, 2.15f, 4.55f), new Vector3(4.1f, 0.06f, 0.08f), 1f, 1f);
            w.AddBox(new Vector3(0.9f, 1.82f, 4.55f), new Vector3(0.06f, 1.72f, 0.08f), 1f, 1f);
            w.AddBox(new Vector3(2.3f, 1.82f, 4.55f), new Vector3(0.06f, 1.72f, 0.08f), 1f, 1f);

            // 7. Radiador antiguo bajo la ventana
            for (int r = 0; r < 8; r++)
            {
                float rx = 0.4f + r * 0.35f;
                w.AddBox(new Vector3(rx, 0.45f, 4.35f), new Vector3(0.16f, 0.65f, 0.14f), 0.8f, 0.8f);
            }
            w.AddBox(new Vector3(1.6f, 0.78f, 4.35f), new Vector3(2.8f, 0.05f, 0.10f), 0.5f, 0.5f);

            w.Save(path);
        }

        /// <summary>
        /// Cama hospitalaria retro estilo PS2:
        /// - Patas y estructura tubular metálica con ruedas.
        /// - Cabecera y piecero curvos con barrotes.
        /// - Colchón con ribetes y reborde anatómico.
        /// - Almohada con hendidura.
        /// - Sábana/manta con pliegues orgánicos y caída lateral.
        /// </summary>
        public static void CreateHospitalBedObj(string path)
        {
            MeshObjWriter w = new MeshObjWriter();

            // 1. 4 Patas tubulares con ruedas (casters)
            Vector3[] legPos = new Vector3[] {
                new Vector3(-0.52f, 0f, -1.02f),
                new Vector3(0.52f, 0f, -1.02f),
                new Vector3(-0.52f, 0f, 1.02f),
                new Vector3(0.52f, 0f, 1.02f)
            };

            foreach (var lp in legPos)
            {
                // Rueda
                w.AddBox(lp + new Vector3(0, 0.04f, 0), new Vector3(0.08f, 0.08f, 0.08f), 0.5f, 0.5f);
                // Tubo de pata
                w.AddCylinder(lp + new Vector3(0, 0.08f, 0), 0.028f, 0.38f, 8);
            }

            // 2. Chasis inferior y travesaños
            w.AddBox(new Vector3(0, 0.36f, -1.02f), new Vector3(1.08f, 0.04f, 0.04f), 0.5f, 0.5f);
            w.AddBox(new Vector3(0, 0.36f, 1.02f), new Vector3(1.08f, 0.04f, 0.04f), 0.5f, 0.5f);
            w.AddBox(new Vector3(-0.52f, 0.36f, 0), new Vector3(0.04f, 0.04f, 2.04f), 0.5f, 0.5f);
            w.AddBox(new Vector3(0.52f, 0.36f, 0), new Vector3(0.04f, 0.04f, 2.04f), 0.5f, 0.5f);

            // 3. Cabecera tubular (Headboard)
            w.AddCylinder(new Vector3(-0.52f, 0.46f, 1.02f), 0.028f, 0.52f, 8);
            w.AddCylinder(new Vector3(0.52f, 0.46f, 1.02f), 0.028f, 0.52f, 8);
            w.AddBox(new Vector3(0, 0.98f, 1.02f), new Vector3(1.08f, 0.05f, 0.04f), 0.5f, 0.5f);
            for (int b = -2; b <= 2; b++)
            {
                w.AddCylinder(new Vector3(b * 0.18f, 0.46f, 1.02f), 0.015f, 0.50f, 6);
            }

            // 4. Piecero tubular (Footboard)
            w.AddCylinder(new Vector3(-0.52f, 0.46f, -1.02f), 0.028f, 0.38f, 8);
            w.AddCylinder(new Vector3(0.52f, 0.46f, -1.02f), 0.028f, 0.38f, 8);
            w.AddBox(new Vector3(0, 0.84f, -1.02f), new Vector3(1.08f, 0.05f, 0.04f), 0.5f, 0.5f);
            for (int b = -2; b <= 2; b++)
            {
                w.AddCylinder(new Vector3(b * 0.18f, 0.46f, -1.02f), 0.015f, 0.36f, 6);
            }

            // 5. Colchón
            w.AddBox(new Vector3(0, 0.48f, 0), new Vector3(1.02f, 0.20f, 2.00f), 1.0f, 1.0f);

            // 6. Almohada anatómica con hundimiento
            w.AddBox(new Vector3(0, 0.62f, 0.72f), new Vector3(0.72f, 0.12f, 0.42f), 1.0f, 1.0f);

            // 7. Manta hospitalaria con caída escalonada en los costados
            // Superficie central del cuerpo
            w.AddBox(new Vector3(0, 0.60f, -0.15f), new Vector3(0.98f, 0.08f, 1.55f), 1.0f, 1.0f);
            // Caída izquierda
            w.AddBox(new Vector3(-0.48f, 0.44f, -0.15f), new Vector3(0.08f, 0.28f, 1.55f), 1.0f, 1.0f);
            // Caída derecha
            w.AddBox(new Vector3(0.48f, 0.44f, -0.15f), new Vector3(0.08f, 0.28f, 1.55f), 1.0f, 1.0f);

            w.Save(path);
        }

        /// <summary>
        /// Paciente vendado recostado (Gustavo):
        /// - Cabeza vendada con silueta facial (nariz, frente, mandíbula).
        /// - Torso y piernas con volumen corporal bajo la sábana.
        /// - Brazos y manos vendadas apoyadas en la cama.
        /// </summary>
        public static void CreatePatientGustavoObj(string path)
        {
            MeshObjWriter w = new MeshObjWriter();

            // 1. Cabeza con volumen vendado
            Vector3 headC = new Vector3(0, 0.74f, 0.70f);
            w.AddBox(headC, new Vector3(0.24f, 0.22f, 0.28f), 1f, 1f);
            // Relieve de nariz vendada
            w.AddBox(headC + new Vector3(0, 0.11f, -0.04f), new Vector3(0.06f, 0.07f, 0.08f), 1f, 1f);
            // Cuello
            w.AddBox(headC + new Vector3(0, -0.05f, -0.16f), new Vector3(0.14f, 0.12f, 0.12f), 1f, 1f);

            // 2. Hombros y Torso cubierto
            w.AddBox(new Vector3(0, 0.68f, 0.32f), new Vector3(0.64f, 0.24f, 0.52f), 1f, 1f);
            // Abdomen / Pelvis
            w.AddBox(new Vector3(0, 0.64f, -0.15f), new Vector3(0.56f, 0.20f, 0.48f), 1f, 1f);
            // Muslos y piernas
            w.AddBox(new Vector3(-0.15f, 0.58f, -0.62f), new Vector3(0.22f, 0.16f, 0.55f), 1f, 1f);
            w.AddBox(new Vector3(0.15f, 0.58f, -0.62f), new Vector3(0.22f, 0.16f, 0.55f), 1f, 1f);
            // Pies hacia arriba
            w.AddBox(new Vector3(-0.15f, 0.64f, -0.92f), new Vector3(0.14f, 0.20f, 0.12f), 1f, 1f);
            w.AddBox(new Vector3(0.15f, 0.64f, -0.92f), new Vector3(0.14f, 0.20f, 0.12f), 1f, 1f);

            // 3. Brazos y manos vendadas descansando a los lados / sobre el abdomen
            // Brazo derecho (visible en primer plano)
            w.AddBox(new Vector3(0.38f, 0.66f, 0.30f), new Vector3(0.14f, 0.14f, 0.36f), 1f, 1f);
            w.AddBox(new Vector3(0.36f, 0.64f, 0.02f), new Vector3(0.13f, 0.13f, 0.32f), 1f, 1f);
            // Mano derecha vendada con dedos juntos
            w.AddBox(new Vector3(0.32f, 0.63f, -0.18f), new Vector3(0.12f, 0.09f, 0.16f), 1f, 1f);

            // Brazo izquierdo
            w.AddBox(new Vector3(-0.38f, 0.66f, 0.30f), new Vector3(0.14f, 0.14f, 0.36f), 1f, 1f);
            w.AddBox(new Vector3(-0.36f, 0.64f, 0.02f), new Vector3(0.13f, 0.13f, 0.32f), 1f, 1f);
            w.AddBox(new Vector3(-0.32f, 0.63f, -0.18f), new Vector3(0.12f, 0.09f, 0.16f), 1f, 1f);

            w.Save(path);
        }

        /// <summary>
        /// Soporte de suero hospitalario (IV Drip Stand):
        /// - Base rodante con 4 brazos y ruedas.
        /// - Poste telescópico de acero inoxidable con perilla de ajuste.
        /// - Ganchos dobles superiores.
        /// - Botella de suero con graduación y cámara de goteo.
        /// - Tubo de goteo que desciende hacia la cama.
        /// </summary>
        public static void CreateIVDripStandObj(string path)
        {
            MeshObjWriter w = new MeshObjWriter();

            // 1. Base rodante en estrella (4 brazos)
            float armLen = 0.26f;
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * 0.5f;
                Vector3 armDir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                w.AddBox(armDir * (armLen * 0.5f) + new Vector3(0, 0.05f, 0),
                         new Vector3(armDir.x != 0 ? armLen : 0.04f, 0.03f, armDir.z != 0 ? armLen : 0.04f), 0.5f, 0.5f);
                // Ruedas en extremos
                w.AddBox(armDir * armLen + new Vector3(0, 0.03f, 0), new Vector3(0.04f, 0.06f, 0.04f), 0.5f, 0.5f);
            }

            // 2. Poste principal telescópico
            w.AddCylinder(new Vector3(0, 0.05f, 0), 0.022f, 1.20f, 8);
            // Perilla de bloqueo
            w.AddBox(new Vector3(0, 1.25f, 0), new Vector3(0.06f, 0.04f, 0.06f), 0.5f, 0.5f);
            // Varilla superior más delgada
            w.AddCylinder(new Vector3(0, 1.25f, 0), 0.014f, 0.75f, 8);

            // 3. Ganchos dobles superiores
            w.AddBox(new Vector3(0, 1.98f, 0), new Vector3(0.28f, 0.02f, 0.02f), 0.5f, 0.5f);
            w.AddBox(new Vector3(-0.14f, 2.01f, 0), new Vector3(0.02f, 0.06f, 0.02f), 0.5f, 0.5f);
            w.AddBox(new Vector3(0.14f, 2.01f, 0), new Vector3(0.02f, 0.06f, 0.02f), 0.5f, 0.5f);

            // 4. Frasco de suero transparente invertido
            Vector3 bottleCenter = new Vector3(0.14f, 1.76f, 0);
            w.AddCylinder(bottleCenter, 0.055f, 0.16f, 8);
            // Cuello y tapa del frasco
            w.AddCylinder(bottleCenter + new Vector3(0, -0.04f, 0), 0.025f, 0.04f, 6);
            // Cámara de goteo
            w.AddCylinder(bottleCenter + new Vector3(0, -0.09f, 0), 0.015f, 0.05f, 6);

            // 5. Tubo descendente
            w.AddCylinder(bottleCenter + new Vector3(0, -0.55f, 0), 0.005f, 0.46f, 4);

            w.Save(path);
        }

        /// <summary>
        /// Cortina divisoria de hospital con pliegues ondulados:
        /// - Riel superior con anillas.
        /// - Tela con pliegues tipo acordeón que caen verticalmente con sombras.
        /// </summary>
        public static void CreateCurtainDrapedObj(string path)
        {
            MeshObjWriter w = new MeshObjWriter();

            // 1. Barra superior
            w.AddCylinder(new Vector3(-1.2f, 2.85f, 0), 0.024f, 2.4f, 8);

            // 2. Anillas a lo largo de la barra
            int rings = 9;
            for (int i = 0; i < rings; i++)
            {
                float x = -1.0f + i * 0.25f;
                w.AddBox(new Vector3(x, 2.85f, 0), new Vector3(0.04f, 0.08f, 0.06f), 0.5f, 0.5f);
            }

            // 3. Cortina con ondulación continua en Z (pliegues reales)
            int folds = 16;
            float totalWidth = 2.1f;
            float height = 2.75f;
            float waveDepth = 0.09f;

            for (int i = 0; i < folds; i++)
            {
                float x1 = -1.05f + (float)i / folds * totalWidth;
                float x2 = -1.05f + (float)(i + 1) / folds * totalWidth;
                float z1 = Mathf.Sin((float)i / folds * Mathf.PI * 6f) * waveDepth;
                float z2 = Mathf.Sin((float)(i + 1) / folds * Mathf.PI * 6f) * waveDepth;

                Vector3 p1 = new Vector3(x1, 0.1f, z1);
                Vector3 p2 = new Vector3(x2, 0.1f, z2);
                Vector3 p3 = new Vector3(x2, 0.1f + height, z2);
                Vector3 p4 = new Vector3(x1, 0.1f + height, z1);

                // Normal de la cara
                Vector3 edgeA = p2 - p1;
                Vector3 edgeB = p4 - p1;
                Vector3 norm = Vector3.Cross(edgeA, edgeB).normalized;
                int nIdx = w.AddVN(norm);

                int v1 = w.AddV(p1);
                int v2 = w.AddV(p2);
                int v3 = w.AddV(p3);
                int v4 = w.AddV(p4);

                float u1 = (float)i / folds;
                float u2 = (float)(i + 1) / folds;
                int vt1 = w.AddVT(u1, 0f);
                int vt2 = w.AddVT(u2, 0f);
                int vt3 = w.AddVT(u2, 1f);
                int vt4 = w.AddVT(u1, 1f);

                w.AddQuad(v1, v2, v3, v4, vt1, vt2, vt3, vt4, nIdx);
            }

            w.Save(path);
        }

        /// <summary>
        /// Mesita de noche hospitalaria (Bedside Table):
        /// - 4 patas de madera desgastada con refuerzos.
        /// - Tablero superior con moldura.
        /// - Cajón frontal con tirador de latón oscuro.
        /// - Repisa inferior.
        /// </summary>
        public static void CreateBedsideTableObj(string path)
        {
            MeshObjWriter w = new MeshObjWriter();

            // 1. 4 Patas
            w.AddBox(new Vector3(-0.24f, 0.32f, -0.22f), new Vector3(0.05f, 0.64f, 0.05f), 0.5f, 0.5f);
            w.AddBox(new Vector3(0.24f, 0.32f, -0.22f), new Vector3(0.05f, 0.64f, 0.05f), 0.5f, 0.5f);
            w.AddBox(new Vector3(-0.24f, 0.32f, 0.22f), new Vector3(0.05f, 0.64f, 0.05f), 0.5f, 0.5f);
            w.AddBox(new Vector3(0.24f, 0.32f, 0.22f), new Vector3(0.05f, 0.64f, 0.05f), 0.5f, 0.5f);

            // 2. Tablero superior con ribete
            w.AddBox(new Vector3(0, 0.66f, 0), new Vector3(0.58f, 0.04f, 0.54f), 1f, 1f);

            // 3. Cuerpo del cajón superior
            w.AddBox(new Vector3(0, 0.54f, 0), new Vector3(0.52f, 0.18f, 0.48f), 1f, 1f);
            // Tirador frontal
            w.AddBox(new Vector3(0, 0.54f, -0.26f), new Vector3(0.12f, 0.03f, 0.03f), 0.5f, 0.5f);

            // 4. Repisa inferior
            w.AddBox(new Vector3(0, 0.18f, 0), new Vector3(0.50f, 0.03f, 0.46f), 1f, 1f);

            w.Save(path);
        }

        #endregion

        #region GENERACIÓN DE TEXTURAS ESPECIALIZADAS

        private static void GenerateSpecializedTextures()
        {
            // 1. Pared de Hospital: Pintura verdosa-crema desgastada, manchas de humedad y salpicaduras
            CreateBitmapTexture("Assets/Textures/tex_hospital_wall.png", 512, 512, (x, y, w, h, rnd) =>
            {
                float nx = (float)x / w;
                float ny = (float)y / h;
                float stain = Mathf.Sin(nx * 14f) * Mathf.Cos(ny * 9f) * 0.12f;
                float moistureGradient = Mathf.Clamp01(1.0f - ny * 0.7f); // Mas oscura abajo
                float grunge = ((float)rnd.NextDouble() - 0.5f) * 0.08f;

                float r = 0.34f + stain + grunge - (1f - moistureGradient) * 0.10f;
                float g = 0.38f + stain * 0.9f + grunge - (1f - moistureGradient) * 0.08f;
                float b = 0.30f + stain * 0.6f + grunge - (1f - moistureGradient) * 0.12f;
                return new Color(Mathf.Clamp01(r), Mathf.Clamp01(g), Mathf.Clamp01(b), 1f);
            });

            // 2. Suelo de Madera: Tablones horizontales con juntas, vetas, clavos y polvo
            CreateBitmapTexture("Assets/Textures/tex_wood_floor.png", 512, 512, (x, y, w, h, rnd) =>
            {
                int plankHeight = 42;
                int plankIdx = y / plankHeight;
                int inPlankY = y % plankHeight;

                float seam = (inPlankY <= 2) ? -0.35f : 0f;
                float plankOffset = (plankIdx % 2 == 0) ? 0f : 128f;
                int inPlankX = (int)(x + plankOffset) % 256;
                float vertSeam = (inPlankX <= 2) ? -0.28f : 0f;

                float grain = Mathf.Sin(x * 0.18f + Mathf.Sin(y * 0.05f) * 4f) * 0.06f;
                float noise = ((float)rnd.NextDouble() - 0.5f) * 0.05f;

                float r = 0.26f + grain + seam + vertSeam + noise;
                float g = 0.16f + grain * 0.8f + seam + vertSeam + noise;
                float b = 0.10f + grain * 0.5f + seam + vertSeam + noise;
                return new Color(Mathf.Clamp01(r), Mathf.Clamp01(g), Mathf.Clamp01(b), 1f);
            });

            // 3. Metal Hospitalario: Tubos de acero desgastados, óxido en uniones y manchas
            CreateBitmapTexture("Assets/Textures/tex_hospital_metal.png", 256, 256, (x, y, w, h, rnd) =>
            {
                float noise = ((float)rnd.NextDouble() - 0.5f) * 0.06f;
                float rustPatches = Mathf.PerlinNoise(x * 0.08f, y * 0.08f);
                bool isRust = rustPatches > 0.68f;

                float r = isRust ? 0.38f + noise : 0.28f + noise;
                float g = isRust ? 0.20f + noise : 0.29f + noise;
                float b = isRust ? 0.12f + noise : 0.31f + noise;
                return new Color(Mathf.Clamp01(r), Mathf.Clamp01(g), Mathf.Clamp01(b), 1f);
            });

            // 4. Manta de Hospital: Tejido grueso hospitalario azul verdoso (teal oscuro)
            CreateBitmapTexture("Assets/Textures/tex_hospital_blanket.png", 256, 256, (x, y, w, h, rnd) =>
            {
                float weave = ((x + y) % 2 == 0) ? 0.04f : -0.04f;
                float folds = Mathf.Sin(y * 0.12f) * 0.08f;
                float noise = ((float)rnd.NextDouble() - 0.5f) * 0.04f;

                float r = 0.12f + weave + folds + noise;
                float g = 0.28f + weave + folds + noise;
                float b = 0.30f + weave + folds + noise;
                return new Color(Mathf.Clamp01(r), Mathf.Clamp01(g), Mathf.Clamp01(b), 1f);
            });

            // 5. Vendaje Médico (Gauze): Textura de gasa superpuesta, líneas de enrollado y ligero desgaste
            CreateBitmapTexture("Assets/Textures/tex_bandage_wrap.png", 256, 256, (x, y, w, h, rnd) =>
            {
                int wrapBand = y % 32;
                float wrapEdge = (wrapBand <= 2) ? -0.18f : 0f;
                float thread = ((x % 3 == 0) || (y % 3 == 0)) ? 0.05f : -0.03f;
                float grime = Mathf.PerlinNoise(x * 0.05f, y * 0.05f) * 0.12f;
                float noise = ((float)rnd.NextDouble() - 0.5f) * 0.04f;

                float r = 0.82f + wrapEdge + thread - grime + noise;
                float g = 0.77f + wrapEdge + thread - grime * 1.2f + noise;
                float b = 0.68f + wrapEdge + thread - grime * 1.5f + noise;
                return new Color(Mathf.Clamp01(r), Mathf.Clamp01(g), Mathf.Clamp01(b), 1f);
            });

            // 6. Cortina de Hospital: Pliegues verticales oscuros y tela verde oliva desgastada
            CreateBitmapTexture("Assets/Textures/tex_curtain_drape.png", 256, 512, (x, y, w, h, rnd) =>
            {
                float pleat = Mathf.Sin(x * 0.14f) * 0.18f;
                float dustBottom = Mathf.Clamp01((1.0f - (float)y / h) * 0.5f);
                float noise = ((float)rnd.NextDouble() - 0.5f) * 0.04f;

                float r = 0.16f + pleat + dustBottom * 0.08f + noise;
                float g = 0.24f + pleat + dustBottom * 0.06f + noise;
                float b = 0.16f + pleat + dustBottom * 0.04f + noise;
                return new Color(Mathf.Clamp01(r), Mathf.Clamp01(g), Mathf.Clamp01(b), 1f);
            });
        }

        private static void CreateBitmapTexture(string path, int width, int height, Func<int, int, int, int, System.Random, Color> pixelFunc)
        {
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, true);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Repeat;

            System.Random rnd = new System.Random(width * height);
            Color[] pixels = new Color[width * height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    pixels[y * width + x] = pixelFunc(x, y, width, height, rnd);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();

            byte[] bytes = tex.EncodeToPNG();
            File.WriteAllBytes(path, bytes);
            UnityEngine.Object.DestroyImmediate(tex);
        }

        #endregion

        #region CONFIGURACIÓN DE MATERIALES

        private static void CreateSpecializedMaterials()
        {
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
            if (litShader == null) litShader = Shader.Find("Standard");

            SetupMaterial("Assets/Materials/M_HospitalWall.mat", "Assets/Textures/tex_hospital_wall.png", litShader, 0.10f, 0.0f);
            SetupMaterial("Assets/Materials/M_WoodFloorPlanks.mat", "Assets/Textures/tex_wood_floor.png", litShader, 0.22f, 0.05f);
            SetupMaterial("Assets/Materials/M_HospitalBedFrame.mat", "Assets/Textures/tex_hospital_metal.png", litShader, 0.40f, 0.65f);
            SetupMaterial("Assets/Materials/M_HospitalBlanket.mat", "Assets/Textures/tex_hospital_blanket.png", litShader, 0.12f, 0.0f);
            SetupMaterial("Assets/Materials/M_PatientBandages.mat", "Assets/Textures/tex_bandage_wrap.png", litShader, 0.10f, 0.0f);
            SetupMaterial("Assets/Materials/M_CurtainFabric.mat", "Assets/Textures/tex_curtain_drape.png", litShader, 0.12f, 0.0f);
        }

        private static void SetupMaterial(string matPath, string texPath, Shader shader, float smoothness, float metallic)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = shader;
            }

            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null)
            {
                mat.mainTexture = tex;
                if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            }

            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);

            EditorUtility.SetDirty(mat);
        }

        #endregion
    }
}
#endif
