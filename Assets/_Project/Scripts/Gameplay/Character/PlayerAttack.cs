using System.Collections.Generic;
using UnityEngine;
using _Project.Scripts.Gameplay.Character;
using _Project.Scripts.Gameplay.Weapons;

public class PlayerAttack : MonoBehaviour
{
    private CharacterStats stats;
    [SerializeField] private WeaponDataSO _weapon;
    private WeaponInstance _weaponInstance;
    private float _nextAttackTime;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private Vector2 attackSize = new Vector2(1f, 1f);
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float attackDistance = 1.46f;
    private Camera _mainCamera;

    private void Awake()
    {
        _mainCamera = Camera.main;
        if (_mainCamera == null)
        {
            Debug.LogError("PlayerAttack needs a Camera tagged MainCamera.", this);
            enabled = false;
            return;
        }

        stats = GetComponent<CharacterStats>();
        if (stats == null)
        {
            Debug.LogError(
                "PlayerAttack requires a CharacterStats component on the same GameObject.", this
            );
            enabled = false;
            return;
        }

        if (attackPoint == null)
        {
            Debug.LogError("Assign an attack point to PlayerAttack.", this);
            enabled = false;
            return;
        }

        if (stats.Attack <= 0f)
        {
            Debug.LogError("Attack damage must be greater than zero.", this);
            enabled = false;
            return;
        }

        if (enemyLayer.value == 0)
        {
            Debug.LogError("Assign the Enemy layer to PlayerAttack's enemy layer mask.", this);
            enabled = false;
        }
        if (_weapon == null)
        {
            Debug.LogError("Assign a WeaponDataSO to PlayerAttack.", this);
            enabled = false;
            return;
        }

        _weaponInstance = WeaponInstance.Create(_weapon, stats.Lucky);
        Debug.Log(
            $"Nhận {_weaponInstance.Data.WeaponName}: " +
            $"Crit Rate +{_weaponInstance.CriticalRateBonus}, " +
            $"Crit Damage +{_weaponInstance.CriticalDamageBonus}",
            this
        );
    }

    private void Update()
    {
        AimAtMouse();
        if (Input.GetButtonDown("Fire1"))
        {
            Attack();
        }
    }

    private void AimAtMouse()
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = Mathf.Abs(_mainCamera.transform.position.z - transform.position.z);
        Vector3 mouseWorldPosition = _mainCamera.ScreenToWorldPoint(mousePosition);
        Vector2 aimDirection = mouseWorldPosition - transform.position;

        if (aimDirection.sqrMagnitude < 0.0001f)
        {
            return;
        }

        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        attackPoint.position = transform.position + (Vector3)(aimDirection.normalized * attackDistance);
        attackPoint.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Attack()
    {
        WeaponDataSO weaponData = _weaponInstance.Data;
        float attacksPerSecond = weaponData.AttackSpeed * stats.AttackSpeed;
        if (attacksPerSecond <= 0f || Time.time < _nextAttackTime) return;
        
        _nextAttackTime = Time.time + 1f / attacksPerSecond;
        
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            attackPoint.position,
            attackSize,
            attackPoint.eulerAngles.z,
            enemyLayer);

        if (hits.Length == 0) return;

        HashSet<EnemyHealth> damagedEnemies = new HashSet<EnemyHealth>();
        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemyHealth = hit.GetComponentInParent<EnemyHealth>();
            if (enemyHealth == null || !damagedEnemies.Add(enemyHealth))
            {
                continue;
            }

            float damage = stats.Attack + weaponData.AttackBonus;
            float criticalRate = Mathf.Clamp(stats.CriticalRate+_weaponInstance.CriticalRateBonus, 0f, 100f);
            bool isCritical = Random.Range(0f, 100f) < criticalRate;
            if (isCritical)
            {
                float criticalDamage = Mathf.Max(0f,stats.CriticalDamage+_weaponInstance.CriticalDamageBonus);
                damage *= 1 + criticalDamage/100f;
                
            }
            enemyHealth.TakeDamage(damage,weaponData.DamageType);
            Debug.Log(
                $"{weaponData.WeaponName}: {damage:0.##} {weaponData.DamageType} damage" +
                (isCritical ? " (CRITICAL)" : ""),
                this
            );
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
        {
            return;
        }

        Matrix4x4 previousMatrix = Gizmos.matrix;
        Gizmos.matrix = Matrix4x4.TRS(
            attackPoint.position,
            Quaternion.Euler(0f, 0f, attackPoint.eulerAngles.z),
            Vector3.one
        );
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(attackSize.x, attackSize.y, 0f));
        Gizmos.matrix = previousMatrix;
    }
}