using EnemyControl;
using EntityStateMachine;
using UnityEngine;

namespace EnemyStateMachine
{
    public class EnemyDeathState : EnemyState
    {
        public EnemyDeathState(
            EnemyController enemy, 
            StateMachine stateMachine, 
            string animBoolName) : base(enemy, stateMachine, animBoolName)
        {}

        private const float DeathBounceForce = 18;

        public override void Enter()
        {
            anim.enabled = false;
            rb.gravityScale = 12;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, DeathBounceForce);
            
            Enemy.GetComponent<Collider2D>().enabled = false;
            
            stateMachine.LockOffStateMachine();
        }
    }
}