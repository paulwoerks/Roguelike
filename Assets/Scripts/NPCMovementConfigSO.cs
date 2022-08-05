using UnityEngine;

public class NPCMovementConfigSO : ScriptableObject
{
    [SerializeField] float stopDuration;
    [SerializeField] float speed;

    public float Speed => speed;
    public float StopDuration => StopDuration;
}
