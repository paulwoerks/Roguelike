using UnityEngine;
using Sirenix.OdinInspector;

[CreateAssetMenu(fileName = "PoolSO", menuName = "Game/Pooling/Object Pool")]
public class PoolSO : SO
{
    [SerializeField] GameObject prefab;
    [SerializeField] int startSize = 1;
    [SerializeField] PoolBehaviour behaviour = PoolBehaviour.Expand;
    [ShowIf("behaviour", PoolBehaviour.Expand)]
    [SerializeField] int growthRate = 1;

    public GameObject Prefab => prefab;
    public int GrowthRate => growthRate;
    public PoolBehaviour Behaviour => behaviour;
    public int PoolStartSize => startSize;

    public void ClonePool(PoolSO origin)
    {
        prefab = origin.prefab;
        behaviour = origin.behaviour;
        startSize = origin.startSize;
        growthRate = origin.growthRate;
        if (growthRate < 1)
            growthRate = 1;
    }

#if UNITY_EDITOR
    [Header("Statistics")]
    public int maxActive = 0;
#endif
}