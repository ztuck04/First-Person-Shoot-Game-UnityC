using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    public float speed = 12f;
    public float gravity = -9.81f * 2f; // Increased gravity for a snappier feel
    public float jumpHeight = 3f;

    public Transform groundCheck;
    public float groundDistance = 0.4f; // Radius of the sphere to check for ground
    public LayerMask groundMask; // Layer for ground objects

    Vector3 velocity;

    bool isGrounded;
    bool isMoving;

    private Vector3 lastPosition = new Vector3(0f, 0f, 0f); // To track the last position of the player

    void Start()
    {
        controller = GetComponent<CharacterController>();
        lastPosition = transform.position; // Initialize lastPosition
    }

    void Update()
    {
        // Check if the player is grounded
        //create a sphere at the groundCheck position with groundDistance radius and check if it collides with any objects on the groundMask layer
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        //Debug.Log("Is Grounded: " + isGrounded);
        if (isGrounded && velocity.y < 0) // Reset velocity when grounded
        {
          
            velocity.y = -2f; // Small negative value to keep the player grounded
        }
        // Get input for movement
        float x = Input.GetAxis("Horizontal"); // red axis
        float z = Input.GetAxis("Vertical"); // blue axis
        Vector3 move = transform.right * x + transform.forward * z;
        // Move the player
        controller.Move(move * speed * Time.deltaTime);
      
      
        // check if the player can jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        // Apply gravity, falling down 
        velocity.y += gravity * Time.deltaTime;
        //execute the movement
        controller.Move(velocity * Time.deltaTime);

        if (lastPosition != gameObject.transform.position)
        {
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }
        lastPosition = gameObject.transform.position; // Update lastPosition, position player stopped moving
    }
}
