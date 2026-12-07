using EntityStateMachine;
using PlayerControl;

namespace PlayerStateMachine
{
    public class PlayerFallState : PlayerAiredState
    {
        public PlayerFallState(
            PlayerController player,
            StateMachine stateMachine,
            string animBoolName) : base(player, stateMachine, animBoolName)
        {
        }

        public override void Update()
        {
            base.Update();
            if (Player.playerCollision.IsGrounded)
            {
                stateMachine.ChangeState(Player.playerMove.MoveInput.x != 0 ? Player.moveState : Player.idleState);
                return;
            }

            if (Player.playerCollision.IsWallDetected)
                stateMachine.ChangeState(Player.wallSlideState);
        }
    }
}