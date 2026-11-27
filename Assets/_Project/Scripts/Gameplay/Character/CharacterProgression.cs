using UnityEngine;
using System;
namespace _Project.Scripts.Gameplay.Character
{
    [DefaultExecutionOrder(-200)]
    public class CharacterProgression : MonoBehaviour
    {
        [SerializeField] private CharacterBaseStatsSO baseStats;
        private const string LevelKey = "AbyssDelver.Character.Level";
        private const string ExperienceKey = "AbyssDelver.Character.Experience";
        public int Level { get; private set; } = 1;
        public int CurrentExperience { get; private set; }
        public int MaxLevel => baseStats.MaxLevel;
        public bool IsMaxLevel => Level >= MaxLevel;
        
        public int ExperienceToNextLevel => IsMaxLevel ? 0 : Level * 100;
        public event Action ProgressionChanged;

        private void Awake()
        {
           
            if (baseStats == null || baseStats.MaxLevel < 1)
            {
                Debug.LogError("CharacterProgression cần CharacterBaseStatsSO có Max Level hợp lệ.", this);
                enabled = false;
                return;
            }
            
            Level = Mathf.Clamp(PlayerPrefs.GetInt(LevelKey, 1),1,MaxLevel);
            CurrentExperience = IsMaxLevel ? 0 : Mathf.Max(0, PlayerPrefs.GetInt(ExperienceKey, 0));
            ProgressionChanged?.Invoke();
            Debug.Log($"Level: {Level}, XP: {CurrentExperience}, cần lên cấp: {ExperienceToNextLevel}");
        }

        public void AddExperience(int amount)
        {
            if (amount <= 0||IsMaxLevel) return;
            CurrentExperience += amount;
            while (!IsMaxLevel && CurrentExperience >= ExperienceToNextLevel)
            {
                CurrentExperience -= ExperienceToNextLevel;
                Level++;
                Debug.Log($"Lên Level {Level}!");
            }

            if (IsMaxLevel)
            {
                CurrentExperience = 0;
            }
            PlayerPrefs.SetInt(LevelKey, Level);
            PlayerPrefs.SetInt(ExperienceKey, CurrentExperience);
            PlayerPrefs.Save();
            ProgressionChanged?.Invoke();
            Debug.Log(
                $"Nhận {amount} XP. XP hiện tại: {CurrentExperience}/{ExperienceToNextLevel}"
            );
        }
    }
}