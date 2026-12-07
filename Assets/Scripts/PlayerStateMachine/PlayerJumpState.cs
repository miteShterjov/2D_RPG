using EntityStateMachine;
using PlayerControl;

namespace PlayerStateMachine
{
    public class PlayerJumpState : PlayerAiredState
    {
        public PlayerJumpState(
            PlayerController player,
            StateMachine stateMachine,
            string animBoolName) : base(player, stateMachine, animBoolName)
        {
        }

        public override void Enter()
        {
            base.Enter();
            Player.playerMove.SetVelocity(
                rb.linearVelocity.x, 
                Player.playerMove.JumpForce);
        }

        public override void Update()
        {
            base.Update();
            if (rb.linearVelocity.y < 0 && stateMachine.CurrentState != Player.jumpAttackState) 
                stateMachine.ChangeState(Player.fallState);
        }
    }
}