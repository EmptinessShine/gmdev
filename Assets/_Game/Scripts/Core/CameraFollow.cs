using UnityEngine;
using TD.VFX;

namespace TD.Core
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 13.5f, -9.2f);
        [SerializeField] private float smoothSpeed = 7f;
        [SerializeField] private Vector2 minXZ = new Vector2(-5.5f, -3.5f);
        [SerializeField] private Vector2 maxXZ = new Vector2(5.5f, 3.5f);

        private CameraShake cameraShake;
        private Vector3 appliedShakeOffset;

        private void Start()
        {
            cameraShake = GetComponent<CameraShake>();
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        private void LateUpdate()
        {
            RemoveShakeOffset();
            if (target != null)
            {
                Vector3 clampedTarget = target.position;
                clampedTarget.x = Mathf.Clamp(clampedTarget.x, minXZ.x, maxXZ.x);
                clampedTarget.z = Mathf.Clamp(clampedTarget.z, minXZ.y, maxXZ.y);
                clampedTarget.y = 0f;

                Vector3 desired = clampedTarget + offset;
                transform.position = Vector3.Lerp(transform.position, desired, Time.unscaledDeltaTime * smoothSpeed);
            }

            if (cameraShake != null && cameraShake.CurrentOffset.sqrMagnitude > 0f)
            {
                appliedShakeOffset = cameraShake.CurrentOffset;
                transform.localPosition += appliedShakeOffset;
            }
        }

        private void OnDisable()
        {
            RemoveShakeOffset();
        }

        private void RemoveShakeOffset()
        {
            if (appliedShakeOffset.sqrMagnitude <= 0f) return;
            transform.localPosition -= appliedShakeOffset;
            appliedShakeOffset = Vector3.zero;
        }
    }
}
