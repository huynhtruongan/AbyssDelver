using _Project.Scripts.Gameplay.Character;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace _Project.Scripts.Gameplay.UI
{
    public class PlayerHealthBar : MonoBehaviour
    {
        [SerializeField] private PlayerHealth _playerHealth;
        [SerializeField] private Slider _hpSlider;
        [SerializeField] private TextMeshProUGUI _hpText;
        

        private void Start()
        {
            if (_playerHealth == null || _hpSlider == null || _hpText == null)
            {
                Debug.LogError("PlayerHealthBar cần được gán PlayerHealth và Slider, text HP trong Inspector.", this);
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
            _hpText.text = $"HP: {_playerHealth.CurrentHp:0}/{_playerHealth.MaxHp:0}";
        }
    }
}