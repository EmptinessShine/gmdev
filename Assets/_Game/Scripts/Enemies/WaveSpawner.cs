using System;
using UnityEngine;
using TD.Core;
using TD.Data;
using Random = UnityEngine.Random;

namespace TD.Enemies
{
    public class WaveSpawner : MonoBehaviour
    {
        public static WaveSpawner Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() => Instance = null;

        [SerializeField] private WaveSetData waveSet;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private Transform basePoint;

        private int waveIndex;
        private int entryIndex;
        private int spawnedInEntry;
        private int aliveInWave;
        private float spawnTimer;
        private float waveDelayTimer;
        private bool waitingNextWave;
        private bool lastCanCallEarly;
        private int lastDelaySecond;

        public bool CanCallNextWaveEarly =>
            waitingNextWave && waveDelayTimer > 0f && isActiveAndEnabled &&
            GameManager.Instance != null && GameManager.Instance.State == GameState.Playing &&
            !GameManager.Instance.IsAnyPauseActive;

        public float NextWaveDelayRemaining => waitingNextWave ? Mathf.Max(0f, waveDelayTimer) : 0f;

        public event Action<bool, float> OnEarlyWaveStateChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                enabled = false;
                return;
            }

            Instance = this;
        }

        private void OnDisable()
        {
            PublishEarlyWaveState();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Configure(WaveSetData newWaveSet)
        {
            waveSet = newWaveSet;
            waveIndex = 0;
            entryIndex = 0;
            spawnedInEntry = 0;
            aliveInWave = 0;
            spawnTimer = 0f;
            waveDelayTimer = 0f;
            waitingNextWave = false;
            PublishEarlyWaveState();
        }

        private void Start()
        {
            if (GameManager.Instance == null || waveSet == null || waveSet.waves == null || waveSet.waves.Length == 0)
            {
                return;
            }

            GameManager.Instance.RegisterTotalEnemies(waveSet.GetTotalEnemyCount());
            GameManager.Instance.SetWaveProgress(1, waveSet.waves.Length);
        }

        private void Update()
        {
            GameManager gameManager = GameManager.Instance;
            if (gameManager == null || gameManager.State != GameState.Playing || gameManager.IsAnyPauseActive)
            {
                if (waitingNextWave) PublishEarlyWaveState();
                return;
            }

            if (waveSet == null || waveSet.waves == null || waveIndex >= waveSet.waves.Length)
            {
                return;
            }

            if (waitingNextWave)
            {
                waveDelayTimer -= Time.deltaTime;
                if (waveDelayTimer <= 0f)
                {
                    StartNextWave(gameManager);
                }
                else
                {
                    PublishEarlyWaveState();
                }
                return;
            }

            WaveDefinition wave = waveSet.waves[waveIndex];
            if (wave.entries != null && entryIndex < wave.entries.Length)
            {
                WaveEntry entry = wave.entries[entryIndex];
                if (spawnedInEntry < entry.count)
                {
                    spawnTimer -= Time.deltaTime;
                    if (spawnTimer <= 0f)
                    {
                        SpawnEnemy(entry.enemyPrefab);
                        spawnedInEntry++;
                        spawnTimer = entry.spawnInterval;
                    }
                    return;
                }

                entryIndex++;
                spawnedInEntry = 0;
                spawnTimer = 0f;
                return;
            }

            if (aliveInWave == 0 && waveIndex + 1 < waveSet.waves.Length)
            {
                waitingNextWave = true;
                waveDelayTimer = wave.delayBeforeNextWave;
                PublishEarlyWaveState();
            }
        }

        public int CallNextWaveEarly()
        {
            if (!CanCallNextWaveEarly) return 0;

            int bonusOre = Mathf.Clamp(Mathf.CeilToInt(NextWaveDelayRemaining * 2f), 5, 25);
            StartNextWave(GameManager.Instance, bonusOre);
            return bonusOre;
        }

        private void StartNextWave(GameManager gameManager, int bonusOre = 0)
        {
            waitingNextWave = false;
            waveDelayTimer = 0f;
            waveIndex++;
            entryIndex = 0;
            spawnedInEntry = 0;
            spawnTimer = 0f;
            gameManager.SetWaveProgress(waveIndex + 1, waveSet.waves.Length);
            if (bonusOre > 0) gameManager.AddGold(bonusOre);
            PublishEarlyWaveState();
        }

        private void PublishEarlyWaveState()
        {
            bool canCallEarly = CanCallNextWaveEarly;
            float remaining = NextWaveDelayRemaining;
            int delaySecond = Mathf.CeilToInt(remaining);
            if (canCallEarly == lastCanCallEarly && delaySecond == lastDelaySecond) return;

            lastCanCallEarly = canCallEarly;
            lastDelaySecond = delaySecond;
            OnEarlyWaveStateChanged?.Invoke(canCallEarly, remaining);
        }

        private void SpawnEnemy(EnemyBase prefab)
        {
            if (prefab == null || spawnPoint == null) return;

            Vector3 jitter = new Vector3(Random.Range(-0.2f, 0.2f), 0f, Random.Range(-0.2f, 0.2f));
            EnemyBase enemy = PrefabPoolManager.Spawn(prefab, spawnPoint.position + jitter, spawnPoint.rotation);
            aliveInWave++;
            enemy.OnDied += HandleEnemyDied;
            enemy.Initialize(basePoint);
        }

        private void HandleEnemyDied(EnemyBase enemy)
        {
            enemy.OnDied -= HandleEnemyDied;
            aliveInWave = Mathf.Max(0, aliveInWave - 1);
        }
    }
}
