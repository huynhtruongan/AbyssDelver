# Enemy Class Diagram

Sơ đồ phần Enemy hiện có trong prototype. Chưa có AI/controller cho di chuyển hoặc tấn công.

```mermaid
classDiagram
    class ScriptableObject {
        <<Unity>>
    }
    class MonoBehaviour {
        <<Unity>>
    }

    class EnemyBaseStatsSO {
        <<ScriptableObject>>
        -float maxHp
        -float attack
        -float armor
        -float magicResistance
        -float moveSpeed
        -float attackCooldown
        -int experienceReward
        +float MaxHp
        +float Attack
        +float Armor
        +float MagicResistance
        +float MoveSpeed
        +float AttackCooldown
        +int ExperienceReward
    }

    class EnemyStats {
        <<MonoBehaviour>>
        -EnemyBaseStatsSO baseStats
        +float MaxHp
        +float Attack
        +float Armor
        +float MagicResistance
        +float MoveSpeed
        +float AttackCooldown
        +int ExperienceReward
    }

    class EnemyHealth {
        <<MonoBehaviour>>
        -EnemyStats stats
        -float currentHp
        +float CurrentHp
        +float MaxHp
        +bool IsDead
        +TakeDamage(float) void
    }

    ScriptableObject <|-- EnemyBaseStatsSO
    MonoBehaviour <|-- EnemyStats
    MonoBehaviour <|-- EnemyHealth

    EnemyStats --> EnemyBaseStatsSO : đọc chỉ số gốc
    EnemyHealth --> EnemyStats : đọc MaxHp
    note for EnemyHealth "currentHp là trạng thái runtime; khởi tạo từ EnemyStats.MaxHp"
```

Asset dữ liệu: `Assets/_Project/ScriptableObjects/Enemies/SlimeStats.asset`.

Enemy prefab có `EnemyStats` và `EnemyHealth`; `EnemyStats` tham chiếu asset `SlimeStats`.
Khi tấn công, `PlayerAttack` ở phần Character gọi `EnemyHealth.TakeDamage()`; quan hệ liên hệ này được thể hiện trong sơ đồ tổng quan.
