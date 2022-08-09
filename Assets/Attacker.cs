using System.Collections;
using UnityEngine;
using Utils;

public class Attacker : MonoBehaviour
{
    [SerializeField] TransformAnchor target;
    [SerializeField] float rechargeTime = 1f;
    [SerializeField] PoolSO projectile;

    Coroutine attackCycle;

    private void Awake()
    {
        target = GetComponent<Protagonist>().TargetClosest;
    }

    private void Update()
    {
        Attack();
    }

    void Attack()
    {
        if (target.Value == null && attackCycle != null)
        {
            StopCoroutine(attackCycle);
            attackCycle = null;
        }
        if (target.Value != null && attackCycle == null)
        {
            attackCycle = StartCoroutine(AttackCycle());
        }
    }

    IEnumerator AttackCycle()
    {
        while (true)
        {
            Pooler.Spawn(projectile, transform.position, Directions.GetDirectionQuaternion(transform.position, target.Value.position));
            yield return new WaitForSeconds(rechargeTime);
        }
    }
}
