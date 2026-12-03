using EntityControl;
using UnityEngine;

namespace EnemyControl
{
    public class EnemyCombatController : EntityCombatController
    {
        private EnemyController enemyController;
        private EnemyMoveController enemyMove;
        private EnemyCollisionController enemyCollision;
        private float originalMoveSpeed;
        private float originalBattleSpeed;
        private float originalAnimSpeed;
        private bool hasActiveSlowDown;

        protected override void Awake()
        {
            base.Awake();
            enemyController = GetComponent<EnemyController>();
            enemyMove = GetComponent<EnemyMoveController>();
            enemyCollision = GetComponent<EnemyCollisionController>();
        }

        public override void PreformAttack()
        {
            if (!enemyController.IsAttackStateActive) return;
            base.PreformAttack();
        }

        protected override void OnSlowDownEffectsChanged(float speedMultiplier)
        {
            if (!hasActiveSlowDown && !Mathf.Approximately(speedMultiplier, 1f))
            {
                originalMoveSpeed = enemyMove.moveSpeed;
                originalBattleSpeed = enemyController.battleMoveSpeed;
                originalAnimSpeed = enemyMove.moveAnimSpeedMultiplier;
                hasActiveSlowDown = true;
            }

            if (!hasActiveSlowDown) return;

            enemyMove.moveSpeed = originalMoveSpeed * speedMultiplier;
            enemyController.battleMoveSpeed = originalBattleSpeed * speedMultiplier;
            enemyMove.moveAnimSpeedMultiplier = originalAnimSpeed * speedMultiplier;

            if (Mathf.Approximately(speedMultiplier, 1f))
                hasActiveSlowDown = false;
        }
    }
}