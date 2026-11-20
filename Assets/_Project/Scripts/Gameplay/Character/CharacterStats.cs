using UnityEngine;


    public class CharacterStats : MonoBehaviour
    {
        [SerializeField] private CharacterBaseStatsSO baseStats;
        
        public float MaxHp => baseStats.MaxHp;
        public float Attack => baseStats.Attack;
        public float Armor => baseStats.Armor;
        public float MagicResistance => baseStats.MagicResistance;
        public float MoveSpeed => baseStats.MoveSpeed;
        public float DashCooldown => baseStats.DashCooldown;
        public float AttackSpeed => baseStats.AttackSpeed;
        public float Lucky => baseStats.Lucky;
        public float CriticalRate => baseStats.CriticalRate;
        public float CriticalDamage => baseStats.CriticalDamage;

        private void Awake()
        {
            if (baseStats == null)
            {
                Debug.LogError("Assign a Character Base Stats asset.", this);
                enabled = false;
            }
        }
    }
