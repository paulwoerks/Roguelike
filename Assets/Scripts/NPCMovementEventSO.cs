using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

#region Info:
// Author:  Paul Woerner
// * Unity Official: 'Chop Chop': https://youtu.be/WLDgtRNK2VE
#endregion

///<summary>Observer for Events that have a bool argument.
///Example: Switch Things Off/On</summary>

[CreateAssetMenu(fileName = "NPCMovementEvent", menuName = "Events/NPC Movement Event")]
public class NPCMovementEventSO : SO
{
    public event Action<NPCMovementConfigSO> GetsRaised; // calls listeners when triggered.
    [SerializeField] bool debug;

#if UNITY_EDITOR
    public List<GameObject> subscribers = new List<GameObject>();
    [Button("Raise")]
#endif
    public void Raise(NPCMovementConfigSO value)
    {
        if (GetsRaised == null) { this.LogWarning("has no Listeners."); }
        GetsRaised(value);

        if (!debug) { return; }
        string subs = "";
        foreach (GameObject subscriber in subscribers)
        {
            subs += "\n[*] '" + subscriber.name + "'";
        }
        this.Log(subs);
    }

    public void Subscribe(Action<NPCMovementConfigSO> call, GameObject subscriber = null)
    {
        GetsRaised += call;
        if (subscriber == null) { return; }
        if (debug) { this.Log("[+] '" + subscriber.name + "'"); }
#if UNITY_EDITOR
        subscribers.Add(subscriber);
#endif
    }

    public void Unsubscribe(Action<NPCMovementConfigSO> call, GameObject subscriber = null)
    {
        GetsRaised -= call;

        if (subscriber == null) { return; }
        if (debug) { this.Log(" [-] '" + subscriber.name + "'"); }
#if UNITY_EDITOR
        subscribers.Remove(subscriber);
#endif
    }
}
