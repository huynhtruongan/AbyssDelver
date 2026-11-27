using _Project.Scripts.Gameplay.Weapons;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Character
{
    public class PlayerEquipment : MonoBehaviour
    {
        [SerializeField] private WeaponDataSO startingWeapon;
        private CharacterStats _characterStats;
        public WeaponInstance CurrentWeapon {get; private set;}

        private void Awake()
        {
            _characterStats = GetComponent<CharacterStats>();
            if (_characterStats == null)
            {
                Debug.LogError("PlayerEquipment cần CharacterStats trên cùng GameObject.", this);
                enabled = false;
                return;
            }

            if (startingWeapon == null)
            {
                Debug.LogError("Hãy gán vũ khí khởi đầu cho PlayerEquipment.", this);
                enabled = false;
                return;
            }

            CurrentWeapon = WeaponInstance.Create(startingWeapon, _characterStats.Lucky);
        }

        public void Equip(WeaponInstance weapon)
        {
            if (weapon == null)
            {
                Debug.LogError("Không thể trang bị WeaponInstance rỗng.", this);
                return;
            }

            CurrentWeapon = weapon;
        }
        
    }
}