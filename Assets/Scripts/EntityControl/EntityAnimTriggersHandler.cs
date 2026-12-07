using UnityEngine;

namespace EntityControl
{
    public class EntityAnimTriggersHandler : MonoBehaviour
    {
        private EntityController entity;
        private EntityCombatController entityCombat;

        protected virtual void Awake()
        {
            entity = GetComponentInParent<EntityController>();
            entityCombat = GetComponentInParent<EntityCombatController>();
        }

        public void CurrentStateAnimTrigger() => entity.CallAnimTrigger();

        public void AttackTrigger() => entityCombat.PreformAttack();
    }
}