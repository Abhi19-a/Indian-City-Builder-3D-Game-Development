// PrototypeSceneBuilder.cs - Editor tool: builds the Stage 2 prototype scene "City.unity".
//
// Menu: Tools > Indian City Builder > Rebuild Prototype Scene
// It (re)creates:
//   Assets/Art/Generated/Meshes     low-poly placeholder tree meshes
//   Assets/Art/Generated/Materials  flat-colour materials
//   Assets/Art/Generated/Prefabs    tree prefabs (coconut palm, neem, banyan)
//   Assets/Scenes/City.unity        ground, sun, sky, haze, camera rig, trees, HUD
// and makes City.unity the only scene in the build.
// Everything here is generated: re-running replaces it. Real Blender models come later.

using System.Collections.Generic;
using IndianCityBuilder.CameraControl;
using IndianCityBuilder.Settings;
using IndianCityBuilder.UI;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace IndianCityBuilder.EditorTools
{
    public static class PrototypeSceneBuilder
    {
        private const string Root = "Assets/Art/Generated";
        private const string MeshDir = Root + "/Meshes";
        private const string MatDir = Root + "/Materials";
        private const string PrefabDir = Root + "/Prefabs";
        private const string ScenePath = "Assets/Scenes/City.unity";

        private const float MapHalfSize = 480f;
        private const float GroundSize = 1400f;   // larger than the map so the edge hides in the haze
        private const int TreeCount = 220;
        private const float TownClearRadius = 70f; // open land in the middle for the first town
        private const int Seed = 2026;

        [MenuItem("Tools/Indian City Builder/Rebuild Prototype Scene")]
        private static void BuildFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
                !EditorUtility.DisplayDialog("Rebuild City scene?",
                    "This replaces Assets/Scenes/City.unity and the generated placeholder art.", "Rebuild", "Cancel"))
                return;
            Build();
        }

        /// <summary>Builds everything without asking. Returns a short summary.</summary>
        public static string Build()
        {
            EnsureFolder(MeshDir);
            EnsureFolder(MatDir);
            EnsureFolder(PrefabDir);

            // ---------- Materials ----------
            Material ground = MakeMaterial("Ground_DryGrass", new Color(0.58f, 0.60f, 0.36f));
            Material bark = MakeMaterial("Bark", new Color(0.40f, 0.29f, 0.20f));
            Material palmLeaf = MakeMaterial("Leaf_Palm", new Color(0.33f, 0.58f, 0.20f));
            Material neemLeaf = MakeMaterial("Leaf_Neem", new Color(0.30f, 0.50f, 0.16f));
            Material banyanLeaf = MakeMaterial("Leaf_Banyan", new Color(0.18f, 0.40f, 0.15f));

            // ---------- Meshes + prefabs ----------
            var palm = MakeTreePrefab("CoconutPalm", BuildCoconutPalm(), bark, palmLeaf);
            var neem = MakeTreePrefab("Neem", BuildNeem(), bark, neemLeaf);
            var banyan = MakeTreePrefab("Banyan", BuildBanyan(), bark, banyanLeaf);
            Mesh groundMesh = SaveMesh(BuildGroundMesh(GroundSize), MeshDir + "/Ground.asset");

            // ---------- Scene ----------
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Sun
            var sunGo = new GameObject("Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.94f, 0.82f);
            sun.intensity = 1.25f;
            sun.shadows = LightShadows.Hard;
            sun.shadowStrength = 0.8f;
            sunGo.transform.rotation = Quaternion.Euler(52f, -35f, 0f);
            GetOrAdd<UniversalAdditionalLightData>(sunGo);

            // Sky, ambient light, haze
            RenderSettings.skybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.56f, 0.66f, 0.80f);
            RenderSettings.ambientEquatorColor = new Color(0.52f, 0.49f, 0.42f);
            RenderSettings.ambientGroundColor = new Color(0.30f, 0.27f, 0.21f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.80f, 0.81f, 0.82f);
            RenderSettings.fogStartDistance = 320f;
            RenderSettings.fogEndDistance = 950f;

            // Ground
            var groundGo = new GameObject("Ground");
            groundGo.AddComponent<MeshFilter>().sharedMesh = groundMesh;
            groundGo.AddComponent<MeshRenderer>().sharedMaterial = ground;
            var groundCol = groundGo.AddComponent<BoxCollider>();
            groundCol.size = new Vector3(GroundSize, 0.1f, GroundSize);
            groundCol.center = new Vector3(0f, -0.05f, 0f);

            // Camera rig
            var rigGo = new GameObject("CameraRig");
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.transform.SetParent(rigGo.transform, false);
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.5f;
            cam.farClipPlane = 1500f;
            cam.clearFlags = CameraClearFlags.Skybox;
            camGo.AddComponent<AudioListener>();
            GetOrAdd<UniversalAdditionalCameraData>(camGo);
            var camCtrl = rigGo.AddComponent<CityCameraController>();
            SetRef(camCtrl, "cam", cam);
            SetFloat(camCtrl, "mapHalfSize", MapHalfSize);

            // Trees
            var envGo = new GameObject("Environment");
            var treesGo = new GameObject("Trees");
            treesGo.transform.SetParent(envGo.transform, false);
            int[] counts = ScatterTrees(treesGo.transform, palm, neem, banyan);

            // Systems
            var systemsGo = new GameObject("Systems");
            var quality = systemsGo.AddComponent<GraphicsQuality>();
            SetRef(quality, "sun", sun);

            // HUD
            BuildHud(quality);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();

            return $"City scene built: {counts[0]} palms, {counts[1]} neem, {counts[2]} banyan; build scenes = [{ScenePath}]";
        }

        // ================= HUD =================

        private static void BuildHud(GraphicsQuality quality)
        {
            var canvasGo = new GameObject("HUD", typeof(RectTransform));
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            // Safe-area panel (keeps HUD clear of notches)
            var safeGo = new GameObject("SafeArea", typeof(RectTransform));
            safeGo.transform.SetParent(canvasGo.transform, false);
            var safeRect = (RectTransform)safeGo.transform;
            safeRect.anchorMin = Vector2.zero;
            safeRect.anchorMax = Vector2.one;
            safeRect.offsetMin = safeRect.offsetMax = Vector2.zero;
            safeGo.AddComponent<SafeAreaFitter>();

            // FPS label (top-left)
            var fpsGo = new GameObject("FpsLabel", typeof(RectTransform));
            fpsGo.transform.SetParent(safeGo.transform, false);
            var fpsRect = (RectTransform)fpsGo.transform;
            fpsRect.anchorMin = fpsRect.anchorMax = new Vector2(0f, 1f);
            fpsRect.pivot = new Vector2(0f, 1f);
            fpsRect.sizeDelta = new Vector2(700f, 100f);
            fpsRect.anchoredPosition = new Vector2(24f, -20f);
            var fpsText = fpsGo.AddComponent<TextMeshProUGUI>();
            fpsText.text = "-- FPS";
            fpsText.fontSize = 34f;
            fpsText.alignment = TextAlignmentOptions.TopLeft;
            fpsText.raycastTarget = false;
            fpsText.outlineWidth = 0.2f;
            fpsText.outlineColor = new Color32(0, 0, 0, 200);
            var fps = fpsGo.AddComponent<FpsCounter>();
            SetRef(fps, "label", fpsText);
            SetRef(fps, "quality", quality);

            // Quality button (top-right)
            var btnGo = new GameObject("QualityButton", typeof(RectTransform));
            btnGo.transform.SetParent(safeGo.transform, false);
            var btnRect = (RectTransform)btnGo.transform;
            btnRect.anchorMin = btnRect.anchorMax = new Vector2(1f, 1f);
            btnRect.pivot = new Vector2(1f, 1f);
            btnRect.sizeDelta = new Vector2(340f, 90f);
            btnRect.anchoredPosition = new Vector2(-24f, -20f);
            var img = btnGo.AddComponent<Image>();
            img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            img.type = Image.Type.Sliced;
            img.color = new Color(0.08f, 0.08f, 0.1f, 0.65f);
            var btn = btnGo.AddComponent<Button>();
            UnityEventTools.AddPersistentListener(btn.onClick, quality.CycleQuality);

            var btnLabelGo = new GameObject("Label", typeof(RectTransform));
            btnLabelGo.transform.SetParent(btnGo.transform, false);
            var lblRect = (RectTransform)btnLabelGo.transform;
            lblRect.anchorMin = Vector2.zero;
            lblRect.anchorMax = Vector2.one;
            lblRect.offsetMin = lblRect.offsetMax = Vector2.zero;
            var lbl = btnLabelGo.AddComponent<TextMeshProUGUI>();
            lbl.text = "Graphics: Medium";
            lbl.fontSize = 34f;
            lbl.alignment = TextAlignmentOptions.Center;
            lbl.color = Color.white;
            lbl.raycastTarget = false;
            SetRef(quality, "label", lbl);

            // Event system (new Input System)
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            var module = esGo.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        // ================= Trees =================

        private static int[] ScatterTrees(Transform parent, GameObject palm, GameObject neem, GameObject banyan)
        {
            var rng = new System.Random(Seed);
            float Rand(float min, float max) => min + (float)rng.NextDouble() * (max - min);

            var clusters = new List<Vector2>();
            for (int i = 0; i < 26; i++)
                clusters.Add(new Vector2(Rand(-MapHalfSize, MapHalfSize), Rand(-MapHalfSize, MapHalfSize)));

            var counts = new int[3];
            int placed = 0, attempts = 0;
            while (placed < TreeCount && attempts < TreeCount * 20)
            {
                attempts++;
                Vector2 p;
                if (rng.NextDouble() < 0.7)
                {
                    Vector2 c = clusters[rng.Next(clusters.Count)];
                    float a = Rand(0f, Mathf.PI * 2f);
                    float d = Rand(0f, 1f) * Rand(0f, 1f) * 45f; // denser near the cluster centre
                    p = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d;
                }
                else
                {
                    p = new Vector2(Rand(-MapHalfSize, MapHalfSize), Rand(-MapHalfSize, MapHalfSize));
                }
                if (Mathf.Abs(p.x) > MapHalfSize || Mathf.Abs(p.y) > MapHalfSize) continue;
                if (p.magnitude < TownClearRadius) continue;

                double roll = rng.NextDouble();
                int type = roll < 0.45 ? 0 : roll < 0.8 ? 1 : 2;
                GameObject prefab = type == 0 ? palm : type == 1 ? neem : banyan;

                var tree = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
                tree.transform.SetPositionAndRotation(new Vector3(p.x, 0f, p.y), Quaternion.Euler(0f, Rand(0f, 360f), 0f));
                tree.transform.localScale = Vector3.one * Rand(0.85f, 1.2f);
                counts[type]++;
                placed++;
            }
            return counts;
        }

        private static Mesh BuildCoconutPalm()
        {
            var rng = new System.Random(11);
            var b = new LowPolyMeshBuilder(2); // 0 = bark, 1 = leaves
            const float height = 7.5f;
            const float lean = 1.1f;
            var centers = new List<Vector3>();
            var radii = new List<float>();
            for (int k = 0; k <= 5; k++)
            {
                float t = k / 5f;
                centers.Add(new Vector3(lean * t * t, t * height, 0f));
                radii.Add(Mathf.Lerp(0.28f, 0.15f, t));
            }
            b.Tube(0, centers, radii, 6, 8f);
            Vector3 top = centers[centers.Count - 1];

            for (int i = 0; i < 9; i++)
            {
                float yaw = i * 40f + (float)rng.NextDouble() * 15f;
                float len = 3.0f + (float)rng.NextDouble() * 0.7f;
                b.Frond(1, top + Vector3.up * 0.1f, yaw, len, 0.42f, 1.1f + (float)rng.NextDouble() * 0.5f);
            }
            b.Blob(1, top + Vector3.up * 0.15f, 0.38f, Vector3.one, 0, 0.1f, rng);
            for (int i = 0; i < 3; i++)
            {
                float a = i * 120f * Mathf.Deg2Rad;
                b.Blob(0, top + new Vector3(Mathf.Cos(a) * 0.28f, -0.3f, Mathf.Sin(a) * 0.28f), 0.17f, Vector3.one, 0, 0.05f, rng);
            }
            return b.ToMesh("CoconutPalm");
        }

        private static Mesh BuildNeem()
        {
            var rng = new System.Random(22);
            var b = new LowPolyMeshBuilder(2);
            b.Tube(0, new List<Vector3> { Vector3.zero, new Vector3(0.05f, 1.4f, 0f), new Vector3(0.12f, 2.8f, 0.05f) },
                new List<float> { 0.24f, 0.2f, 0.15f }, 6);
            b.Stick(0, new Vector3(0.1f, 2.2f, 0f), new Vector3(0.9f, 3.2f, 0.4f), 0.11f, 0.06f, 4);
            b.Stick(0, new Vector3(0.1f, 2.4f, 0f), new Vector3(-0.8f, 3.3f, -0.4f), 0.1f, 0.06f, 4);
            b.Blob(1, new Vector3(0.1f, 3.8f, 0f), 1.9f, new Vector3(1f, 0.85f, 1f), 1, 0.12f, rng);
            b.Blob(1, new Vector3(1.0f, 3.3f, 0.5f), 1.3f, Vector3.one, 0, 0.15f, rng);
            b.Blob(1, new Vector3(-0.9f, 3.4f, -0.5f), 1.3f, Vector3.one, 0, 0.15f, rng);
            b.Blob(1, new Vector3(0.1f, 4.7f, -0.2f), 1.2f, Vector3.one, 0, 0.15f, rng);
            return b.ToMesh("Neem");
        }

        private static Mesh BuildBanyan()
        {
            var rng = new System.Random(33);
            var b = new LowPolyMeshBuilder(2);
            b.Tube(0, new List<Vector3> { Vector3.zero, new Vector3(0f, 1.6f, 0f), new Vector3(0f, 3.2f, 0f) },
                new List<float> { 0.75f, 0.6f, 0.5f }, 8, 10f);
            b.Stick(0, new Vector3(0f, 2.6f, 0f), new Vector3(2.4f, 3.8f, 0.8f), 0.28f, 0.14f, 5);
            b.Stick(0, new Vector3(0f, 2.7f, 0f), new Vector3(-2.3f, 3.9f, -0.6f), 0.28f, 0.14f, 5);
            b.Stick(0, new Vector3(0f, 2.8f, 0f), new Vector3(0.5f, 3.9f, -2.4f), 0.26f, 0.14f, 5);
            b.Stick(0, new Vector3(0f, 2.8f, 0f), new Vector3(-0.6f, 4.0f, 2.3f), 0.26f, 0.14f, 5);

            // Aerial roots hanging from the branches - the banyan's signature look
            for (int i = 0; i < 7; i++)
            {
                float a = (i * 51f + 10f) * Mathf.Deg2Rad;
                float r = 1.6f + (float)rng.NextDouble() * 1.4f;
                var top = new Vector3(Mathf.Cos(a) * r, 3.7f, Mathf.Sin(a) * r);
                b.Stick(0, new Vector3(top.x * 1.05f, 0f, top.z * 1.05f), top, 0.09f, 0.05f, 4);
            }

            var canopy = new[]
            {
                new Vector3(0f, 4.8f, 0f), new Vector3(2.4f, 4.5f, 0.8f), new Vector3(-2.3f, 4.6f, -0.6f),
                new Vector3(0.6f, 4.4f, -2.4f), new Vector3(-0.7f, 4.7f, 2.3f),
            };
            for (int i = 0; i < canopy.Length; i++)
                b.Blob(1, canopy[i], i == 0 ? 2.6f : 2.2f, new Vector3(1f, 0.55f, 1f), i == 0 ? 1 : 0, 0.12f, rng);
            return b.ToMesh("Banyan");
        }

        private static Mesh BuildGroundMesh(float size)
        {
            float h = size * 0.5f;
            var mesh = new Mesh { name = "Ground" };
            mesh.SetVertices(new List<Vector3>
            {
                new Vector3(-h, 0f, -h), new Vector3(-h, 0f, h), new Vector3(h, 0f, h), new Vector3(h, 0f, -h),
            });
            mesh.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            mesh.SetNormals(new List<Vector3> { Vector3.up, Vector3.up, Vector3.up, Vector3.up });
            mesh.RecalculateBounds();
            return mesh;
        }

        // ================= Asset helpers =================

        private static GameObject MakeTreePrefab(string name, Mesh mesh, Material bark, Material leaves)
        {
            Mesh saved = SaveMesh(mesh, $"{MeshDir}/{name}.asset");
            var go = new GameObject(name);
            go.AddComponent<MeshFilter>().sharedMesh = saved;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterials = new[] { bark, leaves };
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/{name}.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static Material MakeMaterial(string name, Color color)
        {
            string path = $"{MatDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", 0.05f);
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Mesh SaveMesh(Mesh mesh, string path)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(mesh, existing);
                EditorUtility.SetDirty(existing);
                return existing;
            }
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }

        private static T GetOrAdd<T>(GameObject go) where T : Component
        {
            return go.TryGetComponent(out T c) ? c : go.AddComponent<T>();
        }

        private static void SetRef(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFloat(Object target, string field, float value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
