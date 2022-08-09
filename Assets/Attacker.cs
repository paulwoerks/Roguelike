using System.Collections;
using UnityEngine;
using Utils;

public class Attacker : MonoBehaviour
{
    [SerializeField] TransformAnchor target;
    [SerializeField] float rechargeTime = 1f;
    [SerializeField] PoolSO projectile;

    bool isCharged = true;

    private void Start()
    {
        target = GetComponent<Protagonist>().TargetClosest;
    }

    private void Update()
    {
        Attack();
    }

    void Attack()
    {
        if (!isCharged || target == null || target.Value == null)
            return;

        Vector3 height = new Vector3(0, 1f, 0);
        Pooler.Spawn(projectile, transform.position + height, Quaternion.LookRotation(Directions.GetDirection(transform.position + height, target.Value.position + height)));
        StartCoroutine(Recharge());
    }
    IEnumerator Recharge()
    {
        isCharged = false;
        yield return new WaitForSeconds(rechargeTime);
        isCharged = true;
    }
}
