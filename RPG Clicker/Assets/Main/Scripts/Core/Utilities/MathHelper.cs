using System;
using UnityEngine;

public static class MathHelper
{
    public static float Round(float value) => MathF.Round(value, 2);

    public static Vector2 RandomizeVector2(Vector2 basicVector, float randomizeValue) => new(
            UnityEngine.Random.Range(basicVector.x - randomizeValue, basicVector.x + randomizeValue),
            UnityEngine.Random.Range(basicVector.y - randomizeValue, basicVector.y + randomizeValue));
}