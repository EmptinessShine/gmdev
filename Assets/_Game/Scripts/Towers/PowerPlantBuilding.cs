using System.Collections.Generic;
using UnityEngine;

namespace TD.Towers
{
    public class PowerPlantBuilding : BuildingBase
    {
        private static readonly List<PowerPlantBuilding> ActivePlants = new List<PowerPlantBuilding>();

        private void OnEnable()
        {
            if (!ActivePlants.Contains(this))
            {
                ActivePlants.Add(this);
            }
        }

        private void OnDisable()
        {
            ActivePlants.Remove(this);
        }

        protected override void OnInitializedOrUpgraded()
        {
            if (rangeIndicator != null && rangeIndicator.gameObject.activeSelf)
            {
                rangeIndicator.Show(CurrentStats.auraRadius);
            }
        }

        public static float GetSpeedMultiplierAt(Vector3 worldPosition)
        {
            float totalBonusPercent = 0f;

            for (int i = 0; i < ActivePlants.Count; i++)
            {
                PowerPlantBuilding plant = ActivePlants[i];
                if (plant == null || !plant.isActiveAndEnabled)
                {
                    continue;
                }

                float radius = plant.CurrentStats.auraRadius;
                if (radius <= 0f)
                {
                    continue;
                }

                Vector3 delta = plant.transform.position - worldPosition;
                delta.y = 0f;
                if (delta.sqrMagnitude <= radius * radius)
                {
                    totalBonusPercent += plant.CurrentStats.speedBonusPercent;
                }
            }

            return 1f + totalBonusPercent * 0.01f;
        }
    }
}
