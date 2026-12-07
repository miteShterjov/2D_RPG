using System;
using System.Collections.Generic;
using EntityControl;
using Interface;
using UnityEngine;

namespace PlayerControl
{
    public class PlayerCombatController : EntityCombatController
    {
        [Space]
        [SerializeField] private float counterRecovery = 0.25f;

        private PlayerMoveController moveController;
        // private PlayerCollisionController collisionController;
        private PlayerController playerController;
        private float originalMoveSpeed;
        private float originalJumpForce;
        private Vector2 originalWallJump;
        private Vector2 originalJumpAttack;
        private Vector2[] originalAttackVelocity;
        private bool hasActiveSlowDown;

        protected override void Awake()
        {
            base.Awake();
            moveController = GetComponent<PlayerMoveController>();
            // collisionController = GetComponent<PlayerCollisionController>();
            playerController = GetComponent<PlayerController>();
        }

        public bool CounterAttackPerformed()
        {
            bool hasPreformedCounter = false;
            GetDetectedColliders();
            HashSet<ICounterable> counteredTargets = new HashSet<ICounterable>();
            
            foreach (Collider2D target in targetColliders)
            {
                ICounterable counterable = target.GetComponentInParent<ICounterable>();
                if (counterable == null || !counteredTargets.Add(counterable)) continue;
                
                if (counterable.CanBeCountered)
                {
                    counterable.HandleCounterAttack();
                    hasPreformedCounter = true;
                }
            }

            return hasPreformedCounter;
        }

        public float GetCounterRecoveryDuration() => counterRecovery;

        protected override void OnSlowDownEffectsChanged(float speedMultiplier)
        {
            if (!hasActiveSlowDown && !Mathf.Approximately(speedMultiplier, 1f))
            {
                originalMoveSpeed = moveController.moveSpeed;
                originalJumpForce = moveController.jumpForce;
                originalWallJump = moveController.wallJumpAngle;
                originalJumpAttack = playerController.jumpAttackVelocity;
                originalAttackVelocity = new Vector2[playerController.attackVelocity.Length];
                Array.Copy(
                    playerController.attackVelocity,
                    originalAttackVelocity,
                    playerController.attackVelocity.Length);
                hasActiveSlowDown = true;
            }

            if (!hasActiveSlowDown) return;

            moveController.moveSpeed = originalMoveSpeed * speedMultiplier;
            moveController.jumpForce = originalJumpForce * speedMultiplier;
            moveController.wallJumpAngle = originalWallJump * speedMultiplier;
            playerController.jumpAttackVelocity = originalJumpAttack * speedMultiplier;
            for (int i = 0; i < playerController.attackVelocity.Length; i++)
            {
                playerController.attackVelocity[i] = originalAttackVelocity[i] * speedMultiplier;
            }

            if (Mathf.Approximately(speedMultiplier, 1f))
                hasActiveSlowDown = false;
        }
    }
}