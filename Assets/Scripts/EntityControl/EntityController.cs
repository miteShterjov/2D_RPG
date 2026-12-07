using EntityStateMachine;
using EntityStats;
using UnityEngine;

namespace EntityControl
{
    public class EntityController : MonoBehaviour
    {
        public Animator Animator { get; private set; }
        public Rigidbody2D Rb => entityMove.rb;
         
        [HideInInspector] public EntityMoveController entityMove;
        [HideInInspector] public EntityCollisionController entityCollision;
        [HideInInspector] public GeneralStats generalStats;
        
        protected StateMachine stateMachine;

        protected virtual void Awake()
        {
            Animator = GetComponentInChildren<Animator>();
            
            entityMove = GetComponent<EntityMoveController>();
            entityCollision = GetComponent<EntityCollisionController>();
            generalStats = GetComponent<GeneralStats>();
        }
        
        protected virtual void Update()
        {
        }
        
        public void CallAnimTrigger() => stateMachine?.CurrentState?.CallAnimTrigger();

        public virtual void EntityDeath()
        {
        }
    }
}