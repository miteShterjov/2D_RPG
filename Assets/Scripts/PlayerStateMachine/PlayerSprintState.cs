using EntityStateMachine;
using PlayerControl;
using UnityEngine;

namespace PlayerStateMachine
{
    public class PlayerSprintState : PlayerState
    {
        public PlayerSprintState(
            PlayerController player, 
            StateMachine stateMachine, 
            string animBoolName) : base(
            player, stateMachine, animBoolName)
        { }

        private float originalGravityScale;

        public override void Enter()
        {
            base.Enter();
            skillsManager.Sprint.OnStartEffect();
            Player.playerVFX.DoImageEchoEffect(Player.playerMove.sprintDuration);
            
            stateTimer = Player.playerMove.sprintDuration;
            
            originalGravityScale = Player.playerMove.rb.gravityScale;
            Player.playerMove.rb.gravityScale = 0;
            
            Player.playerHealth.SetCanTakeDamage(false);
        }
        
        public override void Update()
        {
            base.Update();
            CancelSprintWhenNeeded();
            
            Player.playerMove.SetVelocity(
                Player.playerMove.sprintSpeed * Player.playerMove.FacingDir,
                0);

            if (stateTimer <= 0)
            {
                if (Player.playerCollision.IsGrounded) stateMachine.ChangeState(Player.idleState);
                else stateMachine.ChangeState(Player.fallState);
            }
            
        }
        
        public override void Exit()
        {
            base.Exit();
            skillsManager.Sprint.OnEndEffect();
            Player.playerMove.SetVelocity(Vector2.zero);
            Player.playerMove.rb.gravityScale = originalGravityScale;
            Player.playerHealth.SetCanTakeDamage(true);
        }
        
        private void CancelSprintWhenNeeded()
        {
            if (Player.playerCollision.IsWallDetected)
            {
                if (Player.playerCollision.IsGrounded) stateMachine.ChangeState(Player.idleState);
                else stateMachine.ChangeState(Player.wallSlideState);
            }
        }
    }
}
