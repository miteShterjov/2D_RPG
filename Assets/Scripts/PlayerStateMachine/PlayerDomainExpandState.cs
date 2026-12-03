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
            originalGravity = Rb.gravityScale;
            finalRiseDistance = GetAvailableRiseDistance();
            
            Player.playerMove.SetVelocity(0, Player.riseSpeed);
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
                     Rb.gravityScale = originalGravity;
                     StateMachine.ChangeState(Player.IdleState);
                 }
                
            }
        }

        public override void Exit()
        {
            base.Exit();
            isDomainCreated = false;
        }

        private void Levitate()
        {
            isLevitating = true;
            Rb.linearVelocity = Vector2.zero;
            Rb.gravityScale = 0;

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
                Player.playerCollision.GroundMask);
            
            return hit.collider != null ? hit.distance - 1 : Player.riseMaxDistance;
        }
    }
}