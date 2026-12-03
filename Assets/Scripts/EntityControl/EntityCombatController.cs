using System.Collections;
using System.Collections.Generic;
using Data.ElementalEffectData;
using EntityStats;
using Interface;
using UnityEngine;

namespace EntityControl
{
    public class EntityCombatController : MonoBehaviour
    {
        public Collider2D[] targetColliders;
        public DamageScaleData basicAttackScale;
        
        [Header("Target detection")]
        [SerializeField] private Transform targetCheck;
        [SerializeField] private float targetCheckRadius;
        [SerializeField] private LayerMask targetMask;

        private EntityVFX entityVFX;
        private GeneralStats generalStats;
        private readonly Dictionary<int, SlowDownEffect> slowDownEffects = new Dictionary<int, SlowDownEffect>();
        private int nextSlowDownEffectId;

        private sealed class SlowDownEffect
        {
            public float slowMultiplier;
            public Coroutine expirationCoroutine;
        }

        protected virtual void Awake()
        {
            entityVFX = GetComponent<EntityVFX>();
            generalStats = GetComponent<GeneralStats>();
        }

        public virtual void PreformAttack()
        {
            GetDetectedColliders();
            HashSet<IDamageable> hitTargets = new HashSet<IDamageable>();

            foreach (Collider2D target in targetColliders)
            {
                IDamageable damageable = target.GetComponentInParent<IDamageable>();
                AttackData attackData = generalStats.GetAttackData(basicAttackScale);
                EntityStatusHandler statusHandler = target.GetComponent<EntityStatusHandler>();
                
                if (damageable == null || !hitTargets.Add(damageable)) continue;
                
                float physDmg = attackData.physicalDamage;
                float eleDmg = attackData.elementalDamage;
                ElementType element = attackData.elementalType;
                
                bool wasTargetHit = damageable.TakeDamage(physDmg,eleDmg, element, transform);
                
                if (!wasTargetHit) continue;
                if (element != ElementType.None) statusHandler?.ApplyStatusEffect(element, attackData.elementalEffectData);
                
                entityVFX?.UpdateOnHitEffectColor(element);
                entityVFX?.PlayOnHitEffect(target.transform, attackData.isCritical);
            }
        }
        
        public virtual int SlowDownEntityBy(float duration, float slowMultiplier)
        {
            int effectId = nextSlowDownEffectId++;
            SlowDownEffect effect = new SlowDownEffect { slowMultiplier = slowMultiplier };
            slowDownEffects.Add(effectId, effect);
            effect.expirationCoroutine = StartCoroutine(ExpireSlowDownEffect(effectId, duration));
            UpdateSlowDownEffects();
            return effectId;
        }

        public virtual void ClearSlowDownEffect()
        {
            foreach (SlowDownEffect effect in slowDownEffects.Values)
            {
                if (effect.expirationCoroutine != null)
                    StopCoroutine(effect.expirationCoroutine);
            }

            slowDownEffects.Clear();
            OnSlowDownEffectsChanged(1f);
        }

        public virtual void ClearSlowDownEffect(int effectId)
        {
            RemoveSlowDownEffect(effectId, true);
        }

        protected virtual void OnSlowDownEffectsChanged(float speedMultiplier)
        {
        }

        private IEnumerator ExpireSlowDownEffect(int effectId, float duration)
        {
            yield return new WaitForSeconds(duration);
            RemoveSlowDownEffect(effectId, false);
        }

        private void RemoveSlowDownEffect(int effectId, bool stopCoroutine)
        {
            if (!slowDownEffects.TryGetValue(effectId, out SlowDownEffect effect)) return;

            slowDownEffects.Remove(effectId);
            if (stopCoroutine && effect.expirationCoroutine != null)
                StopCoroutine(effect.expirationCoroutine);

            UpdateSlowDownEffects();
        }

        private void UpdateSlowDownEffects()
        {
            float strongestSlow = 0f;
            foreach (SlowDownEffect effect in slowDownEffects.Values)
                strongestSlow = Mathf.Max(strongestSlow, effect.slowMultiplier);

            OnSlowDownEffectsChanged(1f - strongestSlow);
        }
        
        protected void GetDetectedColliders()
        {
            // ReSharper disable once Unity.PreferNonAllocApi
            targetColliders = Physics2D.OverlapCircleAll(
                targetCheck.position, 
                targetCheckRadius, 
                targetMask);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(targetCheck.position, targetCheckRadius);
        }
    }
}