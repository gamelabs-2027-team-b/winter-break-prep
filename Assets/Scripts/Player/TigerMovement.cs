using UnityEngine;
using UnityEngine.InputSystem;

public class TigerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
    public float groundDrag;
    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    public bool readyToJump;

    [Header("Physics")]
    public float gravity = 2.5f;

    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask whatIsGround;
    bool grounded;
    bool wasGrounded;

    [Header("Audio")]
    public float stepInterval = 0.4f;
    private float stepTimer;

    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    Vector3 moveDirection;

    Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        readyToJump = true;
    }

    private void Update()
    {
        // Check if grounded on prev frame
        wasGrounded = grounded;
        // Ground check raycast
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, whatIsGround);

        // Landing sound if grounded now but wasn't grounded last frame
        if (grounded && !wasGrounded)
        {
            SoundController.PlaySound(SoundType.LANDING);
            // Wait to play step sound again after landing
            stepTimer = stepInterval; 
        }

        MyInput();

        //SpeedControl();

        playFootsteps();

        // Handle drag
        if(grounded)
            rb.linearDamping = groundDrag;
        else
            rb.linearDamping = 0;
            
    }

    private void FixedUpdate()
    {
        MovePlayer();
        ApplyGravity();
    }

    private void MyInput()
    {
        Vector2 moveInput = Vector2.zero;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) moveInput.y += 1f;
            if (Keyboard.current.sKey.isPressed) moveInput.y -= 1f;
            if (Keyboard.current.aKey.isPressed) moveInput.x -= 1f;
            if (Keyboard.current.dKey.isPressed) moveInput.x += 1f;
        }
        horizontalInput = moveInput.x;
        verticalInput = moveInput.y;

        if(Keyboard.current.spaceKey.wasPressedThisFrame && readyToJump && grounded)
        {
            readyToJump = false;

            Jump();
            //Invoke reset jump function with cooldown as delay
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void MovePlayer()
    {
        // Calculate movement direction
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        // Move the player on ground
        if (grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        
        // Move the player in air
        else if(!grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        // Limit velocity if needed
        if(flatVel.magnitude > moveSpeed)
        {
            // Calculate limited velocity & apply instead of current velocity
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }

    private void Jump()
    {
        // Reset y velocity so each jump has the same height
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        //Impulse to apply force once
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);

        SoundController.PlaySound(SoundType.JUMP);
    }

    private void ResetJump()
    {
        readyToJump = true;
    }

    private void ApplyGravity()
    {

        if (!grounded)
        {
            rb.AddForce(Physics.gravity * (gravity), ForceMode.Acceleration);
        }
    }

    private void playFootsteps()
    {

        if (grounded && rb.linearVelocity.magnitude > 0.5f)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                SoundController.PlaySound(SoundType.FOOTSTEP);
                stepTimer = stepInterval;
            }
        }
    }

} 
