using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class TriggerZoneEvent : UnityEvent<bool, GameObject> { }

public class TriggerZoneController : MonoBehaviour
{
    [SerializeField] TriggerZoneEvent enterZone = default;
    [SerializeField] LayerMask layers = default;

    private void OnTriggerEnter(Collider other)
    {
        if ((1 << other.gameObject.layer & layers) != 0)
        {
            enterZone.Invoke(true, other.gameObject);
        } 
    }

    private void OnTriggerExit(Collider other)
    {
        if ((1 << other.gameObject.layer & layers) != 0)
        {
            enterZone.Invoke(false, other.gameObject);
        }
    }
}