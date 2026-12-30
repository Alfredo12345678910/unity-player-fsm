using UnityEngine;

public class IdlePlayerStay : IState
{
    private PlayerMovement player;
    private float waitDuration;
    private float timer;
    private int idleIndex;
    private int idleAmount = 4;

    public IdlePlayerStay(PlayerMovement player, float waitDuration)
    {
        this.player = player;
        this.waitDuration = waitDuration;
    }

    public void Enter()
    {
        timer = 0f;
        idleIndex = 0;
        player.SetIdleIndex(idleIndex);
        player.SetAnimation("isIdle", true);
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

        if(player.IsMoving())
        {
            player.machine.ChangeState(player.walking);
            return;
        }

        ChangeRandomIdle();
    }

    public void Exit()
    {
        player.SetAnimation("isIdle", false);
    }

    private void ChangeRandomIdle()
    {
        timer += Time.deltaTime;
        if(timer < waitDuration) return;

        int newIndex = Random.Range(0, idleAmount);
        while(newIndex == idleIndex)
        {
            newIndex = Random.Range(0, idleAmount);
        }

        idleIndex = newIndex;
        player.SetIdleIndex(idleIndex);
        timer = 0f;
    }
}
