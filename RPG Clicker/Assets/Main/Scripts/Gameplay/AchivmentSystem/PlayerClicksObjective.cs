using System;

[Serializable]
public class PlayerClicksObjective : AchievmentObjective
{
    public int Objective;

    public override string GetDescription()
    {
        return $"Сделай {Objective} кликов";
    }

    public override bool IsCompleted(PlayerStatsFacade playerStats)
    {
        return playerStats.PlayerMetrics.TotalPlayerClicks >= Objective;
    }
}