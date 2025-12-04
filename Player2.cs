
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody rb;
    private PlayerInput xInput;
    public InputActionAsset InputActions;
    private InputAction MoveAction;
    private InputAction jumpAction;
    private Animator anim;
    public float Walkspeed = 2;
    private bool facingRight = true;

    void Awake()
    {
        MoveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();
        xInput = GetComponent<PlayerInput>();
        MoveAction.Enable();
    }


    // Update is called once per frame
    void Update()
    {
        Vector2 input = MoveAction.ReadValue<Vector2>();
        float horizontal = input.x;
        Vector3 velocity = new Vector3(0f, 0f, horizontal) * Walkspeed;
        rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);
        if (jumpAction.WasPressedThisFrame())
        {
            jump();
        }
        bool isMoving = horizontal != 0f;
        anim.SetBool("IsRunning", isMoving);

        if (horizontal > 0 && facingRight == false) { transform.Rotate(0, 180, 0); facingRight = !facingRight; }
        else if (horizontal < 0 && facingRight == true) { transform.Rotate(0, 180, 0); facingRight = !facingRight; }
    }

    private void jump()
    {
        rb.AddForceAtPosition(new Vector3(0, 5f, 0), Vector3.up, ForceMode.Impulse);

    }
}
