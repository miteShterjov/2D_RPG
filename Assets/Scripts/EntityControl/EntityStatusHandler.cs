using System;
using System.Collections;
using Data.ElementalEffectData;
using EntityStats;
using UnityEngine;

namespace EntityControl
{
    public class EntityStatusHandler : MonoBehaviour
    {
        [Header("Thunder Strike")]
        [SerializeField] private GameObject thunderStrikeEffectPrefab;
        [SerializeField] private float currentCharge;
        [SerializeField] private float maxCharges = 1f;
        
        private EntityCombatController entityCombat;
        private GeneralStats generalStats;
        private EntityVFX entityVFX;
        private EntityHealthController entityHealth;
        private ElementType currentEffect = ElementType.None;
        private Coroutine electrifyCo;
        private int chillSlowDownEffectId = -1;
        
        private void Awake()
        {
            entityCombat = GetComponentInParent<EntityCombatController>();
            entityVFX = GetComponentInParent<EntityVFX>();
            generalStats = GetComponent<GeneralStats>();
            entityHealth = GetComponent<EntityHealthController>();
        }

        public void ApplyStatusEffect(ElementType elementType, ElementalEffectData effectData)
        {
            switch (elementType)
            {
                case ElementType.Ice:
                    if (CanEffectBeApplied(ElementType.Ice))
                        ApplyChillEffect(effectData.chillDuration, effectData.chillSlowEffect);
                    break;
                case ElementType.Fire:
                    if (CanEffectBeApplied(ElementType.Fire))
                        ApplyBurningEffect(effectData.burnDuration, effectData.burnDamage);
                    break;
                case ElementType.Lightning:
                    if (CanEffectBeApplied(ElementType.Lightning))
                        ApplyLightningEffect(effectData.shockDuration, effectData.shockDamage, effectData.shockCharge);
                    break;
                case ElementType.None:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(elementType), elementType, null);
            }
        }
        
        public void StopAllStatusEffects()
        {
            StopCoroutine(electrifyCo);
            entityVFX.StopAllStatusEffects();
            currentEffect = ElementType.None;
            currentCharge = 0;
        }

        public void RemoveAllNegativeEffects()
        {
            StopAllCoroutines();
            if (chillSlowDownEffectId >= 0)
                entityCombat?.ClearSlowDownEffect(chillSlowDownEffectId);
            chillSlowDownEffectId = -1;
            currentEffect = ElementType.None;
            entityVFX.StopAllStatusEffects();
        }
        
        private bool CanEffectBeApplied(ElementType effectType)
        {
            // when/if fully charged discharge thunder strike
            if (effectType == ElementType.Lightning && currentEffect == ElementType.Lightning) return true;
            
            return currentEffect == ElementType.None;
        }

        private void ApplyChillEffect(float duration, float moveSpeedSlowMultiplier)
        {
            float iceRes = generalStats.GetElementalResistance(ElementType.Ice);
            float reduceDuration = duration * (1f - iceRes);
            
            StartCoroutine(ChillEffectCo(reduceDuration, moveSpeedSlowMultiplier));
        }
        
        private void ApplyBurningEffect(float duration, float totalDamage)
        {
            float fireRes = generalStats.GetElementalResistance(ElementType.Fire);
            float finalDmg = totalDamage * (1f - fireRes);
            
            StartCoroutine(BurningEffectCo(duration, finalDmg));
        }

        private void ApplyLightningEffect(float duration, float damage, float charge)
        {
            float lightningRes = generalStats.GetElementalResistance(ElementType.Lightning);
            float finalCharge = charge * (1f - lightningRes);
            
            currentCharge += charge + finalCharge;
            
            if (currentCharge >= maxCharges)
            {
                DoThunderStrikeEffect(damage);
                StopElectrifyEffect();
                return;
            }
            
            if (electrifyCo != null) StopCoroutine(electrifyCo);
            electrifyCo = StartCoroutine(ElectrifyEffectCo(duration));
        }
        
        private IEnumerator ChillEffectCo(float duration, float moveSpeedSlowMultiplier)
        {
            chillSlowDownEffectId = entityCombat.SlowDownEntityBy(duration, moveSpeedSlowMultiplier);
            currentEffect = ElementType.Ice;
            entityVFX.PlayOnStatusVFX(duration, ElementType.Ice);
            yield return new WaitForSeconds(duration);
            entityCombat.ClearSlowDownEffect(chillSlowDownEffectId);
            chillSlowDownEffectId = -1;
            currentEffect = ElementType.None;
        }

        private IEnumerator BurningEffectCo(float duration, float totalDamage)
        {
            currentEffect = ElementType.Fire;
            entityVFX.PlayOnStatusVFX(duration, ElementType.Fire);

            const int ticksPerSecond = 2;
            int ticksCount = Mathf.RoundToInt(ticksPerSecond * duration);

            float damagerPerTick = totalDamage / ticksCount;
            // ReSharper disable once PossibleLossOfFraction
            const float ticksInterval = 1f / ticksPerSecond;

            for (int i = 0; i < ticksCount; i++)
            {
                entityHealth.ReduceHealth(damagerPerTick);
                yield return new WaitForSeconds(ticksInterval);
            }
            
            currentEffect = ElementType.None;
        }

        private IEnumerator ElectrifyEffectCo(float duration)
        {
            currentEffect = ElementType.Lightning;
            entityVFX.PlayOnStatusVFX(duration, ElementType.Lightning);
            
            yield return new WaitForSeconds(duration);
            StopElectrifyEffect();
        }
        
        private void StopElectrifyEffect()
        {
            currentEffect = ElementType.None;
            currentCharge = 0;
            entityVFX.StopAllStatusEffects();
        }
        
        private void DoThunderStrikeEffect(float damage)
        {
            Instantiate(thunderStrikeEffectPrefab, transform.position, Quaternion.identity);
            entityHealth.ReduceHealth(damage);
        }
    }
}