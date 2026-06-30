using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ClickerVFX
{
    private Transform _clickerTransform;
    private float _scaleCoefficient;
    private float _revertScaleTime;
    private Image _icon;

    private Tween _currentTween;
    private Vector2 _standartScale;

    public ClickerVFX(Transform clickerTransform, float scaleCoefficient, float revertScaleTime, Image icon)
    {
        _clickerTransform = clickerTransform;
        _scaleCoefficient = scaleCoefficient;
        _revertScaleTime = revertScaleTime;
        _icon = icon;

        _standartScale = _clickerTransform.localScale;
    }

    public void SetIcon(Sprite newIcon)
    {
        if (_icon == null) return;

        _icon.sprite = newIcon;
    }

    public void RandomScaleButton()
    {
        Vector2 newScale = new(
            Random.Range(_standartScale.x - _scaleCoefficient, _standartScale.x + _scaleCoefficient),
            Random.Range(_standartScale.y - _scaleCoefficient, _standartScale.y + _scaleCoefficient));

        _clickerTransform.localScale = newScale;

        RevertScale();
    }

    public void ShowDamageEffect(float damage, Vector2 effectPosition, bool isCrit = false)
    {
        DamageEffectPool.Instance.ShowDamage(damage, effectPosition, isCrit);
    }

    public void RevertScale()
    {
        _currentTween.Kill();
        _currentTween = _clickerTransform.DOScale(_standartScale, _revertScaleTime);
    }
}