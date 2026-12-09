using TD.Core;
using UnityEngine;

namespace TD.VFX
{
    public class HitStop : MonoBehaviour
    {
        private bool isActive;
        private float remainingRealtime;

        public void Trigger(float duration)
        {
            if (duration <= 0f) return;
            if (GameManager.Instance != null && (GameManager.Instance.State != GameState.Playing || GameManager.Instance.IsAnyPauseActive))
            {
                return;
            }

            isActive = true;
            remainingRealtime = Mathf.Max(remainingRealtime, duration);
            Time.timeScale = 0.05f;
        }

        private void Update()
        {
            if (!isActive) return;

            if (GameManager.Instance != null && (GameManager.Instance.State != GameState.Playing || GameManager.Instance.IsAnyPauseActive))
            {
                isActive = false;
                remainingRealtime = 0f;
                GameManager.Instance.RestoreGameplayTimeScale();
                return;
            }

            remainingRealtime -= Time.unscaledDeltaTime;
            if (remainingRealtime <= 0f)
            {
                isActive = false;
                remainingRealtime = 0f;
                RestoreTimeScale();
            }
        }

        private void OnDisable()
        {
            RestoreIfActive();
        }

        private void OnDestroy()
        {
            RestoreIfActive();
        }

        private void RestoreIfActive()
        {
            if (!isActive) return;
            isActive = false;
            remainingRealtime = 0f;
            RestoreTimeScale();
        }

        private static void RestoreTimeScale()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestoreGameplayTimeScale();
            }
            else
            {
                Time.timeScale = 1f;
            }
        }
    }
}
