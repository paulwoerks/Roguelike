using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

[CreateAssetMenu(fileName = "GameObjectEventSO", menuName = "Events/GameObject Event")]
public class GameObjectEvent : SO
{
    public event Action<GameObject> GetsRaised; // calls listeners when triggered.
    [SerializeField] bool debug;

#if UNITY_EDITOR
    public List<GameObject> subscribers = new List<GameObject>();
    [Button("Raise")]
#endif
    public void Raise(GameObject value)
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

    public void Subscribe(Action<GameObject> call, GameObject subscriber = null)
    {
        GetsRaised += call;
        if (subscriber == null) { return; }
        if (debug) { this.Log("[+] '" + subscriber.name + "'"); }
#if UNITY_EDITOR
        subscribers.Add(subscriber);
#endif
    }

    public void Unsubscribe(Action<GameObject> call, GameObject subscriber = null)
    {
        GetsRaised -= call;

        if (subscriber == null) { return; }
        if (debug) { this.Log(" [-] '" + subscriber.name + "'"); }
#if UNITY_EDITOR
        subscribers.Remove(subscriber);
#endif
    }
}