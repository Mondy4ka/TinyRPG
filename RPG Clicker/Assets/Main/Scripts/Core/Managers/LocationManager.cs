using System;
using UnityEngine;
using UnityEngine.UI;

public class LocationManager : SingletonBehaviour<LocationManager>
{
    public event Action<LocationConfig> OnLocationChanged;

    public LocationConfig CurrentLocation => _currentLocation;

    [SerializeField] private Image _background;
    [SerializeField] private LocationConfig[] _locations;

    private PlayerProgress _progress;
    private LocationConfig _currentLocation;

    public void Initialize(PlayerProgress progress)
    {
        _progress = progress;
    }

    public void InitializeStartLocation()
    {
        SwitchLocation(_locations[0]);
    }

    public void SwitchLocation(LocationConfig newLocation)
    {
        if (_currentLocation == newLocation || newLocation.IsAvailable(_progress) == false) return;

        _currentLocation = newLocation;
        _background.sprite = _currentLocation.Background;
        OnLocationChanged?.Invoke(newLocation);
    }
}