using _Project.Scripts.Gameplay.Character;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.Gameplay.UI
{
    public class PlayerHealthBar : MonoBehaviour
    {
        [SerializeField] private PlayerHealth _playerHealth;
        [SerializeField] private Slider _hpSlider;

        private void Start()
        {
            if (_playerHealth == null || _hpSlider == null)
            {
                Debug.LogError("PlayerHealthBar cần được gán PlayerHealth và Slider trong Inspector.", this);
                enabled = false;
                return;
            }

            _hpSlider.minValue = 0f;
            _hpSlider.maxValue = 1f;
            UpdateHealthBar();
        }

        private void Update()
        {
            UpdateHealthBar();
        }

        private void UpdateHealthBar()
        {
            _hpSlider.value = _playerHealth.CurrentHp / _playerHealth.MaxHp;
        }
    }
}