using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpHeight = 2f;
    public float gravity = -20f;

    private CharacterController controller;
    private Vector3 velocity;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        // PC Keyboard Input
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector2 keyboardInput = new Vector2(x, z);

        // Android Mobile Joystick Input
        Vector2 mobileInput = Vector2.zero;

        if (MobileControls.Instance != null)
        {
            mobileInput = MobileControls.Instance.MoveInput;
        }

        // Combine Keyboard and Mobile Input
        Vector2 input = mobileInput.sqrMagnitude > 0.01f
            ? mobileInput
            : keyboardInput;

        input = Vector2.ClampMagnitude(input, 1f);

        // Movement
        Vector3 move =
            transform.right * input.x +
            transform.forward * input.y;

        // Run
        bool running = Input.GetKey(KeyCode.LeftShift);
        float speed = running ? runSpeed : walkSpeed;

        controller.Move(
            move * speed * Time.deltaTime
        );

        // Gravity
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // PC Jump
        bool keyboardJump = Input.GetButtonDown("Jump");

        // Mobile Jump
        bool mobileJump = false;

        if (MobileControls.Instance != null)
        {
            mobileJump = MobileControls.Instance.ConsumeJump();
        }

        if (controller.isGrounded &&
            (keyboardJump || mobileJump))
        {
            velocity.y = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move(
            velocity * Time.deltaTime
        );
    }
}
