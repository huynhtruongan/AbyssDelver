using System;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Enemies
{
    public class EnemyStats : MonoBehaviour
    {
        [SerializeField] private EnemyBaseStatsSO  baseStats;

        public float MaxHp => baseStats.MaxHp;
        public float Attack => baseStats.Attack;
        public float Armor => baseStats.Armor;
        public float MagicResistance => baseStats.MagicResistance;
        public float MoveSpeed => baseStats.MoveSpeed;
        public float AttackCooldown => baseStats.AttackCooldown;
        public int ExperienceReward => baseStats.ExperienceReward;

        private void Awake()
        {
            if (baseStats == null)
            {
                Debug.LogError("EnemyStats requires an Enemy Base Stats asset.", this);
                enabled = false;
            }
            
            
        }
    }
}