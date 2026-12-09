using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TD.Audio;
using TD.Data;
using TD.Save;
using TD.VFX;

namespace TD.Core
{
    public enum GameState
    {
        Playing,
        Paused,
        Won,
        Lost
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() => Instance = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ConfigureFrameRate()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 240;
        }

        [SerializeField] private GameConfig config;
        [SerializeField] private LevelLoader levelLoader;

        public GameConfig Config => config;
        public LevelData ActiveLevel { get; private set; }
        public int Gold { get; private set; }
        public int BaseHp { get; private set; }
        public int Score { get; private set; }
        public int RemainingEnemies { get; private set; }
        public int CurrentWave { get; private set; }
        public int TotalWaves { get; private set; }
        public GameState State { get; private set; }
        public bool IsUpgradePaused { get; private set; }
        public bool IsAnyPauseActive => State == GameState.Paused || IsUpgradePaused;
        public float SpeedMultiplier { get; private set; } = 1f;

        public event Action<int> OnGoldChanged;
        public event Action<int> OnBaseHpChanged;
        public event Action<int> OnScoreChanged;
        public event Action<int> OnEnemiesChanged;
        public event Action<int, int> OnWaveChanged;
        public event Action<GameState> OnStateChanged;
        public event Action<float> OnSpeedChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Time.timeScale = 1f;

            ActiveLevel = levelLoader != null ? levelLoader.LoadActiveLevel() : null;
            Gold = ActiveLevel != null ? ActiveLevel.startingGold : (config != null ? config.startingGold : 0);
            BaseHp = ActiveLevel != null ? ActiveLevel.startingBaseHp : (config != null ? config.startingBaseHp : 1);
            State = GameState.Playing;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Time.timeScale = 1f;
                Instance = null;
            }
        }

        public void RegisterTotalEnemies(int count)
        {
            RemainingEnemies = Mathf.Max(0, count);
            OnEnemiesChanged?.Invoke(RemainingEnemies);
        }

        public void SetWaveProgress(int current, int total)
        {
            CurrentWave = Mathf.Max(0, current);
            TotalWaves = Mathf.Max(0, total);
            OnWaveChanged?.Invoke(CurrentWave, TotalWaves);
        }

        public bool TrySpendGold(int amount)
        {
            if (amount < 0 || Gold < amount)
            {
                return false;
            }

            Gold -= amount;
            OnGoldChanged?.Invoke(Gold);
            return true;
        }

        public void AddGold(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Gold += amount;
            OnGoldChanged?.Invoke(Gold);
        }

        public void AddScore(int points)
        {
            if (points <= 0) return;
            Score += points;
            OnScoreChanged?.Invoke(Score);
        }

        public void DamageBase(int damage)
        {
            if (State != GameState.Playing || damage <= 0)
            {
                return;
            }

            BaseHp = Mathf.Max(0, BaseHp - damage);
            OnBaseHpChanged?.Invoke(BaseHp);
            JuiceManager.Instance?.PlayBaseDamaged();

            if (BaseHp <= 0)
            {
                SetState(GameState.Lost);
            }
        }

        public void ReviveBase(int extraHp)
        {
            if (State != GameState.Lost || extraHp <= 0) return;

            BaseHp = extraHp;
            OnBaseHpChanged?.Invoke(BaseHp);
            SetState(GameState.Playing);
            AudioManager.Instance?.SetPaused(false);
        }

        public void NotifyEnemyDefeated()
        {
            if (RemainingEnemies <= 0)
            {
                return;
            }

            RemainingEnemies = Mathf.Max(0, RemainingEnemies - 1);
            OnEnemiesChanged?.Invoke(RemainingEnemies);

            if (RemainingEnemies == 0 && State == GameState.Playing && BaseHp > 0)
            {
                if (SaveManager.Instance != null)
                {
                    int idx = ActiveLevel != null ? ActiveLevel.levelIndex : 0;
                    SaveManager.Instance.RecordLevelWin(idx, BaseHp);
                    SaveManager.Instance.RecordScore(Score);
                }
                SetState(GameState.Won);
            }
        }

        public bool HasNextLevel =>
            SaveManager.Instance != null &&
            ActiveLevel != null &&
            ActiveLevel.levelIndex + 1 < SaveManager.Instance.LevelCount;

        public void LoadNextLevel()
        {
            if (!HasNextLevel) return;
            SaveManager.Instance.SelectedLevelIndex = ActiveLevel.levelIndex + 1;
            ResetTimeForSceneChange();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void ReturnToMenu()
        {
            ResetTimeForSceneChange();
            SceneManager.LoadScene("MainMenu");
        }

        public void TogglePause()
        {
            if (State == GameState.Playing)
            {
                SetState(GameState.Paused);
                AudioManager.Instance?.SetPaused(true);
            }
            else if (State == GameState.Paused)
            {
                SetState(GameState.Playing);
                AudioManager.Instance?.SetPaused(false);
            }
        }

        public void SetUpgradePause(bool paused)
        {
            if (State != GameState.Playing && State != GameState.Paused) return;
            if (IsUpgradePaused == paused) return;

            IsUpgradePaused = paused;
            RestoreGameplayTimeScale();
        }

        public void ToggleGameSpeed()
        {
            SpeedMultiplier = SpeedMultiplier == 1f ? 2f : 1f;
            if (State == GameState.Playing && !IsAnyPauseActive)
            {
                RestoreGameplayTimeScale();
            }
            OnSpeedChanged?.Invoke(SpeedMultiplier);
        }

        public void RestoreGameplayTimeScale()
        {
            if (State == GameState.Playing || IsAnyPauseActive)
            {
                Time.timeScale = IsAnyPauseActive ? 0f : SpeedMultiplier;
            }
        }

        public void RestartLevel()
        {
            ResetTimeForSceneChange();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void ResetTimeForSceneChange()
        {
            IsUpgradePaused = false;
            SpeedMultiplier = 1f;
            Time.timeScale = 1f;
            AudioManager.Instance?.SetPaused(false);
        }

        private void SetState(GameState newState)
        {
            if (State == newState)
            {
                return;
            }

            State = newState;
            if (State == GameState.Playing || State == GameState.Paused)
            {
                RestoreGameplayTimeScale();
            }
            else
            {
                IsUpgradePaused = false;
                Time.timeScale = 1f;
            }
            if (State == GameState.Won)
            {
                AudioManager.Instance?.PlayWin();
                Vector3 winPos = levelLoader != null ? levelLoader.BasePosition : Vector3.zero;
                JuiceManager.Instance?.PlayWin(winPos);
            }
            else if (State == GameState.Lost) AudioManager.Instance?.PlayLose();
            OnStateChanged?.Invoke(State);
        }
    }
}
