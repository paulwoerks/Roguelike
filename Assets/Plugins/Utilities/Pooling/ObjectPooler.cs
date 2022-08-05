using UnityEngine;
using System.Collections.Generic;

#region Interfaces
public interface IPooledObjectSpawn { void OnSpawn(); } // Use on Scripts whenever you need to do something on spawning
public interface IPooledObjectDespawn { void OnDespawn(); } // Same, but for despawning
#endregion

public class ObjectPooler : MonoBehaviour
{
    enum ObjectPoolerBehaviour { Ignore = 0, Expand = 1 }

    #region Classes
    // Set your pools in Inspector. One Pool for every prefab
    #region Object Pool Settings
    [System.Serializable]
    class ObjectPoolConfig
    {
        [Tooltip("Tag used as key")] public string tag;
        [Tooltip("GameObject to spawn")] public GameObject prefab;
        [Tooltip("number of GameObjects to spawn at Start of the game")] public int size = 0; // how many objects should initialize on start? (How many are usually required in one session).
        [Tooltip("When limit is reached, increase by")] public int growthStep = 1;
    }
    #endregion
    // Used for Dictionary(poolTable).
    #region Object Pool
    class ObjectPool
    {
        public GameObject prefab; // prefab to spawn
        public int startSize; // start size from config to keep track of potential optimization
        public int size; // actual pool size that can increase over time
        public int growthRate; // steps in which the pool size will be increased once the limit of active objects is reached
        public List<GameObject> objects; // List of all initialized objects in pool (active and inactive)
        public int activeObjects; // keep track of active objects in pool

        public ObjectPool(GameObject prefab, int poolSize, int growthStep, List<GameObject> objects)
        {
            this.prefab = prefab;
            this.objects = objects;
            this.startSize = poolSize;
            this.size = poolSize;
            this.growthRate = growthStep;
        }
    }
    #endregion

    #endregion

    #region Variables
    [SerializeField] ObjectPoolerBehaviour behaviour;
    [SerializeField] List<ObjectPoolConfig> pools; // set pools in inspector
    Dictionary<string, ObjectPool> poolTable; // Handles pools in script
    [SerializeField] Transform objectBuffer; // Buffer to store inactive pool objects

    static ObjectPooler instance;
    #endregion

    #region Unity Functions
    void Awake()
    {
        instance = this; // instantiate to use as static
        instance.Configure(); // Set up Dictionary etc.
    }
    #endregion

    #region Public Functions
    // Pool inactive object
    #region Spawn
    // Call from other Scripts to get pooled object
    public static GameObject Spawn(string tag, Vector3 position, Quaternion rotation)
    {
        return instance.SpawnObject(tag, position, rotation);
    }

    GameObject SpawnObject(string tag, Vector3 position, Quaternion rotation)
    {
        GameObject obj = null; // create object to return
        if (!poolTable.ContainsKey(tag)) { this.LogWarning("Trying to spawn Instance: '" + tag + "' doesn't exist."); return null; } // check if tag is a pool
        ObjectPool pool = poolTable[tag]; // get pool

        // Recycle an inactive object in the pool list
        #region Recycle
        if (pool.activeObjects < pool.size)
        {
            foreach (GameObject poolObj in pool.objects)
            {
                if (poolObj.transform.parent == objectBuffer && !poolObj.activeInHierarchy)
                {
                    obj = poolObj;
                    break;
                }
            }

            if (obj == null) { this.LogWarning("No active object found in recycled pool."); return null; }

            // Increase Active Objects
            pool.activeObjects++;
            this.Log("Recycled '" + tag + "' (" + pool.activeObjects + "/" + pool.size + ")");
        }
        #endregion

        // when max pool size isnt reached yet or there is no maxSize set
        if (obj == null)
        {
            switch (behaviour)
            {
                #region Expand
                case ObjectPoolerBehaviour.Expand:
                    pool.size += pool.growthRate;

                    for (int c = pool.activeObjects; c < pool.size; c++)
                    {
                        GameObject newObj = Instantiate(pool.prefab);
                        newObj.name = tag;
                        newObj.transform.SetParent(objectBuffer, false); // Set parent to buffer            newObj.name = tag;
                        pool.objects.Add(newObj);
                    }

                    obj = pool.objects[pool.activeObjects];

                    pool.activeObjects += 1;
                    this.Log("Pool '" + tag + "' size increased: " + pool.startSize + " >> " + pool.size);
                    break;
                #endregion

                #region Ignore
                case ObjectPoolerBehaviour.Ignore:
                    this.LogWarning("Pool '" + tag + "' reached max size: " + pool.size);
                    return null;
                    #endregion
            }
        }

        obj.transform.parent = null;
        obj.transform.SetPositionAndRotation(position, rotation);

        // Trigger OnSpawn if available
        IPooledObjectSpawn objSpawn = obj.GetComponent<IPooledObjectSpawn>();
        if (objSpawn != null) { objSpawn.OnSpawn(); }

        return obj;
    }
    #endregion
    // Despawns pooled object
    #region Despawn
    // Call from other scripts do despawn an object
    public static void Despawn(GameObject obj)
    {
        instance.DespawnObject(obj);
    }

    void DespawnObject(GameObject obj)
    {
        string tag = obj.name;
        if (!poolTable.ContainsKey(obj.name)) { this.LogWarning("Despawn failed: '" + obj.name + "' not found."); return; }

        if (poolTable[tag].activeObjects <= 0) { this.LogWarning("Despawn failed: '" + tag + "' is already inactive."); return; }

        // Trigger OnDespawn if available
        IPooledObjectDespawn objDespawn = obj.GetComponent<IPooledObjectDespawn>();
        if (objDespawn != null) { objDespawn.OnDespawn(); }

        obj.transform.SetParent(objectBuffer.transform, false);
        poolTable[tag].activeObjects--;

        // Old Method (more expensive but cleaner)
        //poolTable[tag].objects.Remove(obj);
        //poolTable[tag].objects.Add(obj);

    }
    #endregion
    // Get info about a pool
    #region Request Info (optional)
    public static int GetActiveObjects(string tag)
    {
        return instance.poolTable[tag].activeObjects;
    }

    public static int GetInactiveObjects(string tag)
    {
        return instance.poolTable[tag].objects.Count - instance.poolTable[tag].activeObjects;
    }

    public static int GetTotalObjects(string tag)
    {
        return instance.poolTable[tag].objects.Count;
    }
    #endregion

    #endregion

    #region Private Functions
    // Fill Dictionary
    #region Configure
    void Configure()
    {
        // Create new Dictionary
        poolTable = new Dictionary<string, ObjectPool>();
        // Configure every pool
        foreach (ObjectPoolConfig pool in pools)
        {
            List<GameObject> objects = new List<GameObject>();
            // Check for invalid settings and correct them.
            if (pool.growthStep <= 0) { pool.growthStep = 1; this.LogWarning("(Configure): False Setting detected: Pool '" + pool.tag + "'s growthStep can't be <= 0. Set to 1. Please fix."); }
            // Instantiate objects for start pool size
            for (int c = 0; c < pool.size; c++)
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.name = pool.tag;
                obj.transform.SetParent(objectBuffer, false); // Set parent to buffer
                objects.Add(obj);
            }
            // Create Object Pool
            ObjectPool objList = new ObjectPool(pool.prefab, pool.size, pool.growthStep, objects);
            // Add to dictionary
            if (poolTable.ContainsKey(pool.tag)) { this.LogWarning("(Configure): Tag has duplicate: '" + pool.tag + "'. Please check poolconfig."); continue; }
            poolTable.Add(pool.tag, objList);
        }
    }
    #endregion

    #endregion
}
