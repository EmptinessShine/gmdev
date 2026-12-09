using System;
using System.Collections;
using TD.Audio;
using TD.Core;
using TD.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TD.Ads
{
    public class AdsManager : MonoBehaviour
    {
        public static AdsManager Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() => Instance = null;

        [SerializeField] private AdsConfig config;
        [SerializeField] private TMP_FontAsset uiFont;

        private Canvas overlayCanvas;
        private GameObject bannerBar;
        private TMP_Text bannerLabel;
        private GameObject fullscreenPanel;
        private TMP_Text fullscreenTitle;
        private TMP_Text fullscreenUnitIdText;
        private TMP_Text fullscreenTimerText;
        private Button fullscreenCloseBtn;
        private TMP_Text fullscreenCloseLabel;

        private float lastInterstitialTime = -999f;
        private Action pendingOnClosed;
        private Action pendingOnRewarded;
        private bool isShowingFullscreen;
        private bool rewardEarned;

        public AdsConfig Config => config;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildTestOverlay();

            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged += RefreshLocalizedTexts;
            }
        }

        private void OnDestroy()
        {
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged -= RefreshLocalizedTexts;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void ShowBanner()
        {
            if (bannerBar != null)
            {
                RefreshLocalizedTexts();
                bannerBar.SetActive(true);
            }
        }

        public void HideBanner()
        {
            if (bannerBar != null)
            {
                bannerBar.SetActive(false);
            }
        }

        public void ShowInterstitial(Action onClosed = null)
        {
            float cooldown = config != null ? config.interstitialCooldownSeconds : 30f;
            if (isShowingFullscreen || Time.realtimeSinceStartup - lastInterstitialTime < cooldown)
            {
                onClosed?.Invoke();
                return;
            }

            lastInterstitialTime = Time.realtimeSinceStartup;
            string unitId = config != null ? config.interstitialAdUnitId : "ca-app-pub-3940256099942544/1033173712";
            StartCoroutine(ShowTestFullscreenRoutine(
                LocalizationManager.Get("ads.interstitial_title", "РЕКЛАМНАЯ ПАУЗА"),
                LocalizationManager.Get("ads.interstitial_desc", "Спасибо за игру в CoreCraft!"),
                unitId,
                2.0f,
                isRewarded: false,
                onRewarded: null,
                onClosed: onClosed));
        }

        public void ShowRewarded(Action onRewarded, Action onClosed = null)
        {
            if (isShowingFullscreen)
            {
                onClosed?.Invoke();
                return;
            }

            string unitId = config != null ? config.rewardedAdUnitId : "ca-app-pub-3940256099942544/5224354917";
            StartCoroutine(ShowTestFullscreenRoutine(
                LocalizationManager.Get("ads.rewarded_title", "БОНУСНАЯ РЕКЛАМА"),
                LocalizationManager.Get("ads.rewarded_desc", "Досмотрите таймер, чтобы забрать награду"),
                unitId,
                3.0f,
                isRewarded: true,
                onRewarded: onRewarded,
                onClosed: onClosed));
        }

        private IEnumerator ShowTestFullscreenRoutine(
            string title,
            string subtitle,
            string unitId,
            float waitSeconds,
            bool isRewarded,
            Action onRewarded,
            Action onClosed)
        {
            isShowingFullscreen = true;
            rewardEarned = false;
            pendingOnRewarded = onRewarded;
            pendingOnClosed = onClosed;

            float prevTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            AudioManager.Instance?.SetPaused(true);

            if (fullscreenPanel != null) fullscreenPanel.SetActive(true);
            if (fullscreenTitle != null) fullscreenTitle.text = title;
            if (fullscreenUnitIdText != null) fullscreenUnitIdText.text = subtitle;
            if (fullscreenCloseBtn != null) fullscreenCloseBtn.interactable = false;

            float remaining = waitSeconds;
            while (remaining > 0f)
            {
                if (fullscreenTimerText != null)
                {
                    fullscreenTimerText.text = LocalizationManager.Format("ads.close_wait", Mathf.CeilToInt(remaining));
                }

                if (fullscreenCloseLabel != null)
                {
                    fullscreenCloseLabel.text = $"{Mathf.CeilToInt(remaining)}...";
                }

                yield return new WaitForSecondsRealtime(0.25f);
                remaining -= 0.25f;
            }

            if (isRewarded)
            {
                rewardEarned = true;
            }

            if (fullscreenTimerText != null) fullscreenTimerText.text = LocalizationManager.Get("ads.ready", "Готово!");
            if (fullscreenCloseBtn != null) fullscreenCloseBtn.interactable = true;
            if (fullscreenCloseLabel != null)
            {
                fullscreenCloseLabel.text = isRewarded
                    ? LocalizationManager.Get("ads.claim", "CLAIM REWARD")
                    : LocalizationManager.Get("settings.close", "CLOSE");
            }

            while (isShowingFullscreen)
            {
                yield return null;
            }

            Time.timeScale = prevTimeScale;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestoreGameplayTimeScale();
                AudioManager.Instance?.SetPaused(GameManager.Instance.State == GameState.Paused);
            }
            else
            {
                AudioManager.Instance?.SetPaused(false);
            }
        }

        private void OnFullscreenCloseClicked()
        {
            if (fullscreenPanel != null) fullscreenPanel.SetActive(false);
            isShowingFullscreen = false;

            if (rewardEarned)
            {
                pendingOnRewarded?.Invoke();
            }

            pendingOnClosed?.Invoke();
            pendingOnRewarded = null;
            pendingOnClosed = null;
        }

        private void RefreshLocalizedTexts()
        {
            if (bannerLabel != null)
            {
                bannerLabel.text = LocalizationManager.Get("ads.banner", "РЕКЛАМА  •  CoreCraft Defense");
            }
        }

        private void BuildTestOverlay()
        {
            if (uiFont == null)
            {
                TMP_Text anyTmp = FindAnyObjectByType<TMP_Text>();
                if (anyTmp != null) uiFont = anyTmp.font;
            }

            GameObject canvasGo = new GameObject("AdsOverlayCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            overlayCanvas = canvasGo.GetComponent<Canvas>();
            overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            overlayCanvas.sortingOrder = 500;

            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;

            // Bottom Banner
            bannerBar = new GameObject("TestBanner", typeof(RectTransform), typeof(Image));
            bannerBar.transform.SetParent(canvasGo.transform, false);
            RectTransform brt = bannerBar.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.5f, 0f);
            brt.anchorMax = new Vector2(0.5f, 0f);
            brt.pivot = new Vector2(0.5f, 0f);
            brt.anchoredPosition = new Vector2(0f, 8f);
            brt.sizeDelta = new Vector2(560f, 44f);
            bannerBar.GetComponent<Image>().color = new Color(0.06f, 0.09f, 0.16f, 0.92f);

            GameObject bTxtGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            bTxtGo.transform.SetParent(bannerBar.transform, false);
            RectTransform btrt = bTxtGo.GetComponent<RectTransform>();
            btrt.anchorMin = Vector2.zero;
            btrt.anchorMax = Vector2.one;
            btrt.offsetMin = new Vector2(12f, 4f);
            btrt.offsetMax = new Vector2(-12f, -4f);
            bannerLabel = bTxtGo.GetComponent<TMP_Text>();
            if (uiFont != null) bannerLabel.font = uiFont;
            bannerLabel.fontSize = 18f;
            bannerLabel.enableAutoSizing = true;
            bannerLabel.fontSizeMin = 12f;
            bannerLabel.fontSizeMax = 18f;
            bannerLabel.alignment = TextAlignmentOptions.Center;
            bannerLabel.color = new Color(0.98f, 0.85f, 0.35f);
            bannerBar.SetActive(false);

            // Fullscreen Interstitial / Rewarded Test Modal
            fullscreenPanel = new GameObject("TestFullscreenAd", typeof(RectTransform), typeof(Image));
            fullscreenPanel.transform.SetParent(canvasGo.transform, false);
            RectTransform frt = fullscreenPanel.GetComponent<RectTransform>();
            frt.anchorMin = Vector2.zero;
            frt.anchorMax = Vector2.one;
            frt.offsetMin = Vector2.zero;
            frt.offsetMax = Vector2.zero;
            fullscreenPanel.GetComponent<Image>().color = new Color(0.03f, 0.05f, 0.09f, 0.94f);

            GameObject card = new GameObject("Card", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(fullscreenPanel.transform, false);
            RectTransform crt = card.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.5f, 0.5f);
            crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = new Vector2(820f, 460f);
            card.GetComponent<Image>().color = new Color(0.12f, 0.16f, 0.25f, 1f);

            fullscreenTitle = CreateText("Title", card.transform, 42f, new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -90), new Vector2(-20, -20), Color.white);
            fullscreenUnitIdText = CreateText("UnitId", card.transform, 28f, new Vector2(0, 0.42f), new Vector2(1, 0.78f), new Vector2(24, 0), new Vector2(-24, 0), new Color(0.75f, 0.88f, 1f));
            fullscreenTimerText = CreateText("Timer", card.transform, 32f, new Vector2(0, 0.26f), new Vector2(1, 0.42f), new Vector2(24, 0), new Vector2(-24, 0), new Color(0.98f, 0.85f, 0.32f));

            GameObject btnGo = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(card.transform, false);
            RectTransform btnRt = btnGo.GetComponent<RectTransform>();
            btnRt.anchorMin = new Vector2(0.5f, 0f);
            btnRt.anchorMax = new Vector2(0.5f, 0f);
            btnRt.anchoredPosition = new Vector2(0f, 74f);
            btnRt.sizeDelta = new Vector2(340f, 110f);
            btnGo.GetComponent<Image>().color = new Color(0.12f, 0.72f, 0.45f);
            fullscreenCloseBtn = btnGo.GetComponent<Button>();
            fullscreenCloseBtn.onClick.AddListener(OnFullscreenCloseClicked);
            fullscreenCloseLabel = CreateText("Label", btnGo.transform, 34f, Vector2.zero, Vector2.one, new Vector2(8, 4), new Vector2(-8, -4), Color.white);

            fullscreenPanel.SetActive(false);
        }

        private TMP_Text CreateText(string name, Transform parent, float size, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax, Color col)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.offsetMin = oMin;
            rt.offsetMax = oMax;
            TMP_Text tmp = go.GetComponent<TMP_Text>();
            if (uiFont != null) tmp.font = uiFont;
            tmp.fontSize = size;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 14f;
            tmp.fontSizeMax = size;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = col;
            return tmp;
        }
    }
}
