using System;

[Serializable]
public class PlayerAutoClickerStats
{
    public event Action<float> OnAutoClickerDamageChanged;
    public event Action<float> OnAutoClickerRateChanged;

    public float AutoClickerDamage
    {
        get => _autoClickerDamage;
        set
        {
            _autoClickerDamage = MathHelper.Round(Math.Max(value, 0));
            OnAutoClickerDamageChanged?.Invoke(_autoClickerDamage);
        }
    }
    public float AutoClickerRate
    {
        get => _autoClickerRate;
        set
        {
            _autoClickerRate = MathHelper.Round(Math.Max(value, 0));
            OnAutoClickerRateChanged?.Invoke(_autoClickerRate);
        }
    }

    private float _autoClickerDamage = 1;
    private float _autoClickerRate = 0;

    public void InitializeUI()
    {
        OnAutoClickerDamageChanged?.Invoke(_autoClickerDamage);
        OnAutoClickerRateChanged?.Invoke(_autoClickerRate);
    }

    public void AutoClickerRateUp(float upValue)
    {
        if (upValue <= 0.001f) return;

        AutoClickerRate += upValue;
    }

    public void AutoClickerDamageUp(float upValue)
    {
        if (upValue <= 0.001f) return;

        AutoClickerDamage += upValue;
    }
}