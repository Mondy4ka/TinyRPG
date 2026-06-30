using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapUI : MonoBehaviour
{
    [SerializeField] private MobDescription _mobDescriptionPrefab;
    [SerializeField] private VerticalLayoutGroup _mobDescriptionParent;
    [SerializeField] private TMP_Text _locationNameText;
    [SerializeField] private TMP_Text _requireLevelText;
    [SerializeField] private GameObject _descriptionPanel;
    [SerializeField] private Button _enterButton;

    private List<MobDescription> _mobDescriptions = new();

    private void Start()
    {
        SetDescriptionPanelActive(false);
    }

    public void SelectLocation(LocationConfig location)
    {
        if (location == null) return;

        SetDescriptionPanelActive(true);

        _locationNameText.text = location.name;
        _requireLevelText.text = $"Require level: {location.RequireLevel}";

        foreach (var mobDescription in _mobDescriptions)
        {
            Destroy(mobDescription.gameObject);
        }

        _mobDescriptions.Clear();

        foreach (var enemy in location.Enemies)
        {
            CreateMobDescription(enemy.EnemyConfig.Sprite, enemy.Chance * 100);
        }

        InitializeSwitchButton(location);
    }

    private void InitializeSwitchButton(LocationConfig location)
    {
        SetEnterButtonActive(true);

        if (location == LocationManager.Instance.CurrentLocation)
        {
            SetEnterButtonActive(false);
        }

        _enterButton.onClick.RemoveAllListeners();
        _enterButton.onClick.AddListener(() => LocationManager.Instance.SwitchLocation(location));
        _enterButton.onClick.AddListener(() => UIManager.Instance.CanvasesManager.ShowCanvas(CanvasType.Main));
    }

    private void CreateMobDescription(Sprite icon, float chance)
    {
        var mobDescription = Instantiate(_mobDescriptionPrefab, _mobDescriptionParent.transform);
        mobDescription.Initialize(icon, chance);
        _mobDescriptions.Add(mobDescription);
    }

    public void SetEnterButtonActive(bool isActive)
    {
        _enterButton.gameObject.SetActive(isActive);
    }

    public void SetDescriptionPanelActive(bool isActive)
    {
        _descriptionPanel.SetActive(isActive);
    }
}