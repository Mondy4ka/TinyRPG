using System;

[Serializable]
public class AutoClickerRateEffect : SkillEffect
{
    public float BonusRate;

    public override void ApplyEffect(PlayerStatsFacade playerStats)
    {
        if (playerStats == null || BonusRate <= 0.01f) return;

        playerStats.PlayerAutoClickerStats.AutoClickerRateUp(BonusRate);
    }

    public override string GetDescription()
    {
        return $"Увеличивает количество кликов в секунду на {BonusRate} ед.";
    }
}