using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour, IPooledObjectSpawn, IPooledObjectDespawn
{
    public int damage = 1;
    public float speed = 10f;
    Coroutine DespawnTimer;
    [SerializeField] PoolSO muzzle;
    [SerializeField] PoolSO impact;

    public void OnSpawn()
    {
        DespawnTimer = StartCoroutine(CountdownDespawn());
        Pooler.Spawn(muzzle, transform.position, transform.rotation);
    }

    public void OnDespawn()
    {
        if (DespawnTimer != null)
        {
            StopCoroutine(DespawnTimer);
            DespawnTimer = null;
        }
        Pooler.Spawn(impact, transform.position, transform.rotation);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            if (other.gameObject.TryGetComponent(out Damagable damagable))
            {
                HitTarget(damagable);
                Pooler.Despawn(gameObject);
            }
        }
    }

    void HitTarget(Damagable damagable)
    {
        damagable.InflictDamage(damage);
    }

    private void FixedUpdate()
    {
        Move();
    }

    public void Move()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    IEnumerator CountdownDespawn()
    {
        yield return new WaitForSeconds(3f);
        Pooler.Despawn(gameObject);
    }
}
