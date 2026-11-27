using _Project.Scripts.Gameplay.Character;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Weapons
{
    public enum WeaponType
    {
        Sword,
        Staff
    }
    [CreateAssetMenu(fileName = "WeaponData", menuName = "Abyss Delver/Weapons/Weapon Data", order = 0)]
    public class WeaponDataSO : ScriptableObject
    {
        [SerializeField] private string weaponName;
        [SerializeField] private WeaponType _weaponType;
        [SerializeField] private DamageType _damageType;
        [SerializeField] private float attackBonus = 5f;
        [SerializeField] private float attackSpeed = 0.5f;
        [SerializeField] private int minCriticalRateBonus;
        [SerializeField] private int maxCriticalRateBonus;
        [SerializeField] private int minCriticalDamageBonus;
        [SerializeField] private int maxCriticalDamageBonus;

        public int MinCriticalRateBonus => minCriticalRateBonus;
        public int MaxCriticalRateBonus => maxCriticalRateBonus;
        public int MinCriticalDamageBonus => minCriticalDamageBonus;
        public int MaxCriticalDamageBonus => maxCriticalDamageBonus;

        public string WeaponName => weaponName;
        public WeaponType WeaponType => _weaponType;
        public DamageType DamageType => _damageType;
        public float AttackBonus => attackBonus;
        public float AttackSpeed => attackSpeed;
    }
}