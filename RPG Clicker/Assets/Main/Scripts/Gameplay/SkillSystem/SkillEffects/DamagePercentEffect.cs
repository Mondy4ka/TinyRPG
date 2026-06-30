using System;

[Serializable]
public class DamagePercentEffect : SkillEffect
{
    public float BonusPercent;

    public override void ApplyEffect(PlayerStatsFacade playerStats)
    {
        if (playerStats == null || BonusPercent <= 0.01f) return;

        playerStats.PlayerCombatStats.DamagePercentUp(BonusPercent);
    }

    public override string GetDescription()
    {
        return $"Увеличивает урон за клик на {BonusPercent * 100}%";
    }
}