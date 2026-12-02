using System.Collections.Generic;
using TD.Audio;
using TD.Core;
using TD.VFX;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace TD.Towers
{
    public class BarricadeWall : BuildingBase
    {
        private static readonly List<BarricadeWall> ActiveWalls = new List<BarricadeWall>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() => ActiveWalls.Clear();

        [SerializeField] private NavMeshObstacle navObstacle;
        [SerializeField] private BoxCollider wallCollider;
        [SerializeField] private GameObject hpBarRoot;
        [SerializeField] private Image hpFillImage;

        private Camera cachedCam;

        public float CurrentHp { get; private set; }
        public float MaxHp => CurrentStats.maxHp;
        public bool IsAlive => CurrentHp > 0f;
        public bool NeedsRepair => IsAlive && CurrentHp < MaxHp - 0.01f;

        private void OnEnable()
        {
            if (!ActiveWalls.Contains(this))
            {
                ActiveWalls.Add(this);
            }
        }

        private void OnDisable()
        {
            ActiveWalls.Remove(this);
        }

        private void LateUpdate()
        {
            if (hpBarRoot == null || !hpBarRoot.activeSelf)
            {
                return;
            }

            if (cachedCam == null) cachedCam = Camera.main;
            if (cachedCam != null)
            {
                hpBarRoot.transform.rotation = cachedCam.transform.rotation;
            }
        }

        protected override void OnInitializedOrUpgraded()
        {
            CurrentHp = CurrentStats.maxHp;
            if (navObstacle == null)
            {
                navObstacle = GetComponent<NavMeshObstacle>();
            }

            if (wallCollider == null)
            {
                wallCollider = GetComponent<BoxCollider>();
            }

            if (navObstacle != null)
            {
                navObstacle.carving = true;
            }

            RefreshHpBar();
        }

        public Vector3 GetClosestPoint(Vector3 fromPosition)
        {
            return wallCollider != null ? wallCollider.ClosestPoint(fromPosition) : transform.position;
        }

        public void TakeDamage(float damage)
        {
            if (!IsAlive || damage <= 0f)
            {
                return;
            }

            CurrentHp = Mathf.Max(0f, CurrentHp - damage);
            RefreshHpBar();
            AudioManager.Instance?.PlayHit();

            if (CurrentHp <= 0f)
            {
                JuiceManager.Instance?.PlayDeath(transform.position, true);
                OwnerSlot?.ClearDestroyedBuilding();
                Destroy(gameObject);
            }
        }

        public float Repair(float amount)
        {
            if (!NeedsRepair || amount <= 0f)
            {
                return 0f;
            }

            float prevHp = CurrentHp;
            CurrentHp = Mathf.Min(MaxHp, CurrentHp + amount);
            float healed = CurrentHp - prevHp;
            if (healed > 0f)
            {
                RefreshHpBar();
            }

            return healed;
        }

        public int GetManualRepairCost()
        {
            if (!NeedsRepair)
            {
                return 0;
            }

            float missingRatio = Mathf.Clamp01((MaxHp - CurrentHp) / Mathf.Max(1f, MaxHp));
            int baseValue = TotalInvestedGold > 0 ? TotalInvestedGold : (Data != null ? Data.buildCost : 35);
            return Mathf.Max(5, Mathf.CeilToInt(baseValue * 0.5f * missingRatio));
        }

        public bool TryManualRepair()
        {
            if (!NeedsRepair || GameManager.Instance == null)
            {
                return false;
            }

            int cost = GetManualRepairCost();
            if (cost <= 0 || !GameManager.Instance.TrySpendGold(cost))
            {
                return false;
            }

            Repair(MaxHp - CurrentHp);
            AudioManager.Instance?.PlayBuild();
            JuiceManager.Instance?.PlayBuildOrUpgrade(transform.position + Vector3.up * 0.5f);
            return true;
        }

        private void RefreshHpBar()
        {
            float max = Mathf.Max(1f, MaxHp);
            float ratio = Mathf.Clamp01(CurrentHp / max);
            if (hpFillImage != null)
            {
                RectTransform rt = hpFillImage.rectTransform;
                rt.anchorMax = new Vector2(ratio, 1f);
                hpFillImage.color = ratio > 0.5f
                    ? new Color(0.28f, 0.88f, 0.38f, 1f)
                    : (ratio > 0.25f ? new Color(0.95f, 0.78f, 0.18f, 1f) : new Color(0.92f, 0.26f, 0.24f, 1f));
            }

            if (hpBarRoot != null)
            {
                hpBarRoot.SetActive(CurrentHp > 0f && CurrentHp < max - 0.01f);
            }
        }

        public static BarricadeWall FindNearestWallInRange(Vector3 position, float maxRange)
        {
            BarricadeWall nearest = null;
            float bestSqr = maxRange * maxRange;

            for (int i = 0; i < ActiveWalls.Count; i++)
            {
                BarricadeWall wall = ActiveWalls[i];
                if (wall == null || !wall.IsAlive)
                {
                    continue;
                }

                Vector3 closest = wall.GetClosestPoint(position);
                Vector3 diff = closest - position;
                diff.y = 0f;
                float sqr = diff.sqrMagnitude;
                if (sqr <= bestSqr)
                {
                    bestSqr = sqr;
                    nearest = wall;
                }
            }

            return nearest;
        }

        public static BarricadeWall FindNearestDamagedWallInRange(Vector3 position, float maxRange)
        {
            BarricadeWall nearest = null;
            float bestSqr = maxRange * maxRange;

            for (int i = 0; i < ActiveWalls.Count; i++)
            {
                BarricadeWall wall = ActiveWalls[i];
                if (wall == null || !wall.isActiveAndEnabled || !wall.NeedsRepair)
                {
                    continue;
                }

                Vector3 closest = wall.GetClosestPoint(position);
                Vector3 diff = closest - position;
                diff.y = 0f;
                float sqr = diff.sqrMagnitude;
                if (sqr <= bestSqr)
                {
                    bestSqr = sqr;
                    nearest = wall;
                }
            }

            return nearest;
        }
    }
}
