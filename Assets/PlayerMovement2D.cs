using System;
using UnityEngine;
using UnityEngine.InputSystem; // Required namespace for Unity 6 Input APIs

public class PlayerMovement2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f; // Configurable movement speed multiplier
    
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;
    private PlayerInput playerInput;
    private InputAction clickAction;
    private InputAction sprintAction;
    private bool clicked;
    private bool sprinting;
    private FishingControls fishingControls;

    private void Start()
    {
        // Cache the reference to the local physics body component
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerInput = GetComponent<PlayerInput>();
        clickAction = playerInput.actions["Click"];
        sprintAction = playerInput.actions["Sprint"];
        fishingControls = GetComponent<FishingControls>();
    }

    private void FixedUpdate()
    {
        // Apply directional velocity change based on fixed physics cycles
        clicked = clickAction.IsPressed();
        if (clicked || fishingControls.IsFishing)
        {
            rb.linearVelocity = new Vector2(0, 0);
            AnimController();
            Debug.Log("Clicked");
        }
        else
        {
            rb.linearVelocity = moveInput * moveSpeed;
            AnimController();
        }
        sprinting = sprintAction.IsPressed();
        if (sprinting)
        {
            moveSpeed = 10f;
            int test1 = UnityEngine.Random.Range(0, 2);
            if (test1 == 0)
            {
                Debug.Log(Fishing_Pools.GetRandomFish("s"));
                Debug.Log("saltwater");
            } else if (test1 == 1)
            {
                Debug.Log(Fishing_Pools.GetRandomFish("f"));
                Debug.Log("freshwater");
            } else
            {
                Debug.Log("nothing");
            }
        }
        else
        {
            moveSpeed = 5f;
        }
    }

    // This callback function runs automatically whenever a move event is fired
    public void OnMoveInput(InputAction.CallbackContext context)
    {
        // Read the absolute directional vector context data (ranging between -1 and 1)
        moveInput = context.ReadValue<Vector2>();
    }

    public void AnimController()
    {
        animator.SetFloat("Horizontal", (1/rb.linearVelocity.x));
        animator.SetFloat("Vertical", (1/rb.linearVelocity.y));
        if (rb.linearVelocity.x != 0 || (rb.linearVelocity.x != 0 & rb.linearVelocity.y != 0))
        {
            animator.SetBool("Moving_H", true);
            animator.SetBool("Moving_V", false);
            if (rb.linearVelocity.x > 0)
            {
                animator.SetFloat("Last_Dir", 4);
            }
            else if (rb.linearVelocity.x < 0) 
            {
                animator.SetFloat("Last_Dir", 3);
            }
        }
        else if (rb.linearVelocity.y != 0)
        {
            animator.SetBool("Moving_V", true);
            animator.SetBool("Moving_H", false);
            if (rb.linearVelocity.y > 0)
            {
                animator.SetFloat("Last_Dir", 2);
            }
            else if (rb.linearVelocity.y < 0)
            {
                animator.SetFloat("Last_Dir", 1);
            }
        }
        else
        {
            animator.SetBool("Moving_H", false);
            animator.SetBool("Moving_V", false);
        }
    }
}