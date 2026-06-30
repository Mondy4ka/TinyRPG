using System;

[Serializable]
public class PlayerMetrics
{
    public event Action<int> OnPlayerClicksChanged;
    public event Action<int> OnAutoClicksChanged;
    public event Action<int> OnKillsChanged;
    public event Action<float> OnDamageChanged;

    public int TotalPlayerClicks { get; private set; }
    public int TotalAutoClicks { get; private set; }
    public int TotalKills { get; private set; }
    public float TotalDamage { get; private set; }

    public void InitializeUI()
    {
        OnPlayerClicksChanged?.Invoke(TotalPlayerClicks);
        OnAutoClicksChanged?.Invoke(TotalAutoClicks);
        OnKillsChanged?.Invoke(TotalKills);
        OnDamageChanged?.Invoke(TotalDamage);
    }

    public void RecordPlayerClick()
    {
        TotalPlayerClicks++;
        OnPlayerClicksChanged?.Invoke(TotalPlayerClicks);
    }

    public void RecordAutoClick()
    {
        TotalAutoClicks++;
        OnAutoClicksChanged?.Invoke(TotalAutoClicks);
    }

    public void RecordKill()
    {
        TotalKills++;
        OnKillsChanged?.Invoke(TotalKills);
    }

    public void RecordDamage(float damage)
    {
        if (damage <= 0.001f) return;

        TotalDamage += damage;
        OnDamageChanged?.Invoke(TotalDamage);
    }
}
