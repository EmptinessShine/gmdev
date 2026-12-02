using UnityEngine;
using TD.Core;

namespace TD.VFX
{
    public class HitStop : MonoBehaviour
    {
        private bool isActive;
        private float remainingRealtime;

        public void Trigger(float duration)
        {
            if (duration <= 0f || !isActiveAndEnabled) return;
            GameManager gameManager = GameManager.Instance;
            if (gameManager != null && (gameManager.State != GameState.Playing || gameManager.IsAnyPauseActive)) return;

            isActive = true;
            remainingRealtime = Mathf.Max(remainingRealtime, duration);
            Time.timeScale = 0.05f;
        }

        private void Update()
        {
            if (!isActive) return;

            GameManager gameManager = GameManager.Instance;
            if (gameManager != null && gameManager.IsAnyPauseActive)
            {
                isActive = false;
                remainingRealtime = 0f;
                return;
            }

            remainingRealtime -= Time.unscaledDeltaTime;
            if (remainingRealtime <= 0f)
            {
                RestoreIfActive();
            }
        }

        private void OnDisable()
        {
            RestoreIfActive();
        }

        private void RestoreIfActive()
        {
            if (!isActive) return;
            isActive = false;
            remainingRealtime = 0f;
            GameManager gameManager = GameManager.Instance;
            if (gameManager != null)
            {
                gameManager.RestoreGameplayTimeScale();
            }
            else
            {
                Time.timeScale = 1f;
            }
        }
    }
}
