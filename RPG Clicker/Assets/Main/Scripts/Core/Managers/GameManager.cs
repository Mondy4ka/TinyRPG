using UnityEngine;
using UnityEngine.EventSystems;

public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private PlayerStatsFacade _playerStats;
    [SerializeField] private ClickerFacade _clicker;
    [SerializeField] private Enemy _enemy;

    private const float MIN_CRIT_CHANCE = 0.00f;
    private const float MAX_CRIT_CHANCE = 1.00f;

    protected override void Awake()
    {
        base.Awake();

        _playerStats.Initialize();
        _clicker.Initialize(_playerStats);

        UIManager.Instance.Initialize(_playerStats, _enemy);
        EnemyManager.Instance.Initialize(_playerStats.PlayerProgress, _clicker.ClickerVFX, _enemy);
        SkillTreeManager.Instance.Initialize(_playerStats);
        AchievementsManager.Instance.Initialize(_playerStats);
        LocationManager.Instance.Initialize(_playerStats.PlayerProgress);
        DamageEffectPool.Instance.InitializePool();
    }

    private void Start()
    {
        LocationManager.Instance.InitializeStartLocation();
        _playerStats.InitializeUI();
        _enemy.InitializeUI();

        _clicker.ClickerArea.OnClick += (eventData) => _playerStats.PlayerMetrics.RecordPlayerClick();
        _clicker.AutoClicker.OnClick += _playerStats.PlayerMetrics.RecordAutoClick;
        _enemy.OnDeath += _playerStats.PlayerMetrics.RecordKill;

        _clicker.ClickerArea.OnClick += (eventData) => _clicker.ClickerVFX.RandomScaleButton();
        _clicker.AutoClicker.OnClick += _clicker.ClickerVFX.RandomScaleButton;
        _clicker.ClickerArea.OnClick += OnClick;
        _clicker.AutoClicker.OnClick += OnAutoClick;
        _enemy.OnExperienceCharge += AddPlayerExperience;
    }

    private void OnDisable()
    {
        _clicker.ClickerArea.OnClick -= (eventData) => _playerStats.PlayerMetrics.RecordPlayerClick();
        _clicker.AutoClicker.OnClick -= _playerStats.PlayerMetrics.RecordAutoClick;
        _enemy.OnDeath -= _playerStats.PlayerMetrics.RecordKill;

        _clicker.ClickerArea.OnClick -= (eventData) => _clicker.ClickerVFX.RandomScaleButton();
        _clicker.AutoClicker.OnClick -= _clicker.ClickerVFX.RandomScaleButton;
        _clicker.ClickerArea.OnClick -= OnClick;
        _clicker.AutoClicker.OnClick -= OnAutoClick;
        _enemy.OnExperienceCharge -= AddPlayerExperience;
    }

    private void AddPlayerExperience(int exp)
    {
        _playerStats.PlayerProgress.AddExperience(exp);
    }

    private void OnClick(PointerEventData eventData)
    {
        float randomCritValue = Random.Range(MIN_CRIT_CHANCE, MAX_CRIT_CHANCE);
        float damage = _playerStats.PlayerCombatStats.Damage;
        bool isCrit = false;

        if (_playerStats.PlayerCombatStats.CritChance > randomCritValue)
        {
            damage += MathHelper.Round(_playerStats.PlayerCombatStats.Damage * _playerStats.PlayerCombatStats.CritPercentDamage);
            isCrit = true;
        }

        _enemy.TakeDamage(damage);
        _playerStats.PlayerMetrics.RecordDamage(damage);

        var effectPosition = MathHelper.RandomizeVector2(eventData.position, 15);
        _clicker.ClickerVFX.ShowDamageEffect(damage, effectPosition, isCrit);
    }

    private void OnAutoClick()
    {
        var damage = _playerStats.PlayerAutoClickerStats.AutoClickerDamage;

        _enemy.TakeDamage(damage);
        _playerStats.PlayerMetrics.RecordDamage(damage);

        var effectPosition = MathHelper.RandomizeVector2(_clicker.transform.position, 25);
        _clicker.ClickerVFX.ShowDamageEffect(damage, effectPosition);
    }
}