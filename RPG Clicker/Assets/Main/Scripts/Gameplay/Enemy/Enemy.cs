using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public event Action OnDeath;
    public event Action<int> OnExperienceCharge;
    public event Action<float, float> OnHealthChanged;

    public EnemyStats Stats => _stats;
    public float Health
    {
        get => _health;
        set
        {
            _health = MathHelper.Round(Mathf.Clamp(value, 0, _stats.MaxHealth));
            OnHealthChanged?.Invoke(_health, _stats.MaxHealth);

            if (_health <= 0.01f)
            {
                OnExperienceCharge?.Invoke(Stats.Experience);
                OnDeath?.Invoke();
            }
        }
    }

    private float _health;
    private EnemyStats _stats;

    public void Initialize(EnemyStats newStats)
    {
        _stats = newStats;
        Health = _stats.MaxHealth;
    }

    public void InitializeUI()
    {
        if (_stats == null) return;

        OnHealthChanged?.Invoke(_health, _stats.MaxHealth);
    }

    public void TakeDamage(float damage)
    {
        Health -= damage;

        SoundManager.Instance.PlaySFX(Stats.EnemyConfig.DamageAudioClip);
    }
}