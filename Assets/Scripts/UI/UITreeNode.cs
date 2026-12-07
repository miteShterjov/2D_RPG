using System;
using System.Collections.Generic;
using System.Linq;
using SkillSystem;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    public class UITreeNode : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
    {
        [Header("Skill details")]
        [SerializeField] private string skillName;
        [SerializeField] private int skillCost;
        [SerializeField] private Image skillIcon;
        [SerializeField] private Color lockedColor;
        [SerializeField] public SkillDataSO skillData;

        [Header("Unlock Details")] 
        public UITreeNode[] neededNodes;
        public UITreeNode[] conflictedNodes;
        public bool isUnlocked;
        public bool isLocked;
        
        private UIHandler uiHandler;
        private RectTransform rectTransform;
        private UISkillTree skillTree;
        private UITreeConnectionHandler connectionHandler;

        private Color colorBeforeHighlight;
        private bool isNodeHighlighted;
        private Material originalIconMaterial;
        private Material grayscaleIconMaterial;
        private const string LockedColorHexString = "#9F9797";
        private static readonly int GrayscalePropertyId = Shader.PropertyToID("_Grayscale");

        private void Awake()
        {
            uiHandler = GetComponentInParent<UIHandler>();
            rectTransform = GetComponent<RectTransform>();
            skillTree = GetComponentInParent<UISkillTree>();
            connectionHandler = GetComponent<UITreeConnectionHandler>();

            if (skillIcon)
            {
                Shader grayscaleShader = Shader.Find("UI/SkillIconGrayscale");
                if (!grayscaleShader)
                {
                    Debug.LogError("UI/SkillIconGrayscale shader could not be found.", this);
                }
                else
                {
                    originalIconMaterial = skillIcon.material;
                    grayscaleIconMaterial = new Material(grayscaleShader);
                    skillIcon.material = grayscaleIconMaterial;
                }
            }

            UpdateSkillIconColor(isUnlocked ? Color.white : GetColorFromHex(LockedColorHexString));
            UpdateSkillIconGrayscale(!isUnlocked);
        }
        
        private void Start()
        {
            if (!skillData)
            {
                Debug.LogError("Skill tree node has no SkillDataSO assigned.", this);
                return;
            }

            UnlockDefaultSkill();
        }
        
        private void OnValidate()
        {
            if (!skillData) return;
            if (!skillIcon)
            {
                Debug.LogError("Skill tree node has no skill icon Image assigned.", this);
                return;
            }

            skillName = skillData.skillName;
            skillCost = skillData.skillCost;
            skillIcon.sprite = skillData.icon;
            gameObject.name = "UITreeNode - " + skillData.skillName;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {   
            if (uiHandler && uiHandler.skillToolTip)
                uiHandler.skillToolTip.ShowToolTip(true, rectTransform, this);
            ToggleNodeHighlight(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (uiHandler && uiHandler.skillToolTip)
                uiHandler.skillToolTip.ShowToolTip(false, rectTransform);
            ToggleNodeHighlight(false);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (CanBeUnlocked()) UnlockSkillPoint();
            else if(isLocked) uiHandler.skillToolTip.LockedSkillEffect();
        }

        public int ResetNodeState()
        {
            int refundedPoints = isUnlocked ? (skillData ? skillData.skillCost : skillCost) : 0;
            isUnlocked = false;
            isLocked = false;
            UpdateSkillIconColor(GetColorFromHex(LockedColorHexString));
            UpdateSkillIconGrayscale(true);
            if (connectionHandler) connectionHandler.ConnectionImageUnlocked(false);
            return refundedPoints;
        }

        public void UnlockDefaultSkill()
        {
            if (skillData && skillData.isUnlockedByDefault) UnlockSkillPoint();
        }

        public void LockChildNodes()
        {
            LockChildNodes(new HashSet<UITreeNode>());
        }

        private void LockChildNodes(HashSet<UITreeNode> visited)
        {
            if (!visited.Add(this)) return;
            isLocked = true;

            if (!connectionHandler)
            {
                Debug.LogError("Skill tree node has no connection handler.", this);
                return;
            }

            foreach (UITreeNode node in connectionHandler.GetAllChildNodes())
                if (node) node.LockChildNodes(visited);
        }

        private void OnDisable()
        {
            if (isNodeHighlighted) ToggleNodeHighlight(false);
            if(isLocked) UpdateSkillIconColor(GetColorFromHex(LockedColorHexString));
            if(isUnlocked) UpdateSkillIconColor(Color.white);
            UpdateSkillIconGrayscale(!isUnlocked);
        }

        private void OnDestroy()
        {
            if (skillIcon && skillIcon.material == grayscaleIconMaterial)
                skillIcon.material = originalIconMaterial;

            if (!grayscaleIconMaterial) return;
            if (Application.isPlaying) Destroy(grayscaleIconMaterial);
            else DestroyImmediate(grayscaleIconMaterial);
        }

        private bool CanBeUnlocked()
        {
            if (isLocked || isUnlocked) return false;
            if (!TryGetSkill(out _)) return false;
            
            if (!skillTree.HasEnoughSkillPoints(skillData.skillCost)) return false;

            if (neededNodes != null && neededNodes.Any(node => !node || !node.isUnlocked))
            {
                return false;
            }

            return conflictedNodes == null || conflictedNodes.All(node => !node || !node.isUnlocked);
        }

        private void UnlockSkillPoint()
        {
            if (!TryGetSkill(out SkillBase skill)) return;

            isUnlocked = true;
            UpdateSkillIconColor(Color.white);
            UpdateSkillIconGrayscale(false);
            LockConflictedNodes();
            skillTree.SpendSkillPoints(skillData.skillCost);
            connectionHandler.ConnectionImageUnlocked(true);
            skill.SetSkillUpgrade(skillData.upgradeData);
        }

        private bool TryGetSkill(out SkillBase skill)
        {
            skill = null;

            if (!skillData)
            {
                Debug.LogError("Cannot unlock a skill tree node without SkillDataSO.", this);
                return false;
            }

            if (skillData.upgradeData == null)
            {
                Debug.LogError($"Talent '{skillData.skillName}' has no upgrade data assigned.", this);
                return false;
            }

            if (!skillTree)
            {
                Debug.LogError("Skill tree node is not under a UISkillTree.", this);
                return false;
            }

            if (!skillTree.skillsManager)
            {
                Debug.LogError("UISkillTree has no PlayerSkillsManager assigned.", this);
                return false;
            }

            if (!Enum.IsDefined(typeof(SkillType), skillData.skillType))
            {
                Debug.LogError($"Talent '{skillData.skillName}' has an invalid skill type.", this);
                return false;
            }

            skill = skillTree.skillsManager.GetSkillByType(skillData.skillType);
            if (!skill)
            {
                Debug.LogError($"No player skill component is assigned for talent '{skillData.skillName}'.", this);
                return false;
            }

            if (!connectionHandler)
            {
                Debug.LogError("Skill tree node has no connection handler.", this);
                return false;
            }

            return true;
        }

        private void UpdateSkillIconColor(Color color)
        {
            if (!skillIcon) return;

            if (isNodeHighlighted)
            {
                colorBeforeHighlight = color;
                skillIcon.color = GetHighlightColor();
            }
            else
            {
                skillIcon.color = color;
            }
        }

        private void UpdateSkillIconGrayscale(bool isGrayscale)
        {
            if (grayscaleIconMaterial)
                grayscaleIconMaterial.SetFloat(GrayscalePropertyId, isGrayscale ? 1f : 0f);
        }

        private void ToggleNodeHighlight(bool isHighlighted)
        {
            if (!skillIcon || isNodeHighlighted == isHighlighted) return;

            if (isHighlighted)
            {
                colorBeforeHighlight = skillIcon.color;
                isNodeHighlighted = true;
                skillIcon.color = GetHighlightColor();
            }
            else
            {
                isNodeHighlighted = false;
                skillIcon.color = colorBeforeHighlight;
            }
        }

        private static Color GetHighlightColor()
        {
            Color highlightColor = Color.white * 0.9f;
            highlightColor.a = 1f;
            return highlightColor;
        }
        
        private Color GetColorFromHex(string hex) => ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.white;
        
        private void LockConflictedNodes()
        {
            if (conflictedNodes == null) return;

            foreach (UITreeNode conflictedNode in conflictedNodes)
            {
                if (!conflictedNode) continue;
                conflictedNode.isLocked = true;
                conflictedNode.LockChildNodes();
                conflictedNode.UpdateSkillIconColor(lockedColor);
            }
        }

    }
}