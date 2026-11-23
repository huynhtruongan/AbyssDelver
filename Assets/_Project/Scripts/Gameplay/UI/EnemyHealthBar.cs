using UnityEngine;
using UnityEngine.UI;
namespace _Project.Scripts.Gameplay.UI
{
    public class EnemyHealthBar : MonoBehaviour
    {
        [SerializeField] private EnemyHealth _enemyHealth;
        [SerializeField] private Slider _hpSlider;

        private void Start()
        {
            if (_enemyHealth == null || _hpSlider == null)
            {
                Debug.LogError("EnemyHealthBar cần được gán EnemyHealth và Slider.", this);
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
            _hpSlider.value = _enemyHealth.CurrentHp/_enemyHealth.MaxHp;
        }
    }
}