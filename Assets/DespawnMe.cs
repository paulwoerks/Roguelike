using System.Collections;
using UnityEngine;

public class DespawnMe : MonoBehaviour, IPooledObjectSpawn, IPooledObjectDespawn
{
    [SerializeField] float despawnTimer = 1f;

    public void OnSpawn()
    {
        StartCoroutine(DespawnTimer());
    }

    public void OnDespawn()
    {
        StopCoroutine(DespawnTimer());
    }

    IEnumerator DespawnTimer()
    {
        yield return new WaitForSeconds(despawnTimer);
        Pooler.Despawn(gameObject);
    }
}
