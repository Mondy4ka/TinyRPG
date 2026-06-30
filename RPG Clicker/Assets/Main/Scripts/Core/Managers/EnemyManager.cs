using UnityEngine;

public class EnemyManager : SingletonBehaviour<EnemyManager>
{
    private PlayerProgress _playerProgress;
    private ClickerVFX _clickerVFX;
    private WeightedEnemy[] _enemies;
    private Enemy _enemy;

    public void Initialize(PlayerProgress playerProgress, ClickerVFX clickerVFX, Enemy enemy)
    {
        if (playerProgress == null || clickerVFX == null || enemy == null) return;

        _playerProgress = playerProgress;
        _clickerVFX = clickerVFX;
        _enemy = enemy;

        _enemy.OnDeath += SetupNewEnemy;
        LocationManager.Instance.OnLocationChanged += SetNewEnemies;
    }

    private void OnDisable()
    {
        _enemy.OnDeath -= SetupNewEnemy;
        LocationManager.Instance.OnLocationChanged -= SetNewEnemies;
    }

    private void SetNewEnemies(LocationConfig location)
    {
        _enemies = location.Enemies;
        SetupNewEnemy();
    }

    private void SetupNewEnemy()
    {
        if (_enemy == null || _enemies.Length <= 0) return;

        float totalChance = 0f;

        foreach (var enemy in _enemies)
        {
            if (enemy == null) continue;

            totalChance += enemy.Chance;
        }

        float tryChance = Random.Range(0.00f, totalChance);
        float currentChance = 0f;

        foreach (var enemy in _enemies)
        {
            if (enemy == null) continue;

            currentChance += enemy.Chance;

            if (tryChance <= currentChance)
            {
                EnemyStats newStats = new(enemy.EnemyConfig, _playerProgress.Level);
                newStats.RandomizeStats();

                _enemy.Initialize(newStats);
                _clickerVFX.SetIcon(newStats.EnemyConfig.Sprite);
                return;
            }
        }
    }
}