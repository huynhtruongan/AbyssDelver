using UnityEngine;

namespace _Project.Scripts.Gameplay.Character
{
    public class PlayerHealth : MonoBehaviour
    {
        private CharacterStats stats;
        private float currentHp;
        public float CurrentHp => currentHp;
        public float MaxHp => stats.MaxHp;
        public bool IsDead => currentHp <= 0f;

        private void Awake()
        {
            stats = GetComponent<CharacterStats>();
            if (stats == null)
            {
                Debug.LogError("PlayerHealth needs CharacterStats on the same GameObject.");
                enabled = false;
                return;
            }

            if (stats.MaxHp <= 0f)
            {
                Debug.LogError("Character Max HP must be greater than zero.", this);
                enabled = false;
                return;
            }
            currentHp = stats.MaxHp;
            
        }

        public void TakeDamage(float damage)
        {
            if(damage <= 0f|| IsDead)
                return;
            currentHp = Mathf.Max(0f,currentHp - damage);
            Debug.Log($"Player nhận {damage} damage. HP: {currentHp}/{MaxHp}", this);
            if (IsDead)
            {
                Debug.Log("Player đã bị hạ gục.", this);
            }
        }
    }
}