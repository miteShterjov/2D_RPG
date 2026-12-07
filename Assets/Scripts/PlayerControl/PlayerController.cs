using System;
using System.Collections;
using EntityControl;
using EntityStateMachine;
using PlayerStateMachine;
using UnityEngine;

namespace PlayerControl
{
    public class PlayerController : EntityController
    {
        public static event Action OnPlayerDeath;
        
        [Header("Attack Details")] 
        public Vector2[] attackVelocity;
        public Vector2 jumpAttackVelocity;
        public float attackVelocityDuration = 0.1f;
        public float comboAttackResetTime = 1f;
        private Coroutine queuedAttackCo;
        [Header("Ultimate ability details")] 
        public float riseSpeed = 25f;
        public float riseMaxDistance = 3;
        
        #region Player Controllers

        public PlayerMoveController playerMove;
        public PlayerCollisionController playerCollision;
        public PlayerCombatController playerCombat;
        public EntityHealthController playerHealth;
        
        public EntityStatusHandler statusHandler;
        public PlayerSkillsManager skillsManager;
        public PlayerVFX playerVFX;
        
        #endregion

        #region  PlayerStates
        
        public PlayerIdleState idleState;
        public PlayerMoveState moveState;
        public PlayerJumpState jumpState;
        public PlayerFallState fallState;
        public PlayerWallSlide wallSlideState;
        public PlayerWallJump wallJump;
        public PlayerSprintState sprintState;
        public PlayerBasicAttackState basicAttackState;
        public PLayerJumpAttackState jumpAttackState;
        public PlayerCounterAttack counterAttack;
        public PlayerSwordThrowState swordThrowState;
        public PlayerDomainExpandState domainExpandState;
        private PlayerDeathState deathState;

        #endregion

        #region AnimStringParams

        private const string IdleAnimConst = "idle";
        private const string MoveAnimConst = "move";
        private const string JumpFallAnimConst = "jumpFall";
        private const string WallSlideAnimConst = "wallSlide";
        private const string SprintAnimConst = "sprint";
        private const string BasicAttackAnimConst = "basicAttack";
        private const string JumpAttackAnimConst = "jumpAttack";
        private const string DeathAnimConst = "death";
        private const string CounterAttackAnimConst = "counterAttack";
        private const string SwordThrowAnimConst = "swordThrow";
        private const string DomainExpandAnimConst = "jumpFall";
        
        #endregion
        
        protected override void Awake()
        {
            base.Awake();
            statusHandler = GetComponent<EntityStatusHandler>();
            skillsManager = GetComponent<PlayerSkillsManager>();
            playerVFX = GetComponent<PlayerVFX>();

            stateMachine = new StateMachine();

            InitPlayerStates();
            InitPlayerControllers();
        }

        protected void Start()
        {
            stateMachine.Initialize(idleState);
        }

        protected void OnDisable()
        {
            if (queuedAttackCo == null) return;
            StopCoroutine(queuedAttackCo);
            queuedAttackCo = null;
        }

        protected override void Update()
        {
            base.Update();
            stateMachine.UpdateActiveState();
        }
        
        public override void EntityDeath()
        {
            base.EntityDeath();
            OnPlayerDeath?.Invoke();
            stateMachine.ChangeState(deathState);
        }

        public void EnterAttackStateWithDelay()
        {
            if (queuedAttackCo != null) StopCoroutine(queuedAttackCo);
            queuedAttackCo = StartCoroutine(EnterAttackStateWithDelayCo());
        }

        private IEnumerator EnterAttackStateWithDelayCo()
        {
            yield return new WaitForEndOfFrame();
            queuedAttackCo = null;
            stateMachine.ChangeState(basicAttackState);
        }
        
        private void InitPlayerControllers()
        {
            playerMove = GetComponent<PlayerMoveController>();
            playerCollision = GetComponent<PlayerCollisionController>();
            playerCombat = GetComponent<PlayerCombatController>();
            playerHealth = GetComponent<EntityHealthController>();
        }
        
        private void InitPlayerStates()
        {
            idleState = new PlayerIdleState(this, stateMachine, IdleAnimConst);
            moveState = new PlayerMoveState(this, stateMachine, MoveAnimConst);
            jumpState = new PlayerJumpState(this, stateMachine, JumpFallAnimConst);
            fallState = new PlayerFallState(this, stateMachine, JumpFallAnimConst);
            wallSlideState = new PlayerWallSlide(this, stateMachine, WallSlideAnimConst);
            wallJump = new PlayerWallJump(this, stateMachine, JumpFallAnimConst);
            sprintState = new PlayerSprintState(this, stateMachine, SprintAnimConst);
            basicAttackState = new PlayerBasicAttackState(this, stateMachine, BasicAttackAnimConst);
            jumpAttackState = new PLayerJumpAttackState(this, stateMachine, JumpAttackAnimConst);
            deathState = new PlayerDeathState(this, stateMachine, DeathAnimConst);
            counterAttack = new PlayerCounterAttack(this, stateMachine, CounterAttackAnimConst);
            swordThrowState = new PlayerSwordThrowState(this, stateMachine, SwordThrowAnimConst);
            domainExpandState = new PlayerDomainExpandState(this, stateMachine, DomainExpandAnimConst);
        }
    }
}