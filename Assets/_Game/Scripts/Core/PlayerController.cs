using System;
using UnityEngine;
using UnityEngine.InputSystem;
using TD.Audio;
using TD.Data;
using TD.Enemies;
using TD.Towers;
using TD.UI;
using TD.VFX;

namespace TD.Core
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() => Instance = null;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private const float EngineerAuraTickInterval = 0.25f;
        private static readonly Collider[] EnemyOverlapBuffer = new Collider[64];

        [Header("Data & Combat")]
        [SerializeField] private PlayerData data;
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private LayerMask enemyLayer;

        [Header("Visuals & Controls")]
        [SerializeField] private Animator animator;
        [SerializeField] private GameObject modelRoot;
        [SerializeField] private HitFlash hitFlash;
        [SerializeField] private VirtualJoystick joystick;
        [SerializeField] private HoldActionButton fireButton;

        private CharacterController controller;
        private Vector3 spawnPosition;
        private float dashTimer;
        private float dashCooldownTimer;
        private float fireCooldownTimer;
        private float respawnTimer;
        private float invulnTimer;
        private float engineerAuraTimer;
        private int lastReportedRespawnTenths;

        public int CurrentHp { get; private set; }
        public int MaxHp => data != null ? data.maxHp : 5;
        public bool IsAlive { get; private set; } = true;
        public float DashCooldownRemaining => Mathf.Max(0f, dashCooldownTimer);
        public float DashCooldownTotal => data != null ? data.dashCooldown : 2.5f;
        public float RespawnRemaining => IsAlive ? 0f : Mathf.Max(0f, respawnTimer);

        public event Action<int, int> OnHpChanged;
        public event Action<float, float> OnDashCooldownChanged;
        public event Action<float> OnRespawnTimerChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            controller = GetComponent<CharacterController>();
            spawnPosition = transform.position;
            CurrentHp = MaxHp;
            IsAlive = true;
            engineerAuraTimer = 0f;
            lastReportedRespawnTenths = 0;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void SetSpawnPoint(Vector3 pos)
        {
            spawnPosition = new Vector3(pos.x, 0f, pos.z);
            if (controller != null)
            {
                controller.enabled = false;
                transform.position = spawnPosition;
                controller.enabled = true;
            }
            else
            {
                transform.position = spawnPosition;
            }
        }

        public void BindControls(VirtualJoystick joy, HoldActionButton fireBtn)
        {
            joystick = joy;
            fireButton = fireBtn;
        }

        private void Update()
        {
            if (data == null || GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
            {
                if (animator != null) animator.SetFloat(SpeedHash, 0f);
                return;
            }

            if (invulnTimer > 0f) invulnTimer -= Time.deltaTime;
            if (fireCooldownTimer > 0f) fireCooldownTimer -= Time.deltaTime;

            if (dashCooldownTimer > 0f)
            {
                dashCooldownTimer = Mathf.Max(0f, dashCooldownTimer - Time.deltaTime);
                OnDashCooldownChanged?.Invoke(dashCooldownTimer, data.dashCooldown);
            }

            if (!IsAlive)
            {
                respawnTimer -= Time.deltaTime;
                if (respawnTimer <= 0f)
                {
                    Respawn();
                }
                else
                {
                    EmitRespawnTimerIfChanged(false);
                }
                return;
            }

            engineerAuraTimer += Time.deltaTime;
            if (engineerAuraTimer >= EngineerAuraTickInterval)
            {
                float dt = Mathf.Min(engineerAuraTimer, 0.5f);
                engineerAuraTimer = 0f;
                TickEngineerAura(dt);
            }

            Vector2 moveInput = ReadMoveInput();
            Vector3 moveDir = new Vector3(moveInput.x, 0f, moveInput.y);
            float moveMag = Mathf.Clamp01(moveDir.magnitude);
            if (moveMag > 1f) moveDir.Normalize();

            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                TriggerDash();
            }

            float speed = data.moveSpeed;
            if (dashTimer > 0f)
            {
                dashTimer -= Time.deltaTime;
                speed = data.dashSpeed;
                if (moveDir.sqrMagnitude < 0.01f)
                {
                    moveDir = transform.forward;
                    moveMag = 1f;
                }
            }

            if (moveDir.sqrMagnitude > 0.001f)
            {
                controller.Move(moveDir * (speed * Time.deltaTime));
                Vector3 pos = transform.position;
                pos.x = Mathf.Clamp(pos.x, data.arenaBoundsMin.x, data.arenaBoundsMax.x);
                pos.z = Mathf.Clamp(pos.z, data.arenaBoundsMin.y, data.arenaBoundsMax.y);
                pos.y = 0f;
                transform.position = pos;
            }

            bool wantsFire = (fireButton != null && fireButton.IsHeld) ||
                             (Keyboard.current != null && Keyboard.current.fKey.isPressed);

            EnemyBase target = wantsFire ? FindNearestEnemy() : null;
            if (target != null)
            {
                RotateToward(target.transform.position - transform.position);
                if (fireCooldownTimer <= 0f)
                {
                    FireAt(target);
                    float speedBoost = PowerPlantBuilding.GetSpeedMultiplierAt(transform.position);
                    fireCooldownTimer = 1f / Mathf.Max(0.1f, data.fireRate * speedBoost);
                }
            }
            else if (moveDir.sqrMagnitude > 0.01f)
            {
                RotateToward(moveDir);
            }

            if (animator != null)
            {
                animator.SetFloat(SpeedHash, dashTimer > 0f ? 1f : moveMag);
            }
        }

        private Vector2 ReadMoveInput()
        {
            Vector2 input = joystick != null ? joystick.Direction : Vector2.zero;

            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                Vector2 kbVec = Vector2.zero;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) kbVec.x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) kbVec.x += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) kbVec.y -= 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) kbVec.y += 1f;
                if (kbVec.sqrMagnitude > input.sqrMagnitude)
                {
                    input = kbVec.normalized;
                }
            }

            return input;
        }

        public void TriggerDash()
        {
            if (!IsAlive || data == null || dashCooldownTimer > 0f) return;
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

            dashTimer = data.dashDuration;
            dashCooldownTimer = data.dashCooldown;
            OnDashCooldownChanged?.Invoke(dashCooldownTimer, data.dashCooldown);
            JuiceManager.Instance?.PlayBuildOrUpgrade(transform.position);
            AudioManager.Instance?.PlayUIClick();
        }

        public void TakeDamage(int damage)
        {
            if (!IsAlive || invulnTimer > 0f || damage <= 0) return;

            CurrentHp = Mathf.Max(0, CurrentHp - damage);
            invulnTimer = data != null ? data.invulnDuration : 0.8f;
            hitFlash?.TriggerFlash();
            JuiceManager.Instance?.PlayHit(transform.position + Vector3.up * 0.9f);
            AudioManager.Instance?.PlayHit();
            OnHpChanged?.Invoke(CurrentHp, MaxHp);

            if (CurrentHp <= 0)
            {
                IsAlive = false;
                respawnTimer = data != null ? data.respawnTime : 3f;
                engineerAuraTimer = 0f;
                if (modelRoot != null) modelRoot.SetActive(false);
                JuiceManager.Instance?.PlayDeath(transform.position + Vector3.up * 0.8f, false);
                AudioManager.Instance?.PlayDeath();
                EmitRespawnTimerIfChanged(true);
            }
        }

        private void Respawn()
        {
            IsAlive = true;
            CurrentHp = MaxHp;
            respawnTimer = 0f;
            engineerAuraTimer = 0f;
            invulnTimer = data != null ? data.invulnDuration : 0.8f;
            SetSpawnPoint(spawnPosition);
            if (modelRoot != null) modelRoot.SetActive(true);
            JuiceManager.Instance?.PlayBuildOrUpgrade(transform.position);
            OnHpChanged?.Invoke(CurrentHp, MaxHp);
            EmitRespawnTimerIfChanged(true);
        }

        private void EmitRespawnTimerIfChanged(bool force)
        {
            float remaining = RespawnRemaining;
            int tenths = Mathf.CeilToInt(remaining * 10f);
            if (force || tenths != lastReportedRespawnTenths)
            {
                lastReportedRespawnTenths = tenths;
                OnRespawnTimerChanged?.Invoke(remaining);
            }
        }

        private void TickEngineerAura(float dt)
        {
            if (data == null || data.engineerAuraRadius <= 0f)
            {
                return;
            }

            if (data.wallRepairPerSecond > 0f)
            {
                BarricadeWall wall = BarricadeWall.FindNearestDamagedWallInRange(transform.position, data.engineerAuraRadius);
                if (wall != null)
                {
                    wall.Repair(data.wallRepairPerSecond * dt);
                }
            }

            if (data.towerThawBonusRate > 0f)
            {
                Tower frozenTower = Tower.FindNearestFrozenInRange(transform.position, data.engineerAuraRadius);
                if (frozenTower != null)
                {
                    frozenTower.ReduceFreeze(data.towerThawBonusRate * dt);
                }
            }
        }

        private EnemyBase FindNearestEnemy()
        {
            int hitCount = Physics.OverlapSphereNonAlloc(transform.position, data.attackRange, EnemyOverlapBuffer, enemyLayer);
            EnemyBase nearest = null;
            float bestSqr = float.MaxValue;

            for (int i = 0; i < hitCount; i++)
            {
                Collider col = EnemyOverlapBuffer[i];
                EnemyOverlapBuffer[i] = null;
                if (col == null) continue;

                EnemyBase e = col.GetComponentInParent<EnemyBase>();
                if (e == null || e.IsDead) continue;
                float sqr = (e.transform.position - transform.position).sqrMagnitude;
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    nearest = e;
                }
            }

            return nearest;
        }

        private void FireAt(EnemyBase target)
        {
            if (projectilePrefab == null) return;

            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position + Vector3.up * 1.1f;
            Projectile proj = PrefabPoolManager.Spawn(projectilePrefab, spawnPos, transform.rotation);
            TowerLevelStats stats = new TowerLevelStats
            {
                damage = data.damage,
                projectileSpeed = data.projectileSpeed,
                slowMultiplier = 1f,
                slowDuration = 0f
            };
            proj.Init(target, stats);
            AudioManager.Instance?.PlayShoot("Gunner");
        }

        private void RotateToward(Vector3 dir)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) return;
            Quaternion targetRot = Quaternion.LookRotation(dir.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 16f);
        }
    }
}
