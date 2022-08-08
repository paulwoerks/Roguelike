using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Protagonist : MonoBehaviour
{
    [SerializeField] bool isInAttackZone;

    [Header("Components")]
    CharacterController characterController;

    [SerializeField] InputReaderSO inputReader;

    MultiTargetManagerSO targetManagerSO;
    [SerializeField] TransformAnchor actorTransform;
    TransformAnchor targetTransform_Closest;

    public TransformAnchor Target_Closest => targetTransform_Closest;

    [SerializeField] float maxSpeed = 5f;
    [SerializeField] float gravity = 3f;
    float currentSpeed = 0f;

    float currentGravity;

    public bool IsGrounded => characterController.isGrounded;

    public bool IsMoving => currentSpeed > 0f;
    public bool IsRunning => currentSpeed / maxSpeed >= 0.98f;

    #region Unity Functions
    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        actorTransform.Provide(transform);
        targetManagerSO = ScriptableObject.CreateInstance<MultiTargetManagerSO>();
        targetManagerSO.SetActor(actorTransform);
        targetManagerSO.SetTarget(TargetCondition.Closest);
    }

    void OnEnable()
    {
        inputReader.MoveEvent += Move;
        inputReader.RotateEvent += Rotate;
    }

    void OnDisable()
    {
        inputReader.MoveEvent -= Move;
        inputReader.RotateEvent -= Rotate;
    }

    void Update()
    {
        targetManagerSO.OnUpdate();
        UpdateGravity();
    }

    private void FixedUpdate()
    {
        inputReader.OnUpdate();
    }
    #endregion

    #region Custom Functions
    public void OnAttackTriggerChange(bool entered, GameObject who)
    {
        if (entered)
        {
            targetManagerSO.AddTarget(who.transform);
        }
        else
        {
            targetManagerSO.RemoveTarget(who.transform);
        }

        isInAttackZone = targetManagerSO.HasTarget;
    }

    private void Move(float inputSpeed)
    {
        currentSpeed = inputSpeed * maxSpeed;
        //characterController.SimpleMove(transform.forward * currentSpeed * 100f * Time.deltaTime);
        characterController.Move((transform.forward + new Vector3(0f, currentGravity, 0f)) * currentSpeed * Time.deltaTime);
    }

    void UpdateGravity()
    {
        if (IsGrounded)
        {
            float groundedGravity = -0.1f;
            currentGravity = groundedGravity;
        } else
        {
            currentGravity -= gravity;
        }
    }

    void Rotate(Vector2 inputDirection)
    {
        transform.LookAt(transform.position + new Vector3(inputDirection.x, 0, inputDirection.y));
        transform.rotation *= Quaternion.Euler(0, -45, 0);
    }
    #endregion
}
