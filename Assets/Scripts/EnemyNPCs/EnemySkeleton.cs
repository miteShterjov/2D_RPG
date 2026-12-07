using EnemyControl;
using EnemyStateMachine;
using Interface;

namespace EnemyNPCs
{
    public class EnemySkeleton : EnemyController, ICounterable
    {
        
        public bool CanBeCountered => cabBeStunned;

        private const string IdleAnimConst = "idle";
        private const string MoveAnimConst = "move";
        private const string AttackAnimConst = "attack";
        private const string BattleAnimConst = "battle";
        private const string StunnedAnimConst = "stun";

        protected override void Awake()
        {
            base.Awake();
            InitEnemyStates();
        }

        protected void Start() => stateMachine.ChangeState(idleState);
        
        private void InitEnemyStates()
        {
            idleState = new EnemyIdleState(this, stateMachine, IdleAnimConst);
            moveState = new EnemyMoveState(this, stateMachine, MoveAnimConst);
            attackState = new EnemyAttackState(this, stateMachine, AttackAnimConst);
            battleState = new EnemyBattleState(this, stateMachine, BattleAnimConst);
            deathState = new EnemyDeathState(this, stateMachine, IdleAnimConst);
            stunnedState = new EnemyStunnedState(this, stateMachine, StunnedAnimConst);
        }

        public void HandleCounterAttack()
        {
            if (!CanBeCountered || stateMachine.CurrentState != attackState) return;
            
            EnableCounterWindow(false);
            stateMachine.ChangeState(stunnedState);
        } 
    }
}
