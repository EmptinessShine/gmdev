using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TD.Ads;
using TD.Audio;
using TD.Core;
using TD.Enemies;
using TD.Save;
using TD.VFX;

namespace TD.UI
{
    public class HudUI : MonoBehaviour
    {
        [Header("HUD Text")]
        [SerializeField] private TMP_Text goldText;
        [SerializeField] private TMP_Text baseHpText;
        [SerializeField] private TMP_Text heartsText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text enemiesText;
        [SerializeField] private TMP_Text waveText;
        [SerializeField] private TMP_Text levelText;

        [Header("Hero Action Controls")]
        [SerializeField] private Button dashButton;
        [SerializeField] private TMP_Text dashButtonLabel;

        [Header("Wave Controls")]
        [SerializeField] private Button speedToggleButton;
        [SerializeField] private TMP_Text speedToggleLabel;
        [SerializeField] private Button earlyWaveButton;
        [SerializeField] private TMP_Text earlyWaveLabel;

        [Header("Juice Toggle")]
        [SerializeField] private Button juiceToggleButton;
        [SerializeField] private TMP_Text juiceToggleLabel;

        [Header("Pause")]
        [SerializeField] private Button pauseButton;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button pauseRestartButton;
        [SerializeField] private Button pauseMenuButton;

        [Header("End Panels")]
        [SerializeField] private GameObject winPanel;
        [SerializeField] private TMP_Text winSummaryText;
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button winRestartButton;
        [SerializeField] private Button winMenuButton;
        [SerializeField] private GameObject losePanel;
        [SerializeField] private Button loseRestartButton;
        [SerializeField] private Button loseMenuButton;

        [Header("Ads (Test Mode)")]
        [SerializeField] private Button adOreButton;
        [SerializeField] private Button reviveAdButton;

        private bool usedReviveThisRun;

        private void Start()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null)
            {
                return;
            }

            gm.OnGoldChanged += UpdateGold;
            gm.OnBaseHpChanged += UpdateBaseHp;
            gm.OnScoreChanged += UpdateScore;
            gm.OnEnemiesChanged += UpdateEnemies;
            gm.OnWaveChanged += UpdateWave;
            gm.OnStateChanged += UpdateStatePanels;

            if (speedToggleButton != null) speedToggleButton.onClick.AddListener(ToggleSpeed);
            if (speedToggleLabel != null)
            {
                gm.OnSpeedChanged += UpdateSpeed;
                UpdateSpeed(gm.SpeedMultiplier);
            }

            if (earlyWaveButton != null) earlyWaveButton.onClick.AddListener(CallEarlyWave);
            if (earlyWaveButton != null || earlyWaveLabel != null)
            {
                WaveSpawner spawner = WaveSpawner.Instance;
                if (spawner != null)
                {
                    spawner.OnEarlyWaveStateChanged += UpdateEarlyWave;
                    UpdateEarlyWave(spawner.CanCallNextWaveEarly, spawner.NextWaveDelayRemaining);
                }
                else
                {
                    UpdateEarlyWave(false, 0f);
                }
            }

            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.OnHpChanged += UpdateHearts;
                PlayerController.Instance.OnDashCooldownChanged += UpdateDashCooldown;
                if (dashButton != null) dashButton.onClick.AddListener(PlayerController.Instance.TriggerDash);
                if (heartsText != null)
                {
                    PlayerController.Instance.OnRespawnTimerChanged += UpdateRespawn;
                    UpdateRespawn(PlayerController.Instance.RespawnRemaining);
                }
                UpdateDashCooldown(PlayerController.Instance.DashCooldownRemaining, PlayerController.Instance.DashCooldownTotal);
            }

            if (pauseButton != null) pauseButton.onClick.AddListener(() => { AudioManager.Instance?.PlayUIClick(); gm.TogglePause(); });
            if (resumeButton != null) resumeButton.onClick.AddListener(() => { AudioManager.Instance?.PlayUIClick(); gm.TogglePause(); });
            if (pauseRestartButton != null) pauseRestartButton.onClick.AddListener(() => { AudioManager.Instance?.PlayUIClick(); RunWithInterstitial(gm.RestartLevel); });
            if (pauseMenuButton != null) pauseMenuButton.onClick.AddListener(() => { AudioManager.Instance?.PlayUIClick(); AdsManager.Instance?.HideBanner(); gm.ReturnToMenu(); });
            if (nextLevelButton != null) nextLevelButton.onClick.AddListener(() => { AudioManager.Instance?.PlayUIClick(); RunWithInterstitial(gm.LoadNextLevel); });
            if (winRestartButton != null) winRestartButton.onClick.AddListener(() => { AudioManager.Instance?.PlayUIClick(); RunWithInterstitial(gm.RestartLevel); });
            if (winMenuButton != null) winMenuButton.onClick.AddListener(() => { AudioManager.Instance?.PlayUIClick(); AdsManager.Instance?.HideBanner(); gm.ReturnToMenu(); });
            if (loseRestartButton != null) loseRestartButton.onClick.AddListener(() => { AudioManager.Instance?.PlayUIClick(); RunWithInterstitial(gm.RestartLevel); });
            if (loseMenuButton != null) loseMenuButton.onClick.AddListener(() => { AudioManager.Instance?.PlayUIClick(); AdsManager.Instance?.HideBanner(); gm.ReturnToMenu(); });

            if (adOreButton != null)
            {
                adOreButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayUIClick();
                    int bonus = AdsManager.Instance != null && AdsManager.Instance.Config != null ? AdsManager.Instance.Config.rewardOreAmount : 100;
                    if (AdsManager.Instance != null) AdsManager.Instance.ShowRewarded(() => gm.AddGold(bonus));
                    else gm.AddGold(bonus);
                });
            }

            if (reviveAdButton != null)
            {
                reviveAdButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayUIClick();
                    int hp = AdsManager.Instance != null && AdsManager.Instance.Config != null ? AdsManager.Instance.Config.rewardReviveHp : 5;
                    void DoRevive()
                    {
                        usedReviveThisRun = true;
                        gm.ReviveBase(hp);
                    }
                    if (AdsManager.Instance != null) AdsManager.Instance.ShowRewarded(DoRevive);
                    else DoRevive();
                });
            }

            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged += RefreshLocalizedHud;
            }

            if (juiceToggleButton != null)
            {
                juiceToggleButton.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayUIClick();
                    JuiceManager.Instance?.ToggleJuice();
                });
            }

            if (JuiceManager.Instance != null)
            {
                JuiceManager.Instance.OnJuiceToggled += UpdateJuiceToggle;
                UpdateJuiceToggle(JuiceManager.Instance.JuiceEnabled);
            }

            if (levelText != null && gm.ActiveLevel != null)
            {
                levelText.text = gm.ActiveLevel.levelName;
            }

            UpdateGold(gm.Gold);
            UpdateBaseHp(gm.BaseHp);
            UpdateScore(gm.Score);
            UpdateEnemies(gm.RemainingEnemies);
            UpdateWave(gm.CurrentWave, gm.TotalWaves);
            ConfigurePausePanelLayout();
            UpdateStatePanels(gm.State);
        }

        private void OnDestroy()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null)
            {
                gm.OnGoldChanged -= UpdateGold;
                gm.OnBaseHpChanged -= UpdateBaseHp;
                gm.OnScoreChanged -= UpdateScore;
                gm.OnEnemiesChanged -= UpdateEnemies;
                gm.OnWaveChanged -= UpdateWave;
                gm.OnStateChanged -= UpdateStatePanels;
                gm.OnSpeedChanged -= UpdateSpeed;
            }

            if (speedToggleButton != null) speedToggleButton.onClick.RemoveListener(ToggleSpeed);
            if (earlyWaveButton != null) earlyWaveButton.onClick.RemoveListener(CallEarlyWave);
            if (WaveSpawner.Instance != null) WaveSpawner.Instance.OnEarlyWaveStateChanged -= UpdateEarlyWave;

            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.OnHpChanged -= UpdateHearts;
                PlayerController.Instance.OnDashCooldownChanged -= UpdateDashCooldown;
                PlayerController.Instance.OnRespawnTimerChanged -= UpdateRespawn;
            }

            if (JuiceManager.Instance != null)
            {
                JuiceManager.Instance.OnJuiceToggled -= UpdateJuiceToggle;
            }

            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged -= RefreshLocalizedHud;
            }
        }

        private static void RunWithInterstitial(System.Action action)
        {
            AdsManager.Instance?.HideBanner();
            if (AdsManager.Instance != null) AdsManager.Instance.ShowInterstitial(action);
            else action?.Invoke();
        }

        private void RefreshLocalizedHud()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null) return;
            UpdateGold(gm.Gold);
            UpdateBaseHp(gm.BaseHp);
            UpdateScore(gm.Score);
            UpdateWave(gm.CurrentWave, gm.TotalWaves);
            if (JuiceManager.Instance != null) UpdateJuiceToggle(JuiceManager.Instance.JuiceEnabled);
        }

        private void UpdateJuiceToggle(bool enabled)
        {
            if (juiceToggleLabel != null)
            {
                juiceToggleLabel.text = enabled
                    ? LocalizationManager.Get("hud.juice_on", "FX: ON")
                    : LocalizationManager.Get("hud.juice_off", "FX: OFF");
            }

            if (juiceToggleButton != null)
            {
                Image img = juiceToggleButton.GetComponent<Image>();
                if (img != null)
                {
                    img.color = enabled ? Color.white : new Color(0.65f, 0.68f, 0.72f);
                }
            }
        }

        private void UpdateGold(int gold)
        {
            if (goldText != null) goldText.text = $"{gold}";
        }

        private void UpdateBaseHp(int hp)
        {
            if (baseHpText != null) baseHpText.text = $"{hp}";
        }

        private void UpdateHearts(int current, int max)
        {
            if (heartsText != null) heartsText.SetText("{0}/{1}", (float)current, max);
        }

        private void UpdateRespawn(float remaining)
        {
            if (heartsText == null) return;
            if (remaining > 0f)
            {
                heartsText.text = LocalizationManager.Format("hud.respawn", Mathf.Ceil(remaining * 10f) * 0.1f);
            }
            else if (PlayerController.Instance != null)
            {
                UpdateHearts(PlayerController.Instance.CurrentHp, PlayerController.Instance.MaxHp);
            }
        }

        private void ToggleSpeed()
        {
            AudioManager.Instance?.PlayUIClick();
            GameManager.Instance?.ToggleGameSpeed();
        }

        private void UpdateSpeed(float multiplier)
        {
            if (speedToggleLabel != null) speedToggleLabel.text = multiplier == 2f ? "2x" : "1x";
        }

        private void CallEarlyWave()
        {
            WaveSpawner spawner = WaveSpawner.Instance;
            if (spawner != null && spawner.CallNextWaveEarly() > 0) AudioManager.Instance?.PlayUIClick();
        }

        private void UpdateEarlyWave(bool canCallEarly, float remaining)
        {
            if (earlyWaveButton != null) earlyWaveButton.interactable = canCallEarly;
            if (earlyWaveLabel == null) return;

            if (canCallEarly) earlyWaveLabel.SetText("Next wave ({0}s)", Mathf.Ceil(remaining));
            else earlyWaveLabel.text = "Next wave";
        }

        private void UpdateScore(int score)
        {
            if (scoreText != null) scoreText.text = $"{score}";
        }

        private void UpdateDashCooldown(float remaining, float total)
        {
            if (dashButton != null) dashButton.interactable = remaining <= 0.01f;
            if (dashButtonLabel != null)
            {
                dashButtonLabel.text = remaining > 0.05f ? $"{remaining:0.0}s" : LocalizationManager.Get("hud.dash", "DASH");
            }
        }

        private void UpdateEnemies(int remaining)
        {
            if (enemiesText != null) enemiesText.text = $"Foes: {remaining}";
        }

        private void UpdateWave(int current, int total)
        {
            if (waveText != null)
            {
                waveText.text = total > 0 ? $"{current}/{total}" : string.Empty;
            }
        }

        private void UpdateStatePanels(GameState state)
        {
            GameManager gm = GameManager.Instance;
            if (state == GameState.Won && winSummaryText != null && gm != null)
            {
                int startingHp = gm.ActiveLevel != null ? gm.ActiveLevel.startingBaseHp :
                    (gm.Config != null ? gm.Config.startingBaseHp : 1);
                int stars = SaveManager.CalculateStars(gm.BaseHp, startingHp);
                winSummaryText.text = $"{MainMenuUI.FormatStars(winSummaryText, stars)}\n{LocalizationManager.Format("hud.base", gm.BaseHp)}/{startingHp}  |  {LocalizationManager.Format("hud.score", gm.Score)}";
            }

            if (pausePanel != null) pausePanel.SetActive(state == GameState.Paused);
            if (winPanel != null) winPanel.SetActive(state == GameState.Won);
            if (losePanel != null) losePanel.SetActive(state == GameState.Lost);

            if (reviveAdButton != null)
            {
                reviveAdButton.gameObject.SetActive(state == GameState.Lost && !usedReviveThisRun);
            }

            if (state == GameState.Playing) AdsManager.Instance?.HideBanner();
            else AdsManager.Instance?.ShowBanner();

            if (nextLevelButton != null && gm != null)
            {
                nextLevelButton.gameObject.SetActive(state == GameState.Won && gm.HasNextLevel);
            }
        }

        private void ConfigurePausePanelLayout()
        {
            if (pausePanel == null) return;
            Transform pauseBox = pausePanel.transform.Find("Box");
            if (pauseBox == null) return;

            if (pauseBox.TryGetComponent<RectTransform>(out RectTransform brt))
            {
                brt.anchorMin = new Vector2(0.5f, 0.5f);
                brt.anchorMax = new Vector2(0.5f, 0.5f);
                brt.pivot = new Vector2(0.5f, 0.5f);
                brt.anchoredPosition = new Vector2(0f, 15f);
                brt.sizeDelta = new Vector2(640f, 620f);
            }

            Transform titleTf = pauseBox.Find("Title") ?? pauseBox.Find("TitleText");
            if (titleTf != null && titleTf.TryGetComponent<RectTransform>(out RectTransform trt))
            {
                trt.anchorMin = new Vector2(0f, 1f);
                trt.anchorMax = new Vector2(1f, 1f);
                trt.pivot = new Vector2(0.5f, 1f);
                trt.anchoredPosition = new Vector2(0f, -18f);
                trt.sizeDelta = new Vector2(-40f, 56f);

                if (titleTf.TryGetComponent<TMP_Text>(out TMP_Text titleTmp))
                {
                    EnsureLocalizedKey(titleTmp, "pause.title");
                }
            }

            Transform audioSliders = pauseBox.Find("AudioSliders");
            if (audioSliders != null)
            {
                if (audioSliders.TryGetComponent<RectTransform>(out RectTransform art))
                {
                    art.anchorMin = Vector2.zero;
                    art.anchorMax = Vector2.one;
                    art.offsetMin = Vector2.zero;
                    art.offsetMax = Vector2.zero;
                }

                PositionPauseSliderRow(audioSliders, "Master", "settings.master", 170f);
                PositionPauseSliderRow(audioSliders, "Music", "settings.music", 112f);
                PositionPauseSliderRow(audioSliders, "SFX", "settings.sfx", 54f);
            }

            Button resolvedResume = resumeButton;
            if (resolvedResume == null)
            {
                Transform resumeTf = pauseBox.Find("PrimaryButton") ?? pauseBox.Find("ResumeButton");
                if (resumeTf != null) resolvedResume = resumeTf.GetComponent<Button>();
            }

            PositionPauseButton(resolvedResume, "pause.resume", -48f, styleAsResume: true);
            PositionPauseButton(pauseRestartButton, "pause.restart", -126f, styleAsResume: false);
            PositionPauseButton(pauseMenuButton, "pause.menu", -204f, styleAsResume: false);
        }

        private static void PositionPauseSliderRow(Transform audioSliders, string prefix, string locKey, float yPos)
        {
            Transform labelTf = audioSliders.Find($"{prefix}Label");
            if (labelTf != null && labelTf.TryGetComponent<RectTransform>(out RectTransform lrt))
            {
                lrt.anchorMin = new Vector2(0.5f, 0.5f);
                lrt.anchorMax = new Vector2(0.5f, 0.5f);
                lrt.offsetMin = new Vector2(-275f, yPos - 20f);
                lrt.offsetMax = new Vector2(-135f, yPos + 20f);

                if (labelTf.TryGetComponent<TMP_Text>(out TMP_Text labelTmp))
                {
                    EnsureLocalizedKey(labelTmp, locKey);
                }
            }

            Transform sliderTf = audioSliders.Find($"{prefix}Slider");
            if (sliderTf != null && sliderTf.TryGetComponent<RectTransform>(out RectTransform srt))
            {
                srt.anchorMin = new Vector2(0.5f, 0.5f);
                srt.anchorMax = new Vector2(0.5f, 0.5f);
                srt.pivot = new Vector2(0.5f, 0.5f);
                srt.anchoredPosition = new Vector2(20f, yPos);
                srt.sizeDelta = new Vector2(270f, 32f);
            }

            Transform valueTf = audioSliders.Find($"{prefix}Value");
            if (valueTf != null && valueTf.TryGetComponent<RectTransform>(out RectTransform vrt))
            {
                vrt.anchorMin = new Vector2(0.5f, 0.5f);
                vrt.anchorMax = new Vector2(0.5f, 0.5f);
                vrt.offsetMin = new Vector2(175f, yPos - 20f);
                vrt.offsetMax = new Vector2(275f, yPos + 20f);
            }
        }

        private void PositionPauseButton(Button btn, string locKey, float yPos, bool styleAsResume)
        {
            if (btn == null) return;
            if (styleAsResume)
            {
                btn.gameObject.SetActive(true);
                btn.transform.SetAsLastSibling();
            }

            if (btn.TryGetComponent<RectTransform>(out RectTransform rt))
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0f, yPos);
                rt.sizeDelta = new Vector2(380f, 64f);
            }

            if (styleAsResume && btn.TryGetComponent<Image>(out Image btnImg) && btnImg.sprite == null)
            {
                Image templateImg = pauseRestartButton != null ? pauseRestartButton.GetComponent<Image>() : null;
                if (templateImg != null && templateImg.sprite != null)
                {
                    btnImg.sprite = templateImg.sprite;
                    btnImg.type = Image.Type.Sliced;
                    btnImg.pixelsPerUnitMultiplier = templateImg.pixelsPerUnitMultiplier;
                }
                btnImg.color = new Color(0.18f, 0.68f, 0.34f, 1f);
            }

            TMP_Text lbl = btn.GetComponentInChildren<TMP_Text>(true);
            if (lbl != null)
            {
                if (styleAsResume)
                {
                    lbl.color = Color.white;
                    lbl.enableAutoSizing = true;
                    lbl.fontSizeMin = 13f;
                    lbl.fontSizeMax = 24f;
                    lbl.alignment = TextAlignmentOptions.Center;

                    TMP_Text templateLbl = pauseRestartButton != null ? pauseRestartButton.GetComponentInChildren<TMP_Text>(true) : null;
                    if (templateLbl != null && templateLbl.font != null)
                    {
                        lbl.font = templateLbl.font;
                    }
                }
                EnsureLocalizedKey(lbl, locKey);
            }
        }

        private static void EnsureLocalizedKey(TMP_Text tmp, string key)
        {
            if (tmp == null || string.IsNullOrEmpty(key)) return;
            tmp.text = LocalizationManager.Get(key, tmp.text);
            LocalizedText lt = tmp.GetComponent<LocalizedText>();
            if (lt == null) lt = tmp.gameObject.AddComponent<LocalizedText>();
            lt.SetKey(key);
        }
    }
}
