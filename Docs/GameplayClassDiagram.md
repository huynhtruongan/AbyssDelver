# Gameplay Class Diagrams

Các sơ đồ được chia theo phạm vi để dễ đọc. Chúng phản ánh code hiện tại; những hệ thống chưa triển khai không được xem là class có sẵn.

- [Character / Player](CharacterClassDiagram.md): chỉ số gốc, di chuyển, tấn công và máu của Player.
- [Enemies](EnemyClassDiagram.md): chỉ số gốc, component đọc stats và máu của Enemy.

## Luồng tương tác hiện tại

```mermaid
flowchart LR
    PlayerAttack[PlayerAttack] -->|gửi sát thương| EnemyHealth[EnemyHealth]
    EnemyHealth -->|HP về 0| DestroyEnemy[Hủy Enemy GameObject]
    PlayerHealth[PlayerHealth] -.->|nhận sát thương khi có nguồn gây damage| PlayerDeath[Phát hiện Player bị hạ]
```

`EnemyController`, `DamageCalculator`, kỹ năng, trang bị và progression chưa được triển khai.
