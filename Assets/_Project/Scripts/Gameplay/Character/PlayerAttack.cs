using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private CharacterStats stats;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private Vector2 attackSize = new Vector2(1f, 1f);
    [SerializeField] private LayerMask enemyLayer;

    private void Awake()
    {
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

        
    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Attack();
        }
    }

    private void Attack()
    {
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
            if ( enemyHealth!= null&& damagedEnemies.Add(enemyHealth))
            {
                Debug.Log("Tấn công " + hits.Length + " enemy");
                enemyHealth.TakeDamage(stats.Attack);
            }
            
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