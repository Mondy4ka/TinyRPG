using System;

[Serializable]
public class CritPercentDamageEffect : SkillEffect
{
    public float BonusPercent;

    public override void ApplyEffect(PlayerStatsFacade playerStats)
    {
        if (playerStats == null || BonusPercent <= 0.01f) return;

        playerStats.PlayerCombatStats.CritDamagePercentUp(BonusPercent);
    }

    public override string GetDescription()
    {
        return $"Увеличивает процент критического урона на {BonusPercent * 100}% (относительно урона за клик)";
    }
}