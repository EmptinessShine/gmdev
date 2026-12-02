using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using TD.Data;
using TD.Enemies;
using TD.Save;

namespace TD.Core
{
    public class LevelLoader : MonoBehaviour
    {
        [SerializeField] private LevelData fallbackLevel;
        [SerializeField] private NavMeshSurface navMeshSurface;
        [SerializeField] private Transform dynamicWallsParent;
        [SerializeField] private Transform slotsParent;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private Transform basePoint;
        [SerializeField] private MeshRenderer groundRenderer;
        [SerializeField] private BuildSlot buildSlotPrefab;
        [SerializeField] private BuildSlot oreSlotPrefab;
        [SerializeField] private GameObject interiorBarrierPrefab;
        [SerializeField] private Material wallMaterial;
        [SerializeField] private WaveSpawner waveSpawner;

        public LevelData ActiveLevel { get; private set; }
        public Vector3 BasePosition => basePoint != null ? basePoint.position : Vector3.zero;

        public LevelData LoadActiveLevel()
        {
            ActiveLevel = SaveManager.Instance != null && SaveManager.Instance.GetSelectedLevel() != null
                ? SaveManager.Instance.GetSelectedLevel()
                : fallbackLevel;

            if (ActiveLevel == null)
            {
                return null;
            }

            if (groundRenderer != null)
            {
                MaterialPropertyBlock mpb = new MaterialPropertyBlock();
                groundRenderer.GetPropertyBlock(mpb);
                mpb.SetColor("_BaseColor", Color.Lerp(Color.white, ActiveLevel.groundColor, 0.35f));
                groundRenderer.SetPropertyBlock(mpb);
            }

            ClearChildren(dynamicWallsParent);
            ClearChildren(slotsParent);

            int wallLayer = LayerMask.NameToLayer("Wall");
            if (ActiveLevel.interiorWalls != null && dynamicWallsParent != null)
            {
                for (int i = 0; i < ActiveLevel.interiorWalls.Length; i++)
                {
                    WallBlock wall = ActiveLevel.interiorWalls[i];
                    SpawnInteriorWall(wall, i + 1, wallLayer >= 0 ? wallLayer : 0);
                }
            }

            if (spawnPoint != null) spawnPoint.position = ActiveLevel.spawnPosition;
            if (basePoint != null) basePoint.position = ActiveLevel.basePosition;

            if (ActiveLevel.slotPositions != null && slotsParent != null && buildSlotPrefab != null)
            {
                for (int i = 0; i < ActiveLevel.slotPositions.Length; i++)
                {
                    BuildSlot slot = Instantiate(buildSlotPrefab, ActiveLevel.slotPositions[i], Quaternion.identity, slotsParent);
                    slot.name = $"BuildSlot_{i + 1}";
                }
            }

            if (ActiveLevel.oreNodePositions != null && slotsParent != null && oreSlotPrefab != null)
            {
                for (int i = 0; i < ActiveLevel.oreNodePositions.Length; i++)
                {
                    BuildSlot oreSlot = Instantiate(oreSlotPrefab, ActiveLevel.oreNodePositions[i], Quaternion.identity, slotsParent);
                    oreSlot.name = $"OreNode_{i + 1}";
                }
            }

            if (navMeshSurface != null)
            {
                Physics.SyncTransforms();
                navMeshSurface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
                navMeshSurface.BuildNavMesh();
            }

            if (waveSpawner != null && ActiveLevel.waveSet != null)
            {
                waveSpawner.Configure(ActiveLevel.waveSet);
            }

            if (Application.isPlaying && PlayerController.Instance != null)
            {
                Vector3 toCenter = (Vector3.zero - ActiveLevel.basePosition).normalized;
                if (toCenter.sqrMagnitude < 0.01f) toCenter = Vector3.left;
                PlayerController.Instance.SetSpawnPoint(ActiveLevel.basePosition + toCenter * 2.2f);
            }

            return ActiveLevel;
        }

        private void SpawnInteriorWall(WallBlock wall, int index, int wallLayer)
        {
            if (interiorBarrierPrefab == null)
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = $"Wall_Dynamic_{index}";
                cube.layer = wallLayer;
                cube.transform.SetParent(dynamicWallsParent, false);
                cube.transform.localPosition = wall.position;
                cube.transform.localScale = wall.scale;
                if (wallMaterial != null) cube.GetComponent<MeshRenderer>().sharedMaterial = wallMaterial;
                return;
            }

            GameObject parent = new GameObject($"Wall_Dynamic_{index}");
            parent.layer = wallLayer;
            parent.transform.SetParent(dynamicWallsParent, false);
            parent.transform.localPosition = wall.position;

            BoxCollider col = parent.AddComponent<BoxCollider>();
            col.size = wall.scale;

            bool alongZ = wall.scale.z >= wall.scale.x;
            float length = alongZ ? wall.scale.z : wall.scale.x;
            float thickness = alongZ ? wall.scale.x : wall.scale.z;
            int segCount = Mathf.Max(1, Mathf.RoundToInt(length / 1.6f));
            float segLen = length / segCount;
            float heightScale = wall.scale.y / 1.5f;

            for (int s = 0; s < segCount; s++)
            {
                float offset = -length * 0.5f + segLen * (s + 0.5f);
                GameObject seg = Instantiate(interiorBarrierPrefab, parent.transform);
                seg.name = $"Seg_{s + 1}";
                seg.layer = wallLayer;
                seg.transform.localPosition = alongZ
                    ? new Vector3(0f, -wall.scale.y * 0.5f, offset)
                    : new Vector3(offset, -wall.scale.y * 0.5f, 0f);
                seg.transform.localRotation = alongZ ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.identity;
                seg.transform.localScale = new Vector3(segLen, heightScale, thickness);
            }
        }

        private static void ClearChildren(Transform parent)
        {
            if (parent == null) return;
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                GameObject child = parent.GetChild(i).gameObject;
                if (Application.isPlaying)
                {
                    child.SetActive(false);
                    child.transform.SetParent(null, false);
                    Destroy(child);
                }
                else
                {
                    DestroyImmediate(child);
                }
            }
        }
    }
}
