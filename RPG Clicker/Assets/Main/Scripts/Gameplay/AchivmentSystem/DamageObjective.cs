using System;

[Serializable]
public class DamageObjective : AchievmentObjective
{
    public float Objective;

    public override string GetDescription()
    {
        return $"Нанеси {Objective} ед. урона";
    }

    public override bool IsCompleted(PlayerStatsFacade playerStats)
    {
        return playerStats.PlayerMetrics.TotalDamage >= Objective;
    }
}