using System;

[Serializable]
public class AutoClicksObjective : AchievmentObjective
{
    public int Objective;

    public override string GetDescription()
    {
        return $"Авто-кликер должен совершить {Objective} кликов";
    }

    public override bool IsCompleted(PlayerStatsFacade playerStats)
    {
        return playerStats.PlayerMetrics.TotalAutoClicks >= Objective;
    }
}