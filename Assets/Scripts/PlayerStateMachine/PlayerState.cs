using EntityStateMachine;
using PlayerControl;
using UnityEngine;

namespace PlayerStateMachine
{
    public abstract class PlayerState : EntityState
    {
        protected readonly PlayerController Player;
        protected readonly PlayerSkillsManager skillsManager;
        
        private static readonly int YVelocity = Animator.StringToHash("yVelocity");

        protected PlayerState(
            PlayerController player, 
            StateMachine stateMachine, 
            string animBoolName
        ) : base(stateMachine, animBoolName)
        {
            this.Player = player;
        
            Anim = player.Animator;
            Rb = player.playerMove.rb;
            generalStats = player.generalStats;
            skillsManager = Player.skillsManager;
        }

        public override void Update()
        {
            base.Update();
         
            if (Player.playerMove.InputActions.Player.Sprint.WasPressedThisFrame()
                && CanSprint()
                && skillsManager.Sprint.TryConsumeSprintCharge())
            {
                StateMachine.ChangeState(Player.SprintState);
            }
            
            if (Player.playerMove.InputActions.Player.UltimateCast.WasPressedThisFrame() 
                && skillsManager.DomainExpansion.CanUseSkill())
            {
                if (skillsManager.DomainExpansion.InstantDomain()) skillsManager.DomainExpansion.CreateDomain();
                else StateMachine.ChangeState(Player.DomainExpandState);
                
                skillsManager.DomainExpansion.SetSkillOnCooldown();
            }
        }

        protected override void UpdateAnimationParams()
        {
            base.UpdateAnimationParams();
            Anim.SetFloat(YVelocity, Rb.linearVelocity.y);
        }

        private bool CanSprint()
        {
            if (!skillsManager.Sprint.CanUseSprint()) return false;
            if (Player.playerCollision.IsWallDetected) return false;
            if (StateMachine.CurrentState == Player.SprintState) return false;
            return true;
        }
    }
}
