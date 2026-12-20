using UnityEngine;
using UnityEngine.InputSystem;

public class Playermovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;
    //private bool playingFootsteps = false;
    public float footstepSpeed = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseController.IsGamePaused)
        {
            if (rb.linearVelocity != Vector2.zero)
            {
                rb.linearVelocity = Vector2.zero;
                StopMovementAnimations();
            }
            // animator.SetBool("isWalking", false);
            // StopFootsteps();
            return;
        }

        rb.linearVelocity = moveInput * moveSpeed;
        animator.SetBool("isWalking", rb.linearVelocity.magnitude > 0);

        // if(rb.velocity.magnitude > 0 && !playingFootsteps)
        // {
        //     StartFootsteps();
        // }
        // else if (rb.velocity.magnitude == 0)
        // {
        //     StopFootsteps();
        // }

    }

    public void StopMovementAnimations()
    {
        animator.SetBool("isWalking", false);
        animator.SetFloat("lastInputX", moveInput.x);
        animator.SetFloat("lastInputY", moveInput.y);
    }

    public void Move(InputAction.CallbackContext context)
    {
        animator.SetBool("isWalking", true);

        if (context.canceled)
        {
            StopMovementAnimations();
        }

        moveInput = context.ReadValue<Vector2>();

        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);
    }

    // void StartFootsteps()
    // {
    //     playingFootsteps = true;
    //     InvokeRepeating(nameof(PlayFootstep), of, footstepSpeed);

    // }

    // void StopFootsteps()
    // {
    //     playingFootsteps = false;
    //     CancelInvoke(nameof(PlayFootstep));
    // }

    // void PlayFootstep()
    // {
    //     SoundEffectManager.Play("Footstep", true);
    // }
}