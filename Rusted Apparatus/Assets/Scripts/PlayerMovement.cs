using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] Transform orientation;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 15f;
    [SerializeField] float playerHeight = 2f;
    private float airMultiplier = 0.4f;
    private float moveMultiplier = 10f;

    [SerializeField] float groundDrag = 5f;
    [SerializeField] float airDrag = 2f;

    float horizontalInput;
    float verticalInput;

    [Header("Jumping")]
    [SerializeField] float jumpForce = 15;
    [SerializeField] float slamSpeed = 30f;

    [Header("Ground Checks")]
    [SerializeField] Transform groundCheck;
    [SerializeField] LayerMask groundMask;
    private bool isGround;
    private float groundDistance = 0.2f;

    [Header("Keybinds")]
    [SerializeField] KeyCode jumpKey = KeyCode.Space;
    [SerializeField] KeyCode slamKey = KeyCode.LeftControl;

    Vector3 moveDirection;
    Vector3 slopeMoveDirection;

    Rigidbody rb;

    RaycastHit slopeHit;

    private bool OnSlope()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out slopeHit, playerHeight / 2f + 0.5f))
        {
            if (slopeHit.normal != Vector3.up)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        return false;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    // Anything that needs to be ran once every frame inside the Update functions
    private void Update()
    {
        // Check if player is grounded
        isGround = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        MyInput();
        ControlDrag();

        if (Input.GetKeyDown(jumpKey) && isGround)
        {
            Jump();
        }

        if (Input.GetKeyDown(slamKey) && !isGround)
        {
            GroundSlam();
        }

        slopeMoveDirection = Vector3.ProjectOnPlane(moveDirection, slopeHit.normal);
    }

    void GroundSlam()
    {
        if (!isGround)
        {
            rb.AddForce(-transform.up * slamSpeed, ForceMode.Impulse);
        }
    }
    void Jump()
    {
        if (isGround)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(orientation.up * jumpForce, ForceMode.Impulse);
        }
    }

    void ControlDrag()
    {
        if (isGround)
        {
            rb.linearDamping = groundDrag;
        }
        else
        {
            rb.linearDamping = airDrag;
        }
    }

    void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
    }

    // Everything Involving the FixedUpdate function
    private void FixedUpdate()
    {
        PlayerMove();
    }

    void PlayerMove()
    {
        if (isGround && !OnSlope())
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * moveMultiplier, ForceMode.Acceleration);
        }
        else if (isGround && OnSlope())
        {
            rb.AddForce(slopeMoveDirection.normalized * moveSpeed * moveMultiplier, ForceMode.Acceleration);
        }
        else if (!isGround)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * moveMultiplier * airMultiplier, ForceMode.Acceleration);
        }
    }
}