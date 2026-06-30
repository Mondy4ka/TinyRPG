using System;
using UnityEngine;

[Serializable]
public class EnemyStats
{
    public float MaxHealth { get; private set; }
    public int Experience { get; private set; }
    public EnemyConfig EnemyConfig { get; private set; }

    public EnemyStats(EnemyConfig config, int playerLevel)
    {
        float upHealth = config.MaxHealth * config.LevelUpHealthPercent * playerLevel;

        EnemyConfig = config;
        MaxHealth = MathHelper.Round(config.MaxHealth + upHealth);
        Experience = (int)(MaxHealth * config.ExperiencePercent);
    }

    public void RandomizeStats()
    {
        var healthVariance = MaxHealth * EnemyConfig.RandomizeHealthPercent;
        var newHealth = UnityEngine.Random.Range(MaxHealth - healthVariance, MaxHealth + healthVariance);

        MaxHealth = Mathf.Round(newHealth);
        Experience = (int)(MaxHealth * EnemyConfig.ExperiencePercent);
    }
}