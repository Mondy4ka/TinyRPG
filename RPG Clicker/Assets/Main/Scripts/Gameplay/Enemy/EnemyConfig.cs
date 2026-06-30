using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyConfig", menuName = "Clicker/EnemyConfig")]
public class EnemyConfig : ScriptableObject
{
    public Sprite Sprite;
    [Min(0)] public float MaxHealth;
    [Min(0)] public float ExperiencePercent;
    [Min(0)] public float LevelUpHealthPercent;
    [Min(0)] public float RandomizeHealthPercent;
    public AudioClip DamageAudioClip;
}