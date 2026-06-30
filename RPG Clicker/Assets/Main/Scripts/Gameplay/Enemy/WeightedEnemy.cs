using System;
using UnityEngine;

[Serializable]
public class WeightedEnemy
{
    public EnemyConfig EnemyConfig => _enemyConfig;
    public float Chance => _chance;

    [SerializeField] private EnemyConfig _enemyConfig;
    [SerializeField, Range(0.00f, 1.00f)] private float _chance;
}