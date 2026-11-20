using UnityEngine;


    [CreateAssetMenu(fileName = "CharacterBaseStats", menuName = "Abyss Delver/Character Base Stats", order = 0)]
    public class CharacterBaseStatsSO : ScriptableObject
    {
        [SerializeField] private float maxHp = 100f;
        [SerializeField] private float attack = 10f;
        [SerializeField] private float armor = 0f;
        [SerializeField] private float magicResistance = 0f;
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float dashCooldown = 2f;
        [SerializeField] private float attackSpeed = 1f;
        [SerializeField] private float lucky = 0f;
        [SerializeField] private float critRate = 0f;
        [SerializeField] private float critDamage = 50f;
        
        public float MaxHp => maxHp;
        public float Attack => attack;
        public float Armor => armor;
        public float MagicResistance => magicResistance;
        public float MoveSpeed => moveSpeed;
        public float DashCooldown => dashCooldown;
        public float AttackSpeed => attackSpeed;
        public float Lucky => lucky;
        public float CriticalRate => critRate;
        public float CriticalDamage => critDamage;
    }
