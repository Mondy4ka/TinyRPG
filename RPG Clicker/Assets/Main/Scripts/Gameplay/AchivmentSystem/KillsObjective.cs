using System;

[Serializable]
public class KillsObjective : AchievmentObjective
{
    public int Objective;

    public override string GetDescription()
    {
        return $"Убей {Objective} монстров";
    }

    public override bool IsCompleted(PlayerStatsFacade playerStats)
    {
        return playerStats.PlayerMetrics.TotalKills >= Objective;
    }
}