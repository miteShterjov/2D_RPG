using EntityStats;
using UnityEngine;

namespace EntityStateMachine
{
    public abstract class EntityState
    {
        protected readonly StateMachine stateMachine;
        protected readonly string animBoolName;

        protected Animator anim;
        protected Rigidbody2D rb;
        protected GeneralStats generalStats;

        protected float stateTimer;
        protected bool triggerCalled;
        
        private static readonly int AttackSpeedMultiplier = Animator.StringToHash("attackSpeedMultiplier");

        protected EntityState(StateMachine stateMachine, string animBoolName)
        {
            this.stateMachine = stateMachine;
            this.animBoolName = animBoolName;
        }
        
        // first point when entering the state
        public virtual void Enter()
        {
            anim.SetBool(animBoolName, true);
            triggerCalled = false;
        }
    
        // this is where the logic of the state is implemented
        public virtual void Update()
        {
            stateTimer -= Time.deltaTime;
            UpdateAnimationParams();
        }
    
        // called when we leave the state
        public virtual void Exit()
        {
            anim.SetBool(animBoolName, false);
        }
        
        public void CallAnimTrigger() => triggerCalled = true;

        protected virtual void UpdateAnimationParams() {}

        protected void SyncAttackSpeed()
        {
            float attackSpeed = generalStats.offenseStats.attackSpeed.GetValue();
            anim.SetFloat(AttackSpeedMultiplier, attackSpeed);
        }
    }
}