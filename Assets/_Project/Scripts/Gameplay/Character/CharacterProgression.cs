using UnityEngine;

namespace _Project.Scripts.Gameplay.Character
{
    [DefaultExecutionOrder(-200)]
    public class CharacterProgression : MonoBehaviour
    {
        private const string LevelKey = "AbyssDelver.Character.Level";
        private const string ExperienceKey = "AbyssDelver.Character.Experience";
        public int Level { get; private set; } = 1;
        public int CurrentExperience { get; private set; }

        public int ExperienceToNextLevel => Level * 100;

        private void Awake()
        {
            Level = Mathf.Max(1, PlayerPrefs.GetInt(LevelKey, 1));
            CurrentExperience = Mathf.Max(0, PlayerPrefs.GetInt(ExperienceKey, 0));
            Debug.Log($"Level: {Level}, XP: {CurrentExperience}, cần lên cấp: {ExperienceToNextLevel}");
        }

        public void AddExperience(int amount)
        {
            if (amount <= 0) return;
            CurrentExperience += amount;
            while (CurrentExperience >= ExperienceToNextLevel)
            {
                CurrentExperience -= ExperienceToNextLevel;
                Level++;
                Debug.Log($"Lên Level {Level}!");
            }

            PlayerPrefs.SetInt(LevelKey, Level);
            PlayerPrefs.SetInt(ExperienceKey, CurrentExperience);
            PlayerPrefs.Save();
            Debug.Log(
                $"Nhận {amount} XP. XP hiện tại: {CurrentExperience}/{ExperienceToNextLevel}"
            );
        }
    }
}