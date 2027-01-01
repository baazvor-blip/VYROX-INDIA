using UnityEngine;
using UnityEngine.EventSystems;

public class MobileControls : MonoBehaviour
{
    public static MobileControls Instance;

    public Vector2 MoveInput { get; private set; }

    public bool JumpPressed { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void SetMovement(Vector2 input)
    {
        MoveInput = Vector2.ClampMagnitude(input, 1f);
    }

    public void PressJump()
    {
        JumpPressed = true;
    }

    public bool ConsumeJump()
    {
        bool pressed = JumpPressed;
        JumpPressed = false;
        return pressed;
    }
}
