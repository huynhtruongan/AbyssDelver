# Character / Player Class Diagram

Sơ đồ phần Player hiện có trong prototype.

```mermaid
classDiagram
    class ScriptableObject {
        <<Unity>>
    }
    class MonoBehaviour {
        <<Unity>>
    }
    class Rigidbody2D {
        <<Unity>>
    }
    class Transform {
        <<Unity>>
    }
    class Collider2D {
        <<Unity>>
    }
    class LayerMask {
        <<Unity>>
    }

    class CharacterBaseStatsSO {
        <<ScriptableObject>>
        -float maxHp
        -float attack
        -float armor
        -float magicResistance
        -float moveSpeed
        -float dashCooldown
        -float attackSpeed
        -float lucky
        -float critRate
        -float critDamage
        +float MaxHp
        +float Attack
        +float Armor
        +float MagicResistance
        +float MoveSpeed
        +float DashCooldown
        +float AttackSpeed
        +float Lucky
        +float CriticalRate
        +float CriticalDamage
    }

    class CharacterStats {
        <<MonoBehaviour>>
        -CharacterBaseStatsSO baseStats
        +float MaxHp
        +float Attack
        +float Armor
        +float MagicResistance
        +float MoveSpeed
        +float DashCooldown
        +float AttackSpeed
        +float Lucky
        +float CriticalRate
        +float CriticalDamage
    }

    class PlayerMovement {
        <<MonoBehaviour>>
        -Vector2 direction
        -Rigidbody2D rb
        -CharacterStats stats
        +Update() void
        +FixedUpdate() void
    }

    class PlayerAttack {
        <<MonoBehaviour>>
        -CharacterStats stats
        -Transform attackPoint
        -Vector2 attackSize
        -LayerMask enemyLayer
        -Attack() void
    }

    class PlayerHealth {
        <<MonoBehaviour>>
        -CharacterStats stats
        -float currentHp
        +float CurrentHp
        +float MaxHp
        +bool IsDead
        +TakeDamage(float) void
    }

    ScriptableObject <|-- CharacterBaseStatsSO
    MonoBehaviour <|-- CharacterStats
    MonoBehaviour <|-- PlayerMovement
    MonoBehaviour <|-- PlayerAttack
    MonoBehaviour <|-- PlayerHealth

    CharacterStats --> CharacterBaseStatsSO : đọc chỉ số gốc
    PlayerMovement --> CharacterStats : đọc MoveSpeed
    PlayerMovement --> Rigidbody2D : di chuyển Player
    PlayerAttack --> CharacterStats : đọc Attack
    PlayerAttack --> Collider2D : truy vấn vùng đánh
    PlayerAttack --> LayerMask : lọc Enemy
    PlayerAttack --> Transform : dùng attack point
    PlayerHealth --> CharacterStats : đọc MaxHp

    note for PlayerHealth "currentHp là trạng thái runtime; khởi tạo từ CharacterStats.MaxHp"
```

Asset dữ liệu: `Assets/_Project/ScriptableObjects/Characters/PlayerBaseStats.asset`.

Player GameObject có `CharacterStats`, `PlayerMovement`, `PlayerAttack` và `PlayerHealth`; `CharacterStats` tham chiếu asset chỉ số gốc.
