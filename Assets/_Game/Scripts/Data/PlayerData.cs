using UnityEngine;

namespace TD.Data
{
    [CreateAssetMenu(fileName = "PlayerData", menuName = "CoreCraft/Player Data")]
    public class PlayerData : ScriptableObject
    {
        [Header("Health & Respawn")]
        public int maxHp = 5;
        public float respawnTime = 3.0f;
        public float invulnDuration = 0.8f;

        [Header("Movement & Dash")]
        public float moveSpeed = 5.8f;
        public float dashSpeed = 13.5f;
        public float dashDuration = 0.22f;
        public float dashCooldown = 2.5f;
        public Vector2 arenaBoundsMin = new Vector2(-10.2f, -6.2f);
        public Vector2 arenaBoundsMax = new Vector2(10.2f, 6.2f);

        [Header("Auto-Aim Blaster")]
        public float attackRange = 7.5f;
        public float fireRate = 3.2f;
        public float damage = 14f;
        public float projectileSpeed = 22f;

        [Header("Engineer Aura")]
        public float engineerAuraRadius = 3.2f;
        public float wallRepairPerSecond = 28f;
        public float towerThawBonusRate = 2.5f;
    }
}
