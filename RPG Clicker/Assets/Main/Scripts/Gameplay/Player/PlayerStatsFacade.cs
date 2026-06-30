using System;
using UnityEngine;

public class PlayerStatsFacade : MonoBehaviour
{
    public event Action OnStatsChanged;

    public PlayerMetrics PlayerMetrics { get; private set; }
    public PlayerProgress PlayerProgress { get; private set; }
    public PlayerCombatStats PlayerCombatStats { get; private set; }
    public PlayerAutoClickerStats PlayerAutoClickerStats { get; private set; }

    [SerializeField] private int _startExperienceToUpLevel;
    [SerializeField] private float _startExperiencePercentUp;

    public void Initialize()
    {
        PlayerProgress = new(_startExperienceToUpLevel, _startExperiencePercentUp);
        PlayerMetrics = new();
        PlayerCombatStats = new();
        PlayerAutoClickerStats = new();

        SubscribeAllEvents();
    }

    public void InitializeUI()
    {
        PlayerMetrics.InitializeUI();
        PlayerProgress.InitializeUI();
        PlayerCombatStats.InitializeUI();
        PlayerAutoClickerStats.InitializeUI();
    }

    private void SubscribeAllEvents()
    {
        PlayerMetrics.OnDamageChanged += (damage) => OnStatsChanged?.Invoke();
        PlayerMetrics.OnKillsChanged += (kills) => OnStatsChanged?.Invoke();
        PlayerMetrics.OnPlayerClicksChanged += (clicks) => OnStatsChanged?.Invoke();
        PlayerMetrics.OnAutoClicksChanged += (clicks) => OnStatsChanged?.Invoke();

        PlayerProgress.OnLevelChanged += (level) => OnStatsChanged?.Invoke();
        PlayerProgress.OnExperienceChanged += (exp, maxExp) => OnStatsChanged?.Invoke();
        PlayerProgress.OnSkillPointsChanged += (points) => OnStatsChanged?.Invoke();

        PlayerCombatStats.OnBaseDamageChanged += (damage) => OnStatsChanged?.Invoke();
        PlayerCombatStats.OnDamageMultiplierChanged += (percent) => OnStatsChanged?.Invoke();
        PlayerCombatStats.OnCritChanceChanged += (chance) => OnStatsChanged?.Invoke();
        PlayerCombatStats.OnCritPercentDamageChanged += (percent) => OnStatsChanged?.Invoke();

        PlayerAutoClickerStats.OnAutoClickerRateChanged += (rate) => OnStatsChanged?.Invoke();
        PlayerAutoClickerStats.OnAutoClickerDamageChanged += (damage) => OnStatsChanged?.Invoke();
    }
}