using UnityEngine;

[CreateAssetMenu(fileName = "New AchivmentConfig", menuName = "Clicker/AchievmentConfig")]
public class AchievmentConfig : ScriptableObject
{
    public Sprite Icon;
    public string Name;
    public string Description;

    [SerializeReference] public AchievmentObjective Objective;

    [ContextMenu("Set Damage Objective")]
    public void SetDamageObjective()
    {
        Objective = new DamageObjective { Objective = 1 };
        GenerateDescription();
    }

    [ContextMenu("Set Kills Objective")]
    public void SetKillsObjective()
    {
        Objective = new KillsObjective { Objective = 1 };
        GenerateDescription();
    }

    [ContextMenu("Set Level Objective")]
    public void SetLevelObjective()
    {
        Objective = new LevelObjective { Objective = 1 };
        GenerateDescription();
    }

    [ContextMenu("Set Clicks Objective")]
    public void SetClicksObjective()
    {
        Objective = new PlayerClicksObjective { Objective = 1 };
        GenerateDescription();
    }

    [ContextMenu("Set Auto-Clicks Objective")]
    public void SetAutoClicksObjective()
    {
        Objective = new AutoClicksObjective { Objective = 1 };
        GenerateDescription();
    }

    public void GenerateDescription()
    {
        if (Objective == null) return;

        Description = Objective.GetDescription();
    }
}