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
        
            anim = player.Animator;
            rb = player.playerMove.rb;
            generalStats = player.generalStats;
            skillsManager = Player.skillsManager;
        }

        public override void Update()
        {
            base.Update();
         
            if (Player.playerMove.InputActions.ActionBar.Sprint.WasPressedThisFrame()
                && CanSprint()
                && skillsManager.Sprint.TryConsumeSprintCharge())
            {
                stateMachine.ChangeState(Player.sprintState);
            }
            
            if (Player.playerMove.InputActions.ActionBar.DominionExpanding.WasPressedThisFrame() 
                && skillsManager.DomainExpansion.CanUseSkill())
            {
                if (skillsManager.DomainExpansion.InstantDomain()) skillsManager.DomainExpansion.CreateDomain();
                else stateMachine.ChangeState(Player.domainExpandState);
                
                skillsManager.DomainExpansion.SetSkillOnCooldown();
            }
        }

        protected override void UpdateAnimationParams()
        {
            base.UpdateAnimationParams();
            anim.SetFloat(YVelocity, rb.linearVelocity.y);
        }

        private bool CanSprint()
        {
            if (!skillsManager.Sprint.CanUseSprint()) return false;
            if (Player.playerCollision.IsWallDetected) return false;
            if (stateMachine.CurrentState == Player.sprintState 
                || stateMachine.CurrentState == Player.domainExpandState ) return false;
            return true;
        }
    }
}
