using TD.Core;
using TD.Data;
using TD.Save;
using TD.UI;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace TD.Editor
{
    public static class Stage9CanyonEnvironmentSetup
    {
        private const string GameplayScenePath = "Assets/_Game/Scenes/Gameplay.unity";
        private const string EnvModelsDir = "Assets/_Game/Art/Models/Env";
        private const string MaterialsDir = "Assets/_Game/Art/Materials";
        private const string PrefabsDir = "Assets/_Game/Prefabs";
        private const string LevelsDir = "Assets/_Game/Data/Levels";

        [MenuItem("Tools/CoreCraft/Build Step 3.5 (Canyon Arena + SaveManager Fix)")]
        public static void Run()
        {
            Texture2D groundTex = ConfigureGroundTexture("Assets/_Game/Art/Tex_CanyonGround.png");
            Material groundMat = CreateOrUpdateGroundMaterial($"{MaterialsDir}/Mat_CanyonGround.mat", groundTex);
            GameObject barrierPrefab = CreateIndustrialBarrierPrefab();

            AssetDatabase.SaveAssets();

            EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);

            // Re-load assets after OpenScene
            groundMat = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialsDir}/Mat_CanyonGround.mat");
            barrierPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabsDir}/Env_IndustrialBarrier.prefab");

            EnsureSaveManagerInGameplay();
            ApplyGroundMaterial(groundMat);
            HideOuterWallRenderers();
            BuildCanyonEnvironment(groundMat);
            UpgradeLighting();

            NavMeshSurface navSurface = Object.FindAnyObjectByType<NavMeshSurface>();
            if (navSurface != null)
            {
                navSurface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
                EditorUtility.SetDirty(navSurface);
            }

            LevelLoader loader = Object.FindAnyObjectByType<LevelLoader>();
            if (loader != null)
            {
                SerializedObject lso = new SerializedObject(loader);
                lso.FindProperty("interiorBarrierPrefab").objectReferenceValue = barrierPrefab;
                lso.ApplyModifiedPropertiesWithoutUndo();
                ValidateAllLevels(loader);
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("CoreCraft Step 3.5 (Canyon Arena + SaveManager Fix) complete!");
        }

        [MenuItem("Tools/CoreCraft/Apply Mobile Joystick & FPS Fix")]
        public static void ApplyMobileJoystickAndFpsFix()
        {
            EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);

            Sprite ringSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Art/UI_CircleRing.png");
            Sprite filledSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Art/UI_CircleFilled.png");

            HudUI hud = Object.FindAnyObjectByType<HudUI>();
            Canvas canvas = hud != null ? hud.GetComponentInParent<Canvas>() : null;
            if (canvas == null)
            {
                Debug.LogError("[Joystick Fix] Hud Canvas not found!");
                return;
            }

            Transform safeArea = canvas.transform.Find("SafeAreaRoot") ?? canvas.transform.Find("SafeArea");
            if (safeArea == null)
            {
                SafeAreaPanel panel = canvas.GetComponentInChildren<SafeAreaPanel>(true);
                safeArea = panel != null ? panel.transform : canvas.transform;
            }

            Transform oldJoy = safeArea.Find("VirtualJoystick");
            if (oldJoy != null) Object.DestroyImmediate(oldJoy.gameObject);
            Transform oldZone = safeArea.Find("JoystickTouchZone");
            if (oldZone != null) Object.DestroyImmediate(oldZone.gameObject);

            GameObject zoneGo = new GameObject("JoystickTouchZone", typeof(RectTransform), typeof(Image), typeof(VirtualJoystick));
            zoneGo.transform.SetParent(safeArea, false);
            zoneGo.transform.SetAsFirstSibling();
            RectTransform zrt = zoneGo.GetComponent<RectTransform>();
            zrt.anchorMin = Vector2.zero;
            zrt.anchorMax = Vector2.zero;
            zrt.pivot = Vector2.zero;
            zrt.anchoredPosition = Vector2.zero;
            zrt.sizeDelta = new Vector2(580f, 520f);
            Image zImg = zoneGo.GetComponent<Image>();
            zImg.color = new Color(0f, 0f, 0f, 0f);
            zImg.raycastTarget = true;

            GameObject ringGo = new GameObject("JoystickRing", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            ringGo.transform.SetParent(zoneGo.transform, false);
            RectTransform rrt = ringGo.GetComponent<RectTransform>();
            rrt.anchorMin = Vector2.zero;
            rrt.anchorMax = Vector2.zero;
            rrt.pivot = new Vector2(0.5f, 0.5f);
            rrt.anchoredPosition = new Vector2(230f, 210f);
            rrt.sizeDelta = new Vector2(310f, 310f);
            Image rImg = ringGo.GetComponent<Image>();
            rImg.sprite = ringSprite;
            rImg.color = new Color(1f, 1f, 1f, 0.72f);
            rImg.raycastTarget = false;
            CanvasGroup cg = ringGo.GetComponent<CanvasGroup>();
            cg.alpha = 0.45f;

            GameObject handleGo = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handleGo.transform.SetParent(ringGo.transform, false);
            RectTransform hrt = handleGo.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0.5f, 0.5f);
            hrt.anchorMax = new Vector2(0.5f, 0.5f);
            hrt.anchoredPosition = Vector2.zero;
            hrt.sizeDelta = new Vector2(145f, 145f);
            Image hImg = handleGo.GetComponent<Image>();
            hImg.sprite = filledSprite;
            hImg.color = new Color(0.28f, 0.85f, 1f, 0.92f);
            hImg.raycastTarget = false;

            VirtualJoystick joy = zoneGo.GetComponent<VirtualJoystick>();
            SerializedObject jso = new SerializedObject(joy);
            jso.FindProperty("touchZone").objectReferenceValue = zrt;
            jso.FindProperty("background").objectReferenceValue = rrt;
            jso.FindProperty("handle").objectReferenceValue = hrt;
            jso.FindProperty("ringCanvasGroup").objectReferenceValue = cg;
            jso.FindProperty("handleRange").floatValue = 0.78f;
            jso.FindProperty("floating").boolValue = true;
            jso.FindProperty("dynamicFollow").boolValue = true;
            jso.ApplyModifiedPropertiesWithoutUndo();

            Transform actions = safeArea.Find("HeroActionButtons");
            if (actions != null)
            {
                RectTransform art = actions.GetComponent<RectTransform>();
                art.anchoredPosition = new Vector2(-60f, 65f);
            }

            PlayerController player = Object.FindAnyObjectByType<PlayerController>();
            bool playerWired = false;
            if (player != null)
            {
                SerializedObject pso = new SerializedObject(player);
                pso.FindProperty("joystick").objectReferenceValue = joy;
                pso.ApplyModifiedPropertiesWithoutUndo();
                playerWired = true;
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log($"[Joystick Fix] touchZone=580x520, ring=310x310 at (230,210), PlayerController wired={playerWired}");
        }

        private static Texture2D ConfigureGroundTexture(string path)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.filterMode = FilterMode.Bilinear;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material CreateOrUpdateGroundMaterial(string path, Texture2D tex)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }

            if (tex != null)
            {
                mat.SetTexture("_BaseMap", tex);
                mat.SetTextureScale("_BaseMap", new Vector2(7f, 5f));
                mat.mainTexture = tex;
                mat.mainTextureScale = new Vector2(7f, 5f);
            }

            mat.SetColor("_BaseColor", Color.white);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.15f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static GameObject CreateIndustrialBarrierPrefab()
        {
            string prefabPath = $"{PrefabsDir}/Env_IndustrialBarrier.prefab";
            GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>($"{EnvModelsDir}/Model_Env_IndustrialBarrier.fbx");
            if (fbx == null)
            {
                Debug.LogError("Missing Model_Env_IndustrialBarrier.fbx");
                return null;
            }

            GameObject root = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
            root.name = "Env_IndustrialBarrier";
            foreach (Collider col in root.GetComponentsInChildren<Collider>(true))
            {
                Object.DestroyImmediate(col);
            }

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
            return saved;
        }

        private static void EnsureSaveManagerInGameplay()
        {
            SaveManager sm = Object.FindAnyObjectByType<SaveManager>();
            if (sm == null)
            {
                GameObject go = new GameObject("SaveManager");
                sm = go.AddComponent<SaveManager>();
            }

            LevelData l1 = AssetDatabase.LoadAssetAtPath<LevelData>($"{LevelsDir}/Level_1.asset");
            LevelData l2 = AssetDatabase.LoadAssetAtPath<LevelData>($"{LevelsDir}/Level_2.asset");
            LevelData l3 = AssetDatabase.LoadAssetAtPath<LevelData>($"{LevelsDir}/Level_3.asset");

            SerializedObject so = new SerializedObject(sm);
            SerializedProperty lvls = so.FindProperty("levels");
            lvls.arraySize = 3;
            lvls.GetArrayElementAtIndex(0).objectReferenceValue = l1;
            lvls.GetArrayElementAtIndex(1).objectReferenceValue = l2;
            lvls.GetArrayElementAtIndex(2).objectReferenceValue = l3;
            so.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log("[SaveManager Check] SaveManager ensured in Gameplay.unity with 3 levels.");
        }

        private static void ApplyGroundMaterial(Material groundMat)
        {
            if (groundMat == null) return;
            GameObject ground = GameObject.Find("Ground");
            if (ground != null && ground.GetComponent<MeshRenderer>() != null)
            {
                ground.GetComponent<MeshRenderer>().sharedMaterial = groundMat;
            }
        }

        private static void HideOuterWallRenderers()
        {
            foreach (Transform t in Object.FindObjectsByType<Transform>())
            {
                if (t.name.StartsWith("OuterWall"))
                {
                    MeshRenderer mr = t.GetComponent<MeshRenderer>();
                    if (mr != null) mr.enabled = false;
                }
            }
        }

        private static void BuildCanyonEnvironment(Material groundMat)
        {
            GameObject old = GameObject.Find("CanyonEnvironment");
            if (old != null) Object.DestroyImmediate(old);

            GameObject envRoot = new GameObject("CanyonEnvironment");

            // Outer backdrop floor so camera edges never show empty void
            GameObject outerDeck = GameObject.CreatePrimitive(PrimitiveType.Cube);
            outerDeck.name = "OuterCanyonDeck";
            outerDeck.transform.SetParent(envRoot.transform, false);
            outerDeck.transform.localPosition = new Vector3(0f, -0.32f, 0f);
            outerDeck.transform.localScale = new Vector3(70f, 0.2f, 50f);
            Object.DestroyImmediate(outerDeck.GetComponent<Collider>());
            if (groundMat != null)
            {
                MeshRenderer mr = outerDeck.GetComponent<MeshRenderer>();
                mr.sharedMaterial = groundMat;
                MaterialPropertyBlock mpb = new MaterialPropertyBlock();
                mr.GetPropertyBlock(mpb);
                mpb.SetColor("_BaseColor", new Color(0.45f, 0.43f, 0.42f, 1f));
                mr.SetPropertyBlock(mpb);
            }

            GameObject cliffAsset = AssetDatabase.LoadAssetAtPath<GameObject>($"{EnvModelsDir}/Model_Env_CliffSegment.fbx");
            GameObject rockAsset = AssetDatabase.LoadAssetAtPath<GameObject>($"{EnvModelsDir}/Model_Env_RockCluster.fbx");
            GameObject pylonAsset = AssetDatabase.LoadAssetAtPath<GameObject>($"{EnvModelsDir}/Model_Env_EnergyPylon.fbx");
            GameObject pipeAsset = AssetDatabase.LoadAssetAtPath<GameObject>($"{EnvModelsDir}/Model_Env_PipeConduit.fbx");
            GameObject corePlatAsset = AssetDatabase.LoadAssetAtPath<GameObject>($"{EnvModelsDir}/Model_Env_CorePlatform.fbx");
            GameObject portalPadAsset = AssetDatabase.LoadAssetAtPath<GameObject>($"{EnvModelsDir}/Model_Env_PortalPad.fbx");

            // Perimeter canyon cliffs along arena bounds (x = +-12.2, z = +-7.7)
            int idx = 0;
            for (float x = -12f; x <= 12f; x += 2.0f)
            {
                SpawnCliff(cliffAsset, envRoot.transform, new Vector3(x, -0.1f, 7.7f), idx++);
                SpawnCliff(cliffAsset, envRoot.transform, new Vector3(x, -0.1f, -7.7f), idx++);
            }
            for (float z = -6f; z <= 6f; z += 2.0f)
            {
                SpawnCliff(cliffAsset, envRoot.transform, new Vector3(-12.2f, -0.1f, z), idx++);
                SpawnCliff(cliffAsset, envRoot.transform, new Vector3(12.2f, -0.1f, z), idx++);
            }

            // Perimeter energy pylons
            Vector3[] pylonPositions =
            {
                new Vector3(-12.4f, 0f, 7.8f),
                new Vector3(12.4f, 0f, 7.8f),
                new Vector3(-12.4f, 0f, -7.8f),
                new Vector3(12.4f, 0f, -7.8f),
                new Vector3(0f, 0f, 8.0f),
                new Vector3(0f, 0f, -8.0f),
            };
            foreach (Vector3 pos in pylonPositions)
            {
                SpawnProp(pylonAsset, envRoot.transform, "EnergyPylon", pos, 0f, 1.0f);
            }

            // Outer rock clusters & industrial pipe conduits outside cliff rim
            Vector3[] rockPositions =
            {
                new Vector3(-15.0f, -0.2f, 4.5f),
                new Vector3(-15.2f, -0.2f, -4.5f),
                new Vector3(15.0f, -0.2f, 5.0f),
                new Vector3(15.2f, -0.2f, -5.0f),
                new Vector3(-6.0f, -0.2f, 10.0f),
                new Vector3(6.5f, -0.2f, -10.0f),
            };
            for (int i = 0; i < rockPositions.Length; i++)
            {
                SpawnProp(rockAsset, envRoot.transform, $"RockCluster_{i + 1}", rockPositions[i], i * 55f, 1.2f);
            }

            SpawnProp(pipeAsset, envRoot.transform, "PipeConduit_W", new Vector3(-14.6f, -0.2f, 0f), 90f, 1.1f);
            SpawnProp(pipeAsset, envRoot.transform, "PipeConduit_E", new Vector3(14.6f, -0.2f, 0f), 90f, 1.1f);
            SpawnProp(pipeAsset, envRoot.transform, "PipeConduit_N", new Vector3(-5.5f, -0.2f, 9.6f), 0f, 1.1f);
            SpawnProp(pipeAsset, envRoot.transform, "PipeConduit_S", new Vector3(5.5f, -0.2f, -9.6f), 180f, 1.1f);

            // BasePoint & SpawnPoint pads
            GameObject basePt = GameObject.Find("BasePoint");
            if (basePt != null && corePlatAsset != null)
            {
                Transform oldPad = basePt.transform.Find("CorePlatform");
                if (oldPad != null) Object.DestroyImmediate(oldPad.gameObject);
                GameObject pad = SpawnProp(corePlatAsset, basePt.transform, "CorePlatform", Vector3.zero, 0f, 1.0f);
                if (pad != null) pad.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            }

            GameObject spawnPt = GameObject.Find("SpawnPoint");
            if (spawnPt != null && portalPadAsset != null)
            {
                Transform oldPad = spawnPt.transform.Find("PortalPad");
                if (oldPad != null) Object.DestroyImmediate(oldPad.gameObject);
                GameObject pad = SpawnProp(portalPadAsset, spawnPt.transform, "PortalPad", Vector3.zero, 0f, 1.0f);
                if (pad != null) pad.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            }
        }

        private static void SpawnCliff(GameObject asset, Transform parent, Vector3 pos, int seed)
        {
            if (asset == null) return;
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            go.name = $"Cliff_{seed}";
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0f, (seed * 47) % 360, 0f);
            float hScale = 0.92f + ((seed * 19) % 25) * 0.012f;
            go.transform.localScale = new Vector3(1.05f, hScale, 1.05f);
            StripColliders(go);
        }

        private static GameObject SpawnProp(GameObject asset, Transform parent, string name, Vector3 pos, float yaw, float scale)
        {
            if (asset == null) return null;
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            go.transform.localScale = Vector3.one * scale;
            StripColliders(go);
            return go;
        }

        private static void StripColliders(GameObject go)
        {
            foreach (Collider col in go.GetComponentsInChildren<Collider>(true))
            {
                Object.DestroyImmediate(col);
            }
        }

        private static void UpgradeLighting()
        {
            foreach (Light l in Object.FindObjectsByType<Light>())
            {
                if (l.type == LightType.Directional)
                {
                    l.color = new Color(1f, 0.94f, 0.85f);
                    l.intensity = 1.25f;
                    break;
                }
            }

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.42f, 0.46f, 0.54f);
            RenderSettings.ambientEquatorColor = new Color(0.30f, 0.28f, 0.27f);
            RenderSettings.ambientGroundColor = new Color(0.14f, 0.12f, 0.11f);
            RenderSettings.fog = false;
        }

        private static void ValidateAllLevels(LevelLoader loader)
        {
            SerializedObject lso = new SerializedObject(loader);
            SerializedProperty fallbackProp = lso.FindProperty("fallbackLevel");
            LevelData originalFallback = fallbackProp.objectReferenceValue as LevelData;

            string[] paths =
            {
                $"{LevelsDir}/Level_1.asset",
                $"{LevelsDir}/Level_2.asset",
                $"{LevelsDir}/Level_3.asset",
            };

            foreach (string path in paths)
            {
                LevelData lvl = AssetDatabase.LoadAssetAtPath<LevelData>(path);
                if (lvl == null) continue;

                fallbackProp.objectReferenceValue = lvl;
                lso.ApplyModifiedPropertiesWithoutUndo();
                loader.LoadActiveLevel();

                NavMeshPath navPath = new NavMeshPath();
                bool ok = NavMesh.CalculatePath(lvl.spawnPosition, lvl.basePosition, NavMesh.AllAreas, navPath)
                          && navPath.status == NavMeshPathStatus.PathComplete;
                Debug.Log($"[NavMesh Check] {lvl.levelName}: {navPath.status} ({navPath.corners.Length} corners, ok={ok})");
            }

            if (originalFallback != null)
            {
                fallbackProp.objectReferenceValue = originalFallback;
                lso.ApplyModifiedPropertiesWithoutUndo();
                loader.LoadActiveLevel();
            }
        }
    }
}
