using UnityEngine;

public class NPCMovement : MonoBehaviour
{
    [SerializeField] NPCMovementConfigSO npcMovementConfig;
    [SerializeField] NPCMovementEventSO channel;
    public NPCMovementConfigSO NPCMovementConfig => npcMovementConfig;

    private void OnEnable()
    {
        if (channel != null)
            channel.Subscribe(Respond);
    }

    private void OnDisable()
    {
        if (channel != null)
            channel.Unsubscribe(Respond);
    }

    void Respond(NPCMovementConfigSO value)
    {
        npcMovementConfig = value;
    }
}
