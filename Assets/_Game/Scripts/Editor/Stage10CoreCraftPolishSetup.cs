using System;
using TD.Data;
using TD.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TD.Editor
{
    public static class Stage10CoreCraftPolishSetup
    {
        private const string GameplayPath = "Assets/_Game/Scenes/Gameplay.unity";
        private const string MainMenuPath = "Assets/_Game/Scenes/MainMenu.unity";
        private const string PlayerDataPath = "Assets/_Game/Data/PlayerData.asset";

        [MenuItem("CoreCraft/Stage 10 - Apply Polish & UI Wiring")]
        public static void Run()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            SaveScene(EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single));
            Scene gameplay = EditorSceneManager.OpenScene(GameplayPath, OpenSceneMode.Single);
            HudUI hud = UnityEngine.Object.FindAnyObjectByType<HudUI>();
            BuildPanelUI buildPanel = UnityEngine.Object.FindAnyObjectByType<BuildPanelUI>();
            if (hud == null || buildPanel == null)
                throw new InvalidOperationException("Gameplay is missing HudUI or BuildPanelUI.");

            WireHud(new SerializedObject(hud));
            WireBuildPanel(new SerializedObject(buildPanel));
            SaveScene(gameplay);

            PlayerData playerData = AssetDatabase.LoadAssetAtPath<PlayerData>(PlayerDataPath)
                ?? throw new InvalidOperationException($"Missing asset: {PlayerDataPath}");
            playerData.engineerAuraRadius = 3.2f;
            playerData.wallRepairPerSecond = 28f;
            playerData.towerThawBonusRate = 2.5f;
            EditorUtility.SetDirty(playerData);
            AssetDatabase.SaveAssetIfDirty(playerData);

            Debug.Log("CoreCraft Stage 10: saved MainMenu, Gameplay and PlayerData defaults.");
        }

        private static void WireHud(SerializedObject hud)
        {
            Button pause = (Button)hud.FindProperty("pauseButton").objectReferenceValue;
            RectTransform topBar = (RectTransform)pause.transform.parent;
            TMP_FontAsset font = ((TMP_Text)hud.FindProperty("waveText").objectReferenceValue).font;

            WireButton(hud, "SpeedToggleButton", "speedToggleButton", "speedToggleLabel",
                topBar, font, "1x", new Vector2(0f, 0f), new Vector2(74f, -50f), new Vector2(116f, 80f), true);
            Button earlyWave = WireButton(hud, "EarlyWaveButton", "earlyWaveButton", "earlyWaveLabel",
                topBar, font, "Next wave", new Vector2(0f, 0f), new Vector2(251f, -50f), new Vector2(214f, 80f), true);
            earlyWave.interactable = false;

            Transform box = ((GameObject)hud.FindProperty("winPanel").objectReferenceValue).transform.Find("Box");
            TMP_Text summary = EnsureText(box, "WinSummaryText", font, "", 26f);
            Place(summary.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(440f, 76f));
            hud.FindProperty("winSummaryText").objectReferenceValue = summary;
            hud.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WireBuildPanel(SerializedObject panel)
        {
            Transform manageGroup = ((GameObject)panel.FindProperty("manageGroup").objectReferenceValue).transform;
            TMP_Text info = (TMP_Text)panel.FindProperty("towerInfoText").objectReferenceValue;
            TMP_Text stats = (TMP_Text)panel.FindProperty("towerStatsText").objectReferenceValue;
            foreach (TMP_Text text in new[] { info, stats })
            {
                RectTransform rect = text.rectTransform;
                rect.offsetMax = new Vector2(340f, rect.offsetMax.y);
                text.enableAutoSizing = true;
                text.fontSizeMin = 16f;
                text.fontSizeMax = text == info ? 30f : 22f;
            }

            Vector2 left = new Vector2(0f, 0.5f);
            Button upgrade = (Button)panel.FindProperty("upgradeButton").objectReferenceValue;
            Button sell = (Button)panel.FindProperty("sellButton").objectReferenceValue;
            Place((RectTransform)upgrade.transform, left, new Vector2(553f, 0f), new Vector2(142f, 96f));
            Place((RectTransform)sell.transform, left, new Vector2(686f, 0f), new Vector2(108f, 96f));
            WireButton(panel, "TargetModeButton", "targetModeButton", "targetModeLabel", manageGroup,
                info.font, "First", left, new Vector2(412f, 0f), new Vector2(124f, 96f), false);
            WireButton(panel, "RepairButton", "repairButton", "repairButtonLabel", manageGroup,
                info.font, "Repair", left, new Vector2(412f, 0f), new Vector2(124f, 96f), false);
            panel.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Button WireButton(SerializedObject owner, string name, string buttonField, string labelField,
            Transform parent, TMP_FontAsset font, string caption, Vector2 anchor, Vector2 position, Vector2 size, bool active)
        {
            Transform existing = parent.Find(name);
            GameObject go = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform));
            if (existing == null) go.transform.SetParent(parent, false);
            Place((RectTransform)go.transform, anchor, position, size);

            Image image = go.GetComponent<Image>() ?? go.AddComponent<Image>();
            image.color = new Color(0.24f, 0.34f, 0.48f);
            Button button = go.GetComponent<Button>() ?? go.AddComponent<Button>();
            button.targetGraphic = image;

            TMP_Text label = EnsureText(go.transform, "Label", font, caption, 26f);
            RectTransform rect = label.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(6f, 4f);
            rect.offsetMax = new Vector2(-6f, -4f);

            go.SetActive(active);
            owner.FindProperty(buttonField).objectReferenceValue = button;
            owner.FindProperty(labelField).objectReferenceValue = label;
            return button;
        }

        private static TMP_Text EnsureText(Transform parent, string name, TMP_FontAsset font, string caption, float size)
        {
            Transform existing = parent.Find(name);
            GameObject go = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform));
            if (existing == null) go.transform.SetParent(parent, false);
            TMP_Text text = go.GetComponent<TMP_Text>() ?? go.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.text = caption;
            text.fontSize = size;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            return text;
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void SaveScene(Scene scene)
        {
            if (!EditorSceneManager.SaveScene(scene))
                throw new InvalidOperationException($"Could not save {scene.path}.");
        }
    }
}
