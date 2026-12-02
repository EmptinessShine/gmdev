using UnityEngine;
using TD.Audio;
using TD.Data;
using TD.Towers;
using TD.VFX;

namespace TD.Core
{
    public class BuildSlot : MonoBehaviour
    {
        [SerializeField] private Transform towerAnchor;
        [SerializeField] private GameObject highlightVisual;
        [SerializeField] private bool isOreNode;

        private bool isSelected;

        public bool IsOreNode => isOreNode;
        public Tower CurrentTower { get; private set; }
        public BuildingBase CurrentBuilding { get; private set; }
        public bool IsOccupied => CurrentTower != null || CurrentBuilding != null;

        private void Awake()
        {
            SetSelected(false);
        }

        public void SetSelected(bool selected)
        {
            isSelected = selected;
            if (highlightVisual != null)
            {
                highlightVisual.SetActive(selected);
            }

            if (CurrentTower != null)
            {
                CurrentTower.SetRangeVisible(selected);
            }
            else if (CurrentBuilding != null)
            {
                CurrentBuilding.SetRangeVisible(selected);
            }
        }

        public bool TryBuild(TowerData towerData)
        {
            if (IsOccupied || isOreNode || towerData == null || towerData.prefab == null || GameManager.Instance == null)
            {
                return false;
            }

            int cost = towerData.GetLevel(0).cost;
            if (!GameManager.Instance.TrySpendGold(cost))
            {
                return false;
            }

            Transform anchor = towerAnchor != null ? towerAnchor : transform;
            CurrentTower = Instantiate(towerData.prefab, anchor.position, anchor.rotation);
            CurrentTower.Initialize(towerData);
            CurrentTower.SetRangeVisible(isSelected);
            AudioManager.Instance?.PlayBuild();
            JuiceManager.Instance?.PlayBuildOrUpgrade(anchor.position);
            return true;
        }

        public bool TryBuildBuilding(BuildingData buildingData)
        {
            if (IsOccupied || buildingData == null || buildingData.prefab == null || GameManager.Instance == null)
            {
                return false;
            }

            if (buildingData.requiresOreNode != isOreNode)
            {
                return false;
            }

            if (!GameManager.Instance.TrySpendGold(buildingData.buildCost))
            {
                return false;
            }

            Transform anchor = towerAnchor != null ? towerAnchor : transform;
            GameObject go = Instantiate(buildingData.prefab, anchor.position, anchor.rotation);
            CurrentBuilding = go.GetComponent<BuildingBase>();
            if (CurrentBuilding != null)
            {
                CurrentBuilding.Initialize(buildingData, this);
                CurrentBuilding.SetRangeVisible(isSelected);
            }

            AudioManager.Instance?.PlayBuild();
            JuiceManager.Instance?.PlayBuildOrUpgrade(anchor.position);
            return true;
        }

        public bool TryUpgrade()
        {
            if (!IsOccupied || GameManager.Instance == null)
            {
                return false;
            }

            if (CurrentTower != null)
            {
                if (!CurrentTower.CanUpgrade) return false;
                int cost = CurrentTower.GetNextUpgradeCost();
                if (!GameManager.Instance.TrySpendGold(cost)) return false;
                CurrentTower.Upgrade();
            }
            else if (CurrentBuilding != null)
            {
                if (!CurrentBuilding.CanUpgrade) return false;
                int cost = CurrentBuilding.GetNextUpgradeCost();
                if (!GameManager.Instance.TrySpendGold(cost)) return false;
                CurrentBuilding.Upgrade();
            }
            else
            {
                return false;
            }

            AudioManager.Instance?.PlayUpgrade();
            Transform anchor = towerAnchor != null ? towerAnchor : transform;
            JuiceManager.Instance?.PlayBuildOrUpgrade(anchor.position);
            return true;
        }

        public int GetSellValue()
        {
            if (!IsOccupied || GameManager.Instance == null || GameManager.Instance.Config == null)
            {
                return 0;
            }

            int invested = CurrentTower != null
                ? CurrentTower.TotalInvestedGold
                : CurrentBuilding.TotalInvestedGold;
            return Mathf.RoundToInt(invested * GameManager.Instance.Config.sellRefundPercent);
        }

        public bool TrySell()
        {
            if (!IsOccupied || GameManager.Instance == null)
            {
                return false;
            }

            int refund = GetSellValue();
            GameManager.Instance.AddGold(refund);
            if (CurrentTower != null)
            {
                Destroy(CurrentTower.gameObject);
                CurrentTower = null;
            }
            else if (CurrentBuilding != null)
            {
                Destroy(CurrentBuilding.gameObject);
                CurrentBuilding = null;
            }

            AudioManager.Instance?.PlaySell();
            return true;
        }

        public void ClearDestroyedBuilding()
        {
            CurrentBuilding = null;
        }
    }
}
