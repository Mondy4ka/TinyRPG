using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SkillNode : MonoBehaviour, IPointerClickHandler
{
    public event Action<SkillNode> OnSelected;

    public SkillConfig LinkedSkill => _linkedSkill;
    public SkillNode[] RequiredSkills => _requiredSkills;
    public bool IsResearched => _isResearched;

    [SerializeField] private SkillConfig _linkedSkill;
    [SerializeField] private Image _icon;
    [SerializeField] private Image _outline;
    [SerializeField] private SkillNode[] _requiredSkills;

    private PlayerStatsFacade _playerStats;
    private bool _isResearched;

    public void Initialize(PlayerStatsFacade playerStats)
    {
        _outline.enabled = false;
        _icon.sprite = _linkedSkill.Icon;
        _playerStats = playerStats;

        _linkedSkill.GenerateDescription();
    }

    public bool TryResearchSkill()
    {
        if (IsCanResearch() == false) return false;

        _isResearched = true;

        SetOutlineActive(true);
        ApplyEffects();

        SkillTreeManager.Instance.SetResearchButtonActive(false);
        return true;
    }

    private bool IsCanResearch()
    {
        if (_requiredSkills.Length > 0)
        {
            foreach (var requireSkill in _requiredSkills)
            {
                if (requireSkill == null || requireSkill.IsResearched == false)
                {
                    return false;
                }
            }
        }

        return _isResearched == false && _playerStats.PlayerProgress.TryUseSkillPoint(_linkedSkill.SkillPointCost) == true;
    }

    private void ApplyEffects()
    {
        if (_linkedSkill == null || _linkedSkill.Effects == null) return;

        foreach (var effect in _linkedSkill.Effects)
        {
            effect.ApplyEffect(_playerStats);
        }
    }

    public void SetOutlineActive(bool isActive)
    {
        _outline.enabled = isActive;
    }

    public void SetOutlineColor(Color color)
    {
        _outline.color = color;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnSelected?.Invoke(this);
    }
}