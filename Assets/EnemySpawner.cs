using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] TransformAnchor playerTransform;
    [SerializeField] PoolSO enemyPool;
    [SerializeField] Vector2 radius = new Vector2(5f, 10f);
    [SerializeField] LayerMask groundMask;

    List<GameObject> enemies = new List<GameObject>();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        GameObject enemy = Pooler.Spawn(enemyPool, GetPosition(), Quaternion.identity);
        enemy.transform.SetParent(transform);
        enemies.Add(enemy);
    }

    Vector3 GetPosition()
    {
        float radius = Random.Range(this.radius.x, this.radius.y);
        float angle = Random.Range(0f, 360f);
        Vector2 xzPosition = new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);

        Vector3 spawnPosition = new Vector3(xzPosition.x + playerTransform.Value.position.x, 0f, xzPosition.y + playerTransform.Value.position.z);

        spawnPosition = GetHeight(spawnPosition);

        return spawnPosition;
    }

    Vector3 GetHeight(Vector3 spawnPosition)
    {
        Vector3 raycastPosition = new Vector3(spawnPosition.x, 500f, spawnPosition.z);

        // Shoot a Raycast to find the Y value on the ground
        RaycastHit hit;
        if (Physics.Raycast(raycastPosition, Vector3.down, out hit, 600f, groundMask))
        {
            this.Log("HIT: " +  hit.collider.gameObject.name);
            spawnPosition = new Vector3(spawnPosition.x, 500f - hit.distance, spawnPosition.z);
            Debug.DrawLine(raycastPosition, spawnPosition, Color.red, 5f);
            return spawnPosition;
        }

        this.LogWarning("No Ground found");
        return spawnPosition;
    }
}
