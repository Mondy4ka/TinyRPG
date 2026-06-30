using DG.Tweening;
using TMPro;
using UnityEngine.UI;

public class PlayerStatsUI
{
    private TMP_Text _levelIndicatorText;
    private TMP_Text _experienceIndicatorText;
    private Image _experienceIndicator;
    private float _indicatiorAnimationTime;

    public PlayerStatsUI(TMP_Text levelText, TMP_Text experienceText, Image experienceIndicator, float indicatiorAnimationTime)
    {
        _levelIndicatorText = levelText;
        _experienceIndicatorText = experienceText;
        _experienceIndicator = experienceIndicator;
        _indicatiorAnimationTime = indicatiorAnimationTime;
    }

    public void Initialize(PlayerStatsFacade playerStats)
    {
        playerStats.PlayerProgress.OnExperienceChanged += UpdateExperienceIndicator;
        playerStats.PlayerProgress.OnLevelChanged += UpdateLevelIndicator;
    }

    public void UpdateLevelIndicator(int level)
    {
        if (_levelIndicatorText == null) return;

        _levelIndicatorText.text = level.ToString();
    }

    public void UpdateExperienceIndicator(int experience, int experiensToUpLevel)
    {
        if (_experienceIndicatorText == null || _experienceIndicator == null) return;

        _experienceIndicator.DOFillAmount((float)experience / experiensToUpLevel, _indicatiorAnimationTime);
        _experienceIndicatorText.text = $"{experience} / {experiensToUpLevel}";
    }
}