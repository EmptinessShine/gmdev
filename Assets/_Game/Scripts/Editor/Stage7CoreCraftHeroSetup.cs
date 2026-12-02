using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TD.Core;
using TD.Data;
using TD.Towers;
using TD.UI;
using TD.VFX;

namespace TD.EditorTools
{
    public static class Stage7CoreCraftHeroSetup
    {
        private const string HeroFbxPath = "Assets/_Game/Art/Models/Hero_Engineer.fbx";
        private const string HeroControllerPath = "Assets/_Game/Art/Models/Hero_Animator.controller";
        private const string HeroMatsDir = "Assets/_Game/Art/Materials/Hero";
        private const string HitFlashShaderPath = "Assets/_Game/Art/Shaders/SG_HitFlash.shadergraph";
        private const string PlayerDataPath = "Assets/_Game/Data/PlayerData.asset";
        private const string PlayerPrefabPath = "Assets/_Game/Prefabs/Player_Hero.prefab";
        private const string SoftDotPath = "Assets/_Game/Art/VFX_SoftDot.png";
        private const string WhiteSpritePath = "Assets/_Game/Art/UI_White.png";
        private const string MainMenuScenePath = "Assets/_Game/Scenes/MainMenu.unity";
        private const string GameplayScenePath = "Assets/_Game/Scenes/Gameplay.unity";

        [MenuItem("Tools/CoreCraft/Build Step 1-2 (A8-9 UI + Rigged Hero)")]
        public static void BuildStep1And2()
        {
            AssetDatabase.Refresh();

            ConfigureHeroFbxImport();
            AnimatorController heroAnim = CreateOrUpdateHeroAnimator();
            Dictionary<string, Material> heroMats = CreateHeroMaterials();
            PlayerData playerData = CreateOrUpdatePlayerData();
            PlayerController heroPrefab = CreateOrUpdateHeroPrefab(playerData, heroAnim, heroMats);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            UpdateMainMenuA89();
            UpdateGameplayA89AndHero();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("CoreCraft Step 1-2 setup complete!");
        }

        private static void ConfigureHeroFbxImport()
        {
            ModelImporter importer = AssetImporter.GetAtPath(HeroFbxPath) as ModelImporter;
            if (importer == null)
            {
                Debug.LogError($"Hero FBX not found at {HeroFbxPath}");
                return;
            }

            importer.animationType = ModelImporterAnimationType.Generic;
            importer.importAnimation = true;
            ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
            if (clips != null && clips.Length > 0)
            {
                for (int i = 0; i < clips.Length; i++)
                {
                    clips[i].loopTime = true;
                }
                importer.clipAnimations = clips;
            }
            importer.SaveAndReimport();
        }

        private static AnimatorController CreateOrUpdateHeroAnimator()
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(HeroControllerPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(HeroControllerPath);
            }

            bool hasSpeed = false;
            foreach (AnimatorControllerParameter p in controller.parameters)
            {
                if (p.name == "Speed") { hasSpeed = true; break; }
            }
            if (!hasSpeed) controller.AddParameter("Speed", AnimatorControllerParameterType.Float);

            AnimationClip idleClip = null;
            AnimationClip runClip = null;
            foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(HeroFbxPath))
            {
                if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                {
                    if (clip.name.ToLower().Contains("idle")) idleClip = clip;
                    else if (clip.name.ToLower().Contains("run")) runClip = clip;
                }
            }

            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            foreach (ChildAnimatorState s in sm.states)
            {
                sm.RemoveState(s.state);
            }

            AnimatorState idleState = sm.AddState("Idle");
            idleState.motion = idleClip;
            sm.defaultState = idleState;

            AnimatorState runState = sm.AddState("Run");
            runState.motion = runClip;

            AnimatorStateTransition toRun = idleState.AddTransition(runState);
            toRun.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            toRun.hasExitTime = false;
            toRun.duration = 0.12f;

            AnimatorStateTransition toIdle = runState.AddTransition(idleState);
            toIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
            toIdle.hasExitTime = false;
            toIdle.duration = 0.12f;

            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static Dictionary<string, Material> CreateHeroMaterials()
        {
            Directory.CreateDirectory(HeroMatsDir);
            Shader hfShader = AssetDatabase.LoadAssetAtPath<Shader>(HitFlashShaderPath) ?? Shader.Find("Universal Render Pipeline/Lit");

            return new Dictionary<string, Material>
            {
                ["M_HeroArmor"] = MakeHeroMat("M_HeroArmor", hfShader, new Color(0.84f, 0.88f, 0.94f), 0.55f),
                ["M_HeroSuit"] = MakeHeroMat("M_HeroSuit", hfShader, new Color(0.18f, 0.21f, 0.26f), 0.35f),
                ["M_HeroAccent"] = MakeHeroMat("M_HeroAccent", hfShader, new Color(0.95f, 0.46f, 0.14f), 0.50f),
                ["M_HeroVisor"] = MakeHeroMat("M_HeroVisor", hfShader, new Color(0.30f, 0.95f, 1.00f), 0.90f)
            };
        }

        private static Material MakeHeroMat(string name, Shader shader, Color color, float smoothness)
        {
            string path = $"{HeroMatsDir}/{name}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (mat.shader != shader)
            {
                mat.shader = shader;
            }

            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_FlashColor")) mat.SetColor("_FlashColor", new Color(2f, 2f, 2f, 1f));
            if (mat.HasProperty("_FlashAmount")) mat.SetFloat("_FlashAmount", 0f);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static PlayerData CreateOrUpdatePlayerData()
        {
            PlayerData pd = AssetDatabase.LoadAssetAtPath<PlayerData>(PlayerDataPath);
            if (pd == null)
            {
                pd = ScriptableObject.CreateInstance<PlayerData>();
                AssetDatabase.CreateAsset(pd, PlayerDataPath);
            }

            pd.maxHp = 5;
            pd.respawnTime = 3.0f;
            pd.invulnDuration = 0.8f;
            pd.moveSpeed = 5.8f;
            pd.dashSpeed = 13.5f;
            pd.dashDuration = 0.22f;
            pd.dashCooldown = 2.5f;
            pd.arenaBoundsMin = new Vector2(-10.2f, -6.2f);
            pd.arenaBoundsMax = new Vector2(10.2f, 6.2f);
            pd.attackRange = 7.5f;
            pd.fireRate = 3.2f;
            pd.damage = 14f;
            pd.projectileSpeed = 22f;
            EditorUtility.SetDirty(pd);
            return pd;
        }

        private static PlayerController CreateOrUpdateHeroPrefab(
            PlayerData playerData, AnimatorController animController, Dictionary<string, Material> matMap)
        {
            GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(HeroFbxPath);
            Projectile projPrefab = AssetDatabase.LoadAssetAtPath<Projectile>("Assets/_Game/Prefabs/Projectiles/Projectile_Basic.prefab");

            GameObject root = new GameObject("Player_Hero");
            CharacterController cc = root.AddComponent<CharacterController>();
            cc.center = new Vector3(0f, 0.92f, 0f);
            cc.radius = 0.42f;
            cc.height = 1.84f;

            PlayerController pc = root.AddComponent<PlayerController>();
            HitFlash hf = root.AddComponent<HitFlash>();

            GameObject modelRoot = Object.Instantiate(fbx, root.transform, false);
            modelRoot.name = "ModelRoot";
            modelRoot.transform.localPosition = Vector3.zero;
            modelRoot.transform.localRotation = Quaternion.identity;

            Renderer primaryRenderer = null;
            foreach (Renderer r in modelRoot.GetComponentsInChildren<Renderer>(true))
            {
                if (primaryRenderer == null) primaryRenderer = r;
                Material[] mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null) continue;
                    string key = mats[i].name.Replace(" (Instance)", "").Trim();
                    if (matMap.TryGetValue(key, out Material mapped)) mats[i] = mapped;
                }
                r.sharedMaterials = mats;
            }

            Animator anim = modelRoot.GetComponent<Animator>();
            if (anim == null) anim = modelRoot.AddComponent<Animator>();
            anim.runtimeAnimatorController = animController;
            anim.applyRootMotion = false;

            GameObject firePoint = new GameObject("FirePoint");
            firePoint.transform.SetParent(root.transform, false);
            firePoint.transform.localPosition = new Vector3(0.40f, 1.05f, 0.55f);

            SerializedObject hfSo = new SerializedObject(hf);
            hfSo.FindProperty("targetRenderer").objectReferenceValue = primaryRenderer;
            hfSo.FindProperty("flashDuration").floatValue = 0.12f;
            hfSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject pcSo = new SerializedObject(pc);
            pcSo.FindProperty("data").objectReferenceValue = playerData;
            pcSo.FindProperty("projectilePrefab").objectReferenceValue = projPrefab;
            pcSo.FindProperty("firePoint").objectReferenceValue = firePoint.transform;
            pcSo.FindProperty("enemyLayer").intValue = LayerMask.GetMask("Enemy");
            pcSo.FindProperty("animator").objectReferenceValue = anim;
            pcSo.FindProperty("modelRoot").objectReferenceValue = modelRoot;
            pcSo.FindProperty("hitFlash").objectReferenceValue = hf;
            pcSo.ApplyModifiedPropertiesWithoutUndo();

            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
            Object.DestroyImmediate(root);
            return saved.GetComponent<PlayerController>();
        }

        private static Sprite EnsureSprite(string path)
        {
            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null && ti.textureType != TextureImporterType.Sprite)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void UpdateMainMenuA89()
        {
            var scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            Sprite whiteSprite = EnsureSprite(WhiteSpritePath);
            TMP_FontAsset font = GetDefaultFont();
            GameObject canvasGo = GameObject.Find("Canvas");
            if (canvasGo == null) return;

            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 1f;
            }

            RectTransform safeArea = EnsureSafeArea(canvasGo.transform);

            ReparentToSafeArea(canvasGo.transform, "TitleText", safeArea);
            ReparentToSafeArea(canvasGo.transform, "SaveInfoText", safeArea);
            ReparentToSafeArea(canvasGo.transform, "Btn_Level_1", safeArea);
            ReparentToSafeArea(canvasGo.transform, "Btn_Level_2", safeArea);
            ReparentToSafeArea(canvasGo.transform, "Btn_Level_3", safeArea);
            ReparentToSafeArea(canvasGo.transform, "ResetProgressButton", safeArea);
            ReparentToSafeArea(canvasGo.transform, "SettingsButton", safeArea);

            Transform titleTf = safeArea.Find("TitleText");
            if (titleTf != null)
            {
                TMP_Text t = titleTf.GetComponent<TMP_Text>();
                t.text = "CORECRAFT";
                t.fontSize = 74f;
                titleTf.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -95f);
            }

            Transform infoTf = safeArea.Find("SaveInfoText");
            if (infoTf != null)
            {
                TMP_Text t = infoTf.GetComponent<TMP_Text>();
                t.fontSize = 36f;
                RectTransform rt = infoTf.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(0f, -170f);
                rt.sizeDelta = new Vector2(1000f, 60f);
            }

            Transform oldPlay = safeArea.Find("PlayButton");
            if (oldPlay != null) Object.DestroyImmediate(oldPlay.gameObject);
            Button playBtn = CreateButton("PlayButton", safeArea, font, whiteSprite, "PLAY", 42f, new Color(0.18f, 0.58f, 0.32f), out _);
            RectTransform prt = playBtn.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.5f, 0.5f);
            prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.anchoredPosition = new Vector2(0f, 175f);
            prt.sizeDelta = new Vector2(380f, 124f);

            for (int i = 1; i <= 3; i++)
            {
                Transform lvl = safeArea.Find($"Btn_Level_{i}");
                if (lvl == null) continue;
                RectTransform lrt = lvl.GetComponent<RectTransform>();
                lrt.anchoredPosition = new Vector2((i - 2) * 410f, -20f);
                lrt.sizeDelta = new Vector2(360f, 165f);
                TMP_Text lbl = lvl.GetComponentInChildren<TMP_Text>();
                if (lbl != null) lbl.fontSize = 36f;
            }

            Transform resetTf = safeArea.Find("ResetProgressButton");
            if (resetTf != null)
            {
                RectTransform rrt = resetTf.GetComponent<RectTransform>();
                rrt.anchoredPosition = new Vector2(-340f, 95f);
                rrt.sizeDelta = new Vector2(300f, 120f);
                TMP_Text lbl = resetTf.GetComponentInChildren<TMP_Text>();
                if (lbl != null) lbl.fontSize = 34f;
            }

            Transform settingsTf = safeArea.Find("SettingsButton");
            if (settingsTf != null)
            {
                RectTransform srt = settingsTf.GetComponent<RectTransform>();
                srt.anchoredPosition = new Vector2(0f, 95f);
                srt.sizeDelta = new Vector2(280f, 120f);
                TMP_Text lbl = settingsTf.GetComponentInChildren<TMP_Text>();
                if (lbl != null) lbl.fontSize = 36f;
            }

            Transform oldQuit = safeArea.Find("QuitButton");
            if (oldQuit != null) Object.DestroyImmediate(oldQuit.gameObject);
            Button quitBtn = CreateButton("QuitButton", safeArea, font, whiteSprite, "Quit", 36f, new Color(0.45f, 0.22f, 0.26f), out _);
            RectTransform qrt = quitBtn.GetComponent<RectTransform>();
            qrt.anchorMin = new Vector2(0.5f, 0f);
            qrt.anchorMax = new Vector2(0.5f, 0f);
            qrt.anchoredPosition = new Vector2(320f, 95f);
            qrt.sizeDelta = new Vector2(260f, 120f);

            MainMenuUI menuUi = canvasGo.GetComponent<MainMenuUI>();
            if (menuUi != null)
            {
                SerializedObject mso = new SerializedObject(menuUi);
                mso.FindProperty("playButton").objectReferenceValue = playBtn;
                mso.FindProperty("quitButton").objectReferenceValue = quitBtn;
                mso.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
        }

        private static void UpdateGameplayA89AndHero()
        {
            var scene = EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);
            PlayerController heroPrefab = AssetDatabase.LoadAssetAtPath<PlayerController>(PlayerPrefabPath);
            Sprite softDotSprite = EnsureSprite(SoftDotPath);
            TMP_FontAsset font = GetDefaultFont();

            // Hero instance
            GameObject oldHero = GameObject.Find("Player_Hero");
            if (oldHero != null) Object.DestroyImmediate(oldHero);
            PlayerController hero = PrefabUtility.InstantiatePrefab(heroPrefab) as PlayerController;
            hero.name = "Player_Hero";
            hero.transform.position = new Vector3(0f, 0f, 0f);

            // CameraRig + CameraFollow
            Camera cam = Camera.main;
            GameObject rig = GameObject.Find("CameraRig");
            if (rig == null) rig = new GameObject("CameraRig");
            CameraFollow follow = rig.GetComponent<CameraFollow>();
            if (follow == null) follow = rig.AddComponent<CameraFollow>();
            SerializedObject fso = new SerializedObject(follow);
            fso.FindProperty("target").objectReferenceValue = hero.transform;
            fso.ApplyModifiedPropertiesWithoutUndo();

            if (cam != null)
            {
                rig.transform.position = new Vector3(0f, 13.5f, -9.2f);
                cam.transform.SetParent(rig.transform, false);
                cam.transform.localPosition = Vector3.zero;
                cam.transform.localRotation = Quaternion.Euler(55f, 0f, 0f);
                cam.fieldOfView = 48f;
            }

            // Canvas A8-9
            GameObject canvasGo = GameObject.Find("Canvas");
            if (canvasGo != null)
            {
                CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
                if (scaler != null)
                {
                    scaler.referenceResolution = new Vector2(1920f, 1080f);
                    scaler.matchWidthOrHeight = 1f;
                }

                RectTransform safeArea = EnsureSafeArea(canvasGo.transform);
                ReparentToSafeArea(canvasGo.transform, "TopBar", safeArea);
                ReparentToSafeArea(canvasGo.transform, "BuildPanelRoot", safeArea);
                ReparentToSafeArea(canvasGo.transform, "FpsCounter", safeArea);

                Transform topBar = safeArea.Find("TopBar");
                HudUI hud = canvasGo.GetComponent<HudUI>();
                if (topBar != null && hud != null)
                {
                    RectTransform tbrt = topBar.GetComponent<RectTransform>();
                    tbrt.offsetMin = new Vector2(0f, -124f);
                    tbrt.offsetMax = Vector2.zero;

                    TMP_Text heartsTxt = EnsureTopText(topBar, "HeartsText", font, "HP: 5/5", 36f, 20f, 220f, new Color(1f, 0.45f, 0.48f));
                    SetTopText(topBar, "BaseHpText", "Base: 20", 36f, 230f, 440f);
                    SetTopText(topBar, "GoldText", "Ore: 110", 36f, 450f, 670f);
                    TMP_Text scoreTxt = EnsureTopText(topBar, "ScoreText", font, "Score: 0", 36f, 680f, 940f, new Color(1f, 0.90f, 0.40f));
                    SetTopText(topBar, "EnemiesText", "Foes: 0", 36f, 950f, 1170f);
                    SetTopText(topBar, "WaveText", "W 1/5", 36f, 1180f, 1340f);

                    Transform lvlTf = topBar.Find("LevelText");
                    if (lvlTf != null) lvlTf.gameObject.SetActive(false);

                    Transform juiceBtn = topBar.Find("JuiceToggleButton");
                    if (juiceBtn != null)
                    {
                        RectTransform jrt = juiceBtn.GetComponent<RectTransform>();
                        jrt.anchoredPosition = new Vector2(-190f, 0f);
                        jrt.sizeDelta = new Vector2(160f, 120f);
                        TMP_Text jlbl = juiceBtn.GetComponentInChildren<TMP_Text>();
                        if (jlbl != null) jlbl.fontSize = 32f;
                    }

                    Transform pauseBtn = topBar.Find("PauseButton");
                    if (pauseBtn != null)
                    {
                        RectTransform prt = pauseBtn.GetComponent<RectTransform>();
                        prt.anchoredPosition = new Vector2(-16f, 0f);
                        prt.sizeDelta = new Vector2(160f, 120f);
                        TMP_Text plbl = pauseBtn.GetComponentInChildren<TMP_Text>();
                        if (plbl != null) plbl.fontSize = 34f;
                    }

                    // Bottom-Left Virtual Joystick
                    Transform oldJoy = safeArea.Find("VirtualJoystick");
                    if (oldJoy != null) Object.DestroyImmediate(oldJoy.gameObject);
                    VirtualJoystick joystick = CreateJoystick(safeArea, softDotSprite);

                    // Bottom-Right Fire & Dash Buttons (>= 120x120)
                    Transform oldActions = safeArea.Find("HeroActionButtons");
                    if (oldActions != null) Object.DestroyImmediate(oldActions.gameObject);
                    GameObject actionsGo = new GameObject("HeroActionButtons", typeof(RectTransform));
                    actionsGo.transform.SetParent(safeArea, false);
                    RectTransform art = actionsGo.GetComponent<RectTransform>();
                    art.anchorMin = new Vector2(1f, 0f);
                    art.anchorMax = new Vector2(1f, 0f);
                    art.pivot = new Vector2(1f, 0f);
                    art.anchoredPosition = new Vector2(-28f, 24f);
                    art.sizeDelta = new Vector2(340f, 180f);

                    Button fireBtnObj = CreateButton("FireButton", actionsGo.transform, font, softDotSprite, "FIRE", 36f, new Color(0.90f, 0.45f, 0.14f, 0.92f), out _);
                    HoldActionButton holdFire = fireBtnObj.gameObject.AddComponent<HoldActionButton>();
                    RectTransform frt = fireBtnObj.GetComponent<RectTransform>();
                    frt.anchorMin = new Vector2(1f, 0f);
                    frt.anchorMax = new Vector2(1f, 0f);
                    frt.pivot = new Vector2(1f, 0f);
                    frt.anchoredPosition = Vector2.zero;
                    frt.sizeDelta = new Vector2(160f, 160f);

                    Button dashBtn = CreateButton("DashButton", actionsGo.transform, font, softDotSprite, "DASH", 34f, new Color(0.18f, 0.62f, 0.85f, 0.92f), out TMP_Text dashLbl);
                    RectTransform drt = dashBtn.GetComponent<RectTransform>();
                    drt.anchorMin = new Vector2(0f, 0f);
                    drt.anchorMax = new Vector2(0f, 0f);
                    drt.pivot = new Vector2(0f, 0f);
                    drt.anchoredPosition = new Vector2(0f, 10f);
                    drt.sizeDelta = new Vector2(138f, 138f);

                    // BuildPanel centered cleanly between Joystick and Action Buttons
                    Transform buildRoot = safeArea.Find("BuildPanelRoot");
                    if (buildRoot != null)
                    {
                        RectTransform brt = buildRoot.GetComponent<RectTransform>();
                        brt.offsetMin = new Vector2(-380f, 18f);
                        brt.offsetMax = new Vector2(380f, 174f);
                    }

                    // FPS Counter below TopBar right edge
                    Transform fpsTf = safeArea.Find("FpsCounter");
                    if (fpsTf != null)
                    {
                        RectTransform fpsRt = fpsTf.GetComponent<RectTransform>();
                        fpsRt.pivot = new Vector2(1f, 1f);
                        fpsRt.anchorMin = new Vector2(1f, 1f);
                        fpsRt.anchorMax = new Vector2(1f, 1f);
                        fpsRt.anchoredPosition = new Vector2(-20f, -134f);
                        fpsRt.sizeDelta = new Vector2(200f, 48f);
                        TMP_Text ft = fpsTf.GetComponent<TMP_Text>();
                        if (ft != null)
                        {
                            ft.fontSize = 34f;
                            ft.alignment = TextAlignmentOptions.TopRight;
                        }
                    }

                    // Bind Hero controls & HudUI
                    SerializedObject hso = new SerializedObject(hud);
                    hso.FindProperty("heartsText").objectReferenceValue = heartsTxt;
                    hso.FindProperty("scoreText").objectReferenceValue = scoreTxt;
                    hso.FindProperty("dashButton").objectReferenceValue = dashBtn;
                    hso.FindProperty("dashButtonLabel").objectReferenceValue = dashLbl;
                    hso.ApplyModifiedPropertiesWithoutUndo();

                    SerializedObject pso = new SerializedObject(hero);
                    pso.FindProperty("joystick").objectReferenceValue = joystick;
                    pso.FindProperty("fireButton").objectReferenceValue = holdFire;
                    pso.ApplyModifiedPropertiesWithoutUndo();
                }

                // Keep modals at top of Canvas render order
                foreach (string modal in new[] { "PausePanel", "WinPanel", "LosePanel" })
                {
                    Transform m = canvasGo.transform.Find(modal);
                    if (m != null) m.SetAsLastSibling();
                }
            }

            EditorSceneManager.SaveScene(scene, GameplayScenePath);
        }

        private static RectTransform EnsureSafeArea(Transform canvasTf)
        {
            Transform existing = canvasTf.Find("SafeAreaRoot");
            if (existing != null) return existing.GetComponent<RectTransform>();

            GameObject go = new GameObject("SafeAreaRoot", typeof(RectTransform), typeof(SafeAreaPanel));
            go.transform.SetParent(canvasTf, false);
            go.transform.SetAsFirstSibling();
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        private static void ReparentToSafeArea(Transform canvasTf, string childName, Transform safeArea)
        {
            Transform child = canvasTf.Find(childName);
            if (child != null) child.SetParent(safeArea, false);
        }

        private static TMP_Text EnsureTopText(Transform topBar, string name, TMP_FontAsset font, string text, float size, float left, float right, Color color)
        {
            Transform tf = topBar.Find(name);
            TMP_Text tmp;
            if (tf == null)
            {
                GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
                go.transform.SetParent(topBar, false);
                tmp = go.GetComponent<TextMeshProUGUI>();
                if (font != null) tmp.font = font;
            }
            else
            {
                tmp = tf.GetComponent<TMP_Text>();
            }

            RectTransform rt = tmp.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.offsetMin = new Vector2(left, 0f);
            rt.offsetMax = new Vector2(right, 0f);
            tmp.text = text;
            tmp.fontSize = size;
            tmp.alignment = TextAlignmentOptions.Left;
            tmp.color = color;
            return tmp;
        }

        private static void SetTopText(Transform topBar, string name, string text, float size, float left, float right)
        {
            Transform tf = topBar.Find(name);
            if (tf == null) return;
            TMP_Text tmp = tf.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.text = text;
                tmp.fontSize = size;
            }
            RectTransform rt = tf.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.offsetMin = new Vector2(left, 0f);
            rt.offsetMax = new Vector2(right, 0f);
        }

        private static VirtualJoystick CreateJoystick(Transform parent, Sprite circleSprite)
        {
            GameObject bg = new GameObject("VirtualJoystick", typeof(RectTransform), typeof(Image), typeof(VirtualJoystick));
            bg.transform.SetParent(parent, false);
            RectTransform bgrt = bg.GetComponent<RectTransform>();
            bgrt.anchorMin = new Vector2(0f, 0f);
            bgrt.anchorMax = new Vector2(0f, 0f);
            bgrt.pivot = new Vector2(0f, 0f);
            bgrt.anchoredPosition = new Vector2(28f, 24f);
            bgrt.sizeDelta = new Vector2(240f, 240f);
            Image bgImg = bg.GetComponent<Image>();
            bgImg.sprite = circleSprite;
            bgImg.color = new Color(0.85f, 0.92f, 1f, 0.28f);

            GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handle.transform.SetParent(bg.transform, false);
            RectTransform hrt = handle.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0.5f, 0.5f);
            hrt.anchorMax = new Vector2(0.5f, 0.5f);
            hrt.anchoredPosition = Vector2.zero;
            hrt.sizeDelta = new Vector2(110f, 110f);
            Image hImg = handle.GetComponent<Image>();
            hImg.sprite = circleSprite;
            hImg.color = new Color(0.35f, 0.92f, 1f, 0.85f);
            hImg.raycastTarget = false;

            VirtualJoystick joy = bg.GetComponent<VirtualJoystick>();
            SerializedObject so = new SerializedObject(joy);
            so.FindProperty("background").objectReferenceValue = bgrt;
            so.FindProperty("handle").objectReferenceValue = hrt;
            so.ApplyModifiedPropertiesWithoutUndo();
            return joy;
        }

        private static Button CreateButton(
            string name, Transform parent, TMP_FontAsset font, Sprite sprite, string label, float size, Color bgColor, out TMP_Text outLabel)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            if (sprite != null) img.sprite = sprite;
            img.color = bgColor;
            Button btn = go.GetComponent<Button>();

            GameObject lblGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            lblGo.transform.SetParent(go.transform, false);
            RectTransform rt = lblGo.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(8f, 6f);
            rt.offsetMax = new Vector2(-8f, -6f);

            TextMeshProUGUI tmp = lblGo.GetComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = label;
            tmp.fontSize = size;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            outLabel = tmp;
            return btn;
        }

        private static TMP_FontAsset GetDefaultFont()
        {
            string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
            foreach (string guid in guids)
            {
                TMP_FontAsset candidate = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guid));
                if (candidate != null && candidate.name.Contains("LiberationSans")) return candidate;
            }
            return guids.Length > 0
                ? AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0]))
                : TMP_Settings.defaultFontAsset;
        }
    }
}
