using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] TransformAnchor playerTransform;
    [SerializeField] PoolSO enemyPool;
    [SerializeField] Vector2 radius = new Vector2(5f, 10f);
    [SerializeField] LayerMask environmentLayer;

    List<GameObject> enemies = new List<GameObject>();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnEnemy();
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            DespawnEnemy();
        }
    }

    public void SpawnEnemy()
    {
        SpawnObject(enemyPool);
    }

    public void DespawnEnemy()
    {
        if (enemies.Count > 0)
        {
            Pooler.Despawn(enemies[0]);
        }
    }


    void SpawnObject(PoolSO pool)
    {
        Vector3 spawnPosition = GetPositionAround(playerTransform.Value.position, radius.x, radius.y); // Spawn around Radius
        spawnPosition.y = GetEnvironmentHeight(spawnPosition, environmentLayer); // Set Height according to Map Height on this position

        GameObject enemy = Pooler.Spawn(pool, spawnPosition, Quaternion.identity);
        enemy.transform.SetParent(transform);
        enemies.Add(enemy);
    }

    Vector3 GetPositionAround(Vector3 origin, float minDistance, float maxDistance)
    {
        float radius = Random.Range(minDistance, maxDistance);
        float angle = Random.Range(0f, 360f);

        Vector3 position = new Vector3(Mathf.Cos(angle) * radius + origin.x, origin.y, Mathf.Sin(angle) * radius + origin.z);
        
        return position;
    }

    float GetEnvironmentHeight(Vector3 horizontalPosition, LayerMask environmentLayer)
    {
        float raycastHeight = 500f;
        horizontalPosition.y = raycastHeight;

        RaycastHit hit;

        if (Physics.Raycast(horizontalPosition, Vector3.down, out hit, raycastHeight, environmentLayer))
            return raycastHeight - hit.distance;
        this.LogWarning("Position is not on the Map");
        return 0;
    }
}
