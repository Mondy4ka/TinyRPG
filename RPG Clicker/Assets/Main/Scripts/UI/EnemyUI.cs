using DG.Tweening;
using TMPro;
using UnityEngine.UI;

public class EnemyUI
{
    private TMP_Text _healthIndicatorText;
    private Image _healthIndicator;
    private float _indicatiorAnimationTime;

    public EnemyUI(TMP_Text enemyHealthText, Image enemyHealthIndicator, float indicatiorAnimationTime)
    {
        _healthIndicator = enemyHealthIndicator;
        _healthIndicatorText = enemyHealthText;
        _indicatiorAnimationTime = indicatiorAnimationTime;
    }

    public void Initialize(Enemy enemy)
    {
        enemy.OnHealthChanged += UpdateHealthIndicator;
    }

    public void UpdateHealthIndicator(float enemyHealth, float maxEnemyHealth)
    {
        if (_healthIndicator == null || _healthIndicatorText == null) return;

        _healthIndicatorText.text = $"{enemyHealth} / {maxEnemyHealth}";
        _healthIndicator.DOFillAmount(enemyHealth / maxEnemyHealth, _indicatiorAnimationTime);
    }
}
