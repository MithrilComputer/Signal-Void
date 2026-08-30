using UnityEngine;

public class MouseLookService : MonoBehaviour
{
    public Transform playerBody;
    public float lookSens = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        float xAxis = Input.GetAxisRaw("Mouse X") * lookSens;
        float yAxis = Input.GetAxisRaw("Mouse Y") * lookSens;

        // Rotate the player body around the Y axis (turn left/right)
        transform.Rotate(Vector3.right * -yAxis);
        playerBody.Rotate(Vector3.up * xAxis);

        if (Input.GetKeyDown(KeyCode.G))
        {
            Cursor.lockState = CursorLockMode.None;
        }
    }
}
