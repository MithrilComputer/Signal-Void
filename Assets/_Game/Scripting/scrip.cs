using UnityEngine;

public class scrip : MonoBehaviour
{
    CharacterController characterController;

    public float speed = 5f;
    public float sprintMultiplier = 1.5f;
    public float mouseSensitivity = 2f;
    public float gravity = -9.81f;

    float verticalVelocity;

    void Start()
    {
        characterController = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        bool sprinting = Input.GetKey(KeyCode.LeftShift);

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
        }

        Vector3 movement =
            transform.right * horizontal +
            transform.forward * vertical;

        // Gravity
        if (characterController.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        movement.y = verticalVelocity;
        
        if (sprinting)
            movement *= sprintMultiplier;

        characterController.Move(movement * speed * Time.deltaTime);

        float mouseX = Input.GetAxis("Mouse X");
        transform.Rotate(Vector3.up * mouseX * mouseSensitivity);
    }
}