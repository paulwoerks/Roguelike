using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] TransformAnchor playerTransform;
    [SerializeField] PoolSO enemyPool;
    [SerializeField] Vector2 radius = new Vector2(5f, 10f);
    [SerializeField] LayerMask layermask;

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
        GameObject enemy = Pooler.Spawn(enemyPool, ChoosePosition(), Quaternion.identity);
        enemy.transform.SetParent(transform);
        enemies.Add(enemy);
    }

    Vector3 ChoosePosition()
    {
        float radius = Random.Range(this.radius.x, this.radius.y);
        float angle = Random.Range(0, 360);
        Vector3 newPos = new Vector3(Mathf.Cos(angle) * radius, 200, Mathf.Sin(angle) * radius);

        float y = GetY(newPos);
        newPos += playerTransform.Value.position;

        newPos = new Vector3(newPos.x, y, newPos.z);

        return newPos;
    }

    float GetY(Vector3 input)
    {
        input = new Vector3(input.x, 200, input.z);
        RaycastHit hit;
        if (Physics.Raycast(input, -Vector3.up, out hit, 1000f, layermask))
        {
            Debug.Log("HIT");
            float offsetDistance = hit.distance - 200;
            return offsetDistance;
        }
        Debug.Log("No Hit");
        return 0f;
    }
}
