using System;

[Serializable]
public class PlayerProgress
{
    public event Action<int> OnLevelChanged;
    public event Action<int> OnSkillPointsChanged;
    public event Action<int, int> OnExperienceChanged;

    public int Level
    {
        get => _level;
        set
        {
            _level = Math.Max(value, 0);
            OnLevelChanged?.Invoke(_level);
        }
    }
    public int Experience
    {
        get => _experience;
        set
        {
            _experience = Math.Max(value, 0);

            if (_experience >= _experienceToUpLevel)
            {
                LevelUp();
            }

            OnExperienceChanged?.Invoke(_experience, _experienceToUpLevel);
        }
    }
    public int SkillPoints
    {
        get => _skillPoints;
        set
        {
            _skillPoints = Math.Max(value, 0);
            OnSkillPointsChanged?.Invoke(_skillPoints);
        }
    }

    private int _experienceToUpLevel;
    private float _experienceToUpLevelCoefficient;

    private int _level = 1;
    private int _experience = 0;
    private int _skillPoints = 0;

    public PlayerProgress(int experienceToUpLevel, float experienceToUpLevelCoefficient)
    {
        _experienceToUpLevel = experienceToUpLevel;
        _experienceToUpLevelCoefficient = experienceToUpLevelCoefficient;
    }

    public void InitializeUI()
    {
        OnLevelChanged?.Invoke(_level);
        OnSkillPointsChanged?.Invoke(_skillPoints);
        OnExperienceChanged?.Invoke(_experience, _experienceToUpLevel);
    }

    public void AddExperience(int experience)
    {
        if (experience < 0) return;

        Experience += experience;
    }

    public void LevelUp()
    {
        Experience -= _experienceToUpLevel;
        Level++;

        _experienceToUpLevel += (int)(_experienceToUpLevel * _experienceToUpLevelCoefficient);

        AddSkillPoint(1);
    }

    public void AddSkillPoint(int count)
    {
        if (count < 0) return;

        SkillPoints += count;
    }

    public bool TryUseSkillPoint(int count)
    {
        if (SkillPoints < count) return false;

        SkillPoints -= count;

        return true;
    }
}