using PlayerControl;
using TMPro;
using UnityEngine;

namespace UI
{
    public class UISkillTree : MonoBehaviour
    {
        [ Header("Skill Tree")]
        [SerializeField] private int skillPoints;
        [SerializeField] private UITreeConnectionHandler[] parentNodes;
        [SerializeField] private TextMeshProUGUI skillPointsText;
        [HideInInspector]public PlayerSkillsManager skillsManager;

        private void Awake()
        {
            skillsManager = FindAnyObjectByType<PlayerSkillsManager>();
        }

        private void Start()
        {
            UpdateAllConnections();
        }

        private void Update()
        {
            UpdateSkillPointsDisplay();
        }

        public bool HasEnoughSkillPoints(int cost) => skillPoints >= cost;
        public void SpendSkillPoints(int cost) => skillPoints -= cost;
        
        public void AddSkillPoints(int points) => skillPoints += points;

        public void UpdateSkillPointsDisplay() => skillPointsText.text = $"Points to spend: {skillPoints}";

        [ContextMenu("Reset Skills Tree")]
        public void RefundAllSkillPoints()
        {
            if (!skillsManager)
            {
                Debug.LogError("Cannot reset the skill tree because PlayerSkillsManager is missing.", this);
                return;
            }

            UpdateAllConnections();
            UITreeNode[] skillNodes = GetComponentsInChildren<UITreeNode>(true);
            int refundedPoints = 0;

            foreach (UITreeNode node in skillNodes)
                refundedPoints += node.ResetNodeState();

            skillPoints += refundedPoints;
            skillsManager.ResetSkillUpgrades();

            foreach (UITreeNode node in skillNodes)
                node.UnlockDefaultSkill();

            UpdateAllConnections();
        }
        
        [ContextMenu("Update All Connections")]
        public void UpdateAllConnections()
        {
            if (parentNodes == null)
            {
                Debug.LogWarning("No parent nodes are configured for the skill tree.", this);
                return;
            }

            foreach (UITreeConnectionHandler parentNode in parentNodes)
            {
                if (parentNode == null) continue;
                parentNode.UpdateAllConnections();
            }
        }
    }
}