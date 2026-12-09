using TD.Core;
using UnityEngine;

namespace TD.VFX
{
    public class CameraShake : MonoBehaviour
    {
        private float remainingTime;
        private float totalDuration;
        private float currentIntensity;

        public Vector3 CurrentOffset { get; private set; }

        public void Shake(float intensity, float duration)
        {
            if (intensity <= 0f || duration <= 0f) return;
            currentIntensity = Mathf.Max(currentIntensity, intensity);
            totalDuration = Mathf.Max(duration, 0.01f);
            remainingTime = Mathf.Max(remainingTime, duration);
        }

        public void StopShake()
        {
            remainingTime = 0f;
            currentIntensity = 0f;
            CurrentOffset = Vector3.zero;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsAnyPauseActive)
            {
                CurrentOffset = Vector3.zero;
                return;
            }

            if (remainingTime <= 0f)
            {
                CurrentOffset = Vector3.zero;
                return;
            }

            remainingTime -= Time.unscaledDeltaTime;
            if (remainingTime <= 0f)
            {
                StopShake();
                return;
            }

            float damper = Mathf.Clamp01(remainingTime / totalDuration);
            Vector2 offset = Random.insideUnitCircle * (currentIntensity * damper);
            CurrentOffset = new Vector3(offset.x, offset.y, 0f);
        }

        private void OnDisable()
        {
            CurrentOffset = Vector3.zero;
        }
    }
}
