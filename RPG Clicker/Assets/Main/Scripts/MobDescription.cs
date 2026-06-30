using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MobDescription : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TMP_Text _chanceText;

    public void Initialize(Sprite icon, float chance)
    {
        if (_icon == null || _chanceText == null) return;

        _icon.sprite = icon;
        _chanceText.text = chance.ToString() + "%";
    }
}
