using System.Collections.Generic;
using TD.Core;
using TD.Data;
using TD.Towers;
using TD.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace TD.Editor
{
    public static class Stage8CoreCraftStep3Setup
    {
        private const string GameplayScenePath = "Assets/_Game/Scenes/Gameplay.unity";
        private const string ModelsDir = "Assets/_Game/Art/Models";
        private const string PrefabsDir = "Assets/_Game/Prefabs";
        private const string DataDir = "Assets/_Game/Data";
        private const string LevelsDir = "Assets/_Game/Data/Levels";

        [MenuItem("Tools/CoreCraft/Build Step 3 (Factories, Walls, Upgrade Modal)")]
        public static void Run()
        {
            // 1. Import & configure crisp UI circle sprites
            Sprite ringSprite = ConfigureSprite("Assets/_Game/Art/UI_CircleRing.png");
            Sprite filledSprite = ConfigureSprite("Assets/_Game/Art/UI_CircleFilled.png");

            // 2. Create BuildingData assets & Building prefabs
            BuildingData drillData = CreateOrUpdateBuildingData(
                $"{DataDir}/Building_Drill.asset",
                "Ore Drill",
                BuildingType.Drill,
                "Mines ore directly into the Core.",
                60,
                true,
                new[]
                {
                    new BuildingLevelStats { upgradeCost = 0, orePerSecond = 3.0f },
                    new BuildingLevelStats { upgradeCost = 80, orePerSecond = 5.5f },
                    new BuildingLevelStats { upgradeCost = 140, orePerSecond = 9.0f },
                });

            BuildingData powerData = CreateOrUpdateBuildingData(
                $"{DataDir}/Building_PowerPlant.asset",
                "Power Node",
                BuildingType.PowerPlant,
                "Boosts nearby Drills and Towers.",
                70,
                false,
                new[]
                {
                    new BuildingLevelStats { upgradeCost = 0, speedBonusPercent = 25f, auraRadius = 5.5f },
                    new BuildingLevelStats { upgradeCost = 90, speedBonusPercent = 45f, auraRadius = 6.5f },
                    new BuildingLevelStats { upgradeCost = 150, speedBonusPercent = 75f, auraRadius = 7.5f },
                });

            BuildingData wallData = CreateOrUpdateBuildingData(
                $"{DataDir}/Building_Wall.asset",
                "Barricade",
                BuildingType.BarricadeWall,
                "Blocks and stalls enemy advances.",
                35,
                false,
                new[]
                {
                    new BuildingLevelStats { upgradeCost = 0, maxHp = 260f },
                    new BuildingLevelStats { upgradeCost = 55, maxHp = 480f },
                    new BuildingLevelStats { upgradeCost = 95, maxHp = 800f },
                });

            GameObject drillPrefab = CreateBuildingPrefab<DrillBuilding>(
                $"{PrefabsDir}/Building_Drill.prefab",
                "Building_Drill",
                new[]
                {
                    $"{ModelsDir}/Model_Drill_Lv1.fbx",
                    $"{ModelsDir}/Model_Drill_Lv2.fbx",
                    $"{ModelsDir}/Model_Drill_Lv3.fbx",
                },
                false,
                false);

            GameObject powerPrefab = CreateBuildingPrefab<PowerPlantBuilding>(
                $"{PrefabsDir}/Building_PowerPlant.prefab",
                "Building_PowerPlant",
                new[]
                {
                    $"{ModelsDir}/Model_PowerPlant_Lv1.fbx",
                    $"{ModelsDir}/Model_PowerPlant_Lv2.fbx",
                    $"{ModelsDir}/Model_PowerPlant_Lv3.fbx",
                },
                true,
                false);

            GameObject wallPrefab = CreateBuildingPrefab<BarricadeWall>(
                $"{PrefabsDir}/Building_Wall.prefab",
                "Building_Wall",
                new[]
                {
                    $"{ModelsDir}/Model_Wall_Lv1.fbx",
                    $"{ModelsDir}/Model_Wall_Lv2.fbx",
                    $"{ModelsDir}/Model_Wall_Lv3.fbx",
                },
                false,
                true);

            AssignBuildingPrefab(drillData, drillPrefab);
            AssignBuildingPrefab(powerData, powerPrefab);
            AssignBuildingPrefab(wallData, wallPrefab);

            // 3. Create OreSlot.prefab & clean empty BuildSlot.prefab NavMeshObstacle
            BuildSlot oreSlotPrefab = CreateOreSlotPrefab();
            RemoveNavMeshObstacleFromEmptyBuildSlot();
            FixTowerPrefabsOrientation();

            // 4. Add 3 Ore Nodes and corridor choke-point slots to Level_1, Level_2, Level_3
            UpdateLevelOreNodes($"{LevelsDir}/Level_1.asset", new[]
            {
                new Vector3(-7.5f, 0f, -5.0f),
                new Vector3(0.0f, 0f, 5.0f),
                new Vector3(7.5f, 0f, 4.8f),
            });
            UpdateLevelOreNodes($"{LevelsDir}/Level_2.asset", new[]
            {
                new Vector3(-7.5f, 0f, -4.8f),
                new Vector3(0.0f, 0f, -5.0f),
                new Vector3(7.5f, 0f, 4.8f),
            });
            UpdateLevelOreNodes($"{LevelsDir}/Level_3.asset", new[]
            {
                new Vector3(-7.8f, 0f, -4.8f),
                new Vector3(0.0f, 0f, 5.0f),
                new Vector3(7.5f, 0f, -4.8f),
            });

            AddChokePointSlots($"{LevelsDir}/Level_1.asset", new[]
            {
                new Vector3(0.0f, 0f, 0.0f),
                new Vector3(7.5f, 0f, 0.5f),
            });
            AddChokePointSlots($"{LevelsDir}/Level_2.asset", new[]
            {
                new Vector3(-3.5f, 0f, 0.0f),
                new Vector3(0.0f, 0f, 0.0f),
            });
            AddChokePointSlots($"{LevelsDir}/Level_3.asset", new[]
            {
                new Vector3(-2.6f, 0f, 0.0f),
                new Vector3(2.6f, 0f, 0.0f),
            });

            AssetDatabase.SaveAssets();

            // 5. Update Gameplay.unity UI, Preview Stage, BuildPanel, LevelLoader
            EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);

            // Re-load after OpenScene
            ringSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Art/UI_CircleRing.png");
            filledSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Art/UI_CircleFilled.png");
            drillData = AssetDatabase.LoadAssetAtPath<BuildingData>($"{DataDir}/Building_Drill.asset");
            powerData = AssetDatabase.LoadAssetAtPath<BuildingData>($"{DataDir}/Building_PowerPlant.asset");
            wallData = AssetDatabase.LoadAssetAtPath<BuildingData>($"{DataDir}/Building_Wall.asset");
            oreSlotPrefab = AssetDatabase.LoadAssetAtPath<BuildSlot>($"{PrefabsDir}/OreSlot.prefab");

            TMP_FontAsset font = TMP_Settings.defaultFontAsset;
            if (font == null)
            {
                font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            }

            FixTopBarAndControls(ringSprite, filledSprite);
            RenderTexture previewRt = EnsureUpgradePreviewStage();
            UpgradePreviewModalUI modalUi = EnsureUpgradePreviewModal(font, previewRt);
            UpdateBuildPanel(font, modalUi, new[] { drillData, powerData, wallData });

            LevelLoader loader = Object.FindAnyObjectByType<LevelLoader>();
            if (loader != null && oreSlotPrefab != null)
            {
                SerializedObject lso = new SerializedObject(loader);
                lso.FindProperty("oreSlotPrefab").objectReferenceValue = oreSlotPrefab;
                lso.ApplyModifiedPropertiesWithoutUndo();

                ValidateAllLevels(loader);
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("CoreCraft Step 3 setup complete!");
        }

        private static Sprite ConfigureSprite(string assetPath)
        {
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static BuildingData CreateOrUpdateBuildingData(
            string path,
            string displayName,
            BuildingType type,
            string desc,
            int buildCost,
            bool requiresOreNode,
            BuildingLevelStats[] levels)
        {
            BuildingData data = AssetDatabase.LoadAssetAtPath<BuildingData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<BuildingData>();
                AssetDatabase.CreateAsset(data, path);
            }

            data.buildingName = displayName;
            data.buildingType = type;
            data.description = desc;
            data.buildCost = buildCost;
            data.requiresOreNode = requiresOreNode;
            data.levels = levels;
            EditorUtility.SetDirty(data);
            return data;
        }

        private static void AssignBuildingPrefab(BuildingData data, GameObject prefab)
        {
            if (data == null || prefab == null) return;
            data.prefab = prefab;
            EditorUtility.SetDirty(data);
        }

        private static GameObject CreateBuildingPrefab<T>(
            string prefabPath,
            string rootName,
            string[] modelPaths,
            bool addRangeIndicator,
            bool addBarricadeObstacle) where T : BuildingBase
        {
            GameObject root = new GameObject(rootName);
            GameObject[] visuals = new GameObject[modelPaths.Length];

            for (int i = 0; i < modelPaths.Length; i++)
            {
                GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPaths[i]);
                if (modelAsset == null)
                {
                    Debug.LogWarning($"Missing model at {modelPaths[i]}");
                    continue;
                }

                GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset);
                inst.name = $"Visual_Lv{i + 1}";
                inst.transform.SetParent(root.transform, false);
                if (addBarricadeObstacle)
                {
                    inst.transform.localScale = new Vector3(1.55f, 1.0f, 1.15f);
                }
                inst.SetActive(i == 0);
                visuals[i] = inst;
            }

            RangeIndicator rangeComp = null;
            if (addRangeIndicator)
            {
                GameObject rangeGo = new GameObject("RangeIndicator");
                rangeGo.transform.SetParent(root.transform, false);
                rangeGo.transform.localPosition = new Vector3(0f, 0.05f, 0f);
                LineRenderer lr = rangeGo.AddComponent<LineRenderer>();
                lr.useWorldSpace = false;
                lr.loop = true;
                lr.startWidth = 0.08f;
                lr.endWidth = 0.08f;
                Material rangeMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Art/Materials/Mat_RangeIndicator.mat");
                if (rangeMat != null) lr.sharedMaterial = rangeMat;
                rangeComp = rangeGo.AddComponent<RangeIndicator>();
                rangeGo.SetActive(false);
            }

            GameObject hpBarRoot = null;
            Image hpFillImage = null;
            if (addBarricadeObstacle)
            {
                BoxCollider col = root.AddComponent<BoxCollider>();
                col.center = new Vector3(0f, 0.7f, 0f);
                col.size = new Vector3(2.8f, 1.4f, 0.9f);

                NavMeshObstacle obs = root.AddComponent<NavMeshObstacle>();
                obs.shape = NavMeshObstacleShape.Box;
                obs.center = new Vector3(0f, 0.7f, 0f);
                obs.size = new Vector3(2.8f, 1.4f, 0.9f);
                obs.carving = true;
                obs.carveOnlyStationary = true;

                GameObject canvasGo = new GameObject("HpBarCanvas", typeof(RectTransform), typeof(Canvas));
                canvasGo.transform.SetParent(root.transform, false);
                canvasGo.transform.localPosition = new Vector3(0f, 2.0f, 0f);
                canvasGo.transform.localScale = Vector3.one * 0.012f;
                Canvas worldCanvas = canvasGo.GetComponent<Canvas>();
                worldCanvas.renderMode = RenderMode.WorldSpace;
                RectTransform wrt = canvasGo.GetComponent<RectTransform>();
                wrt.sizeDelta = new Vector2(180f, 24f);

                GameObject bg = new GameObject("Bg", typeof(RectTransform), typeof(Image));
                bg.transform.SetParent(canvasGo.transform, false);
                RectTransform bgrt = bg.GetComponent<RectTransform>();
                bgrt.anchorMin = Vector2.zero;
                bgrt.anchorMax = Vector2.one;
                bgrt.offsetMin = Vector2.zero;
                bgrt.offsetMax = Vector2.zero;
                bg.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.12f, 0.85f);

                GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
                fill.transform.SetParent(bg.transform, false);
                RectTransform frt = fill.GetComponent<RectTransform>();
                frt.anchorMin = Vector2.zero;
                frt.anchorMax = Vector2.one;
                frt.offsetMin = new Vector2(3f, 3f);
                frt.offsetMax = new Vector2(-3f, -3f);
                hpFillImage = fill.GetComponent<Image>();
                hpFillImage.color = new Color(0.28f, 0.88f, 0.38f, 1f);
                hpFillImage.type = Image.Type.Simple;

                hpBarRoot = canvasGo;
                hpBarRoot.SetActive(false);
            }

            T comp = root.AddComponent<T>();
            SerializedObject so = new SerializedObject(comp);
            SerializedProperty visProp = so.FindProperty("levelVisuals");
            visProp.arraySize = visuals.Length;
            for (int i = 0; i < visuals.Length; i++)
            {
                visProp.GetArrayElementAtIndex(i).objectReferenceValue = visuals[i];
            }

            if (rangeComp != null)
            {
                so.FindProperty("rangeIndicator").objectReferenceValue = rangeComp;
            }

            if (addBarricadeObstacle)
            {
                so.FindProperty("wallCollider").objectReferenceValue = root.GetComponent<BoxCollider>();
                so.FindProperty("hpBarRoot").objectReferenceValue = hpBarRoot;
                so.FindProperty("hpFillImage").objectReferenceValue = hpFillImage;
            }

            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
            return saved;
        }

        private static void FixTowerPrefabsOrientation()
        {
            string[] towerPaths =
            {
                $"{PrefabsDir}/Towers/Tower_Gunner.prefab",
                $"{PrefabsDir}/Towers/Tower_Sniper.prefab",
                $"{PrefabsDir}/Towers/Tower_Slow.prefab",
            };

            foreach (string path in towerPaths)
            {
                GameObject root = PrefabUtility.LoadPrefabContents(path);
                if (root == null) continue;
                Transform head = root.transform.Find("TurretHead");
                if (head != null)
                {
                    for (int i = 1; i <= 3; i++)
                    {
                        Transform vis = head.Find($"LevelVisual_{i}");
                        if (vis != null)
                        {
                            vis.localRotation = Quaternion.Euler(0f, 180f, 0f);
                        }
                    }
                }
                PrefabUtility.SaveAsPrefabAsset(root, path);
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void RemoveNavMeshObstacleFromEmptyBuildSlot()
        {
            string path = $"{PrefabsDir}/BuildSlot.prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            if (root == null) return;
            NavMeshObstacle obs = root.GetComponent<NavMeshObstacle>();
            if (obs != null) Object.DestroyImmediate(obs);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        private static void AddChokePointSlots(string levelPath, Vector3[] extraSlots)
        {
            LevelData level = AssetDatabase.LoadAssetAtPath<LevelData>(levelPath);
            if (level == null || extraSlots == null) return;

            List<Vector3> slots = level.slotPositions != null
                ? new List<Vector3>(level.slotPositions)
                : new List<Vector3>();

            foreach (Vector3 pos in extraSlots)
            {
                bool exists = false;
                for (int i = 0; i < slots.Count; i++)
                {
                    if (Vector3.Distance(slots[i], pos) < 0.75f)
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    slots.Add(pos);
                }
            }

            level.slotPositions = slots.ToArray();
            EditorUtility.SetDirty(level);
        }

        private static BuildSlot CreateOreSlotPrefab()
        {
            string path = $"{PrefabsDir}/OreSlot.prefab";
            int buildSlotLayer = LayerMask.NameToLayer("BuildSlot");
            Material matHighlight = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Art/Materials/Mat_SlotHighlight.mat");
            GameObject oreModel = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelsDir}/Model_OreNode.fbx");

            GameObject root = new GameObject("OreSlot");
            root.layer = buildSlotLayer >= 0 ? buildSlotLayer : 0;

            BoxCollider col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 0.2f, 0f);
            col.size = new Vector3(1.6f, 0.4f, 1.6f);

            NavMeshObstacle obs = root.AddComponent<NavMeshObstacle>();
            obs.carving = true;
            obs.center = new Vector3(0f, 0.25f, 0f);
            obs.size = new Vector3(1.4f, 0.5f, 1.4f);

            if (oreModel != null)
            {
                GameObject vis = (GameObject)PrefabUtility.InstantiatePrefab(oreModel);
                vis.name = "OreVisual";
                vis.transform.SetParent(root.transform, false);
            }

            GameObject highlight = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            highlight.name = "HighlightVisual";
            highlight.transform.SetParent(root.transform, false);
            highlight.transform.localPosition = new Vector3(0f, 0.04f, 0f);
            highlight.transform.localScale = new Vector3(1.9f, 0.04f, 1.9f);
            Object.DestroyImmediate(highlight.GetComponent<Collider>());
            if (matHighlight != null) highlight.GetComponent<MeshRenderer>().sharedMaterial = matHighlight;
            highlight.SetActive(false);

            GameObject anchor = new GameObject("TowerAnchor");
            anchor.transform.SetParent(root.transform, false);
            anchor.transform.localPosition = new Vector3(0f, 0.16f, 0f);

            BuildSlot slot = root.AddComponent<BuildSlot>();
            SerializedObject so = new SerializedObject(slot);
            so.FindProperty("towerAnchor").objectReferenceValue = anchor.transform;
            so.FindProperty("highlightVisual").objectReferenceValue = highlight;
            so.FindProperty("isOreNode").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return saved.GetComponent<BuildSlot>();
        }

        private static void UpdateLevelOreNodes(string levelPath, Vector3[] candidatePositions)
        {
            LevelData level = AssetDatabase.LoadAssetAtPath<LevelData>(levelPath);
            if (level == null) return;

            List<Vector3> valid = new List<Vector3>();
            foreach (Vector3 pos in candidatePositions)
            {
                if (IsPositionClear(level, pos))
                {
                    valid.Add(pos);
                }
            }

            level.oreNodePositions = valid.ToArray();
            EditorUtility.SetDirty(level);
        }

        private static bool IsPositionClear(LevelData level, Vector3 pos)
        {
            if (Vector3.Distance(pos, level.spawnPosition) < 2.5f) return false;
            if (Vector3.Distance(pos, level.basePosition) < 2.8f) return false;

            if (level.slotPositions != null)
            {
                foreach (Vector3 slot in level.slotPositions)
                {
                    if (Vector3.Distance(pos, slot) < 2.2f) return false;
                }
            }

            if (level.interiorWalls != null)
            {
                foreach (WallBlock wall in level.interiorWalls)
                {
                    float halfX = wall.scale.x * 0.5f + 1.1f;
                    float halfZ = wall.scale.z * 0.5f + 1.1f;
                    if (Mathf.Abs(pos.x - wall.position.x) < halfX && Mathf.Abs(pos.z - wall.position.z) < halfZ)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static Canvas FindHudCanvas()
        {
            HudUI hud = Object.FindAnyObjectByType<HudUI>();
            if (hud != null)
            {
                Canvas c = hud.GetComponentInParent<Canvas>();
                if (c != null) return c;
            }

            BuildPanelUI bp = Object.FindAnyObjectByType<BuildPanelUI>();
            return bp != null ? bp.GetComponentInParent<Canvas>() : null;
        }

        private static Transform FindSafeArea(Canvas canvas)
        {
            if (canvas == null) return null;
            Transform t = canvas.transform.Find("SafeAreaRoot") ?? canvas.transform.Find("SafeArea");
            if (t != null) return t;
            SafeAreaPanel panel = canvas.GetComponentInChildren<SafeAreaPanel>(true);
            return panel != null ? panel.transform : canvas.transform;
        }

        private static void FixTopBarAndControls(Sprite ringSprite, Sprite filledSprite)
        {
            Canvas canvas = FindHudCanvas();
            if (canvas == null)
            {
                Debug.LogError("[TopBar/Controls Check] Hud Canvas not found!");
                return;
            }

            Transform safeArea = FindSafeArea(canvas);

            Transform topBar = safeArea.Find("TopBar");
            if (topBar != null)
            {
                Transform enemiesTxt = topBar.Find("EnemiesText");
                if (enemiesTxt != null) enemiesTxt.gameObject.SetActive(false);

                Transform lvlTxt = topBar.Find("LevelText");
                if (lvlTxt != null) lvlTxt.gameObject.SetActive(false);

                Transform statsRowTf = topBar.Find("StatsRow");
                GameObject statsRow = statsRowTf != null ? statsRowTf.gameObject : new GameObject("StatsRow", typeof(RectTransform));
                statsRow.transform.SetParent(topBar, false);

                RectTransform srrt = statsRow.GetComponent<RectTransform>();
                srrt.anchorMin = new Vector2(0f, 0f);
                srrt.anchorMax = new Vector2(1f, 1f);
                srrt.offsetMin = new Vector2(16f, 4f);
                srrt.offsetMax = new Vector2(-360f, -4f);

                HorizontalLayoutGroup hlg = statsRow.GetComponent<HorizontalLayoutGroup>();
                if (hlg == null) hlg = statsRow.AddComponent<HorizontalLayoutGroup>();
                hlg.spacing = 10f;
                hlg.childAlignment = TextAnchor.MiddleLeft;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = true;
                hlg.childForceExpandHeight = true;

                string[] statNames = { "HeartsText", "BaseHpText", "GoldText", "ScoreText", "WaveText" };
                foreach (string statName in statNames)
                {
                    Transform tf = topBar.Find(statName) ?? statsRow.transform.Find(statName);
                    if (tf == null) continue;
                    tf.SetParent(statsRow.transform, false);
                    TMP_Text tmp = tf.GetComponent<TMP_Text>();
                    if (tmp != null)
                    {
                        tmp.enableAutoSizing = true;
                        tmp.fontSizeMin = 20f;
                        tmp.fontSizeMax = 36f;
                        tmp.alignment = TextAlignmentOptions.MidlineLeft;
                    }
                }
            }

            // Replace blurry VFX_SoftDot with crisp UI_CircleRing & UI_CircleFilled
            Transform joystick = safeArea.Find("VirtualJoystick");
            if (joystick != null)
            {
                Image bgImg = joystick.GetComponent<Image>();
                if (bgImg != null && ringSprite != null)
                {
                    bgImg.sprite = ringSprite;
                    bgImg.color = new Color(1f, 1f, 1f, 0.35f);
                }

                Transform handle = joystick.Find("Handle");
                if (handle != null)
                {
                    Image hImg = handle.GetComponent<Image>();
                    if (hImg != null && filledSprite != null)
                    {
                        hImg.sprite = filledSprite;
                        hImg.color = new Color(0.28f, 0.85f, 1f, 0.88f);
                    }
                }
            }

            Transform actions = safeArea.Find("HeroActionButtons") ?? safeArea.Find("ActionButtons");
            bool fireUpdated = false;
            bool dashUpdated = false;
            if (actions != null && filledSprite != null)
            {
                Transform fire = actions.Find("FireButton");
                if (fire != null && fire.GetComponent<Image>() != null)
                {
                    fire.GetComponent<Image>().sprite = filledSprite;
                    fireUpdated = true;
                }

                Transform dash = actions.Find("DashButton");
                if (dash != null && dash.GetComponent<Image>() != null)
                {
                    dash.GetComponent<Image>().sprite = filledSprite;
                    dashUpdated = true;
                }
            }

            Debug.Log($"[TopBar/Controls Check] safeArea={safeArea.name}, topBar={(topBar != null)}, joystick={(joystick != null)}, fire={fireUpdated}, dash={dashUpdated}");
        }

        private static RenderTexture EnsureUpgradePreviewStage()
        {
            string rtPath = "Assets/_Game/Art/UpgradePreviewRT.renderTexture";
            RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(rtPath);
            if (rt == null)
            {
                rt = new RenderTexture(512, 512, 16, RenderTextureFormat.ARGB32);
                AssetDatabase.CreateAsset(rt, rtPath);
            }

            GameObject oldStage = GameObject.Find("UpgradePreviewStage");
            if (oldStage != null) Object.DestroyImmediate(oldStage);

            GameObject stage = new GameObject("UpgradePreviewStage");
            stage.transform.position = new Vector3(500f, -500f, 500f);

            GameObject anchor = new GameObject("PreviewAnchor");
            anchor.transform.SetParent(stage.transform, false);
            anchor.transform.localPosition = Vector3.zero;

            GameObject camGo = new GameObject("PreviewCamera");
            camGo.transform.SetParent(stage.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 2.0f, -3.5f);
            camGo.transform.LookAt(anchor.transform.position + Vector3.up * 0.65f);

            Camera cam = camGo.AddComponent<Camera>();
            cam.targetTexture = rt;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.11f, 0.16f, 1f);
            cam.fieldOfView = 38f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 30f;

            GameObject lightGo = new GameObject("PreviewLight");
            lightGo.transform.SetParent(stage.transform, false);
            lightGo.transform.localPosition = new Vector3(1.5f, 2.6f, -2.5f);
            Light l = lightGo.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 12f;
            l.intensity = 8f;

            cam.enabled = false;
            return rt;
        }

        private static UpgradePreviewModalUI EnsureUpgradePreviewModal(TMP_FontAsset font, RenderTexture rt)
        {
            Canvas canvas = FindHudCanvas();
            if (canvas == null) return null;

            Transform safeArea = FindSafeArea(canvas);
            Transform oldOnCanvas = canvas.transform.Find("UpgradePreviewModal");
            if (oldOnCanvas != null) Object.DestroyImmediate(oldOnCanvas.gameObject);
            Transform oldModal = safeArea.Find("UpgradePreviewModal");
            if (oldModal != null) Object.DestroyImmediate(oldModal.gameObject);

            GameObject modalGo = new GameObject("UpgradePreviewModal", typeof(RectTransform), typeof(Image), typeof(UpgradePreviewModalUI));
            modalGo.transform.SetParent(safeArea, false);
            RectTransform mrt = modalGo.GetComponent<RectTransform>();
            mrt.anchorMin = Vector2.zero;
            mrt.anchorMax = Vector2.one;
            mrt.offsetMin = Vector2.zero;
            mrt.offsetMax = Vector2.zero;
            modalGo.GetComponent<Image>().color = new Color(0.04f, 0.06f, 0.09f, 0.84f);

            GameObject card = new GameObject("Card", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(modalGo.transform, false);
            RectTransform crt = card.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = new Vector2(960f, 580f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.14f, 0.20f, 0.98f);

            TMP_Text titleTxt = CreateText("TitleText", card.transform, font, "Upgrade Preview", 40f,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(24f, -84f), new Vector2(-24f, -16f), TextAlignmentOptions.Center);

            GameObject rawGo = new GameObject("PreviewImage", typeof(RectTransform), typeof(RawImage));
            rawGo.transform.SetParent(card.transform, false);
            RectTransform rrt = rawGo.GetComponent<RectTransform>();
            rrt.anchorMin = new Vector2(0f, 0.5f);
            rrt.anchorMax = new Vector2(0f, 0.5f);
            rrt.anchoredPosition = new Vector2(205f, 10f);
            rrt.sizeDelta = new Vector2(330f, 330f);
            RawImage raw = rawGo.GetComponent<RawImage>();
            raw.texture = rt;

            TMP_Text curTxt = CreateText("CurrentStatsText", card.transform, font, "Current", 36f,
                new Vector2(0.42f, 0.52f), new Vector2(0.96f, 0.84f), Vector2.zero, Vector2.zero, TextAlignmentOptions.TopLeft);
            curTxt.color = new Color(0.82f, 0.86f, 0.92f);

            TMP_Text nextTxt = CreateText("NextStatsText", card.transform, font, "Next", 36f,
                new Vector2(0.42f, 0.22f), new Vector2(0.96f, 0.50f), Vector2.zero, Vector2.zero, TextAlignmentOptions.TopLeft);
            nextTxt.color = new Color(0.45f, 0.95f, 0.58f);

            Button confirmBtn = CreateModalButton("ConfirmButton", card.transform, font, "Upgrade", new Color(0.18f, 0.65f, 0.34f),
                new Vector2(0.55f, 0f), new Vector2(0.55f, 0f), new Vector2(0f, 75f), new Vector2(260f, 120f), out TMP_Text confirmLbl);
            Button cancelBtn = CreateModalButton("CancelButton", card.transform, font, "Cancel", new Color(0.45f, 0.25f, 0.28f),
                new Vector2(0.84f, 0f), new Vector2(0.84f, 0f), new Vector2(0f, 75f), new Vector2(220f, 120f), out _);

            Transform anchor = GameObject.Find("UpgradePreviewStage/PreviewAnchor")?.transform;
            Camera previewCam = GameObject.Find("UpgradePreviewStage/PreviewCamera")?.GetComponent<Camera>();

            UpgradePreviewModalUI modal = modalGo.GetComponent<UpgradePreviewModalUI>();
            SerializedObject mso = new SerializedObject(modal);
            mso.FindProperty("modalRoot").objectReferenceValue = modalGo;
            mso.FindProperty("titleText").objectReferenceValue = titleTxt;
            mso.FindProperty("currentStatsText").objectReferenceValue = curTxt;
            mso.FindProperty("nextStatsText").objectReferenceValue = nextTxt;
            mso.FindProperty("previewImage").objectReferenceValue = raw;
            mso.FindProperty("confirmButton").objectReferenceValue = confirmBtn;
            mso.FindProperty("confirmButtonLabel").objectReferenceValue = confirmLbl;
            mso.FindProperty("cancelButton").objectReferenceValue = cancelBtn;
            mso.FindProperty("previewCamera").objectReferenceValue = previewCam;
            mso.FindProperty("previewAnchor").objectReferenceValue = anchor;
            mso.ApplyModifiedPropertiesWithoutUndo();

            modalGo.SetActive(false);
            return modal;
        }

        private static void UpdateBuildPanel(TMP_FontAsset font, UpgradePreviewModalUI modal, BuildingData[] buildings)
        {
            Canvas canvas = FindHudCanvas();
            if (canvas == null)
            {
                Debug.LogError("[BuildPanel Check] Hud Canvas not found!");
                return;
            }

            BuildPanelUI buildPanel = canvas.GetComponent<BuildPanelUI>();
            Transform safeArea = FindSafeArea(canvas);
            Transform buildRoot = safeArea.Find("BuildPanelRoot") ?? canvas.transform.Find("BuildPanelRoot");
            Transform buildGroup = buildRoot != null ? buildRoot.Find("BuildGroup") : null;
            if (buildPanel == null || buildRoot == null || buildGroup == null)
            {
                Debug.LogError($"[BuildPanel Check] Missing ref: buildPanel={(buildPanel != null)}, buildRoot={(buildRoot != null)}, buildGroup={(buildGroup != null)}");
                return;
            }

            RectTransform brt = buildRoot.GetComponent<RectTransform>();
            brt.offsetMin = new Vector2(-380f, 18f);
            brt.offsetMax = new Vector2(380f, 174f);

            RectTransform bgrt = buildGroup.GetComponent<RectTransform>();
            bgrt.anchorMin = Vector2.zero;
            bgrt.anchorMax = Vector2.one;
            bgrt.offsetMin = Vector2.zero;
            bgrt.offsetMax = Vector2.zero;

            HorizontalLayoutGroup hlg = buildGroup.GetComponent<HorizontalLayoutGroup>();
            if (hlg == null) hlg = buildGroup.gameObject.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f;
            hlg.padding = new RectOffset(12, 12, 10, 10);
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            // Ensure 5 build buttons exist
            List<Button> buttons = new List<Button>();
            List<TMP_Text> labels = new List<TMP_Text>();

            for (int i = 0; i < buildGroup.childCount; i++)
            {
                Button btn = buildGroup.GetChild(i).GetComponent<Button>();
                if (btn != null)
                {
                    TMP_Text lbl = btn.GetComponentInChildren<TMP_Text>(true);
                    if (lbl != null)
                    {
                        lbl.enableAutoSizing = true;
                        lbl.fontSizeMin = 18f;
                        lbl.fontSizeMax = 28f;
                    }
                    buttons.Add(btn);
                    labels.Add(lbl);
                }
            }

            while (buttons.Count < 5)
            {
                int idx = buttons.Count + 1;
                Button btn = CreateModalButton($"BuildBtn_{idx}", buildGroup, font, $"Build {idx}",
                    new Color(0.20f, 0.28f, 0.40f), Vector2.zero, Vector2.one, Vector2.zero, new Vector2(140f, 120f), out TMP_Text lbl);
                lbl.fontSize = 24f;
                lbl.enableAutoSizing = true;
                lbl.fontSizeMin = 18f;
                lbl.fontSizeMax = 28f;
                buttons.Add(btn);
                labels.Add(lbl);
            }

            SerializedObject bpso = new SerializedObject(buildPanel);
            bpso.FindProperty("upgradePreviewModal").objectReferenceValue = modal;

            SerializedProperty bArr = bpso.FindProperty("buildButtons");
            bArr.arraySize = buttons.Count;
            SerializedProperty lArr = bpso.FindProperty("buildButtonLabels");
            lArr.arraySize = labels.Count;

            for (int i = 0; i < buttons.Count; i++)
            {
                bArr.GetArrayElementAtIndex(i).objectReferenceValue = buttons[i];
                lArr.GetArrayElementAtIndex(i).objectReferenceValue = labels[i];
            }

            SerializedProperty availB = bpso.FindProperty("availableBuildings");
            availB.arraySize = buildings.Length;
            for (int i = 0; i < buildings.Length; i++)
            {
                availB.GetArrayElementAtIndex(i).objectReferenceValue = buildings[i];
            }

            bpso.ApplyModifiedPropertiesWithoutUndo();
            Debug.Log($"[BuildPanel Check] buttons={buttons.Count}, buildings={buildings.Length}, modal={(modal != null ? modal.name : "null")}");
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

        private static TMP_Text CreateText(
            string name, Transform parent, TMP_FontAsset font, string text, float size,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, TextAlignmentOptions align)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            TMP_Text tmp = go.GetComponent<TMP_Text>();
            if (font != null) tmp.font = font;
            tmp.text = text;
            tmp.fontSize = size;
            tmp.alignment = align;
            tmp.color = Color.white;
            return tmp;
        }

        private static Button CreateModalButton(
            string name, Transform parent, TMP_FontAsset font, string label, Color bgColor,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta, out TMP_Text tmp)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            go.GetComponent<Image>().color = bgColor;

            tmp = CreateText("Label", go.transform, font, label, 36f, Vector2.zero, Vector2.one,
                new Vector2(8f, 4f), new Vector2(-8f, -4f), TextAlignmentOptions.Center);
            return go.GetComponent<Button>();
        }
    }
}
