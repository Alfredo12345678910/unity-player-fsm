public class RunningState : IState
{
    private PlayerMovement player;

    public RunningState(PlayerMovement player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.SetAnimation("isRunning", true);
    }

    public void Tick()
    {
        player.MoveCharacter();

        if(player.WantsJump())
        {
            player.machine.ChangeState(player.jump);
            return;
        }

        if(player.IsFalling())
        {
            player.machine.ChangeState(player.falling);
            return;
        }

        if(!player.IsMoving())
        {
            player.machine.ChangeState(player.idle);
            return;
        }

        if(!player.IsSprinting())
        {
            player.machine.ChangeState(player.walking);
        }
    }

    public void Exit()
    {
        player.SetAnimation("isRunning", false);
    }
}
