using System.Collections.Generic;
using UnityEngine;

public class DamageEffectPool : SingletonBehaviour<DamageEffectPool>
{
    [SerializeField] private DamageEffect _effectPrefab;
    [SerializeField] private int _poolSize = 20;

    private Queue<DamageEffect> _pool = new();

    public void InitializePool()
    {
        for (int i = 0; i < _poolSize; i++)
        {
            var effect = Instantiate(_effectPrefab, UIManager.Instance.CanvasesManager.Canvases[CanvasType.Main].transform);
            effect.gameObject.SetActive(false);
            _pool.Enqueue(effect);
        }
    }

    public void ShowDamage(float damage, Vector3 position, bool isCritical = false)
    {
        if (_pool.Count == 0)
        {
            var newEffect = Instantiate(_effectPrefab, UIManager.Instance.CanvasesManager.Canvases[CanvasType.Main].transform);
            newEffect.gameObject.SetActive(false);
            _pool.Enqueue(newEffect);
        }

        var effect = _pool.Dequeue();

        effect.gameObject.SetActive(true);
        effect.transform.position = position;
        effect.Initialize(damage, isCritical);
    }

    public void ReturnToPool(DamageEffect effect)
    {
        effect.gameObject.SetActive(false);
        _pool.Enqueue(effect);
    }
}