using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference sprintAction;

    public Vector2 Move{get; private set;}
    public Vector2 Look{get; private set;}
    public bool IsSprinting{get; private set;}

    private bool jumpPressed;

    void OnEnable()
    {
        moveAction.action.started  += OnMove;
        moveAction.action.performed += OnMove;
        moveAction.action.canceled += OnMove;

        lookAction.action.started += OnLook;
        lookAction.action.performed += OnLook;
        lookAction.action.canceled += OnLook;

        jumpAction.action.performed += OnJump;

        sprintAction.action.performed += OnSprint;
        sprintAction.action.canceled += OnSprint;

        moveAction.action.Enable();
        lookAction.action.Enable();
        jumpAction.action.Enable();
        sprintAction.action.Enable();
    }

    void OnDisable()
    {
        moveAction.action.started -= OnMove;
        moveAction.action.performed -= OnMove;
        moveAction.action.canceled -= OnMove;

        lookAction.action.started -= OnLook;
        lookAction.action.performed -= OnLook;
        lookAction.action.canceled -= OnLook;

        jumpAction.action.performed -= OnJump;

        sprintAction.action.performed -= OnSprint;
        sprintAction.action.canceled -= OnSprint;

        moveAction.action.Disable();
        lookAction.action.Disable();
        jumpAction.action.Disable();
        sprintAction.action.Disable();

        Move = Vector2.zero;
        Look = Vector2.zero;
        IsSprinting = false;
        jumpPressed = false;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        Move = ctx.ReadValue<Vector2>();
        Debug.Log($"Move: {ctx.phase} - {Move}");
        
    }
    private void OnLook(InputAction.CallbackContext ctx)
    {
        Look = ctx.ReadValue<Vector2>();
        Debug.Log($"Look: {ctx.phase} - {Look}"); 
    }

    private void OnJump(InputAction.CallbackContext ctx)
    {
        jumpPressed = true;
    }

    private void OnSprint(InputAction.CallbackContext ctx)
    {
        IsSprinting = ctx.ReadValueAsButton();
    }

    public bool UseJump()
    {
        bool pressed = jumpPressed;
        jumpPressed = false;
        return pressed;
    }


}