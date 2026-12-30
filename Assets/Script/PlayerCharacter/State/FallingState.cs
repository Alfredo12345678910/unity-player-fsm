public class FallingState : IState
{
    private PlayerMovement player;

    public FallingState(PlayerMovement player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.SetAnimation("isFalling", true);
    }

    public void Tick()
    {
        player.IgnoreJump();
        player.MoveCharacter();

        if(!player.IsGrounded) return;

        if(!player.IsMoving())
        {
            player.machine.ChangeState(player.idle);
        }
        else if(player.IsSprinting())
        {
            player.machine.ChangeState(player.running);
        }
        else
        {
            player.machine.ChangeState(player.walking);
        }
    }

    public void Exit()
    {
        player.SetAnimation("isFalling", false);
    }
}
