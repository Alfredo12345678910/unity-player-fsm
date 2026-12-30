public class JumpState : IState
{
    private PlayerMovement player;

    public JumpState(PlayerMovement player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.StartJump();
        player.SetAnimation("isJumping", true);
    }

    public void Tick()
    {
        player.IgnoreJump();
        player.MoveCharacter();

        if(player.VerticalVelocity <= 0f)
        {
            player.machine.ChangeState(player.falling);
        }
    }

    public void Exit()
    {
        player.SetAnimation("isJumping", false);
    }
}
