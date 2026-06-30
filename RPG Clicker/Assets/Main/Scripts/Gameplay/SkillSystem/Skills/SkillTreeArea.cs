using UnityEngine;
using UnityEngine.EventSystems;

public class SkillTreeArea : MonoBehaviour, IDragHandler
{
    [SerializeField] private float _maxXPosition;
    [SerializeField] private float _maxYPosition;

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 newPosition = (Vector2)transform.localPosition + eventData.delta;

        newPosition.x = Mathf.Clamp(newPosition.x, - _maxXPosition, _maxXPosition);
        newPosition.y = Mathf.Clamp(newPosition.y, -_maxYPosition, _maxYPosition);

        transform.localPosition = newPosition;
    }
}