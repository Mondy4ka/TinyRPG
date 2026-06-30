using System;

[Serializable]
public class CritChanceEffect : SkillEffect
{
    public float BonusPercent;

    public override void ApplyEffect(PlayerStatsFacade playerStats)
    {
        if (playerStats == null || BonusPercent <= 0.01f) return;

        playerStats.PlayerCombatStats.CritChanceUp(BonusPercent);
    }

    public override string GetDescription()
    {
        return $"Увеличивает шанс критического удара на {BonusPercent * 100}%";
    }
}