using System.Collections.Generic;
using UnityEngine;

public enum TargetCondition { Closest, Farest, Strongest, Weakest, LowHP, HighHP }

[CreateAssetMenu(menuName = "Characters/Player/TargetManager")]
public class MultiTargetManagerSO : SO
{
    [SerializeField] List<Transform> targets = new List<Transform>();

    [SerializeField] TransformAnchor actor;
    [SerializeField] TransformAnchor closestTarget;

    public bool HasTarget => targets.Count > 0;
    public TransformAnchor ClosestTarget => closestTarget;

    public void OnUpdate()
    {
        UpdateClosestTarget();
    }

    public void AddTarget(Transform target)
    {
        if (target == null) return;

        if (targets.Contains(target)) return;
        targets.Add(target);

        if (target.TryGetComponent(out Damagable damagable))
            damagable.OnDie += RemoveTarget;
    }

    public void RemoveTarget(Transform target)
    {
        if (target == null) return;
        targets.Remove(target);

        if (target.TryGetComponent(out Damagable damagable))
            damagable.OnDie -= RemoveTarget;
    }

    void UpdateClosestTarget()
    {
        if (closestTarget == null) return;

        if (!actor.isSet) { this.LogWarning("Actor " + actor.name + " not set"); return; }

        float minDistance = float.MaxValue;

        Transform newTarget = null;
        foreach (Transform target in targets)
        {
            float distance = Vector3.Distance(actor.Value.position, target.position);

            if (distance < minDistance)
            {
                minDistance = distance;
                newTarget = target;
            }
        }
        if (newTarget == null)
            closestTarget.Unset();
        else
            closestTarget.Provide(newTarget);
    }

    #region Setter
    public void SetActor(Transform actor)
    {
        this.actor = CreateInstance<TransformAnchor>();
        this.actor.Provide(actor);
    }
    public void SetActor(TransformAnchor actorTransform)
    {
        this.actor = actorTransform;
    }

    public void SetTarget(TargetCondition type, TransformAnchor targetTransform = null)
    {
        switch (type)
        {
            case TargetCondition.Closest:
                if (targetTransform == null)
                    if (closestTarget == null)
                        closestTarget = CreateInstance<TransformAnchor>();
                    else
                        closestTarget = targetTransform;
                break;
        }
    }
    #endregion
}
