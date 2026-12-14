using Data.ElementalEffectData;
using EntityControl;
using Enums;
using PlayerControl;
using SkillSystem;
using Unity.VisualScripting;
using UnityEngine;

namespace SystemSkills
{
    public class SkillBase : MonoBehaviour
    {
        [DoNotSerialize]
        [HideInInspector] public PlayerController player;
        [HideInInspector] public EntityHealthController entityHealthController;
        [HideInInspector] public DamageScaleData damageScaleData;
        [HideInInspector] public PlayerSkillsManager skillsManager;
        
        [Header("General Details")]
        [SerializeField] protected SkillType skillType;
        [SerializeField] protected SkillUpgradeType upgradeType;
        [SerializeField] protected float cooldown;
        
        private float lastTimeUsed;
        private SkillUpgradeType initialUpgradeType;
        private float initialCooldown;
        private DamageScaleData initialDamageScaleData;
        private bool hasCapturedInitialState;

        protected virtual void Awake()
        {
            player = GetComponentInParent<PlayerController>();
            if (player == null) Debug.LogError("PlayerController player is null in SkillBase.cs!");
            skillsManager = player.GetComponent<PlayerSkillsManager>();
            entityHealthController = player.GetComponent<EntityHealthController>();
            CaptureInitialSkillState();
            lastTimeUsed -= cooldown;
        }

        internal void CaptureInitialSkillState()
        {
            if (hasCapturedInitialState) return;

            initialUpgradeType = upgradeType;
            initialCooldown = cooldown;
            initialDamageScaleData = damageScaleData;
            hasCapturedInitialState = true;
        }

        public virtual void TryUseSkill()
        {
        }

        public void SetSkillUpgrade(UpgradeData upgradeData)
        {
            upgradeType = upgradeData.upgradeType;
            cooldown = upgradeData.cooldown;
            damageScaleData = upgradeData.damageScaleData ?? damageScaleData ?? new DamageScaleData();
            ResetCooldown();
        }

        public void ResetSkillUpgrade()
        {
            upgradeType = initialUpgradeType;
            cooldown = initialCooldown;
            damageScaleData = initialDamageScaleData;
            ResetCooldown();
        }
        
        public virtual bool CanUseSkill()
        {
            if (upgradeType == SkillUpgradeType.None) return false;
            return !OnCooldown();
        }

        private void ResetCooldown() => lastTimeUsed = Time.time - cooldown;
        
        public void ReduceCooldownBy(float reduction) => lastTimeUsed -= reduction;
        
        public void SetSkillOnCooldown() => lastTimeUsed = Time.time;
        
        protected bool UpgradeIsUnlocked(SkillUpgradeType skillUpgradeType) => this.upgradeType == skillUpgradeType;
        
        protected bool OnCooldown() => Time.time < lastTimeUsed + cooldown;
    }
}