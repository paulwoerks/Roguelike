using System.Collections.Generic;
using UnityEngine;

public class PoolManagerSO : PoolSO
{
    public List<GameObject> instances = new List<GameObject>();
    public int activeInstances = 0;

#if UNITY_EDITOR
    public PoolSO preset;

    public void SetPreset(PoolSO preset)
    {
        this.preset = preset;
    }

    public void RefreshStatistics()
    {
        if (activeInstances > preset.maxActive)
        {
            preset.maxActive = activeInstances;
        }
    }
#endif
}