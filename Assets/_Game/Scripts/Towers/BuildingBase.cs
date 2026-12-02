using TD.Core;
using TD.Data;
using UnityEngine;

namespace TD.Towers
{
    public class BuildingBase : MonoBehaviour
    {
        [SerializeField] protected GameObject[] levelVisuals;
        [SerializeField] protected RangeIndicator rangeIndicator;

        public BuildingData Data { get; private set; }
        public BuildSlot OwnerSlot { get; private set; }
        public int LevelIndex { get; private set; }
        public int LevelNumber => LevelIndex + 1;
        public int TotalInvestedGold { get; private set; }

        public BuildingLevelStats CurrentStats => Data != null ? Data.GetStats(LevelIndex) : default;
        public bool CanUpgrade => Data != null && Data.levels != null && LevelIndex + 1 < Data.levels.Length;

        public virtual void Initialize(BuildingData buildingData, BuildSlot ownerSlot)
        {
            Data = buildingData;
            OwnerSlot = ownerSlot;
            LevelIndex = 0;
            TotalInvestedGold = buildingData != null ? buildingData.buildCost : 0;
            RefreshVisuals();
            OnInitializedOrUpgraded();
        }

        public int GetNextUpgradeCost()
        {
            if (!CanUpgrade)
            {
                return 0;
            }

            return Data.GetStats(LevelIndex + 1).upgradeCost;
        }

        public virtual void Upgrade()
        {
            if (!CanUpgrade)
            {
                return;
            }

            LevelIndex++;
            TotalInvestedGold += CurrentStats.upgradeCost;
            RefreshVisuals();
            OnInitializedOrUpgraded();
        }

        public void SetPreviewLevel(BuildingData buildingData, int levelIndex)
        {
            Data = buildingData;
            LevelIndex = Mathf.Clamp(levelIndex, 0, buildingData != null && buildingData.levels != null ? buildingData.levels.Length - 1 : 0);
            RefreshVisuals();
            if (rangeIndicator != null) rangeIndicator.Hide();
        }

        public virtual void SetRangeVisible(bool visible)
        {
            if (rangeIndicator == null)
            {
                return;
            }

            float radius = CurrentStats.auraRadius;
            if (visible && radius > 0.01f)
            {
                rangeIndicator.Show(radius);
            }
            else
            {
                rangeIndicator.Hide();
            }
        }

        protected virtual void OnInitializedOrUpgraded()
        {
        }

        protected void RefreshVisuals()
        {
            if (levelVisuals == null)
            {
                return;
            }

            for (int i = 0; i < levelVisuals.Length; i++)
            {
                if (levelVisuals[i] != null)
                {
                    levelVisuals[i].SetActive(i == LevelIndex);
                }
            }
        }
    }
}
