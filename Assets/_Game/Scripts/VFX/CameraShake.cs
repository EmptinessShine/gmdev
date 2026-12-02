using UnityEngine;
using TD.Core;

namespace TD.VFX
{
    [DefaultExecutionOrder(-1)]
    public class CameraShake : MonoBehaviour
    {
        private bool hasCameraFollow;
        private float remainingTime;
        private float totalDuration;
        private float currentIntensity;

        public Vector3 CurrentOffset { get; private set; }

        private void Start()
        {
            hasCameraFollow = GetComponent<CameraFollow>() != null;
        }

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
            SetOffset(Vector3.zero);
        }

        private void LateUpdate()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsAnyPauseActive)
            {
                SetOffset(Vector3.zero);
                return;
            }

            if (remainingTime <= 0f) return;

            remainingTime -= Time.unscaledDeltaTime;
            if (remainingTime <= 0f)
            {
                StopShake();
                return;
            }

            float damper = Mathf.Clamp01(remainingTime / totalDuration);
            Vector2 offset = Random.insideUnitCircle * (currentIntensity * damper);
            SetOffset(new Vector3(offset.x, offset.y, 0f));
        }

        private void SetOffset(Vector3 offset)
        {
            if (!hasCameraFollow && !CurrentOffset.Equals(offset))
            {
                transform.localPosition += offset - CurrentOffset;
            }
            CurrentOffset = offset;
        }

        private void OnDisable()
        {
            StopShake();
        }
    }
}
