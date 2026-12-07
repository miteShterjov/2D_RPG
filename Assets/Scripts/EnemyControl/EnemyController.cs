using EnemyStateMachine;
using EntityControl;
using EntityStateMachine;
using PlayerControl;
using UnityEngine;

namespace EnemyControl
{
    public class EnemyController : EntityController
    {
        [Header("Battle Config")] [SerializeField]
        public float battleMoveSpeed = 3f;
        [SerializeField] public float attackDistance = 2f;
        [SerializeField] public float battleTimeDuration = 5f;
        [SerializeField] public float minRetreatDistance = 2f;
        [SerializeField] public Vector2 retreatVelocity;
        [Header("Stunned Config")] 
        [SerializeField] public float stunnedDuration = 1f;
        [SerializeField] public Vector2 stunnedVelocity = new Vector2(3f, 3f);
        public bool cabBeStunned;

        public EnemyIdleState idleState;
        public EnemyMoveState moveState;
        public EnemyAttackState attackState;
        public EnemyBattleState battleState;
        protected EnemyDeathState deathState;
        protected EnemyStunnedState stunnedState;

        public bool IsAttackStateActive => stateMachine != null && stateMachine.CurrentState == attackState;
        
        [HideInInspector] public EnemyMoveController enemyMove;
        [HideInInspector] public EnemyCollisionController enemyCollision;
        [HideInInspector] public EnemyCombatController enemyCombat;
        [HideInInspector] public EnemyHealthController enemyHealth;
        
        public Transform Player { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            stateMachine = new StateMachine();
            InitEnemyControllers();
        }

        protected override void Update()
        {
            base.Update();
            stateMachine.UpdateActiveState();
        }

        private void OnEnable() => PlayerController.OnPlayerDeath += HandlePlayerDeath;
        private void OnDisable() => PlayerController.OnPlayerDeath -= HandlePlayerDeath;
        
        public void EnableCounterWindow(bool enable) => cabBeStunned = enable;

        public override void EntityDeath()
        {
            base.EntityDeath();
            stateMachine.ChangeState(deathState);
        }

        public void TryEnterBattleState(Transform player)
        {
            if (stateMachine.CurrentState == battleState) return;
            if (stateMachine.CurrentState == attackState) return;
            
            this.Player = player;
            stateMachine.ChangeState(battleState);
        }

        private void InitEnemyControllers()
        {
            enemyMove = GetComponent<EnemyMoveController>();
            enemyCollision = GetComponent<EnemyCollisionController>();
            enemyCombat = GetComponent<EnemyCombatController>();
            enemyHealth = GetComponent<EnemyHealthController>();
        }

        private void HandlePlayerDeath()
        {
            Player = null;
            if (stateMachine.CurrentState == deathState || stateMachine.CurrentState == idleState) return;
            stateMachine.ChangeState(idleState);
        }
    }
}