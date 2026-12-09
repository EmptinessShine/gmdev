using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TD.Ads;
using TD.Audio;
using TD.Core;
using TD.Data;
using TD.Save;

namespace TD.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        private static TMP_FontAsset starFont;

        [Header("Primary Actions")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button quitButton;

        [Header("Level Select")]
        [SerializeField] private Button[] levelButtons;
        [SerializeField] private TMP_Text[] levelButtonLabels;
        [SerializeField] private TMP_Text saveInfoText;

        [Header("Reset Progress")]
        [SerializeField] private Button resetProgressButton;
        [SerializeField] private GameObject confirmResetPanel;
        [SerializeField] private Button confirmResetYesButton;
        [SerializeField] private Button confirmResetCancelButton;

        [Header("Settings")]
        [SerializeField] private Button settingsButton;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Button closeSettingsButton;

        [Header("Localization & Store/Ads")]
        [SerializeField] private Button langEnButton;
        [SerializeField] private Button langRuButton;
        [SerializeField] private Button langKzButton;
        [SerializeField] private Button privacyPolicyButton;

        private void Start()
        {
            Time.timeScale = 1f;

            for (int i = 0; i < levelButtons.Length; i++)
            {
                int index = i;
                if (levelButtons[i] != null)
                {
                    levelButtons[i].onClick.AddListener(() => StartLevel(index));
                }
            }

            if (playButton != null) playButton.onClick.AddListener(PlayLatestUnlocked);
            if (quitButton != null) quitButton.onClick.AddListener(QuitGame);

            if (resetProgressButton != null) resetProgressButton.onClick.AddListener(OpenResetConfirm);
            if (confirmResetYesButton != null) confirmResetYesButton.onClick.AddListener(ConfirmReset);
            if (confirmResetCancelButton != null) confirmResetCancelButton.onClick.AddListener(CloseResetConfirm);

            if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
            if (closeSettingsButton != null) closeSettingsButton.onClick.AddListener(CloseSettings);

            if (langEnButton != null) langEnButton.onClick.AddListener(() => SelectLanguage("en"));
            if (langRuButton != null) langRuButton.onClick.AddListener(() => SelectLanguage("ru"));
            if (langKzButton != null) langKzButton.onClick.AddListener(() => SelectLanguage("kz"));
            if (privacyPolicyButton != null) privacyPolicyButton.onClick.AddListener(OpenPrivacyPolicy);

            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged += RefreshLevelButtons;
            }

            if (confirmResetPanel != null) confirmResetPanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            RefreshLevelButtons();
            AdsManager.Instance?.ShowBanner();
        }

        private void OnDestroy()
        {
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged -= RefreshLevelButtons;
            }
        }

        private void RefreshLevelButtons()
        {
            SaveManager sm = SaveManager.Instance;
            LevelData[] levels = sm != null ? sm.Levels : null;

            for (int i = 0; i < levelButtons.Length; i++)
            {
                bool hasLevel = levels != null && i < levels.Length && levels[i] != null;
                if (levelButtons[i] != null) levelButtons[i].gameObject.SetActive(hasLevel);
                if (!hasLevel) continue;

                bool unlocked = sm.IsLevelUnlocked(i);
                int bestHp = sm.GetBestBaseHp(i);
                if (levelButtons[i] != null) levelButtons[i].interactable = unlocked;

                if (i < levelButtonLabels.Length && levelButtonLabels[i] != null)
                {
                    string status = !unlocked
                        ? LocalizationManager.Get("menu.locked", "LOCKED")
                        : (bestHp > 0 ? LocalizationManager.Format("menu.best_hp", bestHp) : LocalizationManager.Get("menu.unlocked", "Unlocked"));
                    int stars = sm.GetBestStars(i);
                    if (unlocked && stars > 0)
                    {
                        status += " " + FormatStars(levelButtonLabels[i], stars);
                    }
                    string lvlName = LocalizationManager.Get("level." + levels[i].levelName, levels[i].levelName);
                    levelButtonLabels[i].text = $"{lvlName}\n{status}";
                }
            }

            if (saveInfoText != null && sm != null)
            {
                saveInfoText.text = $"{LocalizationManager.Get("menu.unlocked", "Unlocked")}: {sm.Data.unlockedLevelCount}/{sm.LevelCount}  |  {LocalizationManager.Format("menu.best_score", sm.Data.bestScore)}";
            }

            RefreshLanguageButtons();
        }

        private void SelectLanguage(string code)
        {
            AudioManager.Instance?.PlayUIClick();
            LocalizationManager.Instance?.SetLanguage(code);
        }

        private void RefreshLanguageButtons()
        {
            string cur = LocalizationManager.Instance != null ? LocalizationManager.Instance.CurrentLanguage : "en";
            SetLangBtnState(langEnButton, cur == "en");
            SetLangBtnState(langRuButton, cur == "ru");
            SetLangBtnState(langKzButton, cur == "kz");
        }

        private static void SetLangBtnState(Button btn, bool active)
        {
            if (btn == null) return;
            Image img = btn.GetComponent<Image>();
            if (img != null)
            {
                img.color = active ? new Color(1f, 0.85f, 0.25f) : Color.white;
            }
        }

        private static void OpenPrivacyPolicy()
        {
            AudioManager.Instance?.PlayUIClick();
            string url = AdsManager.Instance != null && AdsManager.Instance.Config != null
                ? AdsManager.Instance.Config.privacyPolicyUrl
                : "https://rasul-corecraft.github.io/privacy-policy.html";
            Application.OpenURL(url);
        }

        internal static string FormatStars(TMP_Text label, int count)
        {
            const char star = '\u2605';
            if (count <= 0) return string.Empty;

            TMP_FontAsset font = label.font;
            if (font != null && !font.HasCharacter(star, true, true))
            {
                if (starFont == null)
                {
                    starFont = TMP_FontAsset.CreateFontAsset("Segoe UI Symbol", "Regular")
                        ?? TMP_FontAsset.CreateFontAsset("DejaVu Sans", "Book")
                        ?? TMP_FontAsset.CreateFontAsset("Apple Symbols", "Regular");
                }

                if (starFont != null && starFont.HasCharacter(star, false, true))
                {
                    font.fallbackFontAssetTable ??= new System.Collections.Generic.List<TMP_FontAsset>();
                    if (!font.fallbackFontAssetTable.Contains(starFont)) font.fallbackFontAssetTable.Add(starFont);
                }
                else
                {
                    return $"{count}/3";
                }
            }

            return new string(star, count);
        }

        private void PlayLatestUnlocked()
        {
            int idx = SaveManager.Instance != null ? Mathf.Max(0, SaveManager.Instance.Data.unlockedLevelCount - 1) : 0;
            StartLevel(idx);
        }

        private void QuitGame()
        {
            AudioManager.Instance?.PlayUIClick();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void StartLevel(int index)
        {
            AudioManager.Instance?.PlayUIClick();
            AdsManager.Instance?.HideBanner();
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.SelectedLevelIndex = index;
            }
            SceneManager.LoadScene("Gameplay");
        }

        private void OpenResetConfirm()
        {
            AudioManager.Instance?.PlayUIClick();
            if (confirmResetPanel != null) confirmResetPanel.SetActive(true);
        }

        private void CloseResetConfirm()
        {
            AudioManager.Instance?.PlayUIClick();
            if (confirmResetPanel != null) confirmResetPanel.SetActive(false);
        }

        private void ConfirmReset()
        {
            AudioManager.Instance?.PlayUIClick();
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.ResetProgress();
            }
            CloseResetConfirm();
            RefreshLevelButtons();
        }

        private void OpenSettings()
        {
            AudioManager.Instance?.PlayUIClick();
            if (settingsPanel != null) settingsPanel.SetActive(true);
        }

        private void CloseSettings()
        {
            AudioManager.Instance?.PlayUIClick();
            if (settingsPanel != null) settingsPanel.SetActive(false);
        }
    }
}
