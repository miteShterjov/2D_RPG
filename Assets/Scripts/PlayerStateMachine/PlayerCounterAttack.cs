using EntityStateMachine;
using PlayerControl;
using UnityEngine;

namespace PlayerStateMachine
{
    public class PlayerCounterAttack : PlayerState
    {
        private static readonly int CounterAttackPerformed = Animator.StringToHash("counterAttackPerformed");
        private PlayerCombatController playerCombat;
        private bool counterEnemy;

        public PlayerCounterAttack(
            PlayerController player,
            StateMachine stateMachine,
            string animBoolName) : base(player, stateMachine, animBoolName)
        {
            playerCombat = player.GetComponent<PlayerCombatController>();
        }

        public override void Enter()
        {
            base.Enter();
            counterEnemy = playerCombat.CounterAttackPerformed();

            if (counterEnemy) playerCombat.PreformAttack();

            anim.SetBool(CounterAttackPerformed, counterEnemy);
            stateTimer = playerCombat.GetCounterRecoveryDuration();
        }
        
        public override void Update()
        {
            base.Update();
            
            Player.playerMove.SetVelocity(0, rb.linearVelocity.y);
           
            if (triggerCalled) stateMachine.ChangeState(Player.idleState);
            
            if (stateTimer < 0 && !counterEnemy) stateMachine.ChangeState(Player.idleState);
        }
    }
}