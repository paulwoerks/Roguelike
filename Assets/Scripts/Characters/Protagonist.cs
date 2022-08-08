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

    [SerializeField] float coyoteTimeMax = 0.2f;
    float coyoteTime;

    public bool isGrounded;

    public bool IsGrounded => coyoteTime < coyoteTimeMax;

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
        isGrounded = IsGrounded;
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
        Vector3 movement = transform.forward * currentSpeed;
        Vector3 _gravity = Vector3.down * gravity;
        characterController.Move((movement + _gravity) * Time.deltaTime);
    }

    void UpdateGravity()
    {
        CoyoteControl();

        if (IsGrounded)
            currentGravity = -1f;
        else
            currentGravity -= gravity * Time.deltaTime;
    }

    void CoyoteControl()
    {
        if (characterController.isGrounded)
            coyoteTime = 0f;
        else
            coyoteTime += Time.deltaTime;
    }

    void Rotate(Vector2 inputDirection)
    {
        transform.LookAt(transform.position + new Vector3(inputDirection.x, 0, inputDirection.y));
        transform.rotation *= Quaternion.Euler(0, -45, 0);
    }
    #endregion
}
