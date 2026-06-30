using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ClickerArea))]
public class ClickerFacade : MonoBehaviour
{
    public ClickerArea ClickerArea { get; private set; }
    public AutoClicker AutoClicker { get; private set; }
    public ClickerVFX ClickerVFX { get; private set; }

    [SerializeField] private float _buttonScaleCoefficient;
    [SerializeField] private float _buttonScaleRevertTime;
    
    public void Initialize(PlayerStatsFacade playerStats)
    {
        var image = GetComponent<Image>();
        ClickerArea = GetComponent<ClickerArea>();

        AutoClicker = new AutoClicker(playerStats);
        ClickerVFX = new ClickerVFX(transform, _buttonScaleCoefficient, _buttonScaleRevertTime, image);
    }

    private void LateUpdate()
    {
        if (AutoClicker == null) return;

        AutoClicker.Update();
    }
}