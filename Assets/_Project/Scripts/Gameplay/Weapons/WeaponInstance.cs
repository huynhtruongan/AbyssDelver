using System;
using UnityEngine;


namespace _Project.Scripts.Gameplay.Weapons
{
    public class WeaponInstance 
    {
        public WeaponDataSO Data { get; }
        public int CriticalRateBonus { get; }
        public int CriticalDamageBonus { get; }

        private WeaponInstance(WeaponDataSO data, int criticalRateBonus, int criticalDamageBonus)
        {
            Data = data;
            CriticalRateBonus = criticalRateBonus;
            CriticalDamageBonus = criticalDamageBonus;
        }

        public static WeaponInstance Create(WeaponDataSO data, float lucky)
        {
            if (data == null)
            {
                throw new ArgumentException(nameof(data));
            }

            float perfectChance = Mathf.Clamp(1f + Mathf.Max(0f, lucky) * 0.1f, 0f, 20f);
            bool isPerfect = UnityEngine.Random.Range(0f, 100f) < perfectChance;
            int criticalRateBonus = isPerfect
                ? data.MaxCriticalRateBonus
                : UnityEngine.Random.Range(data.MinCriticalRateBonus, data.MaxCriticalRateBonus + 1);
            int criticalDamageBonus = isPerfect
                ? data.MaxCriticalDamageBonus
                : UnityEngine.Random.Range(data.MinCriticalDamageBonus, data.MaxCriticalDamageBonus + 1);
            
            return new WeaponInstance(data,criticalRateBonus,criticalDamageBonus);
        }
        
        
    }
}