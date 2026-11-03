using UnityEngine;

public class PlayerMovementController : MonoBehaviour
{
    private CharacterController characterController;
    
    [Header("Locomotion Settings")]

    [SerializeField]
    private float walkSpeed = 5f;

    [SerializeField]
    private float runSpeed = 10f;

    [SerializeField]
    private float crouchSpeed = 2.5f;

    [SerializeField]
    private float acceleration = 10f;

    [SerializeField]
    private float airAcceleration = 1f;

    [SerializeField]
    private float damping = 10f;

    [SerializeField]

    private float airDamping = 0.05f;

    [Header("Body Settings")]


    public bool IsRunning => isRunning;

    public bool IsMoving { get; private set; } = false;

    public bool IsGrounded => characterController.isGrounded;

    public float CurrentSpeed => new Vector2(currentVelocity.x, currentVelocity.z).magnitude;


    private Vector3 currentVelocity = Vector3.zero;

    private Vector3 inputVector = Vector3.zero;

    private Vector3 gravityVelocity = Vector3.zero;

    bool isRunning = false;

    bool isCrouching = false;


    private void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        UpdateInput();

        ApplyGravity();

        UpdateMovementVector();

        ApplyMovementVector();
    }

    private void UpdateInput()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        inputVector = new Vector3(horizontalInput, 0f, verticalInput);
        inputVector = Vector3.ClampMagnitude(inputVector, 1f);

        IsMoving = inputVector.magnitude > 0.2;

        if (characterController.isGrounded)
        {
            isRunning = Input.GetKey(KeyCode.LeftShift);
            isCrouching = Input.GetKey(KeyCode.LeftControl);
        }
        else
        {
            isRunning = false;
            isCrouching = false;
        }
    }

    private void UpdateMovementVector()
    {
        if(inputVector.magnitude <= 0.08f)
        {
            float trueDamping = characterController.isGrounded ? damping : airDamping;

            currentVelocity = Vector3.MoveTowards(
                currentVelocity,
                Vector3.zero,
                trueDamping * currentVelocity.magnitude * Time.deltaTime
            );

            return;
        }

        float trueAcceleration = characterController.isGrounded ? acceleration : airAcceleration;

        Vector3 moveDirection =
            transform.forward * inputVector.z +
            transform.right * inputVector.x;

        if (isCrouching)
        {
            currentVelocity += trueAcceleration * moveDirection * Time.deltaTime;

            if (currentVelocity.magnitude > crouchSpeed)
            {
                currentVelocity = currentVelocity.normalized * crouchSpeed;
            }

            return;
        }

        if(isRunning)
        {
            currentVelocity += trueAcceleration * moveDirection * Time.deltaTime;

            if (currentVelocity.magnitude > runSpeed)
            {
                currentVelocity = currentVelocity.normalized * runSpeed;
            }

            return;
        }

        currentVelocity += trueAcceleration * moveDirection * Time.deltaTime;
        
        if (currentVelocity.magnitude > walkSpeed)
        {
            currentVelocity = currentVelocity.normalized * walkSpeed;
        }
    }

    private void ApplyGravity()
    {
        if (characterController.isGrounded)
        {
            gravityVelocity.y = -2f;
            return;
        }

        gravityVelocity += Physics.gravity * Time.deltaTime;
    }

    private void ApplyMovementVector()
    {
        characterController.Move((currentVelocity + gravityVelocity) * Time.deltaTime);
    }
}
