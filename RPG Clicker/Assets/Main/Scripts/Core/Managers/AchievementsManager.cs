using System.Collections.Generic;
using UnityEngine;

public class AchievementsManager : SingletonBehaviour<AchievementsManager>
{
    [SerializeField] private Achievment _achivmentPrefab;
    [SerializeField] private AchievmentConfig[] _achivmentConfigs;
    [SerializeField] private Transform _achivmentsParent;

    private PlayerStatsFacade _playerStats;
    private List<Achievment> _achivments = new();

    public void Initialize(PlayerStatsFacade playerStats)
    {
        _playerStats = playerStats;

        foreach (var config in _achivmentConfigs)
        {
            var achivment = Instantiate(_achivmentPrefab, _achivmentsParent);

            achivment.Initialize(config);
            _achivments.Add(achivment);
        }

        _playerStats.OnStatsChanged += CheckAllAchievements;
    }

    private void OnDisable()
    {
        _playerStats.OnStatsChanged -= CheckAllAchievements;
    }

    private void CheckAllAchievements()
    {
        if (_achivments.Count <= 0) return;

        foreach (var achievement in _achivments)
        {
            if (achievement.IsCompleted(_playerStats))
            {
                achievement.SetCompletedIndicator(true);
            }
        }
    }
}
