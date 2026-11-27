using System;
using _Project.Scripts.Gameplay.Enemies;
using _Project.Scripts.Gameplay.Character;

using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    private EnemyStats stats;
    private float currentHp;
    private float _lastDamageTime;
    public int ExperienceReward => stats.ExperienceReward;

    public float CurrentHp => currentHp;
    public float MaxHp => stats.MaxHp;
    public bool IsDead => currentHp <= 0f;

    private void Awake()
    {
        
        stats = GetComponent<EnemyStats>();
        if (stats == null)
        {
            Debug.LogError("EnemyHealth requires EnemyStats on the same GameObject.", this);
            enabled = false;
            return;
        }

        if (stats.MaxHp <= 0f)
        {
            Debug.LogError("Max HP must be greater than zero.", this);
            enabled = false;
            return;
        }

        currentHp = stats.MaxHp;
        _lastDamageTime = Time.time;
    }

    public void TakeDamage(float damage, DamageType damageType)
    {
        if (damage <= 0f)
        {
            Debug.LogError("Damage must be greater than zero.", this);
            return;
        }

        if (currentHp <= 0f)
        {
            return;
        }

        float defense = damageType == DamageType.Physical ? stats.Armor : stats.MagicResistance;
        float finalDamage = damage * 100f / (100f + Mathf.Max(0f, defense));
        currentHp = Mathf.Max(0f, currentHp - finalDamage);
        Debug.Log($"{name} nhận {finalDamage:0.##} {damageType} damage. HP: {currentHp}/{MaxHp}", this);
        _lastDamageTime = Time.time;
        Debug.Log($"{name} HP: {currentHp}/{MaxHp}", this);

        if (currentHp == 0f)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError("Không tìm thấy Player để nhận XP.", this);
            }
            else
            {
                CharacterProgression progression = player.GetComponent<CharacterProgression>();
                if (progression == null)
                {
                    Debug.LogError("Player cần có CharacterProgression để nhận XP.", player);
                }
                else
                {
                    progression.AddExperience(ExperienceReward);
                }
            }

            Destroy(gameObject);
        }
    }

    public void Heal(float amount)
    {
        if (amount <= 0f || IsDead || currentHp >= MaxHp)
        {
            return;
        }

        currentHp = Mathf.Min(MaxHp, currentHp + amount);
    }

    private void Update()
    {
        if (IsDead || currentHp >= MaxHp)
        {
            return;
        }

        if (Time.time - _lastDamageTime < stats.RegenerationDelay)
        {
            return;
        }

        Heal(stats.HpHealPerSecond * Time.deltaTime);
    }
}