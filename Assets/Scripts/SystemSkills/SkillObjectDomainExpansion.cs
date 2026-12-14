using System.Collections.Generic;
using EnemyControl;
using UnityEngine;

namespace SystemSkills
{
    public class SkillObjectDomainExpansion : SkillObjectBase
    {
        private readonly Dictionary<EnemyController, int> activeSlowDowns =
            new Dictionary<EnemyController, int>();
        private Vector3 targetScale;
        private bool isShrinking;
        private float expandSpeed = 2;
        private float slowDownPercentage = 0.8f;
        private float duration;
        private SkillDomainExpansion domainManager;

        private void Update()
        {
            HandleScaling();
        }

        public void SetupDomain(SkillDomainExpansion domainExpansion)
        {
            domainManager = domainExpansion;
            duration = domainManager.GetDomainDuration();
            slowDownPercentage = domainManager.GetSlowPercentage();
            float maxSize = domainManager.maxDomainSize;
            expandSpeed = domainManager.expandSpeed;
            targetScale = Vector3.one * maxSize;
            Invoke(nameof(ShrinkDomain), duration);
        }

        private void HandleScaling()
        {
            float sizeDifference = Mathf.Abs(transform.lossyScale.x - targetScale.x);
            bool shouldChangeScale = sizeDifference > 0.1f;
            
            if (shouldChangeScale)
                transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * expandSpeed);

            if (isShrinking && sizeDifference < 0.1f) TerminateDomain();
        }

        private void ShrinkDomain()
        {
            targetScale = Vector3.zero;
            isShrinking = true;
        }

        private void TerminateDomain()
        {
            domainManager.ClearTargets();
            Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy == null || activeSlowDowns.ContainsKey(enemy)) return;

            domainManager.AddTarget(enemy);
            int effectId = enemy.enemyCombat.SlowDownEntityBy(duration, slowDownPercentage);
            activeSlowDowns.Add(enemy, effectId);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy == null || !activeSlowDowns.Remove(enemy, out int effectId)) return;

            enemy.enemyCombat.ClearSlowDownEffect(effectId);
        }
    }
}