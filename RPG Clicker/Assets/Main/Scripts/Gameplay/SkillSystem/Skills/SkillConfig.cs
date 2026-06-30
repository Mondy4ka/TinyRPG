using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkillConfig", menuName = "Clicker/SkillConfig")]
public class SkillConfig : ScriptableObject
{
    public Sprite Icon;
    public string Name;
    public string Description;
    public int SkillPointCost;

    [SerializeReference] public List<SkillEffect> Effects;

    [ContextMenu("Add Damage Flat Effect")]
    public void AddDamageFlatEffect()
    {
        Effects.Add(new DamageFlatEffect { DamageBonus = 1 });
        GenerateDescription();
    }

    [ContextMenu("Add Damage Percent Effect")]
    public void AddDamagePercentEffect()
    {
        Effects.Add(new DamagePercentEffect { BonusPercent = 0.1f });
        GenerateDescription();
    }

    [ContextMenu("Add Crit Chance Effect")]
    public void AddCritChanceEffect()
    {
        Effects.Add(new CritChanceEffect { BonusPercent = 0.05f });
        GenerateDescription();
    }

    [ContextMenu("Add Crit Damage Effect")]
    public void AddCritDamageEffect()
    {
        Effects.Add(new CritPercentDamageEffect { BonusPercent = 0.2f });
        GenerateDescription();
    }

    [ContextMenu("Add Auto Clicker Damage Effect")]
    public void AddAutoClickerDamageEffect()
    {
        Effects.Add(new AutoClickerDamageEffect { BonusDamage = 1 });
        GenerateDescription();
    }

    [ContextMenu("Add Auto Clicker Rate Effect")]
    public void AddAutoClickerRateEffect()
    {
        Effects.Add(new AutoClickerRateEffect { BonusRate = 0.5f });
        GenerateDescription();
    }

    [ContextMenu("Clear All Effects")]
    public void ClearEffects()
    {
        Effects.Clear();
        GenerateDescription();
    }

    public void GenerateDescription()
    {
        Description = string.Empty;

        foreach (var effect in Effects)
        {
            Description += effect.GetDescription();
            Description += "\n";
        }
    }
}