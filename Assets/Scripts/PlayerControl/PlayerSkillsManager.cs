using System;
using Enums;
using SkillSystem;
using SystemSkills;
using UnityEngine;

namespace PlayerControl
{
    public class PlayerSkillsManager : MonoBehaviour
    {
        public SkillSprint Sprint {get; private set;}
        public SkillShard Shard {get; private set;}
        public SkillSwordThrow SwordThrow {get; private set;}
        public SkillTimeEcho TimeEcho {get; private set;}
        public SkillDomainExpansion DomainExpansion {get; private set;}

        private SkillBase[] allSkills;
        
        private void Awake()
        {
            Sprint = GetComponentInChildren<SkillSprint>();
            Shard = GetComponentInChildren<SkillShard>();
            SwordThrow = GetComponentInChildren<SkillSwordThrow>();
            TimeEcho = GetComponentInChildren<SkillTimeEcho>();
            DomainExpansion = GetComponentInChildren<SkillDomainExpansion>();
            
            allSkills = GetComponentsInChildren<SkillBase>(true);
            foreach (SkillBase skill in allSkills)
                skill.CaptureInitialSkillState();
        }

        public void ResetSkillUpgrades()
        {
            foreach (SkillBase skill in allSkills)
                skill.ResetSkillUpgrade();
        }

        public void ReduceAllSkillsCooldown(float amount)
        {
            foreach (SkillBase skill in allSkills) skill.ReduceCooldownBy(amount);
        }

        public SkillBase GetSkillByType(SkillType skillType)
        {
            return skillType switch
            {
                SkillType.TimeShard => Shard,
                SkillType.Sprint => Sprint,
                SkillType.SwordThrow => SwordThrow,
                SkillType.TimeEcho => TimeEcho,
                SkillType.DomainExpansion => DomainExpansion,
                _ => throw new ArgumentOutOfRangeException(nameof(skillType), skillType, null)
            };
        }
    }
} 