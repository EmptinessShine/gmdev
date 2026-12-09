using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TD.Audio;
using TD.Core;
using TD.Data;
using TD.Towers;

namespace TD.UI
{
    public class BuildPanelUI : MonoBehaviour
    {
        private struct BuildOption
        {
            public TowerData towerData;
            public BuildingData buildingData;
            public string label;
            public int cost;
            public Sprite icon;
        }

        [Header("References")]
        [SerializeField] private SlotSelector slotSelector;
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private GameObject buildGroup;
        [SerializeField] private GameObject manageGroup;
        [SerializeField] private UpgradePreviewModalUI upgradePreviewModal;

        [Header("Build Buttons")]
        [SerializeField] private TowerData[] availableTowers;
        [SerializeField] private BuildingData[] availableBuildings;
        [SerializeField] private Button[] buildButtons;
        [SerializeField] private TMP_Text[] buildButtonLabels;
        [SerializeField] private Image[] buildButtonIcons;
        [SerializeField] private Sprite[] towerIcons;
        [SerializeField] private Sprite[] buildingIcons;

        [Header("Manage Buttons")]
        [SerializeField] private TMP_Text towerInfoText;
        [SerializeField] private TMP_Text towerStatsText;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private TMP_Text upgradeButtonLabel;
        [SerializeField] private Button sellButton;
        [SerializeField] private TMP_Text sellButtonLabel;
        [SerializeField] private Button targetModeButton;
        [SerializeField] private TMP_Text targetModeLabel;
        [SerializeField] private Button repairButton;
        [SerializeField] private TMP_Text repairButtonLabel;

        private BuildSlot currentSlot;
        private bool watchSelectedWall;
        private float nextRepairRefresh;
        private int displayedRepairCost = -1;
        private readonly List<BuildOption> activeOptions = new List<BuildOption>();

        private void Start()
        {
            for (int i = 0; i < buildButtons.Length; i++)
            {
                int index = i;
                if (buildButtons[i] != null)
                {
                    buildButtons[i].onClick.AddListener(() => OnBuildClicked(index));
                }
            }

            if (upgradeButton != null) upgradeButton.onClick.AddListener(OnUpgradeClicked);
            if (sellButton != null) sellButton.onClick.AddListener(OnSellClicked);
            if (targetModeButton != null) targetModeButton.onClick.AddListener(OnTargetModeClicked);
            if (repairButton != null) repairButton.onClick.AddListener(OnRepairClicked);

            if (slotSelector != null)
            {
                slotSelector.OnSlotSelected += HandleSlotSelected;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGoldChanged += HandleGoldChanged;
                GameManager.Instance.OnStateChanged += HandleStateChanged;
            }

            RefreshUI();
        }

        private void OnDestroy()
        {
            if (targetModeButton != null) targetModeButton.onClick.RemoveListener(OnTargetModeClicked);
            if (repairButton != null) repairButton.onClick.RemoveListener(OnRepairClicked);

            if (slotSelector != null)
            {
                slotSelector.OnSlotSelected -= HandleSlotSelected;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGoldChanged -= HandleGoldChanged;
                GameManager.Instance.OnStateChanged -= HandleStateChanged;
            }
        }

        private void HandleSlotSelected(BuildSlot slot)
        {
            currentSlot = slot;
            RefreshUI();
        }

        private void HandleGoldChanged(int _)
        {
            RefreshUI();
        }

        private void HandleStateChanged(GameState _)
        {
            RefreshUI();
        }

        private void OnBuildClicked(int index)
        {
            AudioManager.Instance?.PlayUIClick();
            if (currentSlot == null || index < 0 || index >= activeOptions.Count)
            {
                return;
            }

            BuildOption opt = activeOptions[index];
            bool built = opt.towerData != null
                ? currentSlot.TryBuild(opt.towerData)
                : currentSlot.TryBuildBuilding(opt.buildingData);

            if (built)
            {
                RefreshUI();
            }
        }

        private void OnUpgradeClicked()
        {
            AudioManager.Instance?.PlayUIClick();
            if (currentSlot == null || !currentSlot.IsOccupied)
            {
                return;
            }

            if (upgradePreviewModal != null)
            {
                upgradePreviewModal.OpenForSlot(currentSlot, RefreshUI);
            }
            else if (currentSlot.TryUpgrade())
            {
                RefreshUI();
            }
        }

        private void OnSellClicked()
        {
            AudioManager.Instance?.PlayUIClick();
            if (currentSlot != null && currentSlot.TrySell())
            {
                if (slotSelector != null)
                {
                    slotSelector.ClearSelection();
                }
                else
                {
                    RefreshUI();
                }
            }
        }

        private void OnTargetModeClicked()
        {
            if (currentSlot == null || currentSlot.CurrentTower == null) return;
            AudioManager.Instance?.PlayUIClick();
            RefreshTargetMode(currentSlot.CurrentTower.CycleTargetMode());
        }

        private void OnRepairClicked()
        {
            if (currentSlot == null || !(currentSlot.CurrentBuilding is BarricadeWall wall) || wall == null) return;
            wall.TryManualRepair();
            RefreshUI();
        }

        private void Update()
        {
            if (!watchSelectedWall || Time.unscaledTime < nextRepairRefresh) return;
            nextRepairRefresh = Time.unscaledTime + 0.25f;

            GameManager gm = GameManager.Instance;
            if (gm != null && currentSlot != null && currentSlot.CurrentBuilding is BarricadeWall wall && wall != null)
            {
                RefreshRepair(wall, gm.Gold);
            }
            else
            {
                RefreshUI();
            }
        }

        private void RefreshTargetMode(TowerTargetMode mode)
        {
            if (targetModeLabel == null) return;
            targetModeLabel.text = mode == TowerTargetMode.Strongest ? "Strong" :
                (mode == TowerTargetMode.Closest ? "Close" : "First");
        }

        private void RefreshRepair(BarricadeWall wall, int gold)
        {
            int cost = wall != null ? wall.GetManualRepairCost() : 0;
            bool canRepair = cost > 0;
            if (repairButton != null)
            {
                if (repairButton.gameObject.activeSelf != canRepair) repairButton.gameObject.SetActive(canRepair);
                bool affordable = canRepair && gold >= cost;
                if (repairButton.interactable != affordable) repairButton.interactable = affordable;
            }
            if (repairButtonLabel != null && repairButtonLabel.gameObject.activeSelf != canRepair)
            {
                repairButtonLabel.gameObject.SetActive(canRepair);
            }
            if (repairButtonLabel != null && canRepair && cost != displayedRepairCost)
            {
                repairButtonLabel.SetText("Repair\n{0}g", (float)cost);
            }
            displayedRepairCost = cost;
        }

        private void RefreshUI()
        {
            GameManager gm = GameManager.Instance;
            bool canShow = currentSlot != null && gm != null && gm.State == GameState.Playing;
            Tower tower = canShow ? currentSlot.CurrentTower : null;
            BarricadeWall wall = canShow ? currentSlot.CurrentBuilding as BarricadeWall : null;
            watchSelectedWall = wall != null && (repairButton != null || repairButtonLabel != null);
            if (targetModeButton != null) targetModeButton.gameObject.SetActive(tower != null);
            if (targetModeLabel != null) targetModeLabel.gameObject.SetActive(tower != null);
            if (tower != null) RefreshTargetMode(tower.TargetMode);
            if (repairButton != null || repairButtonLabel != null) RefreshRepair(wall, gm != null ? gm.Gold : 0);

            if (panelRoot != null) panelRoot.SetActive(canShow);
            if (!canShow) return;

            bool occupied = currentSlot.IsOccupied;
            if (buildGroup != null) buildGroup.SetActive(!occupied);
            if (manageGroup != null) manageGroup.SetActive(occupied);

            int currentGold = gm.Gold;

            if (!occupied)
            {
                RebuildBuildOptions();
                for (int i = 0; i < buildButtons.Length; i++)
                {
                    bool hasOption = i < activeOptions.Count;
                    if (buildButtons[i] != null)
                    {
                        buildButtons[i].gameObject.SetActive(hasOption);
                    }

                    if (!hasOption) continue;

                    BuildOption opt = activeOptions[i];
                    if (buildButtons[i] != null) buildButtons[i].interactable = currentGold >= opt.cost;
                    if (i < buildButtonLabels.Length && buildButtonLabels[i] != null)
                    {
                        buildButtonLabels[i].text = $"{opt.label}\n{opt.cost}g";
                    }
                    if (buildButtonIcons != null && i < buildButtonIcons.Length && buildButtonIcons[i] != null)
                    {
                        buildButtonIcons[i].enabled = opt.icon != null;
                        buildButtonIcons[i].sprite = opt.icon;
                    }
                }
            }
            else
            {
                RefreshManageGroup(currentGold);
            }
        }

        private void RebuildBuildOptions()
        {
            activeOptions.Clear();

            if (!currentSlot.IsOreNode && availableTowers != null)
            {
                for (int i = 0; i < availableTowers.Length; i++)
                {
                    TowerData td = availableTowers[i];
                    if (td == null) continue;
                    activeOptions.Add(new BuildOption
                    {
                        towerData = td,
                        label = LocalizationManager.Get("tower." + td.towerName, td.towerName),
                        cost = td.GetLevel(0).cost,
                        icon = towerIcons != null && i < towerIcons.Length ? towerIcons[i] : null
                    });
                }
            }

            if (availableBuildings != null)
            {
                for (int i = 0; i < availableBuildings.Length; i++)
                {
                    BuildingData bd = availableBuildings[i];
                    if (bd == null || bd.requiresOreNode != currentSlot.IsOreNode) continue;
                    activeOptions.Add(new BuildOption
                    {
                        buildingData = bd,
                        label = LocalizationManager.Get("bld." + bd.buildingName, bd.buildingName),
                        cost = bd.buildCost,
                        icon = buildingIcons != null && i < buildingIcons.Length ? buildingIcons[i] : null
                    });
                }
            }
        }

        private void RefreshManageGroup(int currentGold)
        {
            bool canUpgrade = false;
            int upCost = 0;

            if (currentSlot.CurrentTower != null)
            {
                Tower tower = currentSlot.CurrentTower;
                if (towerInfoText != null) towerInfoText.text = $"{tower.Data.towerName} (Lv.{tower.LevelNumber})";

                if (towerStatsText != null)
                {
                    TowerLevelStats s = tower.CurrentStats;
                    float boost = PowerPlantBuilding.GetSpeedMultiplierAt(tower.transform.position);
                    string boostTxt = boost > 1.01f ? $" (+{Mathf.RoundToInt((boost - 1f) * 100f)}%)" : string.Empty;
                    string stats = $"DMG: {s.damage:0} | SPD: {s.fireRate:0.#}/s{boostTxt} | RNG: {s.range:0.#}";
                    if (s.slowDuration > 0f && s.slowMultiplier < 1f)
                    {
                        int slowPct = Mathf.RoundToInt((1f - s.slowMultiplier) * 100f);
                        stats += $"\nSLOW: {slowPct}% ({s.slowDuration:0.#}s)";
                    }

                    towerStatsText.text = stats;
                }

                canUpgrade = tower.CanUpgrade;
                upCost = tower.GetNextUpgradeCost();
            }
            else if (currentSlot.CurrentBuilding != null)
            {
                BuildingBase b = currentSlot.CurrentBuilding;
                if (towerInfoText != null) towerInfoText.text = $"{b.Data.buildingName} (Lv.{b.LevelNumber})";

                if (towerStatsText != null)
                {
                    string summary = b.Data.GetStatsSummary(b.LevelIndex);
                    if (b is DrillBuilding)
                    {
                        float boost = PowerPlantBuilding.GetSpeedMultiplierAt(b.transform.position);
                        if (boost > 1.01f)
                        {
                            summary += $" (+{Mathf.RoundToInt((boost - 1f) * 100f)}%)";
                        }
                    }
                    else if (b is BarricadeWall wall)
                    {
                        summary = $"HP: {wall.CurrentHp:0}/{wall.MaxHp:0}";
                    }

                    towerStatsText.text = summary;
                }

                canUpgrade = b.CanUpgrade;
                upCost = b.GetNextUpgradeCost();
            }

            if (upgradeButton != null && upgradeButtonLabel != null)
            {
                if (canUpgrade)
                {
                    upgradeButton.interactable = currentGold >= upCost;
                    upgradeButtonLabel.text = $"{LocalizationManager.Get("build.upgrade", "UPGRADE")}\n{upCost}g";
                }
                else
                {
                    upgradeButton.interactable = false;
                    upgradeButtonLabel.text = LocalizationManager.Get("build.max", "MAX");
                }
            }

            if (sellButtonLabel != null)
            {
                sellButtonLabel.text = $"{LocalizationManager.Get("build.sell", "SELL")}\n+{currentSlot.GetSellValue()}g";
            }
        }
    }
}
