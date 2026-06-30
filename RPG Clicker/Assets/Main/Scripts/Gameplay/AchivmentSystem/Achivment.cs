using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Achievment : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private Image _completeIndicator;
    [SerializeField] private TMP_Text _name;
    [SerializeField] private TMP_Text _description;

    private AchievmentConfig _linkedAchievment;

    public void Initialize(AchievmentConfig config)
    {
        _linkedAchievment = config;
        _linkedAchievment.GenerateDescription();

        _icon.sprite = _linkedAchievment.Icon;
        _name.text = _linkedAchievment.Name;
        _description.text = _linkedAchievment.Description;

        SetCompletedIndicator(false);
    }

    public bool IsCompleted(PlayerStatsFacade playerStats)
    {
        if (_linkedAchievment == null) return false;

        return _linkedAchievment.Objective.IsCompleted(playerStats);
    }

    public void SetCompletedIndicator(bool isActive)
    {
        if (_completeIndicator == null) return;

        _completeIndicator.enabled = isActive;
    }
}