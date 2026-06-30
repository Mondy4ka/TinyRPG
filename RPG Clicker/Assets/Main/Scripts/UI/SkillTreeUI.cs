using TMPro;
using UnityEngine;

public class SkillTreeUI
{
    private GameObject _descriptionPanel;
    private TMP_Text _descriptionText;
    private TMP_Text _nameText;
    private TMP_Text _skillPointsIndicator;
    private TMP_Text _requireSkillPointsIndicator;

    public SkillTreeUI(GameObject descriptionPanel, TMP_Text descriptionText, TMP_Text nameText, TMP_Text skillPointsIndicator, TMP_Text requireSkillPointsIndocator)
    {
        _descriptionPanel = descriptionPanel;
        _descriptionText = descriptionText;
        _nameText = nameText;
        _skillPointsIndicator = skillPointsIndicator;
        _requireSkillPointsIndicator = requireSkillPointsIndocator;
    }

    public void Initialize(PlayerStatsFacade playerStats)
    {
        playerStats.PlayerProgress.OnSkillPointsChanged += UpdateSkillPointsIndicator;

        _descriptionPanel.SetActive(false);
    }

    public void SetDescriptionPanelActive(bool isActive)
    {
        if (_descriptionPanel == null) return;

        _descriptionPanel.SetActive(isActive);
    }

    public void SetDescription(string description)
    {
        if (_descriptionText == null) return;

        _descriptionText.text = description;
    }

    public void SetName(string name)
    {
        if (_nameText == null) return;

        _nameText.text = name;
    }

    public void UpdateSkillPointsIndicator(int value)
    {
        if (_skillPointsIndicator == null) return;

        _skillPointsIndicator.text = value.ToString();
    }

    public void SetRequireSkillPointsIndicator(int value)
    {
        if (_requireSkillPointsIndicator == null) return;

        _requireSkillPointsIndicator.text = value.ToString();
    }
}
