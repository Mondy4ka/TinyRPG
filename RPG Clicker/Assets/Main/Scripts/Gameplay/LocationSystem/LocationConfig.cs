using UnityEngine;

[CreateAssetMenu(fileName = "New LocationConfig", menuName = "Clicker/LocationConfig")]
public class LocationConfig : ScriptableObject
{
    public string Name;
    public Sprite Background;
    public int RequireLevel;
    public WeightedEnemy[] Enemies;

    public bool IsAvailable(PlayerProgress playerProgress)
    {
        return playerProgress.Level >= RequireLevel;
    }
}