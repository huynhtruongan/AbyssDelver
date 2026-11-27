using System;
using _Project.Scripts.Gameplay.Character;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.Gameplay.UI
{
    public class CharacterProgressionUI : MonoBehaviour
    {
        [SerializeField] private CharacterProgression _progression;
        [SerializeField] private Slider _expSlider;
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private TextMeshProUGUI _experienceText;

        private void Awake()
        {
            if (_progression == null || _levelText == null || _experienceText == null || _expSlider == null)
            {
                Debug.LogError(
                    "CharacterProgressionUI cần CharacterProgression, hai Text và Slider.",
                    this
                );
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_progression == null)
            {
                return;
            }
            _progression.ProgressionChanged += UpdateUI;
            UpdateUI();
        }

        private void OnDisable()
        {
            if( _progression != null )
            {
                _progression.ProgressionChanged -= UpdateUI;
            }
        }

        private void UpdateUI()
        {
            _levelText.text = $"Level: {_progression.Level}/{_progression.MaxLevel}";
            _expSlider.minValue = 0;

            if (_progression.IsMaxLevel)
            {
                _experienceText.text = "XP: MAX";
                _expSlider.maxValue = 1;
                _expSlider.value = 1;
                return;
            }
            _experienceText.text = $"XP: {_progression.CurrentExperience}/{_progression.ExperienceToNextLevel}";
            
            _expSlider.maxValue = _progression.ExperienceToNextLevel;
            _expSlider.value = _progression.CurrentExperience;
        }
    }
}