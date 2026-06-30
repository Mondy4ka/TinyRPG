using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : SingletonBehaviour<UIManager>
{
    public CanvasesManager CanvasesManager { get; private set; }
    public SkillTreeUI SkillTreeUI { get; private set; }
    public EnemyUI EnemyUI { get; private set; }
    public PlayerStatsUI PlayerStatsUI { get; private set; }
    public MapUI MapUI => _mapUI;

    [Header("TotalSettings")]
    [SerializeField] private float _indicatiorAnimationTime;

    [Header("MainUI")]
    [SerializeField] private Canvas _mainCanvas;
    [SerializeField] private Button _skillTreeButton;
    [SerializeField] private Button _achievmentsButton;
    [SerializeField] private Button[] _backToMainButtons;

    [Header("EnemyUI")]
    [SerializeField] private TMP_Text _enemyHealthIndicatorText;
    [SerializeField] private Image _enemyHealthIndicator;

    [Header("PlayerStatsUI")]
    [SerializeField] private TMP_Text _levelIndicatorText;
    [SerializeField] private TMP_Text _experienceIndicatorText;
    [SerializeField] private Image _experienceIndicator;

    [Header("AchivmentsUI")]
    [SerializeField] private Canvas _achivmentsCanvas;

    [Header("SkillTreeUI")]
    [SerializeField] private Canvas _skillTreeCanvas;
    [SerializeField] private GameObject _skillDescriptionPanel;
    [SerializeField] private TMP_Text _skillDescriptionText;
    [SerializeField] private TMP_Text _skillNameText;
    [SerializeField] private TMP_Text _skillPointsIndicator;
    [SerializeField] private TMP_Text _requireSkillPointsIndicator;

    [Header("MapUI")]
    [SerializeField] private MapUI _mapUI;
    [SerializeField] private Canvas _mapCanvas;
    [SerializeField] private Button _mapButton;


    public void Initialize(PlayerStatsFacade playerStats, Enemy enemy)
    {
        CanvasesManager = new(_mainCanvas, _achivmentsCanvas, _skillTreeCanvas, _mapCanvas);
        SkillTreeUI = new(_skillDescriptionPanel, _skillDescriptionText, _skillNameText, _skillPointsIndicator, _requireSkillPointsIndicator);
        EnemyUI = new(_enemyHealthIndicatorText, _enemyHealthIndicator, _indicatiorAnimationTime);
        PlayerStatsUI = new(_levelIndicatorText, _experienceIndicatorText, _experienceIndicator, _indicatiorAnimationTime);

        InitializeButtons();
        InitializeUI(playerStats, enemy);

        CanvasesManager.ShowCanvas(CanvasType.Main);
    }

    public void InitializeUI(PlayerStatsFacade playerStats, Enemy enemy)
    {
        SkillTreeUI.Initialize(playerStats);
        EnemyUI.Initialize(enemy);
        PlayerStatsUI.Initialize(playerStats);
    }

    public void InitializeButtons()
    {
        _skillTreeButton.onClick.AddListener(() => CanvasesManager.ShowCanvas(CanvasType.SkillTree));
        _achievmentsButton.onClick.AddListener(() => CanvasesManager.ShowCanvas(CanvasType.Achievments));
        _mapButton.onClick.AddListener(() => CanvasesManager.ShowCanvas(CanvasType.Map));
        _mapButton.onClick.AddListener(() => MapUI.SetDescriptionPanelActive(false));
        _mapButton.onClick.AddListener(() => MapUI.SetEnterButtonActive(true));

        foreach (var button in _backToMainButtons)
        {
            button.onClick.AddListener(() => CanvasesManager.ShowCanvas(CanvasType.Main));
        }
    }
}