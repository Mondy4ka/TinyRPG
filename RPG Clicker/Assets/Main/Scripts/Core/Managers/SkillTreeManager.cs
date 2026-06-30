using System;
using UnityEngine;
using UnityEngine.UI;

public class SkillTreeManager : SingletonBehaviour<SkillTreeManager>
{
    [SerializeField] private Button _researchSkillButton;
    [SerializeField] private SkillNode[] _skillNodes;

    [SerializeField] private Color _selectedOutlineColor;
    [SerializeField] private Color _requiredOutlineColor;
    [SerializeField] private Color _researchedOutlineColor;

    private SkillNode _selectedSkill;

    public void Initialize(PlayerStatsFacade playerStats)
    {
        foreach (var skillNode in _skillNodes)
        {
            if (skillNode != null)
            {
                skillNode.Initialize(playerStats);
                skillNode.OnSelected += SelectSkill;
            }
        }
    }

    private void OnDisable()
    {
        foreach (var skillNode in _skillNodes)
        {
            if (skillNode != null)
            {
                skillNode.OnSelected -= SelectSkill;
            }
        }
    }

    private void TryResearchSkill(SkillNode node)
    {
        bool researchSuccess = node.TryResearchSkill();

        if (researchSuccess)
        {
            ResetAllHighlights();
            SetResearchButtonActive(false);
        }
    }

    public void SelectSkill(SkillNode newSelectNode)
    {
        if (newSelectNode == null || _selectedSkill == newSelectNode) return;

        ResetAllHighlights();
        HighlightRequirements(newSelectNode);
        UpdateSkillInfo(newSelectNode);
        SetupResearchButton(newSelectNode);

        _selectedSkill = newSelectNode;
    }

    private void SetupResearchButton(SkillNode node)
    {
        SetResearchButtonActive(!node.IsResearched);

        _researchSkillButton.onClick.RemoveAllListeners();
        _researchSkillButton.onClick.AddListener(() => TryResearchSkill(node));
    }

    private void UpdateSkillInfo(SkillNode node)
    {
        UIManager.Instance.SkillTreeUI.SetDescriptionPanelActive(true);
        UIManager.Instance.SkillTreeUI.SetDescription(node.LinkedSkill.Description);
        UIManager.Instance.SkillTreeUI.SetName(node.LinkedSkill.Name);
        UIManager.Instance.SkillTreeUI.SetRequireSkillPointsIndicator(node.LinkedSkill.SkillPointCost);
    }

    private void HighlightRequirements(SkillNode node)
    {
        if (node.RequiredSkills.Length > 0)
        {
            foreach (var requireSkill in node.RequiredSkills)
            {
                requireSkill.SetOutlineColor(requireSkill.IsResearched ? _researchedOutlineColor : _requiredOutlineColor);
                requireSkill.SetOutlineActive(true);
            }
        }

        node.SetOutlineColor(node.IsResearched ? _researchedOutlineColor : _selectedOutlineColor);
        node.SetOutlineActive(true);
    }

    private void ResetAllHighlights()
    {
        foreach (var skillNode in _skillNodes)
        {
            if (skillNode != null)
            {
                if (skillNode.IsResearched == false)
                {
                    skillNode.SetOutlineActive(false);
                }
                else
                {
                    skillNode.SetOutlineColor(_researchedOutlineColor);
                }
            }
        }
    }

    public void ResetSelectedSkill()
    {
        if (_selectedSkill == null) return;

        _selectedSkill = null;

        ResetAllHighlights();
        SetResearchButtonActive(false);
        UIManager.Instance.SkillTreeUI.SetDescriptionPanelActive(false);
    }

    public void SetResearchButtonActive(bool isActive)
    {
        if (_researchSkillButton == null) return;

        _researchSkillButton.gameObject.SetActive(isActive);
    }
}