using TD.Core;
using TD.Towers;
using UnityEngine;

namespace TD.Enemies
{
    public class RunnerEnemy : EnemyBase
    {
        private enum RunnerState
        {
            Move,
            WindUp,
            Attack,
            Cooldown
        }

        private RunnerState state;
        private float stateTimer;
        private BarricadeWall targetWall;
        private bool attackingHero;

        public override void Initialize(Transform targetBase)
        {
            base.Initialize(targetBase);
            state = RunnerState.Move;
            stateTimer = 0f;
            targetWall = null;
            attackingHero = false;
        }

        protected override void UpdateBehavior()
        {
            switch (state)
            {
                case RunnerState.Move:
                    UpdateMoveState();
                    break;

                case RunnerState.WindUp:
                    stateTimer -= Time.deltaTime;
                    SetVisualPulse(1f + 0.22f * Mathf.Abs(Mathf.Sin(Time.time * 18f)));
                    if (stateTimer <= 0f)
                    {
                        state = RunnerState.Attack;
                    }
                    break;

                case RunnerState.Attack:
                    SetVisualPulse(1f);
                    if (attackingHero)
                    {
                        if (IsHeroInRange(data.attackRange + 0.6f))
                        {
                            DamageHero();
                        }
                        attackingHero = false;
                    }
                    else if (targetWall != null && targetWall.IsAlive)
                    {
                        targetWall.TakeDamage(data.baseDamage * data.wallDamageMultiplier);
                        targetWall = null;
                    }
                    else
                    {
                        DealBaseDamage();
                    }
                    stateTimer = data.attackCooldown;
                    state = RunnerState.Cooldown;
                    break;

                case RunnerState.Cooldown:
                    stateTimer -= Time.deltaTime;
                    if (stateTimer <= 0f)
                    {
                        state = RunnerState.Move;
                    }
                    break;
            }
        }

        private void UpdateMoveState()
        {
            if (IsHeroInRange(data.detectRange) && PlayerController.Instance != null)
            {
                if (IsHeroInRange(data.attackRange) && IsOnScreen())
                {
                    attackingHero = true;
                    targetWall = null;
                    EnterWindUp();
                    return;
                }

                MoveToPosition(PlayerController.Instance.transform.position);
                return;
            }

            if (TryApproachBlockedWall(out BarricadeWall wall))
            {
                if (wall != null && IsOnScreen())
                {
                    targetWall = wall;
                    attackingHero = false;
                    FacePosition(wall.transform.position);
                    EnterWindUp();
                }
                return;
            }

            MoveToBase();
            if (IsInBaseAttackRange() && IsOnScreen())
            {
                targetWall = null;
                attackingHero = false;
                EnterWindUp();
            }
        }

        private void EnterWindUp()
        {
            StopMovement();
            stateTimer = data.attackWindUpDuration;
            TriggerWindUpFeedback(1.2f);
            state = RunnerState.WindUp;
        }
    }
}
