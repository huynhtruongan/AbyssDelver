using _Project.Scripts.Gameplay.Character;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Enemies
{
    [CreateAssetMenu(fileName = "EnemyBaseStatsSO", menuName = "Abyss Delver/Enemy Base Stats", order = 0)]
    public class EnemyBaseStatsSO : ScriptableObject
    {
        [SerializeField] private float maxHp = 50f;
        [SerializeField] private float regenerationDelay = 5f;
        [SerializeField] private float hpHealPerSecond = 10f;
        [SerializeField] private float attack = 50f;
        [SerializeField] private float armor = 0f;
        [SerializeField] private float magicResistance = 0f;
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private float attackCooldown = 1f;
        [SerializeField] private int experienceReward;
        [SerializeField] private DamageType damageType = DamageType.Physical;

        public float MaxHp => maxHp;
        public float RegenerationDelay => regenerationDelay;
        public float HpHealPerSecond => hpHealPerSecond;
        public float Attack => attack;
        public float Armor => armor;
        public float MagicResistance => magicResistance;
        public float MoveSpeed => moveSpeed;
        public float AttackCooldown => attackCooldown;
        public int ExperienceReward => experienceReward;
        public DamageType AttackDamageType => damageType;
    }
}