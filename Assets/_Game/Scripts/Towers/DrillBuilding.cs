using TD.Core;
using TD.VFX;
using UnityEngine;

namespace TD.Towers
{
    public class DrillBuilding : BuildingBase
    {
        private const int PickupFxOreStep = 5;

        [SerializeField] private float spinSpeedDegPerSec = 90f;

        private float oreAccumulator;
        private int fxOreCounter;

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            {
                return;
            }

            float boost = PowerPlantBuilding.GetSpeedMultiplierAt(transform.position);
            oreAccumulator += CurrentStats.orePerSecond * boost * Time.deltaTime;

            if (oreAccumulator >= 1f)
            {
                int wholeOre = Mathf.FloorToInt(oreAccumulator);
                oreAccumulator -= wholeOre;
                GameManager.Instance.AddGold(wholeOre);

                fxOreCounter += wholeOre;
                if (fxOreCounter >= PickupFxOreStep)
                {
                    fxOreCounter %= PickupFxOreStep;
                    JuiceManager.Instance?.PlayPickup(transform.position + Vector3.up * 1.1f);
                }
            }

            if (levelVisuals != null && LevelIndex < levelVisuals.Length && levelVisuals[LevelIndex] != null)
            {
                levelVisuals[LevelIndex].transform.Rotate(0f, spinSpeedDegPerSec * boost * Time.deltaTime * 0.25f, 0f);
            }
        }
    }
}
