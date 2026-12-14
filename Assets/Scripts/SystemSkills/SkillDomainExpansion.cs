using System.Collections.Generic;
using EnemyControl;
using Enums;
using SkillSystem;
using UnityEngine;

namespace SystemSkills
{
    public class SkillDomainExpansion : SkillBase
    {
        [Header("Domain Config")]
        [SerializeField] private GameObject domainPrefab;
        [SerializeField] public float maxDomainSize = 10;
        [SerializeField] public float expandSize = 3;
        [SerializeField] public float expandSpeed = 2f;
        [Header("Slow Down Upgrade")] 
        [SerializeField] private float slowDownPercentage = .8f;
        [SerializeField] private float slowDownDomainDuration = 5f;
        [Header("Shard Casting Upgrade")] 
        [SerializeField] private float shardCastDomainSlow = .9f;
        [SerializeField] private float shardCastDomainDuration = 8f;
        [SerializeField] private int shardsToCast = 10;
        [Header("Time Echo Cast Upgrades")]
        [SerializeField] private int echoToCast = 8;
        [SerializeField] private float echoCastDomainSLow = 1;
        [SerializeField] private float echoCastDomainDuration = 6f;
        // [SerializeField] private float healthToRestoreWithEcho = 0.05f;
        
        private List<EnemyController> trappedTargets = new List<EnemyController>();
        private Transform currentTarget;
        private float spellCastTimer;
        private float spellsPerSecond;


        public void DoSpellCasting()
        {
            spellCastTimer -= Time.deltaTime;

            if (currentTarget == null) currentTarget = FindTargetInDomain();
            if (currentTarget == null || !(spellCastTimer < 0)) return;
            CastSpell(currentTarget);
            spellCastTimer = 1 / spellsPerSecond;
            currentTarget = null;
        }
        
        public float GetDomainDuration()
        {
            return upgradeType switch
            {
                SkillUpgradeType.DomainSlowingDown => slowDownDomainDuration,
                SkillUpgradeType.DomainShardSpam => shardCastDomainDuration,
                SkillUpgradeType.DomainEchoSpam => echoCastDomainDuration,
                _ => 0
            };
        }

        public float GetSlowPercentage()
        {
            return upgradeType switch
            {
                SkillUpgradeType.DomainSlowingDown => slowDownPercentage,
                SkillUpgradeType.DomainShardSpam => shardCastDomainSlow,
                SkillUpgradeType.DomainEchoSpam => echoCastDomainSLow,
                _ => 0
            };
        }

        private int GetSpellToCast()
        {
            return upgradeType switch
            {
                SkillUpgradeType.DomainEchoSpam => echoToCast,
                SkillUpgradeType.DomainShardSpam => shardsToCast,
                _ => 0
            };
        }
        
        public bool InstantDomain()
        {
            return upgradeType != SkillUpgradeType.DomainEchoSpam
                   && upgradeType != SkillUpgradeType.DomainShardSpam;
        }
        public void CreateDomain()
        {
            spellsPerSecond = GetSpellToCast() / GetDomainDuration();
            GameObject domain = Instantiate(domainPrefab, transform.position, Quaternion.identity);
            domain.GetComponent<SkillObjectDomainExpansion>().SetupDomain(this);
        }

        public void AddTarget(EnemyController targetToAdd) => trappedTargets.Add(targetToAdd);

        public void ClearTargets()
        {
            foreach (EnemyController target in trappedTargets)
            {
                target.enemyCombat.SlowDownEntityBy(GetDomainDuration(), GetSlowPercentage());
            }
            trappedTargets = new List<EnemyController>();
        }

        private Transform FindTargetInDomain()
        {
            trappedTargets.RemoveAll(target => target == null || target.enemyHealth.isDead);
            if (trappedTargets.Count == 0) return null;
            
            int randomIndex = Random.Range(0, trappedTargets.Count);
            return trappedTargets[randomIndex].transform;
        }

        private void CastSpell(Transform target)
        {
            if (upgradeType == SkillUpgradeType.DomainEchoSpam)
            {
                Vector3 offset = Random.value < .5f ? Vector3.right : Vector3.left;
                skillsManager.TimeEcho.CreateTimeEcho(target.position + offset);
            }

            if (upgradeType == SkillUpgradeType.DomainShardSpam)
            {
                skillsManager.Shard.CreateRawShard(target, true);
            }
        }
    }
}