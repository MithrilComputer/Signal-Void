using UnityEngine;

public class MouseLookService : MonoBehaviour
{
    public Transform playerBody;
    public float lookSens = 2f;

    private float xRotation = 0;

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

        xRotation += -yAxis;

        if (xRotation >= 89.5f)
        {
            xRotation = 89.5f;
        }
        
        if (xRotation <= -89.5f)
        {
            xRotation = -89.5f;
        }

        transform.rotation = Quaternion.Euler(xRotation, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);

        playerBody.Rotate(Vector3.up * xAxis);

        if (Input.GetKeyDown(KeyCode.G))
        {
            if(Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
            }
        }
    }
}
