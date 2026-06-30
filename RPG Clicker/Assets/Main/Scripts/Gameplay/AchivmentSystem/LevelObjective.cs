using System;

[Serializable]
public class LevelObjective : AchievmentObjective
{
    public int Objective;

    public override string GetDescription()
    {
        return $"Достигни {Objective} уровня";
    }

    public override bool IsCompleted(PlayerStatsFacade playerStats)
    {
        return playerStats.PlayerProgress.Level >= Objective;
    }
}