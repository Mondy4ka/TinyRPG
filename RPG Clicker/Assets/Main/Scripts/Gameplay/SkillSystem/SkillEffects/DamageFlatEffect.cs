using System;

[Serializable]
public class DamageFlatEffect : SkillEffect
{
    public float DamageBonus;

    public override void ApplyEffect(PlayerStatsFacade playerStats)
    {
        if (playerStats == null || DamageBonus <= 0.01f) return;

        playerStats.PlayerCombatStats.DamageFlatUp(DamageBonus);
    }

    public override string GetDescription()
    {
        return $"Увеличивает урон за клик на {DamageBonus} ед.";
    }
}