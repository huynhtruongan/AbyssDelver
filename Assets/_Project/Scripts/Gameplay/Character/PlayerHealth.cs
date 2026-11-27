using System;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Character
{
    public enum DamageType
    {
        Physical,
        Magical
    }

    public class PlayerHealth : MonoBehaviour
    {
        private CharacterStats stats;
        private float currentHp;
        private float maxHp;
        private float _lastDamageTime;
        public float CurrentHp => currentHp;
        public float MaxHp => stats.MaxHp;
        public float HpHealPerSecond => stats.HpHealPerSecond;
        public bool IsDead => currentHp <= 0f;
        private CharacterProgression _progression;
        private float _lastMaxHp;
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
            _progression = GetComponent<CharacterProgression>();
            if (_progression == null)
            {
                Debug.LogError("PlayerHealth cần CharacterProgression trên cùng GameObject.", this);
                enabled = false;
                return;
            }
            _lastMaxHp = stats.MaxHp;
        }

        public void TakeDamage(float damage, DamageType damageType)
        {
            if (damage <= 0f || IsDead)
                return;
            float defense = damageType == DamageType.Physical ? stats.Armor : stats.MagicResistance;
            float finalDamage = damage * 100f / (100f + Mathf.Max(0f, defense));
            currentHp = Mathf.Max(0f, currentHp - finalDamage);
            _lastDamageTime = Time.time;
            Debug.Log($"Player nhận {damage} damage. HP: {currentHp}/{MaxHp}", this);
            if (IsDead)
            {
                Debug.Log("Player đã bị hạ gục.", this);
            }
        }

        private void HandleProgressionChanged()
        {
            float newMaxHp = stats.MaxHp;
            if (newMaxHp > _lastMaxHp)
            {
                currentHp = newMaxHp;
            }
            _lastMaxHp = newMaxHp;
        }

        private void OnEnable()
        {
            if(_progression!=null)
            {
                _progression.ProgressionChanged += HandleProgressionChanged;
            }
        }
        private void OnDisable()
        {
            if (_progression != null)
            {
                _progression.ProgressionChanged -= HandleProgressionChanged;
            }
        }
        private void Start()
        {
            currentHp = stats.MaxHp;
            _lastDamageTime = Time.time;
        }

        private void Update()
        {
            if (IsDead || currentHp >= stats.MaxHp)
            {
                return;
            }

            if (Time.time - _lastDamageTime < stats.RegenerationDelay)
            {
                return;
            }

            currentHp = Mathf.Min(stats.MaxHp, currentHp + HpHealPerSecond * Time.deltaTime);
        }
    }
}