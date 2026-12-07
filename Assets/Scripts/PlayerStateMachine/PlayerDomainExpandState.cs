using PlayerControl;
using Unity.VisualScripting;
using UnityEngine;
using StateMachine = EntityStateMachine.StateMachine;
using Update = UnityEngine.PlayerLoop.Update;

namespace PlayerStateMachine
{
    public class PlayerDomainExpandState : PlayerState
    {
        private Vector2 originalPosition;
        private float originalGravity;
        private float finalRiseDistance;

        private bool isLevitating;
        private bool isDomainCreated;
        
        public PlayerDomainExpandState(
            PlayerController player, 
            StateMachine stateMachine, 
            string animBoolName) : base(player, stateMachine, animBoolName)
        { }

        public override void Enter()
        {
            base.Enter();
            
            originalPosition = Player.transform.position;
            originalGravity = rb.gravityScale;
            finalRiseDistance = GetAvailableRiseDistance();
            
            Player.playerMove.SetVelocity(0, Player.riseSpeed);
            
            Player.playerHealth.SetCanTakeDamage(false);
        }

        public override void Update()
        {
            base.Update();

            if (Vector2.Distance(originalPosition, Player.transform.position) >= finalRiseDistance && !isLevitating)
            {
                Levitate();
            }

            if (isLevitating)
            {
                 skillsManager.DomainExpansion.DoSpellCasting();
                 
                 if (stateTimer < 0)
                 {
                     isLevitating = false;
                     rb.gravityScale = originalGravity;
                     stateMachine.ChangeState(Player.idleState);
                 }
                
            }
        }

        public override void Exit()
        {
            base.Exit();
            isDomainCreated = false;
            Player.playerHealth.SetCanTakeDamage(true);
        }

        private void Levitate()
        {
            isLevitating = true;
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0;

            stateTimer = skillsManager.DomainExpansion.GetDomainDuration();
            
            if (!isDomainCreated)
            {
                isDomainCreated = true;
                skillsManager.DomainExpansion.CreateDomain();
            }
        }

        private float GetAvailableRiseDistance()
        {
            RaycastHit2D hit = Physics2D.Raycast(
                Player.transform.position, 
                Vector2.up, 
                Player.riseMaxDistance,
                Player.playerCollision.groundMask);
            
            return hit.collider != null ? hit.distance - 1 : Player.riseMaxDistance;
        }
    }
}