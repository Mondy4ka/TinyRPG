using System;

[Serializable]
public class PlayerCombatStats
{
    public event Action<float> OnBaseDamageChanged;
    public event Action<float> OnDamageMultiplierChanged;
    public event Action<float> OnCritPercentDamageChanged;
    public event Action<float> OnCritChanceChanged;

    public float Damage => MathHelper.Round(BaseDamage * DamageMultiplier);
    public float BaseDamage
    {
        get => _baseDamage;
        set
        {
            _baseDamage = MathHelper.Round(Math.Max(value, 1));
            OnBaseDamageChanged?.Invoke(_baseDamage);
        }
    }
    public float DamageMultiplier
    {
        get => _damageMultiplier;
        set
        {
            _damageMultiplier = MathHelper.Round(Math.Max(value, 1));
            OnDamageMultiplierChanged?.Invoke(_damageMultiplier);
        }
    }
    public float CritChance
    {
        get => _critChance;
        set
        {
            _critChance = MathHelper.Round(Math.Clamp(value, 0, 1));
            OnCritChanceChanged?.Invoke(_critChance);
        }
    }
    public float CritPercentDamage
    {
        get => _critPercentDamage;
        set
        {
            _critPercentDamage = MathHelper.Round(Math.Max(value, 0));
            OnCritPercentDamageChanged?.Invoke(_critPercentDamage);
        }
    }

    private float _baseDamage = 1;
    private float _damageMultiplier = 1;
    private float _critChance = 0.05f;
    private float _critPercentDamage = 0.5f;

    public void InitializeUI()
    {
        OnBaseDamageChanged?.Invoke(_baseDamage);
        OnCritChanceChanged?.Invoke(_critChance);
        OnCritPercentDamageChanged?.Invoke(_critPercentDamage);
    }

    public void DamageFlatUp(float upValue)
    {
        if (upValue <= 0.001f) return;

        BaseDamage += upValue;
    }

    public void DamagePercentUp(float upPercernt)
    {
        if (upPercernt <= 0.001f) return;

        DamageMultiplier += upPercernt;
    }

    public void CritChanceUp(float upValue)
    {
        if (upValue <= 0.001f) return;

        CritChance += upValue;
    }

    public void CritDamagePercentUp(float upPercernt)
    {
        if (upPercernt <= 0.001f) return;

        CritPercentDamage += CritPercentDamage * upPercernt;
    }
}