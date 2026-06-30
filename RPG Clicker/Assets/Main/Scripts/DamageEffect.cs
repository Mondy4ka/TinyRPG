using DG.Tweening;
using TMPro;
using UnityEngine;

public class DamageEffect : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Color _normalColor;
    [SerializeField] private Color _critColor;

    public void Initialize(float damage, bool isCrit)
    {
        if (_text == null) return;

        _text.text = damage.ToString();
        _text.color = isCrit ? _critColor : _normalColor;

        Move();
    }

    private void Move()
    {
        DOTween.Sequence().Append(transform.DOMoveY(transform.position.y + 100.0f, 1.0f))
            .Append(_text.DOFade(0, 1.0f))
            .OnComplete(() => DamageEffectPool.Instance.ReturnToPool(this));
    }
}
