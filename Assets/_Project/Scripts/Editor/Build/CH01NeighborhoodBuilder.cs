#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace MUUKIA.BuildTools
{
    /// <summary>
    /// Construye el entorno barrial real de Hermosillo alrededor de CH01_01_Home:
    /// calles asfaltadas, banquetas con guarnición, bardas vecinas, casas de un piso con tinacos,
    /// naranjos, palmeras, postes con cables aéreos y un sedán vecino estacionado (0 colliders internos).
    /// </summary>
    public static class CH01NeighborhoodBuilder
    {
        public static void BuildNeighborhood(
            MUUKIA_StyleProfile style,
            PrologueMaterialLibrarySO mats,
            MaterialFactory.MaterialLibrary oldMats,
            PrefabFactory_Props.PropsPrefabLibrary props)
        {
            GameObject prev = GameObject.Find("Barrio_Hermosillo_Exterior");
            if (prev != null) Object.DestroyImmediate(prev);

            var root = new GameObject("Barrio_Hermosillo_Exterior").transform;
            Material foliageMat = oldMats != null && oldMats.FoliageDesert != null ? oldMats.FoliageDesert : mats.YaquiStatueStone;
            Material citrusMat = oldMats != null && oldMats.PillAmber != null ? oldMats.PillAmber : mats.PaintedMetalRust;

            // 1. Calles de asfalto (Este y Sur) + banquetas con guarnición
            PrologueArtPassUtil.AddVisualPrim(root, "Street_East_Asphalt", PrimitiveType.Cube,
                new Vector3(26.5f, -0.02f, 4.0f), Vector3.zero, new Vector3(7.4f, 0.04f, 52.0f), mats.AsphaltRoad, true, false);
            PrologueArtPassUtil.AddVisualPrim(root, "Street_South_Asphalt", PrimitiveType.Cube,
                new Vector3(8.0f, -0.02f, -7.8f), Vector3.zero, new Vector3(44.0f, 0.04f, 6.8f), mats.AsphaltRoad, true, false);
            PrologueArtPassUtil.AddVisualPrim(root, "Sidewalk_East_Casa", PrimitiveType.Cube,
                new Vector3(21.4f, 0.04f, 4.0f), Vector3.zero, new Vector3(2.8f, 0.08f, 26.0f), mats.PedestalConcrete, true, false);
            PrologueArtPassUtil.AddVisualPrim(root, "Sidewalk_East_Opposite", PrimitiveType.Cube,
                new Vector3(31.4f, 0.04f, 4.0f), Vector3.zero, new Vector3(2.6f, 0.08f, 46.0f), mats.PedestalConcrete, true, false);
            PrologueArtPassUtil.AddVisualPrim(root, "Sidewalk_South_Casa", PrimitiveType.Cube,
                new Vector3(6.0f, 0.04f, -2.2f), Vector3.zero, new Vector3(28.0f, 0.08f, 4.2f), mats.PedestalConcrete, true, false);

            // 2. Casas vecinas de Hermosillo (un piso, ventanas oscuras, pórtico y tinacos negros en azotea)
            BuildNeighborHouse(root, "NeighborHouse_East1", new Vector3(36.2f, 0f, -1.5f), 180f, mats.BrickAdobePlaster, mats);
            BuildNeighborHouse(root, "NeighborHouse_East2", new Vector3(36.5f, 0f, 10.5f), 180f, mats.BrickAdobePlasterDamaged, mats);
            BuildNeighborHouse(root, "NeighborHouse_South", new Vector3(5.5f, 0f, -16.8f), 0f, mats.BrickAdobePlaster, mats);
            BuildNeighborHouse(root, "NeighborHouse_North", new Vector3(6.5f, 0f, 17.5f), 180f, mats.BrickAdobePlasterDamaged, mats);

            // Bardas vecinas cerrando perspectiva de lotes lindantes
            PrologueArtPassUtil.AddVisualPrim(root, "Barda_NorthLot", PrimitiveType.Cube, new Vector3(5.5f, 0.95f, 12.8f), Vector3.zero, new Vector3(14.5f, 1.90f, 0.18f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Barda_WestLot", PrimitiveType.Cube, new Vector3(-5.8f, 0.95f, 4.3f), Vector3.zero, new Vector3(0.18f, 1.90f, 16.0f), mats.BrickAdobePlasterDamaged, true);
            PrologueArtPassUtil.AddVisualPrim(root, "Barda_EastOpposite", PrimitiveType.Cube, new Vector3(32.5f, 0.95f, 4.2f), Vector3.zero, new Vector3(0.18f, 1.90f, 32.0f), mats.PedestalConcrete, true);

            // 3. Naranjos (fronda densa + frutos naranja) y palmeras sonorenses
            BuildNaranjo(root, "Naranjo_PatioN", new Vector3(13.2f, 0f, 7.6f), 1.05f, mats, foliageMat, citrusMat);
            BuildNaranjo(root, "Naranjo_FrontSW", new Vector3(-2.6f, 0f, -2.5f), 1.15f, mats, foliageMat, citrusMat);
            BuildNaranjo(root, "Naranjo_NorthYard", new Vector3(4.9f, 0f, 11.4f), 0.96f, mats, foliageMat, citrusMat);
            BuildNaranjo(root, "Naranjo_EastOpp", new Vector3(31.2f, 0f, 14.5f), 1.10f, mats, foliageMat, citrusMat);

            BuildPalmTree(root, "Palma_Sidewalk_1", new Vector3(21.2f, 0f, -3.5f), 7.8f, mats, foliageMat);
            BuildPalmTree(root, "Palma_Sidewalk_2", new Vector3(21.2f, 0f, 12.2f), 8.6f, mats, foliageMat);
            BuildPalmTree(root, "Palma_Opposite_1", new Vector3(31.2f, 0f, -6.5f), 9.2f, mats, foliageMat);
            BuildPalmTree(root, "Palma_North_1", new Vector3(9.8f, 0f, 14.8f), 7.4f, mats, foliageMat);

            // 4. Postes eléctricos + cables aéreos tendidos sobre la calle
            Vector3[] polePositions = { new Vector3(21.6f, 0f, -9.0f), new Vector3(21.6f, 0f, 4.5f), new Vector3(21.6f, 0f, 18.0f) };
            for (int i = 0; i < polePositions.Length; i++)
            {
                if (props != null && props.UtilityPole != null)
                    PrologueArtPassUtil.SpawnVisualPrefab(props.UtilityPole, root, "Visual_StreetPole_" + i, polePositions[i], new Vector3(0f, 90f, 0f), Vector3.one, true);
                if (i > 0) AddOverheadWires(root, polePositions[i - 1], polePositions[i], mats.AsphaltRoad);
            }

            // 5. Auto vecino estacionado en la acera de enfrente (usando MESH_Sedan_LOD0 corregido)
            Mesh sedanMesh = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Vehicles/MESH_Sedan_LOD0.asset");
            Mesh wheelMesh = PrologueArtPassUtil.LoadMesh("Assets/_Project/Art/Meshes/Vehicles/MESH_Sedan_Wheel.asset");
            if (sedanMesh != null)
            {
                var car = new GameObject("Visual_Neighbor_ParkedSedan").transform;
                car.SetParent(root, false);
                car.localPosition = new Vector3(24.2f, 0.02f, -1.6f);
                PrologueArtPassUtil.AddVisualMesh(car, "Body", sedanMesh, Vector3.zero, Vector3.zero, Vector3.one, mats.BusVinylSeat, true);
                if (wheelMesh != null)
                {
                    foreach (float wx in new[] { -0.84f, 0.84f })
                    foreach (float wz in new[] { 1.38f, -1.38f })
                        PrologueArtPassUtil.AddVisualMesh(car, $"Wheel_{wx:F1}_{wz:F1}", wheelMesh, new Vector3(wx, 0.32f, wz), Vector3.zero, Vector3.one, mats.AsphaltRoad, true);
                }
            }
        }

        private static void BuildNeighborHouse(Transform parent, string name, Vector3 pos, float yaw, Material wallMat, PrologueMaterialLibrarySO mats)
        {
            var h = new GameObject(name).transform;
            h.SetParent(parent, false);
            h.localPosition = pos;
            h.localEulerAngles = new Vector3(0f, yaw, 0f);
            PrologueArtPassUtil.AddVisualPrim(h, "MainVolume", PrimitiveType.Cube, new Vector3(0f, 1.45f, 0f), Vector3.zero, new Vector3(8.2f, 2.90f, 6.4f), wallMat, true);
            PrologueArtPassUtil.AddVisualPrim(h, "RoofParapet", PrimitiveType.Cube, new Vector3(0f, 2.98f, 0f), Vector3.zero, new Vector3(8.45f, 0.22f, 6.65f), mats.PedestalConcrete, true);
            PrologueArtPassUtil.AddVisualPrim(h, "PorchOverhang", PrimitiveType.Cube, new Vector3(-4.45f, 2.38f, 0f), Vector3.zero, new Vector3(1.15f, 0.14f, 4.2f), mats.PaintedMetalRust, true);
            PrologueArtPassUtil.AddVisualPrim(h, "FrontWin", PrimitiveType.Cube, new Vector3(-4.12f, 1.50f, -1.5f), Vector3.zero, new Vector3(0.08f, 1.05f, 1.35f), mats.GlassDirty, true, false);
            // Tinaco negro en la azotea sobre base metálica
            PrologueArtPassUtil.AddVisualPrim(h, "TinacoStand", PrimitiveType.Cube, new Vector3(1.8f, 3.34f, 1.2f), Vector3.zero, new Vector3(0.95f, 0.50f, 0.95f), mats.PaintedMetalRust, true);
            PrologueArtPassUtil.AddVisualPrim(h, "TinacoTank", PrimitiveType.Cylinder, new Vector3(1.8f, 4.18f, 1.2f), Vector3.zero, new Vector3(1.05f, 0.62f, 1.05f), mats.AsphaltRoad, true);
        }

        private static void BuildNaranjo(Transform parent, string name, Vector3 pos, float scale, PrologueMaterialLibrarySO mats, Material foliageMat, Material citrusMat)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localScale = Vector3.one * scale;
            PrologueArtPassUtil.AddVisualPrim(t, "Trunk", PrimitiveType.Cylinder, new Vector3(0f, 0.92f, 0f), Vector3.zero, new Vector3(0.24f, 0.92f, 0.24f), mats.WoodDarkWorn, true);
            Vector3[] lobes = { new Vector3(0f, 2.20f, 0f), new Vector3(-0.55f, 1.95f, 0.35f), new Vector3(0.52f, 2.00f, -0.30f), new Vector3(0.20f, 2.52f, 0.32f) };
            for (int i = 0; i < lobes.Length; i++)
                PrologueArtPassUtil.AddVisualPrim(t, "Foliage_" + i, PrimitiveType.Sphere, lobes[i], Vector3.zero, new Vector3(1.45f, 1.12f, 1.38f), foliageMat, true);
            Vector3[] fruits = { new Vector3(-0.62f, 2.02f, 0.55f), new Vector3(0.55f, 2.15f, -0.42f), new Vector3(0.10f, 2.38f, 0.72f) };
            for (int i = 0; i < fruits.Length; i++)
                PrologueArtPassUtil.AddVisualPrim(t, "Orange_" + i, PrimitiveType.Sphere, fruits[i], Vector3.zero, Vector3.one * 0.11f, citrusMat, true, false);
        }

        private static void BuildPalmTree(Transform parent, string name, Vector3 pos, float height, PrologueMaterialLibrarySO mats, Material foliageMat)
        {
            var p = new GameObject(name).transform;
            p.SetParent(parent, false);
            p.localPosition = pos;
            int segs = 5;
            float segH = height / segs;
            for (int i = 0; i < segs; i++)
            {
                float bend = i * 0.06f;
                PrologueArtPassUtil.AddVisualPrim(p, "TrunkSeg_" + i, PrimitiveType.Cylinder,
                    new Vector3(bend, (i + 0.5f) * segH, 0f), new Vector3(0f, 0f, -3f),
                    new Vector3(0.32f - i * 0.025f, segH * 0.52f, 0.32f - i * 0.025f), mats.WoodDarkWorn, true);
            }
            Vector3 crown = new Vector3(0.24f, height, 0f);
            PrologueArtPassUtil.AddVisualPrim(p, "CrownHub", PrimitiveType.Sphere, crown, Vector3.zero, new Vector3(0.85f, 0.55f, 0.85f), foliageMat, true);
            for (int f = 0; f < 10; f++)
            {
                float yaw = f * 36f;
                float tilt = (f % 2 == 0) ? 18f : 34f;
                PrologueArtPassUtil.AddVisualPrim(p, "Frond_" + f, PrimitiveType.Cube,
                    crown + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, -0.14f, 1.25f),
                    new Vector3(tilt, yaw, 0f), new Vector3(0.42f, 0.05f, 2.45f), foliageMat, true);
            }
        }

        private static void AddOverheadWires(Transform parent, Vector3 a, Vector3 b, Material wireMat)
        {
            float[] wireXs = { -0.55f, 0.55f };
            for (int w = 0; w < wireXs.Length; w++)
            {
                Vector3 p0 = a + new Vector3(wireXs[w], 5.82f, 0f);
                Vector3 p1 = b + new Vector3(wireXs[w], 5.82f, 0f);
                const int steps = 4;
                for (int s = 0; s < steps; s++)
                {
                    float t0 = (float)s / steps;
                    float t1 = (float)(s + 1) / steps;
                    Vector3 s0 = Vector3.Lerp(p0, p1, t0) - Vector3.up * (Mathf.Sin(t0 * Mathf.PI) * 0.42f);
                    Vector3 s1 = Vector3.Lerp(p0, p1, t1) - Vector3.up * (Mathf.Sin(t1 * Mathf.PI) * 0.42f);
                    Vector3 mid = (s0 + s1) * 0.5f;
                    var go = PrologueArtPassUtil.AddVisualPrim(parent, $"Wire_{w}_{s}", PrimitiveType.Cylinder,
                        mid, Vector3.zero, new Vector3(0.022f, Vector3.Distance(s0, s1) * 0.5f, 0.022f), wireMat, true, false);
                    go.transform.up = (s1 - s0).normalized;
                }
            }
        }
    }
}
#endif
