using System.Collections.Generic;
using UnityEngine;

public interface IPooledObjectSpawn { void OnSpawn(); } // Use on Scripts whenever you need to do something on spawning
public interface IPooledObjectDespawn { void OnDespawn(); } // Same, but for despawning
public enum PoolBehaviour { Ignore = 0, Expand = 1 }

public class Pooler : MonoBehaviour
{
    [SerializeField] List<PoolSO> preloadedPools = new List<PoolSO>(); // Pools that get preloaded on Awake

    Dictionary<string, PoolManagerSO> pools = new Dictionary<string, PoolManagerSO>();
    Transform instanceCache = null;

    static Pooler instance;

    private void Awake()
    {
        instance = this;

        instanceCache = new GameObject("Cache").transform;
        instanceCache.transform.SetParent(transform);
        instanceCache.gameObject.SetActive(false);

        foreach (PoolSO pool in preloadedPools)
        {
            instance.InstantiateNewPool(pool);
        }
    }

    #region Public Functions
    ///<summary>Spawn a GameObject Instance from a Pool</summary>
    public static GameObject Spawn(PoolSO poolToSpawn, Vector3 position, Quaternion rotation)
    {
        return instance.SpawnInstance(poolToSpawn, position, rotation);
    }

    public static void Despawn(GameObject instance)
    {
        Pooler.instance.DespawnInstance(instance);
    }
    #endregion

    #region Private Functions
    GameObject SpawnInstance(PoolSO poolToSpawn, Vector3 position, Quaternion rotation)
    {
        PoolManagerSO pool = GetInternalPool(poolToSpawn);

        GameObject instance = TryRecycleFromPool(pool); // Get Instance from Pool

        // Act in Behaviour
        if (instance == null)
        {
            switch (pool.Behaviour)
            {
                case PoolBehaviour.Ignore:
                    return null;
                case PoolBehaviour.Expand:
                    instance = ExpandPool(pool);
                    break;
            }
        }

        if (instance == null)
            return null;

        instance.transform.parent = null;
        instance.transform.SetPositionAndRotation(position, rotation);

        // Trigger OnSpawn if available
        IPooledObjectSpawn ISpawn = instance.GetComponent<IPooledObjectSpawn>();
        if (ISpawn != null)
            ISpawn.OnSpawn();
        return instance;
    }

    ///<summary>Returns active Instance to the pool</summary>
    void DespawnInstance(GameObject obj)
    {
        if (!pools.ContainsKey(obj.name)) { this.LogWarning("Despawn failed: '" + obj.name + "' not found."); return; }
        if (pools[obj.name].activeInstances <= 0) { this.LogWarning("Despawn failed: '" + tag + "' is already inactive."); return; }

        IPooledObjectDespawn objDespawn = obj.GetComponent<IPooledObjectDespawn>();
        if (objDespawn != null) { objDespawn.OnDespawn(); }

        obj.transform.SetParent(instanceCache.transform, false);
        pools[obj.name].activeInstances--;
    }

    ///<summary>Return PoolManager</summary>
    PoolManagerSO GetInternalPool(PoolSO pool)
    {
        if (pools.ContainsKey("[#]" + pool.Prefab.name + ""))
        {
            return pools["[#]" + pool.Prefab.name + ""];
        }
        return InstantiateNewPool(pool); ;
    }

    ///<summary>Create new PoolManager</summary>
    PoolManagerSO InstantiateNewPool(PoolSO origin)
    {
        PoolManagerSO pool = ScriptableObject.CreateInstance<PoolManagerSO>();
        pool.ClonePool(origin);
#if UNITY_EDITOR
        pool.SetPreset(origin);
#endif

        // Instantiate StartSize
        for (int i = 0; i < pool.PoolStartSize; i++)
            AddInstanceToPool(pool);
        pools.Add("[#]" + pool.Prefab.name + "", pool);

        return pool;
    }

    ///<summary>Tries to Recycle an inactive Instance from the Pool</summary>
    GameObject TryRecycleFromPool(PoolManagerSO pool)
    {
        if (pool.activeInstances < pool.instances.Count)
        {
            foreach (GameObject instance in pool.instances)
            {
                if (instance.transform.parent == null || instance.activeInHierarchy || !instance.transform.parent.transform.Equals(instanceCache))
                    continue;

                pool.activeInstances++;
                return instance;
            }
        }
        return null;
    }

    ///<summary>Expands the Pool by growthRate</summary>
    GameObject ExpandPool(PoolManagerSO pool)
    {
        int poolSize = pool.instances.Count + pool.GrowthRate;

        for (int c = pool.activeInstances; c < poolSize; c++)
            AddInstanceToPool(pool);

        pool.activeInstances++;

#if UNITY_EDITOR
        pool.RefreshStatistics();
#endif

        return pool.instances[pool.activeInstances - 1];
    }

    ///<summary>Creates an Instance and adds it to the selected Pool</summary>
    void AddInstanceToPool(PoolManagerSO pool)
    {
        GameObject newInstance = Instantiate(pool.Prefab);
        newInstance.name = "[#]" + newInstance.name.Replace("(Clone)", "");
        newInstance.transform.SetParent(instanceCache, false); // Store in Cache
        pool.instances.Add(newInstance);
    }
    #endregion
}
