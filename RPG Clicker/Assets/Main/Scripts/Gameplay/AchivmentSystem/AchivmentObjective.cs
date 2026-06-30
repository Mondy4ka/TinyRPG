using System;

[Serializable]
public abstract class AchievmentObjective
{
    public abstract bool IsCompleted(PlayerStatsFacade playerStats);
    public abstract string GetDescription();
}
