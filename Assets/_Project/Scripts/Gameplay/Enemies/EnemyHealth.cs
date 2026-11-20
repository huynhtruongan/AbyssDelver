using _Project.Scripts.Gameplay.Enemies;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    private EnemyStats stats;
    private float currentHp;
    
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
    }

    public void TakeDamage(float damage)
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

        currentHp = Mathf.Max(0f, currentHp - damage);
        Debug.Log($"{name} HP: {currentHp}/{MaxHp}", this);

        if (currentHp == 0f)
        {
            Destroy(gameObject);
        }
    }
}