using System.Collections.Generic;
using System.IO;
using TD.Ads;
using TD.Core;
using TD.Data;
using TD.UI;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace TD.Editor
{
    public static class Stage10ReleaseStyleBSetup
    {
        private const string MainMenuScenePath = "Assets/_Game/Scenes/MainMenu.unity";
        private const string GameplayScenePath = "Assets/_Game/Scenes/Gameplay.unity";
        private const string StyleBDir = "Assets/_Game/Art/UI_StyleB";
        private const string FontTtfPath = "Assets/_Game/Art/Fonts/CoreCraft_Bold.ttf";
        private const string FontSdfPath = "Assets/_Game/Art/Fonts/CoreCraft_Bold_SDF.asset";
        private const string AdsConfigPath = "Assets/_Game/Data/AdsConfig.asset";
        private const string StoreIconPath = "Assets/_Game/Art/Store/CoreCraft_Icon_512.png";
        private const string LevelsDir = "Assets/_Game/Data/Levels";

        private struct StyleBSprites
        {
            public Sprite panelDark, panelLight, pill;
            public Sprite btnGreen, btnGold, btnBlue, btnRed, btnPurple;
            public Sprite circleFire, circleDash, joyRing, joyHandle;
            public Sprite iconHeart, iconShield, iconOre, iconTrophy, iconWave;
            public Sprite iconGunner, iconSniper, iconSlow, iconDrill, iconPower, iconWall, iconAdPlay;
        }

        [MenuItem("Tools/CoreCraft/Build Step 4 (Style B UI, Localization, AdMob, Pooling, Release)")]
        public static void Run()
        {
            ConfigureAllStyleBSprites();
            TMP_FontAsset boldFont = CreateOrUpdateBoldFont();
            AdsConfig adsConfig = CreateOrUpdateAdsConfig();
            ConfigureReleasePlayerSettings();
            ApplyCartoonToonLook();
            AssetDatabase.SaveAssets();

            UpdateMainMenuScene(boldFont, adsConfig);
            UpdateGameplayScene(boldFont, adsConfig);

            Debug.Log("CoreCraft Step 4 (Style B UI, Localization, AdMob, Pooling, Release) complete!");
        }

        [MenuItem("Tools/CoreCraft/Build Release APK & AAB")]
        public static void BuildReleaseAndroid()
        {
            Directory.CreateDirectory("Builds");
            string[] scenes = { MainMenuScenePath, GameplayScenePath };

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

            EditorUserBuildSettings.buildAppBundle = false;
            BuildReport apkReport = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = "Builds/CoreCraft_Release_v1.0.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            if (apkReport.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"APK Build failed: {apkReport.summary.result} (errors={apkReport.summary.totalErrors})");
            }
            else
            {
                Debug.Log($"[Build Check] APK Succeeded: {apkReport.summary.outputPath} ({apkReport.summary.totalSize / (1024f * 1024f):F2} MB)");
            }

            EditorUserBuildSettings.buildAppBundle = true;
            BuildReport aabReport = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = "Builds/CoreCraft_Release_v1.0.aab",
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            EditorUserBuildSettings.buildAppBundle = false;

            if (aabReport.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"AAB Build failed: {aabReport.summary.result} (errors={aabReport.summary.totalErrors})");
            }
            else
            {
                Debug.Log($"[Build Check] AAB Succeeded: {aabReport.summary.outputPath} ({aabReport.summary.totalSize / (1024f * 1024f):F2} MB)");
            }
        }

        private static void ConfigureAllStyleBSprites()
        {
            string[] sliced =
            {
                "UI_B_PanelDark.png", "UI_B_PanelLight.png", "UI_B_Pill.png",
                "UI_B_BtnGreen.png", "UI_B_BtnGold.png", "UI_B_BtnBlue.png", "UI_B_BtnRed.png", "UI_B_BtnPurple.png"
            };
            foreach (string fn in sliced)
            {
                ConfigureSprite($"{StyleBDir}/{fn}", new Vector4(40f, 40f, 40f, 40f));
            }

            string[] simple =
            {
                "UI_B_CircleFire.png", "UI_B_CircleDash.png", "UI_B_JoyRing.png", "UI_B_JoyHandle.png",
                "Icon_Heart.png", "Icon_Shield.png", "Icon_Ore.png", "Icon_Trophy.png", "Icon_Wave.png",
                "Icon_Gunner.png", "Icon_Sniper.png", "Icon_Slow.png", "Icon_Drill.png", "Icon_Power.png", "Icon_Wall.png", "Icon_AdPlay.png"
            };
            foreach (string fn in simple)
            {
                ConfigureSprite($"{StyleBDir}/{fn}", Vector4.zero);
            }

            ConfigureSprite(StoreIconPath, Vector4.zero);
        }

        private static void ConfigureSprite(string path, Vector4 border)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            if (border != Vector4.zero) imp.spriteBorder = border;
            imp.SaveAndReimport();
        }

        private static StyleBSprites LoadSprites()
        {
            return new StyleBSprites
            {
                panelDark = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/UI_B_PanelDark.png"),
                panelLight = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/UI_B_PanelLight.png"),
                pill = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/UI_B_Pill.png"),
                btnGreen = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/UI_B_BtnGreen.png"),
                btnGold = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/UI_B_BtnGold.png"),
                btnBlue = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/UI_B_BtnBlue.png"),
                btnRed = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/UI_B_BtnRed.png"),
                btnPurple = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/UI_B_BtnPurple.png"),
                circleFire = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/UI_B_CircleFire.png"),
                circleDash = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/UI_B_CircleDash.png"),
                joyRing = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/UI_B_JoyRing.png"),
                joyHandle = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/UI_B_JoyHandle.png"),
                iconHeart = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/Icon_Heart.png"),
                iconShield = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/Icon_Shield.png"),
                iconOre = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/Icon_Ore.png"),
                iconTrophy = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/Icon_Trophy.png"),
                iconWave = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/Icon_Wave.png"),
                iconGunner = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/Icon_Gunner.png"),
                iconSniper = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/Icon_Sniper.png"),
                iconSlow = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/Icon_Slow.png"),
                iconDrill = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/Icon_Drill.png"),
                iconPower = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/Icon_Power.png"),
                iconWall = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/Icon_Wall.png"),
                iconAdPlay = AssetDatabase.LoadAssetAtPath<Sprite>($"{StyleBDir}/Icon_AdPlay.png")
            };
        }

        private static TMP_FontAsset CreateOrUpdateBoldFont()
        {
            Font ttf = AssetDatabase.LoadAssetAtPath<Font>(FontTtfPath);
            if (ttf == null) return TMP_Settings.defaultFontAsset;

            TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontSdfPath);
            if (existing != null) AssetDatabase.DeleteAsset(FontSdfPath);

            TMP_FontAsset sdf = TMP_FontAsset.CreateFontAsset(ttf, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            if (sdf == null) return TMP_Settings.defaultFontAsset;

            sdf.name = "CoreCraft_Bold_SDF";
            sdf.isMultiAtlasTexturesEnabled = true;
            AssetDatabase.CreateAsset(sdf, FontSdfPath);
            if (sdf.material != null) AssetDatabase.AddObjectToAsset(sdf.material, sdf);
            if (sdf.atlasTexture != null) AssetDatabase.AddObjectToAsset(sdf.atlasTexture, sdf);
            EditorUtility.SetDirty(sdf);

            // Pre-populate EN/RU/KZ characters including Kazakh specific glyphs
            string seedChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!?:.,+-/%()[]|<> " +
                               "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя" +
                               "ӘҒҚҢӨҰҮҺІәғқңөұүһі★☆•";
            sdf.TryAddCharacters(seedChars, out _);
            AssetDatabase.SaveAssets();
            return sdf;
        }

        private static AdsConfig CreateOrUpdateAdsConfig()
        {
            AdsConfig cfg = AssetDatabase.LoadAssetAtPath<AdsConfig>(AdsConfigPath);
            if (cfg == null)
            {
                cfg = ScriptableObject.CreateInstance<AdsConfig>();
                AssetDatabase.CreateAsset(cfg, AdsConfigPath);
            }
            EditorUtility.SetDirty(cfg);
            return cfg;
        }

        private static void ConfigureReleasePlayerSettings()
        {
            PlayerSettings.companyName = "CoreCraftStudio";
            PlayerSettings.productName = "CoreCraft";
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.Android.bundleVersionCode = 2;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.corecraft.defense");

            Texture2D iconTex = AssetDatabase.LoadAssetAtPath<Texture2D>(StoreIconPath);
            if (iconTex != null)
            {
                PlayerSettings.SetIcons(NamedBuildTarget.Android, new[] { iconTex }, IconKind.Any);
            }
        }

        private static void UpdateMainMenuScene(TMP_FontAsset boldFont, AdsConfig adsConfig)
        {
            EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
            StyleBSprites sp = LoadSprites();
            adsConfig = AssetDatabase.LoadAssetAtPath<AdsConfig>(AdsConfigPath);
            boldFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontSdfPath) ?? boldFont;

            EnsureCoreManagers(adsConfig, boldFont, includePool: false);

            Canvas canvas = Object.FindAnyObjectByType<Canvas>();
            if (canvas == null) return;

            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;
            }

            ApplyFontToAll(canvas.transform, boldFont);
            MainMenuUI menuUi = canvas.GetComponent<MainMenuUI>();
            Transform safe = canvas.transform.Find("SafeAreaRoot") ?? canvas.transform;

            // Style Title
            Transform titleTf = safe.Find("TitleText");
            if (titleTf != null && titleTf.TryGetComponent<TMP_Text>(out var t))
            {
                t.text = "CORECRAFT";
                t.color = new Color(1f, 0.84f, 0.22f);
                t.fontSize = 62f;
                t.enableAutoSizing = false;
                RectTransform trt = titleTf.GetComponent<RectTransform>();
                trt.anchorMin = new Vector2(0.5f, 1f);
                trt.anchorMax = new Vector2(0.5f, 1f);
                trt.pivot = new Vector2(0.5f, 1f);
                trt.anchoredPosition = new Vector2(0f, -90f);
                trt.sizeDelta = new Vector2(800f, 84f);
            }

            Transform saveTf = safe.Find("SaveInfoText");
            if (saveTf != null && saveTf.TryGetComponent<RectTransform>(out var srt))
            {
                srt.anchorMin = new Vector2(0.5f, 1f);
                srt.anchorMax = new Vector2(0.5f, 1f);
                srt.pivot = new Vector2(0.5f, 1f);
                srt.anchoredPosition = new Vector2(0f, -162f);
                srt.sizeDelta = new Vector2(700f, 44f);
                if (saveTf.TryGetComponent<TMP_Text>(out var st))
                {
                    st.fontSize = 24f;
                    st.enableAutoSizing = true;
                    st.fontSizeMin = 16f;
                    st.fontSizeMax = 24f;
                }
            }

            // Style primary buttons
            StyleButton(safe.Find("Btn_Play") ?? safe.Find("PlayButton"), sp.btnGreen, boldFont, "menu.play", Color.white);
            StyleButton(safe.Find("Btn_Settings") ?? safe.Find("SettingsButton"), sp.btnBlue, boldFont, "menu.settings", Color.white);
            StyleButton(safe.Find("Btn_Reset") ?? safe.Find("ResetProgressButton"), sp.btnRed, boldFont, "menu.reset", Color.white);
            StyleButton(safe.Find("Btn_Quit") ?? safe.Find("QuitButton"), sp.btnPurple, boldFont, "menu.quit", Color.white);

            // Arrange existing bottom action buttons cleanly in one horizontal row at y=104 (above 44px banner)
            var bottomBtns = new List<RectTransform>();
            foreach (string bottomName in new[] { "Btn_Play", "PlayButton", "Btn_Settings", "SettingsButton", "Btn_Reset", "ResetProgressButton", "Btn_Quit", "QuitButton" })
            {
                Transform btf = safe.Find(bottomName);
                if (btf != null && btf.gameObject.activeSelf && btf.TryGetComponent<RectTransform>(out var brt) && !bottomBtns.Contains(brt))
                {
                    bottomBtns.Add(brt);
                }
            }
            for (int i = 0; i < bottomBtns.Count; i++)
            {
                RectTransform brt = bottomBtns[i];
                brt.anchorMin = new Vector2(0.5f, 0f);
                brt.anchorMax = new Vector2(0.5f, 0f);
                brt.pivot = new Vector2(0.5f, 0.5f);
                float x = (i - (bottomBtns.Count - 1) * 0.5f) * 264f;
                brt.anchoredPosition = new Vector2(x, 104f);
                brt.sizeDelta = new Vector2(240f, 64f);
            }

            for (int i = 1; i <= 3; i++)
            {
                Transform lvlTf = safe.Find($"Btn_Level_{i}");
                if (lvlTf == null) continue;
                StyleButton(lvlTf, sp.panelLight, boldFont, null, Color.white, wrapText: true, ppuMultiplier: 1.6f, maxFont: 24f, minFont: 16f);
                RectTransform lrt = lvlTf.GetComponent<RectTransform>();
                lrt.anchorMin = new Vector2(0.5f, 0.5f);
                lrt.anchorMax = new Vector2(0.5f, 0.5f);
                lrt.pivot = new Vector2(0.5f, 0.5f);
                lrt.anchoredPosition = new Vector2((i - 2) * 390f, 20f);
                lrt.sizeDelta = new Vector2(350f, 170f);
                TMP_Text lt = lvlTf.GetComponentInChildren<TMP_Text>(true);
                if (lt != null)
                {
                    RectTransform ltrt = lt.GetComponent<RectTransform>();
                    ltrt.offsetMin = new Vector2(18f, 16f);
                    ltrt.offsetMax = new Vector2(-18f, -16f);
                }
            }

            // Language Bar (EN / RU / KZ) + Privacy Policy button
            Transform oldLang = safe.Find("LangBar");
            if (oldLang != null) Object.DestroyImmediate(oldLang.gameObject);

            GameObject langBar = new GameObject("LangBar", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            langBar.transform.SetParent(safe, false);
            RectTransform lbrt = langBar.GetComponent<RectTransform>();
            lbrt.anchorMin = new Vector2(1f, 1f);
            lbrt.anchorMax = new Vector2(1f, 1f);
            lbrt.pivot = new Vector2(1f, 1f);
            lbrt.anchoredPosition = new Vector2(-24f, -18f);
            lbrt.sizeDelta = new Vector2(252f, 56f);
            HorizontalLayoutGroup hlg = langBar.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            Button enBtn = CreateStyledButton("Btn_EN", langBar.transform, sp.btnGold, boldFont, "EN", 22f, Color.black, out _);
            Button ruBtn = CreateStyledButton("Btn_RU", langBar.transform, sp.btnGold, boldFont, "RU", 22f, Color.black, out _);
            Button kzBtn = CreateStyledButton("Btn_KZ", langBar.transform, sp.btnGold, boldFont, "KZ", 22f, Color.black, out _);

            Transform oldPriv = safe.Find("Btn_Privacy");
            if (oldPriv != null) Object.DestroyImmediate(oldPriv.gameObject);
            Button privBtn = CreateStyledButton("Btn_Privacy", safe, sp.btnPurple, boldFont, "ПОЛИТИКА", 20f, Color.white, out TMP_Text privLbl);
            RectTransform prt = privBtn.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0f, 1f);
            prt.anchorMax = new Vector2(0f, 1f);
            prt.pivot = new Vector2(0f, 1f);
            prt.anchoredPosition = new Vector2(24f, -18f);
            prt.sizeDelta = new Vector2(210f, 56f);
            AttachLocalized(privLbl, "menu.privacy");

            // Settings & Confirm Panels
            Transform settingsBox = canvas.transform.Find("SettingsPanel/Box");
            StylePanel(settingsBox, sp.panelDark, 1.6f);
            if (settingsBox != null) settingsBox.GetComponent<RectTransform>().sizeDelta = new Vector2(640f, 460f);
            Transform closeBtn = canvas.transform.Find("SettingsPanel/Box/CloseButton");
            StyleButton(closeBtn, sp.btnBlue, boldFont, "settings.close", Color.white);
            if (closeBtn != null && closeBtn.TryGetComponent<RectTransform>(out var cbrt))
            {
                cbrt.sizeDelta = new Vector2(220f, 62f);
                cbrt.anchoredPosition = new Vector2(0f, 44f);
            }

            Transform confirmBox = canvas.transform.Find("ConfirmResetPanel/Box");
            StylePanel(confirmBox, sp.panelDark, 1.6f);
            if (confirmBox != null) confirmBox.GetComponent<RectTransform>().sizeDelta = new Vector2(580f, 300f);
            Transform yesBtn = canvas.transform.Find("ConfirmResetPanel/Box/ConfirmYesButton");
            Transform cancelBtn = canvas.transform.Find("ConfirmResetPanel/Box/ConfirmCancelButton");
            StyleButton(yesBtn, sp.btnRed, boldFont, "menu.reset_yes", Color.white);
            StyleButton(cancelBtn, sp.btnBlue, boldFont, "menu.cancel", Color.white);
            if (yesBtn != null && yesBtn.TryGetComponent<RectTransform>(out var yrt)) { yrt.sizeDelta = new Vector2(220f, 62f); yrt.anchoredPosition = new Vector2(-125f, -72f); }
            if (cancelBtn != null && cancelBtn.TryGetComponent<RectTransform>(out var crtx)) { crtx.sizeDelta = new Vector2(220f, 62f); crtx.anchoredPosition = new Vector2(125f, -72f); }

            if (menuUi != null)
            {
                SerializedObject mso = new SerializedObject(menuUi);
                mso.FindProperty("langEnButton").objectReferenceValue = enBtn;
                mso.FindProperty("langRuButton").objectReferenceValue = ruBtn;
                mso.FindProperty("langKzButton").objectReferenceValue = kzBtn;
                mso.FindProperty("privacyPolicyButton").objectReferenceValue = privBtn;
                mso.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        }

        private static void UpdateGameplayScene(TMP_FontAsset boldFont, AdsConfig adsConfig)
        {
            EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);
            StyleBSprites sp = LoadSprites();
            adsConfig = AssetDatabase.LoadAssetAtPath<AdsConfig>(AdsConfigPath);
            boldFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontSdfPath) ?? boldFont;

            EnsureCoreManagers(adsConfig, boldFont, includePool: true);

            HudUI hud = Object.FindAnyObjectByType<HudUI>();
            Canvas canvas = hud != null ? hud.GetComponentInParent<Canvas>() : null;
            if (canvas == null) return;

            ApplyFontToAll(canvas.transform, boldFont);
            Transform safe = canvas.transform.Find("SafeAreaRoot") ?? canvas.transform;

            // 1. Style TopBar + Stat Pills with Style B Icons
            Transform topBar = safe.Find("TopBar");
            if (topBar != null)
            {
                RectTransform tbrt = topBar.GetComponent<RectTransform>();
                tbrt.anchorMin = new Vector2(0f, 1f);
                tbrt.anchorMax = new Vector2(1f, 1f);
                tbrt.pivot = new Vector2(0.5f, 1f);
                tbrt.anchoredPosition = new Vector2(0f, -10f);
                tbrt.sizeDelta = new Vector2(0f, 68f);

                Image tbImg = topBar.GetComponent<Image>();
                if (tbImg != null) tbImg.color = Color.clear;

                Transform statsRow = topBar.Find("StatsRow");
                if (statsRow != null)
                {
                    RectTransform srrt = statsRow.GetComponent<RectTransform>();
                    srrt.anchorMin = new Vector2(0f, 0f);
                    srrt.anchorMax = new Vector2(1f, 1f);
                    srrt.offsetMin = new Vector2(18f, 6f);
                    srrt.offsetMax = new Vector2(-320f, -6f);

                    HorizontalLayoutGroup srh = statsRow.GetComponent<HorizontalLayoutGroup>();
                    if (srh != null)
                    {
                        srh.childForceExpandWidth = false;
                        srh.childControlWidth = true;
                        srh.childControlHeight = true;
                        srh.childAlignment = TextAnchor.MiddleLeft;
                        srh.spacing = 8f;
                    }
                    WrapStatWithIconPill(statsRow, "HeartsText", sp.pill, sp.iconHeart);
                    WrapStatWithIconPill(statsRow, "BaseHpText", sp.pill, sp.iconShield);
                    WrapStatWithIconPill(statsRow, "GoldText", sp.pill, sp.iconOre);
                    WrapStatWithIconPill(statsRow, "ScoreText", sp.pill, sp.iconTrophy);
                    WrapStatWithIconPill(statsRow, "WaveText", sp.pill, sp.iconWave);
                }

                Transform juiceTf = topBar.Find("JuiceToggleButton");
                StyleButton(juiceTf, sp.btnPurple, boldFont, null, Color.white, maxFont: 22f);
                if (juiceTf != null && juiceTf.TryGetComponent<RectTransform>(out var jrt))
                {
                    jrt.anchorMin = new Vector2(1f, 0.5f);
                    jrt.anchorMax = new Vector2(1f, 0.5f);
                    jrt.pivot = new Vector2(1f, 0.5f);
                    jrt.anchoredPosition = new Vector2(-166f, 0f);
                    jrt.sizeDelta = new Vector2(138f, 56f);
                }

                Transform pauseTf = topBar.Find("PauseButton");
                StyleButton(pauseTf, sp.btnBlue, boldFont, "hud.pause", Color.white, maxFont: 22f);
                if (pauseTf != null && pauseTf.TryGetComponent<RectTransform>(out var prt2))
                {
                    prt2.anchorMin = new Vector2(1f, 0.5f);
                    prt2.anchorMax = new Vector2(1f, 0.5f);
                    prt2.pivot = new Vector2(1f, 0.5f);
                    prt2.anchoredPosition = new Vector2(-18f, 0f);
                    prt2.sizeDelta = new Vector2(138f, 56f);
                }

                Transform speedTf = topBar.Find("SpeedToggleButton") ?? safe.Find("SubTopBar/SpeedToggleButton");
                Transform earlyWaveTf = topBar.Find("EarlyWaveButton") ?? safe.Find("SubTopBar/EarlyWaveButton");
                if (speedTf != null) speedTf.SetParent(topBar, false);
                if (earlyWaveTf != null) earlyWaveTf.SetParent(topBar, false);
                StyleButton(speedTf, sp.btnGold, boldFont, null, Color.black, maxFont: 22f);
                StyleButton(earlyWaveTf, sp.btnBlue, boldFont, "hud.next_wave", Color.white, maxFont: 20f);

                // Clean SubTopBar holding AdOreButton, EarlyWaveButton, SpeedToggleButton side-by-side
                Transform oldSub = safe.Find("SubTopBar");
                if (oldSub != null) Object.DestroyImmediate(oldSub.gameObject);
                Transform oldAdOre = safe.Find("AdOreButton");
                if (oldAdOre != null) Object.DestroyImmediate(oldAdOre.gameObject);

                GameObject subBar = new GameObject("SubTopBar", typeof(RectTransform), typeof(HorizontalLayoutGroup));
                subBar.transform.SetParent(safe, false);
                RectTransform sbrt = subBar.GetComponent<RectTransform>();
                sbrt.anchorMin = new Vector2(0f, 1f);
                sbrt.anchorMax = new Vector2(0f, 1f);
                sbrt.pivot = new Vector2(0f, 1f);
                sbrt.anchoredPosition = new Vector2(18f, -86f);
                sbrt.sizeDelta = new Vector2(680f, 56f);
                HorizontalLayoutGroup subHlg = subBar.GetComponent<HorizontalLayoutGroup>();
                subHlg.spacing = 10f;
                subHlg.childForceExpandWidth = false;
                subHlg.childForceExpandHeight = false;
                subHlg.childControlWidth = false;
                subHlg.childControlHeight = false;

                Button adOreBtn = CreateStyledButton("AdOreButton", subBar.transform, sp.btnGold, boldFont, "+100 РУДЫ (AD)", 20f, Color.black, out TMP_Text adOreLbl);
                adOreBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(210f, 54f);
                AttachLocalized(adOreLbl, "hud.ad_ore");

                if (earlyWaveTf != null)
                {
                    earlyWaveTf.SetParent(subBar.transform, false);
                    earlyWaveTf.GetComponent<RectTransform>().sizeDelta = new Vector2(200f, 54f);
                }
                if (speedTf != null)
                {
                    speedTf.SetParent(subBar.transform, false);
                    speedTf.GetComponent<RectTransform>().sizeDelta = new Vector2(110f, 54f);
                }

                SerializedObject hso = new SerializedObject(hud);
                hso.FindProperty("adOreButton").objectReferenceValue = adOreBtn;
                hso.ApplyModifiedPropertiesWithoutUndo();
            }

            // 2. Arcade Joystick, Fire & Dash
            Transform joyZone = safe.Find("JoystickTouchZone");
            if (joyZone != null)
            {
                Transform ring = joyZone.Find("JoystickRing");
                if (ring != null && sp.joyRing != null)
                {
                    Image ri = ring.GetComponent<Image>();
                    ri.sprite = sp.joyRing;
                    ri.color = Color.white;
                    Transform handle = ring.Find("Handle");
                    if (handle != null && sp.joyHandle != null)
                    {
                        Image hi = handle.GetComponent<Image>();
                        hi.sprite = sp.joyHandle;
                        hi.color = Color.white;
                    }
                }
            }

            Transform actions = safe.Find("HeroActionButtons");
            if (actions != null)
            {
                Transform fire = actions.Find("FireButton");
                if (fire != null && sp.circleFire != null)
                {
                    fire.GetComponent<RectTransform>().sizeDelta = new Vector2(156f, 156f);
                    Image fi = fire.GetComponent<Image>();
                    fi.sprite = sp.circleFire;
                    fi.color = Color.white;
                    TMP_Text ft = fire.GetComponentInChildren<TMP_Text>(true);
                    if (ft != null)
                    {
                        AttachLocalized(ft, "hud.fire");
                        PositionCircleButtonLabel(ft, 20f);
                    }
                }

                Transform dash = actions.Find("DashButton");
                if (dash != null && sp.circleDash != null)
                {
                    dash.GetComponent<RectTransform>().sizeDelta = new Vector2(134f, 134f);
                    Image di = dash.GetComponent<Image>();
                    di.sprite = sp.circleDash;
                    di.color = Color.white;
                    TMP_Text dt = dash.GetComponentInChildren<TMP_Text>(true);
                    if (dt != null)
                    {
                        AttachLocalized(dt, "hud.dash");
                        PositionCircleButtonLabel(dt, 18f);
                    }
                }
            }

            // 3. BuildPanel Style B Cards + Icons
            BuildPanelUI buildPanel = canvas.GetComponent<BuildPanelUI>();
            Transform buildRoot = safe.Find("BuildPanelRoot");
            if (buildRoot != null)
            {
                RectTransform brrt = buildRoot.GetComponent<RectTransform>();
                brrt.offsetMin = new Vector2(-420f, 16f);
                brrt.offsetMax = new Vector2(420f, 194f);
                StylePanel(buildRoot, sp.panelDark, 1.6f);

                Transform buildGroup = buildRoot.Find("BuildGroup");
                if (buildGroup != null && buildPanel != null)
                {
                    HorizontalLayoutGroup bgh = buildGroup.GetComponent<HorizontalLayoutGroup>();
                    if (bgh != null)
                    {
                        bgh.padding = new RectOffset(14, 14, 12, 12);
                        bgh.spacing = 10f;
                    }
                    List<Image> icons = new List<Image>();
                    for (int i = 0; i < buildGroup.childCount; i++)
                    {
                        Transform child = buildGroup.GetChild(i);
                        Button btn = child.GetComponent<Button>();
                        if (btn == null) continue;
                        StyleButton(child, sp.panelLight, boldFont, null, Color.white, wrapText: true, ppuMultiplier: 2.0f, maxFont: 20f, minFont: 13f);

                        Transform iconTf = child.Find("Icon");
                        Image iconImg = iconTf != null ? iconTf.GetComponent<Image>() : null;
                        if (iconImg == null)
                        {
                            GameObject iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                            iconGo.transform.SetParent(child, false);
                            iconImg = iconGo.GetComponent<Image>();
                            iconImg.raycastTarget = false;
                        }
                        RectTransform irt = iconImg.GetComponent<RectTransform>();
                        irt.anchorMin = new Vector2(0.5f, 1f);
                        irt.anchorMax = new Vector2(0.5f, 1f);
                        irt.pivot = new Vector2(0.5f, 1f);
                        irt.anchoredPosition = new Vector2(0f, -10f);
                        irt.sizeDelta = new Vector2(62f, 62f);
                        iconImg.preserveAspect = true;
                        icons.Add(iconImg);

                        TMP_Text lbl = child.GetComponentInChildren<TMP_Text>(true);
                        if (lbl != null)
                        {
                            RectTransform lrt = lbl.GetComponent<RectTransform>();
                            lrt.anchorMin = new Vector2(0f, 0.04f);
                            lrt.anchorMax = new Vector2(1f, 0.48f);
                            lrt.offsetMin = new Vector2(8f, 4f);
                            lrt.offsetMax = new Vector2(-8f, 0f);
                        }
                    }

                    SerializedObject bpso = new SerializedObject(buildPanel);
                    SerializedProperty iconArr = bpso.FindProperty("buildButtonIcons");
                    iconArr.arraySize = icons.Count;
                    for (int i = 0; i < icons.Count; i++) iconArr.GetArrayElementAtIndex(i).objectReferenceValue = icons[i];

                    SerializedProperty tIcons = bpso.FindProperty("towerIcons");
                    tIcons.arraySize = 3;
                    tIcons.GetArrayElementAtIndex(0).objectReferenceValue = sp.iconGunner;
                    tIcons.GetArrayElementAtIndex(1).objectReferenceValue = sp.iconSniper;
                    tIcons.GetArrayElementAtIndex(2).objectReferenceValue = sp.iconSlow;

                    SerializedProperty bIcons = bpso.FindProperty("buildingIcons");
                    bIcons.arraySize = 3;
                    bIcons.GetArrayElementAtIndex(0).objectReferenceValue = sp.iconDrill;
                    bIcons.GetArrayElementAtIndex(1).objectReferenceValue = sp.iconPower;
                    bIcons.GetArrayElementAtIndex(2).objectReferenceValue = sp.iconWall;
                    bpso.ApplyModifiedPropertiesWithoutUndo();
                }

                Transform manageGroup = buildRoot.Find("ManageGroup");
                if (manageGroup != null)
                {
                    StyleButton(manageGroup.Find("UpgradeButton"), sp.btnGreen, boldFont, null, Color.white, ppuMultiplier: 2.0f, maxFont: 22f, minFont: 13f);
                    StyleButton(manageGroup.Find("SellButton"), sp.btnRed, boldFont, null, Color.white, ppuMultiplier: 2.0f, maxFont: 22f, minFont: 13f);
                    StyleButton(manageGroup.Find("TargetModeButton"), sp.btnBlue, boldFont, null, Color.white, ppuMultiplier: 2.0f, maxFont: 22f, minFont: 13f);
                    StyleButton(manageGroup.Find("RepairButton"), sp.btnGold, boldFont, null, Color.black, ppuMultiplier: 2.0f, maxFont: 22f, minFont: 13f);
                }
            }

            // 4. Modals & End Panels (Pause, Win, Lose + Revive Ad Button, UpgradePreviewModal)
            Transform upgCard = safe.Find("UpgradePreviewModal/Card");
            StylePanel(upgCard, sp.panelDark, 1.6f);
            StyleButton(safe.Find("UpgradePreviewModal/Card/ConfirmButton"), sp.btnGreen, boldFont, null, Color.white, maxFont: 24f);
            StyleButton(safe.Find("UpgradePreviewModal/Card/CancelButton"), sp.btnRed, boldFont, "menu.cancel", Color.white, maxFont: 24f);

            Transform pauseBox = canvas.transform.Find("PausePanel/Box");
            LayoutPauseModal(pauseBox, sp, boldFont);

            Transform winBox = canvas.transform.Find("WinPanel/Box");
            LayoutModalBox(winBox, sp.panelDark);
            StyleModalButton(winBox?.Find("NextLevelButton"), sp.btnGreen, boldFont, "end.next", Color.white, 45f);
            StyleModalButton(winBox?.Find("RestartButton"), sp.btnGold, boldFont, "pause.restart", Color.black, -40f);
            StyleModalButton(winBox?.Find("MenuButton"), sp.btnRed, boldFont, "pause.menu", Color.white, -125f);

            Transform loseBox = canvas.transform.Find("LosePanel/Box");
            LayoutModalBox(loseBox, sp.panelDark);
            if (loseBox != null)
            {
                Transform oldRevive = loseBox.Find("ReviveAdButton");
                if (oldRevive != null) Object.DestroyImmediate(oldRevive.gameObject);
                Button reviveBtn = CreateStyledButton("ReviveAdButton", loseBox, sp.btnGreen, boldFont, "ВОЗРОДИТЬСЯ +5 HP (AD)", 24f, Color.white, out TMP_Text revLbl);
                RectTransform rrt = reviveBtn.GetComponent<RectTransform>();
                rrt.anchorMin = new Vector2(0.5f, 0.5f);
                rrt.anchorMax = new Vector2(0.5f, 0.5f);
                rrt.anchoredPosition = new Vector2(0f, 45f);
                rrt.sizeDelta = new Vector2(340f, 70f);
                AttachLocalized(revLbl, "end.revive");

                StyleModalButton(loseBox.Find("RestartButton"), sp.btnGold, boldFont, "pause.restart", Color.black, -40f);
                StyleModalButton(loseBox.Find("MenuButton"), sp.btnRed, boldFont, "pause.menu", Color.white, -125f);

                SerializedObject hso = new SerializedObject(hud);
                hso.FindProperty("reviveAdButton").objectReferenceValue = reviveBtn;
                hso.ApplyModifiedPropertiesWithoutUndo();
            }

            // Bright sunny cartoon lighting + fresh cartoon scene meshes for Gameplay scene
            ApplySunnySceneLighting();
            RebindSceneEnvMeshes();

            // Re-validate NavMesh on all 3 levels
            LevelLoader loader = Object.FindAnyObjectByType<LevelLoader>();
            if (loader != null) ValidateAllLevels(loader);

            VerifyGameplaySceneMeshes();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        }

        private static void EnsureCoreManagers(AdsConfig adsConfig, TMP_FontAsset boldFont, bool includePool)
        {
            if (Object.FindAnyObjectByType<LocalizationManager>() == null)
            {
                new GameObject("LocalizationManager", typeof(LocalizationManager));
            }

            AdsManager ads = Object.FindAnyObjectByType<AdsManager>();
            if (ads == null)
            {
                ads = new GameObject("AdsManager", typeof(AdsManager)).GetComponent<AdsManager>();
            }
            SerializedObject aso = new SerializedObject(ads);
            if (adsConfig != null) aso.FindProperty("config").objectReferenceValue = adsConfig;
            if (boldFont != null) aso.FindProperty("uiFont").objectReferenceValue = boldFont;
            aso.ApplyModifiedPropertiesWithoutUndo();

            if (includePool && Object.FindAnyObjectByType<PrefabPoolManager>() == null)
            {
                new GameObject("PrefabPoolManager", typeof(PrefabPoolManager));
            }
        }

        private static void WrapStatWithIconPill(Transform statsRow, string textName, Sprite pillSprite, Sprite iconSprite)
        {
            Transform existingPill = statsRow.Find($"Pill_{textName}");
            Transform tf = existingPill != null ? existingPill.Find(textName) : statsRow.Find(textName);
            if (tf == null) return;

            TMP_Text tmp = tf.GetComponent<TMP_Text>();
            if (tmp == null) return;

            GameObject pill = existingPill != null
                ? existingPill.gameObject
                : new GameObject($"Pill_{textName}", typeof(RectTransform), typeof(Image));

            if (existingPill == null)
            {
                pill.transform.SetParent(statsRow, false);
                pill.transform.SetSiblingIndex(tf.GetSiblingIndex());
            }

            LayoutElement le = pill.GetComponent<LayoutElement>() ?? pill.AddComponent<LayoutElement>();
            le.preferredWidth = 142f;
            le.preferredHeight = 56f;
            le.flexibleWidth = 0f;

            Image pImg = pill.GetComponent<Image>();
            if (pillSprite != null)
            {
                pImg.sprite = pillSprite;
                pImg.type = Image.Type.Sliced;
                pImg.pixelsPerUnitMultiplier = 2.2f;
                pImg.color = Color.white;
            }

            Transform existingIcon = pill.transform.Find("Icon");
            if (iconSprite != null)
            {
                GameObject iconGo = existingIcon != null
                    ? existingIcon.gameObject
                    : new GameObject("Icon", typeof(RectTransform), typeof(Image));
                if (existingIcon == null) iconGo.transform.SetParent(pill.transform, false);

                RectTransform irt = iconGo.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0f, 0.5f);
                irt.anchorMax = new Vector2(0f, 0.5f);
                irt.anchoredPosition = new Vector2(24f, 0f);
                irt.sizeDelta = new Vector2(34f, 34f);
                iconGo.GetComponent<Image>().sprite = iconSprite;
            }

            tf.SetParent(pill.transform, false);
            RectTransform trt = tf.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(44f, 6f);
            trt.offsetMax = new Vector2(-10f, -6f);
            tmp.fontSize = 24f;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 15f;
            tmp.fontSizeMax = 24f;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
        }

        private static void PositionCircleButtonLabel(TMP_Text lbl, float maxFont = 20f)
        {
            if (lbl == null) return;
            RectTransform lrt = lbl.GetComponent<RectTransform>();
            lrt.anchorMin = new Vector2(0.08f, 0.08f);
            lrt.anchorMax = new Vector2(0.92f, 0.40f);
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            lbl.fontSize = maxFont;
            lbl.enableAutoSizing = true;
            lbl.fontSizeMin = 12f;
            lbl.fontSizeMax = maxFont;
            lbl.textWrappingMode = TextWrappingModes.NoWrap;
            lbl.alignment = TextAlignmentOptions.Center;
        }

        private static void StylePanel(Transform tf, Sprite sprite, float ppuMultiplier = 1.6f)
        {
            if (tf == null || sprite == null) return;
            Image img = tf.GetComponent<Image>();
            if (img == null) return;
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = ppuMultiplier;
            img.color = Color.white;
        }

        private static void LayoutModalBox(Transform box, Sprite panelDark)
        {
            if (box == null) return;
            StylePanel(box, panelDark, 1.6f);
            RectTransform brt = box.GetComponent<RectTransform>();
            brt.sizeDelta = new Vector2(500f, 460f);
            Transform title = box.Find("Title") ?? box.Find("TitleText");
            if (title != null && title.TryGetComponent<RectTransform>(out var trt))
            {
                trt.anchorMin = new Vector2(0f, 0.78f);
                trt.anchorMax = new Vector2(1f, 0.95f);
                trt.offsetMin = new Vector2(20f, 0f);
                trt.offsetMax = new Vector2(-20f, 0f);
            }
        }

        private static void LayoutPauseModal(Transform pauseBox, StyleBSprites sp, TMP_FontAsset boldFont)
        {
            if (pauseBox == null) return;
            StylePanel(pauseBox, sp.panelDark, 1.6f);

            RectTransform brt = pauseBox.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.5f, 0.5f);
            brt.anchorMax = new Vector2(0.5f, 0.5f);
            brt.pivot = new Vector2(0.5f, 0.5f);
            brt.anchoredPosition = new Vector2(0f, 15f);
            brt.sizeDelta = new Vector2(640f, 620f);

            Transform title = pauseBox.Find("Title") ?? pauseBox.Find("TitleText");
            if (title != null && title.TryGetComponent<RectTransform>(out var trt))
            {
                trt.anchorMin = new Vector2(0f, 1f);
                trt.anchorMax = new Vector2(1f, 1f);
                trt.pivot = new Vector2(0.5f, 1f);
                trt.anchoredPosition = new Vector2(0f, -18f);
                trt.sizeDelta = new Vector2(-40f, 56f);
                if (title.TryGetComponent<TMP_Text>(out var titleTmp))
                {
                    if (boldFont != null) titleTmp.font = boldFont;
                    AttachLocalized(titleTmp, "pause.title");
                }
            }

            Transform audioSliders = pauseBox.Find("AudioSliders");
            if (audioSliders != null)
            {
                if (audioSliders.TryGetComponent<RectTransform>(out var art))
                {
                    art.anchorMin = Vector2.zero;
                    art.anchorMax = Vector2.one;
                    art.offsetMin = Vector2.zero;
                    art.offsetMax = Vector2.zero;
                }

                LayoutPauseSliderRow(audioSliders, "Master", "settings.master", 170f, boldFont);
                LayoutPauseSliderRow(audioSliders, "Music", "settings.music", 112f, boldFont);
                LayoutPauseSliderRow(audioSliders, "SFX", "settings.sfx", 54f, boldFont);
            }

            Transform resumeBtnTf = pauseBox.Find("PrimaryButton") ?? pauseBox.Find("ResumeButton");
            StyleModalButton(resumeBtnTf, sp.btnGreen, boldFont, "pause.resume", Color.white, -48f, 380f, 64f);
            StyleModalButton(pauseBox.Find("RestartButton"), sp.btnGold, boldFont, "pause.restart", Color.black, -126f, 380f, 64f);
            StyleModalButton(pauseBox.Find("MenuButton"), sp.btnRed, boldFont, "pause.menu", Color.white, -204f, 380f, 64f);
        }

        private static void LayoutPauseSliderRow(Transform audioSliders, string prefix, string locKey, float yPos, TMP_FontAsset boldFont)
        {
            Transform labelTf = audioSliders.Find($"{prefix}Label");
            if (labelTf != null && labelTf.TryGetComponent<RectTransform>(out var lrt))
            {
                lrt.anchorMin = new Vector2(0.5f, 0.5f);
                lrt.anchorMax = new Vector2(0.5f, 0.5f);
                lrt.offsetMin = new Vector2(-275f, yPos - 20f);
                lrt.offsetMax = new Vector2(-135f, yPos + 20f);
                if (labelTf.TryGetComponent<TMP_Text>(out var labelTmp))
                {
                    if (boldFont != null) labelTmp.font = boldFont;
                    AttachLocalized(labelTmp, locKey);
                }
            }

            Transform sliderTf = audioSliders.Find($"{prefix}Slider");
            if (sliderTf != null && sliderTf.TryGetComponent<RectTransform>(out var srt))
            {
                srt.anchorMin = new Vector2(0.5f, 0.5f);
                srt.anchorMax = new Vector2(0.5f, 0.5f);
                srt.pivot = new Vector2(0.5f, 0.5f);
                srt.anchoredPosition = new Vector2(20f, yPos);
                srt.sizeDelta = new Vector2(270f, 32f);
            }

            Transform valueTf = audioSliders.Find($"{prefix}Value");
            if (valueTf != null && valueTf.TryGetComponent<RectTransform>(out var vrt))
            {
                vrt.anchorMin = new Vector2(0.5f, 0.5f);
                vrt.anchorMax = new Vector2(0.5f, 0.5f);
                vrt.offsetMin = new Vector2(175f, yPos - 20f);
                vrt.offsetMax = new Vector2(275f, yPos + 20f);
                if (valueTf.TryGetComponent<TMP_Text>(out var valTmp) && boldFont != null)
                {
                    valTmp.font = boldFont;
                }
            }
        }

        private static void StyleModalButton(Transform btnTf, Sprite sprite, TMP_FontAsset font, string locKey, Color textColor, float yPos, float width = 340f, float height = 70f)
        {
            if (btnTf == null) return;
            StyleButton(btnTf, sprite, font, locKey, textColor, maxFont: 24f);
            RectTransform rt = btnTf.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, yPos);
            rt.sizeDelta = new Vector2(width, height);
        }

        private static void StyleButton(
            Transform tf,
            Sprite sprite,
            TMP_FontAsset font,
            string locKey,
            Color textColor,
            bool wrapText = false,
            float ppuMultiplier = 2.0f,
            float maxFont = 24f,
            float minFont = 13f)
        {
            if (tf == null) return;
            Image img = tf.GetComponent<Image>();
            if (img != null && sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = ppuMultiplier;
                img.color = Color.white;
            }

            TMP_Text lbl = tf.GetComponentInChildren<TMP_Text>(true);
            if (lbl != null)
            {
                if (font != null) lbl.font = font;
                lbl.color = textColor;
                lbl.enableAutoSizing = true;
                lbl.fontSizeMin = minFont;
                lbl.fontSizeMax = maxFont;
                lbl.fontSize = maxFont;
                lbl.textWrappingMode = wrapText ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
                lbl.overflowMode = wrapText ? TextOverflowModes.Overflow : TextOverflowModes.Ellipsis;
                lbl.alignment = TextAlignmentOptions.Center;
                RectTransform lrt = lbl.GetComponent<RectTransform>();
                lrt.offsetMin = new Vector2(16f, 10f);
                lrt.offsetMax = new Vector2(-16f, -10f);
                if (!string.IsNullOrEmpty(locKey)) AttachLocalized(lbl, locKey);
            }
        }

        private static Button CreateStyledButton(
            string name, Transform parent, Sprite sprite, TMP_FontAsset font, string text, float size, Color textColor, out TMP_Text lbl)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = 2.0f;
            }

            GameObject lgo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            lgo.transform.SetParent(go.transform, false);
            RectTransform lrt = lgo.GetComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = new Vector2(16f, 10f);
            lrt.offsetMax = new Vector2(-16f, -10f);
            lbl = lgo.GetComponent<TMP_Text>();
            if (font != null) lbl.font = font;
            lbl.text = text;
            lbl.fontSize = size;
            lbl.enableAutoSizing = true;
            lbl.fontSizeMin = 13f;
            lbl.fontSizeMax = size;
            lbl.textWrappingMode = TextWrappingModes.NoWrap;
            lbl.overflowMode = TextOverflowModes.Ellipsis;
            lbl.alignment = TextAlignmentOptions.Center;
            lbl.color = textColor;
            return go.GetComponent<Button>();
        }

        private static void AttachLocalized(TMP_Text tmp, string key)
        {
            if (tmp == null || string.IsNullOrEmpty(key)) return;
            LocalizedText lt = tmp.GetComponent<LocalizedText>();
            if (lt == null) lt = tmp.gameObject.AddComponent<LocalizedText>();
            lt.SetKey(key);
        }

        private static void ApplyFontToAll(Transform root, TMP_FontAsset font)
        {
            if (root == null || font == null) return;
            foreach (TMP_Text tmp in root.GetComponentsInChildren<TMP_Text>(true))
            {
                tmp.font = font;
            }
        }

        private static void ValidateAllLevels(LevelLoader loader)
        {
            SerializedObject lso = new SerializedObject(loader);
            SerializedProperty fallbackProp = lso.FindProperty("fallbackLevel");
            LevelData originalFallback = fallbackProp.objectReferenceValue as LevelData;

            string[] paths = { $"{LevelsDir}/Level_1.asset", $"{LevelsDir}/Level_2.asset", $"{LevelsDir}/Level_3.asset" };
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

        private static void ApplySunnySceneLighting()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.76f, 0.88f, 1.0f);
            RenderSettings.ambientEquatorColor = new Color(0.98f, 0.88f, 0.76f);
            RenderSettings.ambientGroundColor = new Color(0.62f, 0.46f, 0.36f);

            Light[] lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            foreach (Light l in lights)
            {
                if (l.type == LightType.Directional)
                {
                    l.intensity = 1.45f;
                    l.color = new Color(1.0f, 0.96f, 0.88f);
                    EditorUtility.SetDirty(l);
                }
            }
        }

        private static void ApplyCartoonToonLook()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Shader toonShader = Shader.Find("CoreCraft/Toon");
            if (toonShader == null)
            {
                Debug.LogWarning("[ToonLook] Shader 'CoreCraft/Toon' not found.");
                return;
            }

            Shader hitFlashShader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/_Game/Art/Shaders/SG_HitFlash.shadergraph")
                                    ?? Shader.Find("Universal Render Pipeline/Lit");
            Texture2D groundTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Game/Art/Tex_CanyonGround.png");

            // 1. Update only Mat_CanyonGround + Hero materials (never convert VFX/transparent/Enemy materials)
            int updated = 0;
            Material groundMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Art/Materials/Mat_CanyonGround.mat");
            if (groundMat != null)
            {
                groundMat.shader = toonShader;
                if (groundTex != null) groundMat.SetTexture("_BaseMap", groundTex);
                groundMat.SetColor("_BaseColor", new Color(1.0f, 0.96f, 0.90f, 1.0f));
                groundMat.SetColor("_ShadowColor", new Color(0.76f, 0.56f, 0.44f, 1.0f));
                groundMat.SetFloat("_OutlineWidth", 0.0f);
                groundMat.SetColor("_RimColor", new Color(1.0f, 0.92f, 0.78f, 1.0f));
                groundMat.SetFloat("_RimPower", 0.08f);
                EditorUtility.SetDirty(groundMat);
                updated++;
            }

            string[] heroGuids = AssetDatabase.FindAssets("t:Material", new[] { "Assets/_Game/Art/Materials/Hero" });
            foreach (string guid in heroGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null) continue;
                Color baseCol = mat.HasProperty("_BaseColor") ? mat.GetColor("_BaseColor") : Color.white;
                Texture baseMap = mat.HasProperty("_BaseMap") ? mat.GetTexture("_BaseMap") : null;
                mat.shader = toonShader;
                if (baseMap != null) mat.SetTexture("_BaseMap", baseMap);
                mat.SetColor("_BaseColor", baseCol);
                mat.SetColor("_ShadowColor", new Color(0.58f, 0.62f, 0.76f, 1.0f));
                mat.SetColor("_OutlineColor", new Color(0.06f, 0.09f, 0.16f, 1.0f));
                mat.SetFloat("_OutlineWidth", 0.028f);
                mat.SetColor("_RimColor", new Color(1.0f, 0.95f, 0.85f, 1.0f));
                mat.SetFloat("_RimPower", 0.22f);
                EditorUtility.SetDirty(mat);
                updated++;
            }

            // 2. Create/update Cartoon CoreCraft/Toon materials + Enemy SG_HitFlash materials
            string cartoonDir = "Assets/_Game/Art/Materials/Cartoon";
            string enemyCartoonDir = "Assets/_Game/Art/Materials/Cartoon/Enemies";
            Directory.CreateDirectory(cartoonDir);
            Directory.CreateDirectory(enemyCartoonDir);

            var paletteColors = new Dictionary<string, Color>
            {
                ["M_Navy"] = new Color(0.16f, 0.22f, 0.34f, 1f),
                ["M_Slate"] = new Color(0.48f, 0.56f, 0.68f, 1f),
                ["M_Orange"] = new Color(1.00f, 0.54f, 0.12f, 1f),
                ["M_Gold"] = new Color(1.00f, 0.80f, 0.16f, 1f),
                ["M_Purple"] = new Color(0.66f, 0.32f, 0.96f, 1f),
                ["M_Magenta"] = new Color(0.94f, 0.26f, 0.58f, 1f),
                ["M_Cyan"] = new Color(0.14f, 0.88f, 1.00f, 1f),
                ["M_Sky"] = new Color(0.22f, 0.66f, 1.00f, 1f),
                ["M_Red"] = new Color(0.98f, 0.24f, 0.26f, 1f),
                ["M_White"] = new Color(0.96f, 0.98f, 1.00f, 1f),
                ["M_CliffA"] = new Color(0.86f, 0.46f, 0.24f, 1f),
                ["M_CliffB"] = new Color(0.95f, 0.60f, 0.34f, 1f),
                ["M_Teal"] = new Color(0.14f, 0.72f, 0.74f, 1f),
            };

            var toonMats = new Dictionary<string, Material>();
            foreach (var kv in paletteColors)
            {
                string matPath = $"{cartoonDir}/{kv.Key}.mat";
                Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (m == null)
                {
                    m = new Material(toonShader);
                    AssetDatabase.CreateAsset(m, matPath);
                }
                else
                {
                    m.shader = toonShader;
                }
                m.SetColor("_BaseColor", kv.Value);
                m.SetColor("_ShadowColor", new Color(0.58f, 0.62f, 0.76f, 1.0f));
                m.SetColor("_OutlineColor", new Color(0.06f, 0.09f, 0.16f, 1.0f));
                m.SetFloat("_OutlineWidth", 0.028f);
                m.SetColor("_RimColor", new Color(1.0f, 0.95f, 0.85f, 1.0f));
                m.SetFloat("_RimPower", 0.22f);
                EditorUtility.SetDirty(m);
                toonMats[kv.Key] = m;
                updated++;
            }

            string[] enemyMatKeys = { "M_Red", "M_Navy", "M_Gold", "M_Teal", "M_Slate", "M_Purple", "M_Cyan", "M_White" };
            var enemyMats = new Dictionary<string, Material>();
            foreach (string key in enemyMatKeys)
            {
                string matPath = $"{enemyCartoonDir}/{key}_Enemy.mat";
                Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (m == null)
                {
                    m = new Material(hitFlashShader);
                    AssetDatabase.CreateAsset(m, matPath);
                }
                else
                {
                    m.shader = hitFlashShader;
                }
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", paletteColors[key]);
                if (m.HasProperty("_FlashColor")) m.SetColor("_FlashColor", new Color(2f, 2f, 2f, 1f));
                if (m.HasProperty("_FlashAmount")) m.SetFloat("_FlashAmount", 0f);
                if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.35f);
                EditorUtility.SetDirty(m);
                enemyMats[key] = m;
                updated++;
            }

            AssetDatabase.SaveAssets();

            // 3. Remap every FBX ModelImporter under Assets/_Game/Art/Models
            string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { "Assets/_Game/Art/Models" });
            foreach (string guid in modelGuids)
            {
                string fbxPath = AssetDatabase.GUIDToAssetPath(guid);
                if (!fbxPath.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase)) continue;
                ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
                if (importer == null) continue;

                bool isEnemy = fbxPath.Contains("Model_Enemy_");
                var sourceMap = isEnemy ? enemyMats : toonMats;
                foreach (var kv in sourceMap)
                {
                    importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), kv.Key), kv.Value);
                }
                importer.SaveAndReimport();
            }

            // 4. Re-bind MeshFilters & MeshRenderers on Prefabs so zero Missing (Mesh) occur
            RebindAllCartoonPrefabs();

            Debug.Log($"[ToonLook] Applied CoreCraft/Toon & Cartoon remaps ({updated} materials, {modelGuids.Length} FBX models).");
        }

        private static bool RebindMeshFromFbx(Transform target, string fbxPath)
        {
            if (target == null) return false;
            GameObject fbxAsset = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (fbxAsset == null)
            {
                Debug.LogWarning($"[Mesh Check] Missing FBX at {fbxPath}");
                return false;
            }
            MeshFilter srcMf = fbxAsset.GetComponentInChildren<MeshFilter>(true);
            MeshRenderer srcMr = fbxAsset.GetComponentInChildren<MeshRenderer>(true);
            if (srcMf == null || srcMf.sharedMesh == null) return false;

            MeshFilter dstMf = target.GetComponent<MeshFilter>() ?? target.GetComponentInChildren<MeshFilter>(true);
            MeshRenderer dstMr = target.GetComponent<MeshRenderer>() ?? target.GetComponentInChildren<MeshRenderer>(true);
            if (dstMf != null) dstMf.sharedMesh = srcMf.sharedMesh;
            if (dstMr != null && srcMr != null) dstMr.sharedMaterials = srcMr.sharedMaterials;
            return dstMf != null;
        }

        private static void RebindAllCartoonPrefabs()
        {
            const string ModelsDir = "Assets/_Game/Art/Models";
            const string EnvDir = "Assets/_Game/Art/Models/Env";

            RebindTowerPrefab("Assets/_Game/Prefabs/Towers/Tower_Gunner.prefab",
                $"{ModelsDir}/Model_TowerBase_Gunner.fbx",
                new[] { $"{ModelsDir}/Model_Gunner_Lv1.fbx", $"{ModelsDir}/Model_Gunner_Lv2.fbx", $"{ModelsDir}/Model_Gunner_Lv3.fbx" });
            RebindTowerPrefab("Assets/_Game/Prefabs/Towers/Tower_Sniper.prefab",
                $"{ModelsDir}/Model_TowerBase_Sniper.fbx",
                new[] { $"{ModelsDir}/Model_Sniper_Lv1.fbx", $"{ModelsDir}/Model_Sniper_Lv2.fbx", $"{ModelsDir}/Model_Sniper_Lv3.fbx" });
            RebindTowerPrefab("Assets/_Game/Prefabs/Towers/Tower_Slow.prefab",
                $"{ModelsDir}/Model_TowerBase_Slow.fbx",
                new[] { $"{ModelsDir}/Model_Slow_Lv1.fbx", $"{ModelsDir}/Model_Slow_Lv2.fbx", $"{ModelsDir}/Model_Slow_Lv3.fbx" });

            RebindLeveledPrefab("Assets/_Game/Prefabs/Building_Drill.prefab",
                new[] { $"{ModelsDir}/Model_Drill_Lv1.fbx", $"{ModelsDir}/Model_Drill_Lv2.fbx", $"{ModelsDir}/Model_Drill_Lv3.fbx" });
            RebindLeveledPrefab("Assets/_Game/Prefabs/Building_PowerPlant.prefab",
                new[] { $"{ModelsDir}/Model_PowerPlant_Lv1.fbx", $"{ModelsDir}/Model_PowerPlant_Lv2.fbx", $"{ModelsDir}/Model_PowerPlant_Lv3.fbx" });
            RebindLeveledPrefab("Assets/_Game/Prefabs/Building_Wall.prefab",
                new[] { $"{ModelsDir}/Model_Wall_Lv1.fbx", $"{ModelsDir}/Model_Wall_Lv2.fbx", $"{ModelsDir}/Model_Wall_Lv3.fbx" });

            RebindSinglePrefab("Assets/_Game/Prefabs/OreSlot.prefab", $"{ModelsDir}/Model_OreNode.fbx", "Model");
            RebindSinglePrefab("Assets/_Game/Prefabs/Enemies/Enemy_Runner.prefab", $"{ModelsDir}/Model_Enemy_Runner.fbx", "Model");
            RebindSinglePrefab("Assets/_Game/Prefabs/Enemies/Enemy_Tank.prefab", $"{ModelsDir}/Model_Enemy_Tank.fbx", "Model");
            RebindSinglePrefab("Assets/_Game/Prefabs/Enemies/Enemy_FrostMage.prefab", $"{ModelsDir}/Model_Enemy_FrostMage.fbx", "Model");

            // Rebuild Env_IndustrialBarrier.prefab cleanly from Model_Env_IndustrialBarrier.fbx
            GameObject barrierFbx = AssetDatabase.LoadAssetAtPath<GameObject>($"{EnvDir}/Model_Env_IndustrialBarrier.fbx");
            if (barrierFbx != null)
            {
                GameObject barrierRoot = (GameObject)PrefabUtility.InstantiatePrefab(barrierFbx);
                barrierRoot.name = "Env_IndustrialBarrier";
                foreach (Collider col in barrierRoot.GetComponentsInChildren<Collider>(true))
                    Object.DestroyImmediate(col);
                PrefabUtility.SaveAsPrefabAsset(barrierRoot, "Assets/_Game/Prefabs/Env_IndustrialBarrier.prefab");
                Object.DestroyImmediate(barrierRoot);
            }

            // Verify zero Missing (Mesh) across all prefabs
            int missing = 0;
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Game/Prefabs" });
            foreach (string guid in prefabGuids)
            {
                GameObject p = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (p == null) continue;
                foreach (MeshFilter mf in p.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (mf.sharedMesh == null)
                    {
                        missing++;
                        Debug.LogError($"[Mesh Check] Missing Mesh in prefab {p.name}/{mf.name}");
                    }
                }
            }
            Debug.Log($"[Mesh Check] Prefabs missingMeshes={missing}");
        }

        private static void RebindTowerPrefab(string prefabPath, string baseFbx, string[] levelFbx)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null) return;
            using (var scope = new PrefabUtility.EditPrefabContentsScope(prefabPath))
            {
                Transform root = scope.prefabContentsRoot.transform;
                RebindMeshFromFbx(root.Find("BaseModel"), baseFbx);
                Transform head = root.Find("TurretHead");
                if (head != null)
                {
                    for (int i = 0; i < levelFbx.Length; i++)
                        RebindMeshFromFbx(head.Find($"LevelVisual_{i + 1}"), levelFbx[i]);
                }
            }
        }

        private static void RebindLeveledPrefab(string prefabPath, string[] levelFbx)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null) return;
            using (var scope = new PrefabUtility.EditPrefabContentsScope(prefabPath))
            {
                Transform root = scope.prefabContentsRoot.transform;
                foreach (MeshFilter mf in root.GetComponentsInChildren<MeshFilter>(true))
                {
                    string n = mf.name;
                    if (n.Contains("Lv1") || n.Contains("LevelVisual_1") || n.EndsWith("_1"))
                        RebindMeshFromFbx(mf.transform, levelFbx[0]);
                    else if (n.Contains("Lv2") || n.Contains("LevelVisual_2") || n.EndsWith("_2"))
                        RebindMeshFromFbx(mf.transform, levelFbx[1]);
                    else if (n.Contains("Lv3") || n.Contains("LevelVisual_3") || n.EndsWith("_3"))
                        RebindMeshFromFbx(mf.transform, levelFbx[2]);
                }
                PruneDeadMeshFilters(root);
            }
        }

        private static void RebindSinglePrefab(string prefabPath, string fbxPath, string preferredChildHint)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null) return;
            using (var scope = new PrefabUtility.EditPrefabContentsScope(prefabPath))
            {
                Transform root = scope.prefabContentsRoot.transform;
                MeshFilter[] mfs = root.GetComponentsInChildren<MeshFilter>(true);
                Transform chosen = null;
                foreach (MeshFilter mf in mfs)
                {
                    string n = mf.name;
                    if (n.Contains("Highlight") || n.Contains("Range") || n.Contains("Frozen") || n.Contains("Ring") || n.Contains("Shadow"))
                        continue;
                    if (!string.IsNullOrEmpty(preferredChildHint) && (n.Contains(preferredChildHint) || n.Contains("VisualRoot")))
                    {
                        chosen = mf.transform;
                        break;
                    }
                    if (chosen == null) chosen = mf.transform;
                }
                if (chosen != null) RebindMeshFromFbx(chosen, fbxPath);
                PruneDeadMeshFilters(root);
            }
        }

        private static void PruneDeadMeshFilters(Transform root)
        {
            foreach (MeshFilter mf in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf == null || mf.sharedMesh != null) continue;
                GameObject go = mf.gameObject;
                if (go.transform != root && go.GetComponent<Collider>() == null && go.GetComponents<MonoBehaviour>().Length == 0 && go.transform.childCount == 0)
                {
                    Object.DestroyImmediate(go);
                }
                else
                {
                    if (go.TryGetComponent<MeshRenderer>(out var mr)) Object.DestroyImmediate(mr);
                    Object.DestroyImmediate(mf);
                }
            }
        }

        private static void RebindSceneEnvMeshes()
        {
            const string EnvDir = "Assets/_Game/Art/Models/Env";
            Material groundMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Art/Materials/Mat_CanyonGround.mat");
            if (groundMat != null)
            {
                groundMat.SetTextureScale("_BaseMap", new Vector2(7f, 5f));
                groundMat.mainTextureScale = new Vector2(7f, 5f);
                EditorUtility.SetDirty(groundMat);
            }

            foreach (MeshFilter mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (mf == null) continue;
                string n = mf.gameObject.name;
                string pn = mf.transform.parent != null ? mf.transform.parent.name : "";
                if (n.Contains("Cliff") || pn.Contains("Cliff"))
                    RebindMeshFromFbx(mf.transform, $"{EnvDir}/Model_Env_CliffSegment.fbx");
                else if (n.Contains("CorePlatform") || pn.Contains("CorePlatform"))
                    RebindMeshFromFbx(mf.transform, $"{EnvDir}/Model_Env_CorePlatform.fbx");
                else if (n.Contains("PortalPad") || pn.Contains("PortalPad"))
                    RebindMeshFromFbx(mf.transform, $"{EnvDir}/Model_Env_PortalPad.fbx");
                else if (n.Contains("Barrier") || pn.Contains("Barrier"))
                    RebindMeshFromFbx(mf.transform, $"{EnvDir}/Model_Env_IndustrialBarrier.fbx");
                else if (n == "Ground" && groundMat != null && mf.TryGetComponent<MeshRenderer>(out var gmr))
                    gmr.sharedMaterial = groundMat;
            }

            foreach (MeshFilter mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (mf == null || mf.sharedMesh != null) continue;
                GameObject go = mf.gameObject;
                if (go.GetComponent<Collider>() == null && go.GetComponents<MonoBehaviour>().Length == 0 && go.transform.childCount == 0)
                {
                    Object.DestroyImmediate(go);
                }
                else
                {
                    if (go.TryGetComponent<MeshRenderer>(out var mr)) Object.DestroyImmediate(mr);
                    Object.DestroyImmediate(mf);
                }
            }
        }

        private static void VerifyGameplaySceneMeshes()
        {
            int sceneMissing = 0;
            foreach (MeshFilter mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (mf.sharedMesh == null)
                {
                    sceneMissing++;
                    Debug.LogError($"[Mesh Check] Missing Mesh in Gameplay scene: {mf.gameObject.name}");
                }
            }
            Debug.Log($"[Mesh Check] GameplayScene missingMeshes={sceneMissing}");
        }

        [MenuItem("Tools/CoreCraft/Capture Verification Screenshots")]
        public static void CaptureVerificationScreenshots()
        {
            string scratchDir = @"C:\Users\Shine\.gemini\antigravity\brain\6af58655-858d-4e00-ba02-ac507bf1276d\scratch";
            Directory.CreateDirectory(scratchDir);
            CaptureScenePng(MainMenuScenePath, Path.Combine(scratchDir, "final_mainmenu.png"));
            CaptureScenePng(GameplayScenePath, Path.Combine(scratchDir, "final_gameplay.png"));
        }

        private static void CaptureScenePng(string scenePath, string outPath)
        {
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            Camera cam = Camera.main ?? Object.FindAnyObjectByType<Camera>();
            if (cam == null)
            {
                Debug.LogError($"[Verify Capture] No Camera in {scenePath}");
                return;
            }

            foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                c.renderMode = RenderMode.ScreenSpaceCamera;
                c.worldCamera = cam;
                c.planeDistance = 1f;
            }

            Canvas.ForceUpdateCanvases();
            int w = 1280, h = 720;
            RenderTexture rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            cam.targetTexture = null;
            RenderTexture.active = null;
            Object.DestroyImmediate(rt);

            File.WriteAllBytes(outPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            Debug.Log($"[Verify Capture] Saved {outPath}");
        }
    }
}
