using EnemyControl;
using EntityStateMachine;
using UnityEngine;

namespace EnemyStateMachine
{
    public class EnemyMoveState : EnemyGroundedState
    {
        public EnemyMoveState(
            EnemyController enemy, 
            StateMachine stateMachine, 
            string animBoolName) : base(enemy, stateMachine, animBoolName)
        { }

        public override void Enter()
        {
            base.Enter();
            if (!Enemy.enemyCollision.IsGrounded || Enemy.enemyCollision.IsWallDetected) Enemy.enemyMove.FlipEntitySprite();
        }

        public override void Update()
        {
            base.Update();
            if (stateMachine.CurrentState == Enemy.battleState) return;
            
            Enemy.entityMove.SetVelocity(
                Enemy.enemyMove.moveSpeed * Enemy.enemyMove.FacingDir,
                Enemy.Rb.linearVelocity.y
            );

            if (!Enemy.entityCollision.IsGrounded || Enemy.enemyCollision.IsWallDetected)
            {
                Enemy.enemyMove.SetVelocity(Vector3.zero.x, rb.linearVelocity.y);
                stateMachine.ChangeState(Enemy.idleState);
            }
        }
    }
}