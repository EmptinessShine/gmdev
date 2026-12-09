using System;
using System.Collections.Generic;
using UnityEngine;
using TD.Audio;
using TD.Core;
using TD.Data;
using TD.Enemies;
using TD.VFX;

namespace TD.Towers
{
    public enum TowerTargetMode
    {
        First,
        Strongest,
        Closest
    }

    public class Tower : MonoBehaviour
    {
        private static readonly List<Tower> ActiveTowers = new List<Tower>();
        private static readonly Collider[] OverlapBuffer = new Collider[64];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() => ActiveTowers.Clear();

        [SerializeField] private LayerMask enemyLayer;
        [SerializeField] private Transform turretHead;
        [SerializeField] private Transform firePoint;
        [SerializeField] private GameObject[] levelVisuals;
        [SerializeField] private GameObject frozenVisual;
        [SerializeField] private RangeIndicator rangeIndicator;

        private float fireCooldown;
        private float freezeTimer;
        private bool isRangeVisible;

        public TowerData Data { get; private set; }
        public int LevelIndex { get; private set; }
        public int LevelNumber => LevelIndex + 1;
        public int TotalInvestedGold { get; private set; }
        public TowerLevelStats CurrentStats => Data.GetLevel(LevelIndex);
        public bool CanUpgrade => Data != null && LevelIndex + 1 < Data.MaxLevel;
        public bool IsFrozen => freezeTimer > 0f;
        public TowerTargetMode TargetMode { get; private set; } = TowerTargetMode.First;

        public event Action OnFired;
        public event Action<float> OnFrozen;

        private void OnEnable()
        {
            if (!ActiveTowers.Contains(this))
            {
                ActiveTowers.Add(this);
            }
        }

        private void OnDisable()
        {
            ActiveTowers.Remove(this);
        }

        public void Initialize(TowerData towerData)
        {
            Data = towerData;
            LevelIndex = 0;
            TotalInvestedGold = CurrentStats.cost;
            TargetMode = TowerTargetMode.First;
            fireCooldown = 0f;
            freezeTimer = 0f;
            if (frozenVisual != null) frozenVisual.SetActive(false);
            SetRangeVisible(false);
            ApplyLevelVisual();
        }

        public void SetRangeVisible(bool visible)
        {
            isRangeVisible = visible;
            if (rangeIndicator == null)
            {
                return;
            }

            if (visible && Data != null)
            {
                rangeIndicator.Show(CurrentStats.range);
            }
            else
            {
                rangeIndicator.Hide();
            }
        }

        public int GetNextUpgradeCost()
        {
            return CanUpgrade ? Data.GetLevel(LevelIndex + 1).cost : 0;
        }

        public void Upgrade()
        {
            if (!CanUpgrade)
            {
                return;
            }

            LevelIndex++;
            TotalInvestedGold += CurrentStats.cost;
            ApplyLevelVisual();
            if (isRangeVisible && rangeIndicator != null)
            {
                rangeIndicator.Show(CurrentStats.range);
            }
        }

        public void SetPreviewLevel(TowerData towerData, int levelIndex)
        {
            Data = towerData;
            LevelIndex = Mathf.Clamp(levelIndex, 0, towerData != null && towerData.levels != null ? towerData.levels.Length - 1 : 0);
            ApplyLevelVisual();
            if (rangeIndicator != null) rangeIndicator.Hide();
            if (frozenVisual != null) frozenVisual.SetActive(false);
        }

        public TowerTargetMode CycleTargetMode()
        {
            TargetMode = TargetMode switch
            {
                TowerTargetMode.First => TowerTargetMode.Strongest,
                TowerTargetMode.Strongest => TowerTargetMode.Closest,
                _ => TowerTargetMode.First
            };
            return TargetMode;
        }

        public void ApplyFreeze(float duration)
        {
            if (duration <= 0f)
            {
                return;
            }

            freezeTimer = Mathf.Max(freezeTimer, duration);
            if (frozenVisual != null) frozenVisual.SetActive(true);
            AudioManager.Instance?.PlayFreeze();
            JuiceManager.Instance?.PlayFreeze(transform.position + Vector3.up * 0.8f);
            OnFrozen?.Invoke(duration);
        }

        public void ReduceFreeze(float seconds)
        {
            if (seconds <= 0f || freezeTimer <= 0f)
            {
                return;
            }

            freezeTimer = Mathf.Max(0f, freezeTimer - seconds);
            if (freezeTimer <= 0f && frozenVisual != null)
            {
                frozenVisual.SetActive(false);
            }
        }

        public static Tower FindNearestFrozenInRange(Vector3 position, float maxRange)
        {
            Tower nearest = null;
            float bestSqr = maxRange * maxRange;

            for (int i = 0; i < ActiveTowers.Count; i++)
            {
                Tower tower = ActiveTowers[i];
                if (tower == null || !tower.isActiveAndEnabled || !tower.IsFrozen)
                {
                    continue;
                }

                Vector3 diff = tower.transform.position - position;
                diff.y = 0f;
                float sqr = diff.sqrMagnitude;
                if (sqr <= bestSqr)
                {
                    bestSqr = sqr;
                    nearest = tower;
                }
            }

            return nearest;
        }

        private void ApplyLevelVisual()
        {
            float scale = CurrentStats.visualScale > 0f ? CurrentStats.visualScale : 1f;
            transform.localScale = Vector3.one * scale;

            if (levelVisuals == null || levelVisuals.Length == 0)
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

        private void Update()
        {
            if (Data == null || GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            {
                return;
            }

            if (freezeTimer > 0f)
            {
                freezeTimer -= Time.deltaTime;
                if (freezeTimer <= 0f && frozenVisual != null)
                {
                    frozenVisual.SetActive(false);
                }
                return;
            }

            fireCooldown -= Time.deltaTime;
            EnemyBase target = FindTarget();
            if (target == null)
            {
                return;
            }

            RotateToward(target.transform.position);

            if (fireCooldown <= 0f)
            {
                FireAt(target);
                float boost = PowerPlantBuilding.GetSpeedMultiplierAt(transform.position);
                fireCooldown = 1f / Mathf.Max(0.01f, CurrentStats.fireRate * boost);
            }
        }

        private EnemyBase FindTarget()
        {
            int hitCount = Physics.OverlapSphereNonAlloc(transform.position, CurrentStats.range, OverlapBuffer, enemyLayer);
            EnemyBase bestEnemy = null;
            float bestScore = TargetMode == TowerTargetMode.Closest ? float.MaxValue : float.MinValue;

            for (int i = 0; i < hitCount; i++)
            {
                Collider col = OverlapBuffer[i];
                OverlapBuffer[i] = null;
                if (col == null)
                {
                    continue;
                }

                EnemyBase enemy = col.GetComponentInParent<EnemyBase>();
                if (enemy == null || enemy.IsDead)
                {
                    continue;
                }

                switch (TargetMode)
                {
                    case TowerTargetMode.First:
                        if (enemy.DistanceTraveled > bestScore)
                        {
                            bestScore = enemy.DistanceTraveled;
                            bestEnemy = enemy;
                        }
                        break;

                    case TowerTargetMode.Strongest:
                        if (enemy.CurrentHp > bestScore ||
                            (Mathf.Approximately(enemy.CurrentHp, bestScore) && bestEnemy != null && enemy.DistanceTraveled > bestEnemy.DistanceTraveled))
                        {
                            bestScore = enemy.CurrentHp;
                            bestEnemy = enemy;
                        }
                        break;

                    case TowerTargetMode.Closest:
                        Vector3 diff = enemy.transform.position - transform.position;
                        diff.y = 0f;
                        float sqr = diff.sqrMagnitude;
                        if (sqr < bestScore)
                        {
                            bestScore = sqr;
                            bestEnemy = enemy;
                        }
                        break;
                }
            }

            return bestEnemy;
        }

        private void RotateToward(Vector3 worldPos)
        {
            if (turretHead == null)
            {
                return;
            }

            Vector3 dir = worldPos - turretHead.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                turretHead.rotation = Quaternion.RotateTowards(turretHead.rotation, targetRot, 540f * Time.deltaTime);
            }
        }

        private void FireAt(EnemyBase target)
        {
            if (Data.projectilePrefab == null)
            {
                return;
            }

            Transform spawn = firePoint != null ? firePoint : transform;
            Projectile proj = PrefabPoolManager.Spawn(Data.projectilePrefab, spawn.position, spawn.rotation);
            proj.Init(target, CurrentStats);
            AudioManager.Instance?.PlayShoot(Data.towerName);
            OnFired?.Invoke();
        }

        private void OnDrawGizmosSelected()
        {
            if (Data == null)
            {
                return;
            }

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, CurrentStats.range);
        }
    }
}
