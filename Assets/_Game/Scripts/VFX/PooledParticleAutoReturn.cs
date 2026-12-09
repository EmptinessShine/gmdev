using TD.Core;
using UnityEngine;

namespace TD.VFX
{
    public class PooledParticleAutoReturn : MonoBehaviour
    {
        private ParticleSystem ps;
        private float fallbackTimer;

        private void Awake()
        {
            ps = GetComponent<ParticleSystem>();
        }

        private void OnEnable()
        {
            fallbackTimer = ps != null ? ps.main.duration + ps.main.startLifetime.constantMax + 0.35f : 1.5f;
            if (ps != null)
            {
                ps.Clear(true);
                ps.Play(true);
            }
        }

        private void Update()
        {
            fallbackTimer -= Time.unscaledDeltaTime;
            if (ps != null && ps.IsAlive(true) && fallbackTimer > 0f)
            {
                return;
            }

            PrefabPoolManager.Despawn(gameObject);
        }
    }
}
