using System;
using UnityEngine;

public class AutoClicker
{
    public event Action OnClick;

    private PlayerStatsFacade _playerStats;
    private float _nextClickTime;

    public AutoClicker(PlayerStatsFacade playerStats)
    {
        _playerStats = playerStats;
    }

    public void Update()
    {
        _nextClickTime += Time.deltaTime;

        if (_nextClickTime < 1 / _playerStats.PlayerAutoClickerStats.AutoClickerRate) return;

        _nextClickTime = 0;
        OnClick?.Invoke();
    }
}