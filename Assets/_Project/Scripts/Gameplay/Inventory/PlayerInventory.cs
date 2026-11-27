using System;
using UnityEngine;
using System.Collections.Generic;
using _Project.Scripts.Gameplay.Weapons;

namespace _Project.Scripts.Gameplay.Inventory
{
    public class PlayerInventory : MonoBehaviour
    {
        [SerializeField] private int capacity = 20;

        private readonly List<WeaponInstance> _weapons = new List<WeaponInstance>();
        public IReadOnlyList<WeaponInstance> Weapons => _weapons;
        
        public int Capacity => capacity;
        public int Count => _weapons.Count;
        public int FreeSlots => capacity - _weapons.Count;
        public event Action InventoryChanged;

        private void Awake()
        {
            if (capacity <= 0)
            {
                Debug.LogError("Inventory capacity phải lớn hơn 0.", this);
                enabled = false;
            }
        }

        public bool TryAddWeapon(WeaponInstance weapon)
        {
            if (weapon == null)
            {
                Debug.LogError("Không thể thêm vũ khí rỗng vào inventory.", this);
                return false;
            }

            if (_weapons.Count >= capacity)
            {
                Debug.LogWarning("Inventory đã đầy, không thể nhận thêm vũ khí.", this);
                return false;
            }
            _weapons.Add(weapon);
            InventoryChanged?.Invoke();
            return true;
        }
        
    }
}