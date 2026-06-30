using System;

[Serializable]
public abstract class SkillEffect
{
    public abstract void ApplyEffect(PlayerStatsFacade playerStats);

    public abstract string GetDescription();
}