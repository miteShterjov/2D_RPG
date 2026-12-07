using EntityStateMachine;
using PlayerControl;

namespace PlayerStateMachine
{
    public class PlayerGroundedState : PlayerState
    {
        protected PlayerGroundedState(
            PlayerController player, 
            StateMachine stateMachine, 
            string animBoolName) : base(player, stateMachine, animBoolName)
        {
        }

        public override void Update()
        {
            base.Update();
            
            if (rb.linearVelocity.y < 0 && !Player.playerCollision.IsGrounded)
            {
                stateMachine.ChangeState(Player.fallState);
                return;
            }
            
            if (Player.playerMove.InputActions.Player.Jump.WasPressedThisFrame()) 
            {
                stateMachine.ChangeState(Player.jumpState);
                return;
            }
            
            if (Player.playerMove.InputActions.Player.Attack.WasPressedThisFrame())
            {
                stateMachine.ChangeState(Player.basicAttackState);
                return;
            }
            
            if (Player.playerMove.InputActions.Player.CounterAttack.WasPressedThisFrame())
            {
                stateMachine.ChangeState(Player.counterAttack);
            }

            if (Player.playerMove.InputActions.Player.RangeAttack.WasPressedThisFrame() 
                && skillsManager.SwordThrow.CanUseSkill())
            {
                stateMachine.ChangeState(Player.swordThrowState);
            }
        }
    }
}