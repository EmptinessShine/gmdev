using System;
using UnityEngine;

namespace TD.Data
{
    public enum BuildingType
    {
        Drill,
        PowerPlant,
        BarricadeWall
    }

    [Serializable]
    public struct BuildingLevelStats
    {
        public int upgradeCost;
        public float maxHp;
        public float orePerSecond;
        public float speedBonusPercent;
        public float auraRadius;
    }

    [CreateAssetMenu(fileName = "BuildingData", menuName = "CoreCraft/Building Data")]
    public class BuildingData : ScriptableObject
    {
        public string buildingName;
        public BuildingType buildingType;
        public string description;
        public int buildCost;
        public bool requiresOreNode;
        public GameObject prefab;
        public GameObject[] levelVisualPrefabs;
        public BuildingLevelStats[] levels;

        public BuildingLevelStats GetStats(int levelIndex)
        {
            if (levels == null || levels.Length == 0)
            {
                return default;
            }

            int clamped = Mathf.Clamp(levelIndex, 0, levels.Length - 1);
            return levels[clamped];
        }

        public string GetStatsSummary(int levelIndex)
        {
            BuildingLevelStats s = GetStats(levelIndex);
            switch (buildingType)
            {
                case BuildingType.Drill:
                    return $"Ore/s: {s.orePerSecond:F1}";
                case BuildingType.PowerPlant:
                    return $"Speed: +{s.speedBonusPercent:F0}%  |  Radius: {s.auraRadius:F1}m";
                case BuildingType.BarricadeWall:
                    return $"HP: {s.maxHp:F0}";
                default:
                    return string.Empty;
            }
        }
    }
}
