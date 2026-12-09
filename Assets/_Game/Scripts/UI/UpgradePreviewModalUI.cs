using System;
using TD.Audio;
using TD.Core;
using TD.Data;
using TD.Towers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TD.UI
{
    public class UpgradePreviewModalUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject modalRoot;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text currentStatsText;
        [SerializeField] private TMP_Text nextStatsText;
        [SerializeField] private RawImage previewImage;
        [SerializeField] private Button confirmButton;
        [SerializeField] private TMP_Text confirmButtonLabel;
        [SerializeField] private Button cancelButton;

        [Header("3D Preview")]
        [SerializeField] private Camera previewCamera;
        [SerializeField] private Transform previewAnchor;
        [SerializeField] private float spinSpeed = 35f;

        private BuildSlot targetSlot;
        private Action onUpgradedCallback;
        private GameObject previewInstance;
        private bool initialized;

        private void Awake()
        {
            EnsureInitialized();
        }

        private void EnsureInitialized()
        {
            if (initialized)
            {
                return;
            }

            initialized = true;
            if (confirmButton != null) confirmButton.onClick.AddListener(OnConfirmClicked);
            if (cancelButton != null) cancelButton.onClick.AddListener(Close);
        }

        private void OnDisable()
        {
            ClearPreview();
            if (previewCamera != null) previewCamera.enabled = false;
            GameManager.Instance?.SetUpgradePause(false);
        }

        private void Update()
        {
            if (previewInstance != null && modalRoot != null && modalRoot.activeSelf)
            {
                previewInstance.transform.Rotate(0f, spinSpeed * Time.unscaledDeltaTime, 0f, Space.World);
            }
        }

        public void OpenForSlot(BuildSlot slot, Action onUpgraded)
        {
            if (slot == null || !slot.IsOccupied)
            {
                return;
            }

            EnsureInitialized();
            targetSlot = slot;
            onUpgradedCallback = onUpgraded;

            if (slot.CurrentTower != null && slot.CurrentTower.CanUpgrade)
            {
                SetupTowerPreview(slot.CurrentTower);
            }
            else if (slot.CurrentBuilding != null && slot.CurrentBuilding.CanUpgrade)
            {
                SetupBuildingPreview(slot.CurrentBuilding);
            }
            else
            {
                return;
            }

            if (previewCamera != null) previewCamera.enabled = true;
            if (modalRoot != null) modalRoot.SetActive(true);
            GameManager.Instance?.SetUpgradePause(true);
        }

        public void Close()
        {
            AudioManager.Instance?.PlayUIClick();
            ClearPreview();
            if (previewCamera != null) previewCamera.enabled = false;
            if (modalRoot != null) modalRoot.SetActive(false);
            GameManager.Instance?.SetUpgradePause(false);
            targetSlot = null;
            onUpgradedCallback = null;
        }

        private void OnConfirmClicked()
        {
            AudioManager.Instance?.PlayUIClick();
            if (targetSlot != null && targetSlot.TryUpgrade())
            {
                Action cb = onUpgradedCallback;
                Close();
                cb?.Invoke();
            }
        }

        private void SetupTowerPreview(Tower tower)
        {
            int curLv = tower.LevelIndex;
            int nextLv = curLv + 1;
            int cost = tower.GetNextUpgradeCost();
            int gold = GameManager.Instance != null ? GameManager.Instance.Gold : 0;

            if (titleText != null)
            {
                string tName = LocalizationManager.Get("tower." + tower.Data.towerName, tower.Data.towerName);
                titleText.text = LocalizationManager.Format("build.preview_title", tName, curLv + 1, nextLv + 1);
            }

            if (currentStatsText != null)
            {
                currentStatsText.text = $"{LocalizationManager.Format("build.current", curLv + 1)}\n{FormatTowerStats(tower.Data.GetLevel(curLv))}";
            }

            if (nextStatsText != null)
            {
                nextStatsText.text = $"{LocalizationManager.Format("build.next", nextLv + 1)}\n{FormatTowerStats(tower.Data.GetLevel(nextLv))}";
            }

            if (confirmButton != null) confirmButton.interactable = gold >= cost;
            if (confirmButtonLabel != null) confirmButtonLabel.text = LocalizationManager.Format("build.confirm", cost);

            SpawnPreviewModel(tower.Data.prefab != null ? tower.Data.prefab.gameObject : null, nextLv, tower.Data, null);
        }

        private void SetupBuildingPreview(BuildingBase building)
        {
            int curLv = building.LevelIndex;
            int nextLv = curLv + 1;
            int cost = building.GetNextUpgradeCost();
            int gold = GameManager.Instance != null ? GameManager.Instance.Gold : 0;

            if (titleText != null)
            {
                string bName = LocalizationManager.Get("bld." + building.Data.buildingName, building.Data.buildingName);
                titleText.text = LocalizationManager.Format("build.preview_title", bName, curLv + 1, nextLv + 1);
            }

            if (currentStatsText != null)
            {
                currentStatsText.text = $"{LocalizationManager.Format("build.current", curLv + 1)}\n{building.Data.GetStatsSummary(curLv)}";
            }

            if (nextStatsText != null)
            {
                nextStatsText.text = $"{LocalizationManager.Format("build.next", nextLv + 1)}\n{building.Data.GetStatsSummary(nextLv)}";
            }

            if (confirmButton != null) confirmButton.interactable = gold >= cost;
            if (confirmButtonLabel != null) confirmButtonLabel.text = LocalizationManager.Format("build.confirm", cost);

            SpawnPreviewModel(building.Data.prefab, nextLv, null, building.Data);
        }

        private void SpawnPreviewModel(GameObject prefab, int nextLevelIndex, TowerData towerData, BuildingData buildingData)
        {
            ClearPreview();
            if (prefab == null || previewAnchor == null)
            {
                return;
            }

            previewInstance = Instantiate(prefab, previewAnchor.position, previewAnchor.rotation, previewAnchor);
            previewInstance.transform.localPosition = Vector3.zero;
            previewInstance.transform.localRotation = Quaternion.identity;

            Tower previewTower = previewInstance.GetComponent<Tower>();
            if (previewTower != null && towerData != null)
            {
                previewTower.SetPreviewLevel(towerData, nextLevelIndex);
            }

            BuildingBase previewBuilding = previewInstance.GetComponent<BuildingBase>();
            if (previewBuilding != null && buildingData != null)
            {
                previewBuilding.SetPreviewLevel(buildingData, nextLevelIndex);
            }

            foreach (Collider col in previewInstance.GetComponentsInChildren<Collider>(true))
            {
                col.enabled = false;
            }

            foreach (MonoBehaviour mb in previewInstance.GetComponentsInChildren<MonoBehaviour>(true))
            {
                mb.enabled = false;
            }
        }

        private void ClearPreview()
        {
            if (previewInstance != null)
            {
                Destroy(previewInstance);
                previewInstance = null;
            }
        }

        private static string FormatTowerStats(TowerLevelStats s)
        {
            string txt = $"DMG: {s.damage:0}\nSPD: {s.fireRate:0.#}/s\nRNG: {s.range:0.#}";
            if (s.slowDuration > 0f && s.slowMultiplier < 1f)
            {
                int slowPct = Mathf.RoundToInt((1f - s.slowMultiplier) * 100f);
                txt += $"\nSLOW: {slowPct}% ({s.slowDuration:0.#}s)";
            }

            return txt;
        }
    }
}
