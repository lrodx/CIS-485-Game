using UnityEngine;
using UnityEngine.InputSystem; // Required namespace for Unity 6 Input APIs

public class PlayerMovement2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f; // Configurable movement speed multiplier
    
    private Rigidbody2D rb;
    private Vector2 moveInput;

    private void Start()
    {
        // Cache the reference to the local physics body component
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        // Apply directional velocity change based on fixed physics cycles
        rb.linearVelocity = moveInput * moveSpeed;
    }

    // This callback function runs automatically whenever a move event is fired
    public void OnMoveInput(InputAction.CallbackContext context)
    {
        // Read the absolute directional vector context data (ranging between -1 and 1)
        moveInput = context.ReadValue<Vector2>();
    }
}