using System.Collections.Generic;
using UnityEngine;

namespace TD.Core
{
    public class PrefabPoolManager : MonoBehaviour
    {
        public static PrefabPoolManager Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() => Instance = null;

        private readonly Dictionary<GameObject, Stack<GameObject>> pools = new Dictionary<GameObject, Stack<GameObject>>();
        private readonly Dictionary<GameObject, GameObject> instanceToPrefab = new Dictionary<GameObject, GameObject>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            if (prefab == null) return null;

            if (Instance == null)
            {
                return Instantiate(prefab, position, rotation);
            }

            return Instance.SpawnInternal(prefab, position, rotation);
        }

        public static T Spawn<T>(T prefabComponent, Vector3 position, Quaternion rotation) where T : Component
        {
            if (prefabComponent == null) return null;
            GameObject go = Spawn(prefabComponent.gameObject, position, rotation);
            return go != null ? go.GetComponent<T>() : null;
        }

        public static void Despawn(GameObject instance)
        {
            if (instance == null) return;

            if (Instance == null)
            {
                Destroy(instance);
                return;
            }

            Instance.DespawnInternal(instance);
        }

        private GameObject SpawnInternal(GameObject prefab, Vector3 position, Quaternion rotation)
        {
            if (!pools.TryGetValue(prefab, out Stack<GameObject> stack))
            {
                stack = new Stack<GameObject>();
                pools[prefab] = stack;
            }

            while (stack.Count > 0)
            {
                GameObject pooled = stack.Pop();
                if (pooled == null) continue;

                pooled.transform.SetPositionAndRotation(position, rotation);
                pooled.SetActive(true);
                return pooled;
            }

            GameObject created = Instantiate(prefab, position, rotation);
            instanceToPrefab[created] = prefab;
            return created;
        }

        private void DespawnInternal(GameObject instance)
        {
            if (!instanceToPrefab.TryGetValue(instance, out GameObject prefab) || prefab == null)
            {
                Destroy(instance);
                return;
            }

            instance.SetActive(false);
            if (!pools.TryGetValue(prefab, out Stack<GameObject> stack))
            {
                stack = new Stack<GameObject>();
                pools[prefab] = stack;
            }

            stack.Push(instance);
        }
    }
}
