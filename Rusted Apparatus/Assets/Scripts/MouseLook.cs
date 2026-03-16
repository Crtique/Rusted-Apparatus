using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [SerializeField] float mouseSensX = 500f;
    [SerializeField] float mouseSensY = 500f;

    [SerializeField] Transform cam;
    [SerializeField] Transform orientation;

    private float xRotation;
    private float yRotation;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Lock mouse cursor to the screen
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        // Mouse Inputs
        float mouseX = Input.GetAxis("Mouse X") * mouseSensX * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensY * Time.deltaTime;

        // Camera Rotations
        yRotation += mouseX;
        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // rotate the camera on both axis
        cam.transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.transform.rotation = Quaternion.Euler(0, yRotation, 0);
    }
}
