using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;
    [SerializeField] private float speed = 4f;
    [SerializeField] private float runSpeed = 7f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float idleWaitDuration = 4f;

    private CharacterController controller;
    private PlayerInputReader input;
    private float verticalVelocity;

    public StateMachine machine {get; private set;}

    public IdlePlayerStay idle {get; private set;}
    public WalkingState walking {get; private set;}
    public RunningState running {get; private set;}
    public JumpState jump {get; private set;}
    public FallingState falling {get; private set;}

    public bool IsGrounded {get; private set;}
    public float VerticalVelocity { get => verticalVelocity;}

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputReader>();

        machine = new StateMachine();

        idle = new IdlePlayerStay(this, idleWaitDuration);
        walking = new WalkingState(this);
        running = new RunningState(this);
        jump = new JumpState(this);
        falling = new FallingState(this);
    }

    void Start()
    {
        machine.ChangeState(idle);
    }

    void Update()
    {
        machine.Tick();
    }

    private Vector3 GetMoveDirection()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * input.Move.y + right * input.Move.x;
        return Vector3.ClampMagnitude(direction, 1f);
    }

    private void RotateCharacter(Vector3 direction)
    {
        if(direction.sqrMagnitude < 0.001f) return;
        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            target,
            1 - Mathf.Exp(-rotationSpeed * Time.deltaTime)
        );
    }

    private float Sprint()
    {
        if(input.IsSprinting) return runSpeed;
        return speed;
    }

    public void MoveCharacter()
    {
        Vector3 direction = GetMoveDirection();
        RotateCharacter(direction);

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = direction * Sprint();
        velocity.y = verticalVelocity;
        CollisionFlags flags = 
            controller.Move(velocity * Time.deltaTime);

        IsGrounded = (flags & CollisionFlags.Below) != 0;
        if(IsGrounded)
            verticalVelocity = -2f;
    }

    public bool IsMoving()
    {
        return input.Move.sqrMagnitude >= 0.001f;
    }

    public bool IsSprinting()
    {
        return input.IsSprinting;
    }

    public bool WantsJump()
    {
        return input.UseJump() && IsGrounded;
    }

    public void IgnoreJump()
    {
        input.UseJump();
    }

    public void StartJump()
    {
        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    public bool IsFalling()
    {
        return !IsGrounded && verticalVelocity < -3f;
    }

    public void SetAnimation(string parameter, bool value)
    {
        animator.SetBool(parameter, value);
    }

    public void SetIdleIndex(int index)
    {
        animator.SetInteger("idleIndex", index);
    }
}
