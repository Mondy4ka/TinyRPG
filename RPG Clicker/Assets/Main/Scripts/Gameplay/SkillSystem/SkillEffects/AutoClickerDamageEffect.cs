using System;

[Serializable]
public class AutoClickerDamageEffect : SkillEffect
{
    public float BonusDamage;

    public override void ApplyEffect(PlayerStatsFacade playerStats)
    {
        if (playerStats == null || BonusDamage <= 0.01f) return;

        playerStats.PlayerAutoClickerStats.AutoClickerDamageUp(BonusDamage);
    }

    public override string GetDescription()
    {
        return $"”величивает урон автоматического кликера на {BonusDamage} ед.";
    }
}