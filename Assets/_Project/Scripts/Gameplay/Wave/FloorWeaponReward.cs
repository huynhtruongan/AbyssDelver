using UnityEngine;
using _Project.Scripts.Gameplay.Character;
using _Project.Scripts.Gameplay.Weapons;
using TMPro;
using UnityEngine.UI;

namespace _Project.Scripts.Gameplay.Wave
{
    public class FloorWeaponReward : MonoBehaviour
    {
        [SerializeField] private WaveManager waveManager;
        [SerializeField] private PlayerEquipment playerEquipment;
        [SerializeField] private CharacterStats  characterStats;
        [SerializeField] private GameObject rewardPanel;
        [SerializeField] private Button swordButton;
        [SerializeField] private Button staffButton;
        [SerializeField] private WeaponDataSO swordData;
        [SerializeField] private WeaponDataSO staffData;
        
        private WeaponInstance _swordReward;
        private WeaponInstance _staffReward;
        private TMP_Text _swordButtonText;
        private TMP_Text _staffButtonText;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private TMP_Text resultText;

        private void Awake()
        {
            if (waveManager == null ||
                playerEquipment == null ||
                characterStats == null ||
                rewardPanel == null ||
                swordButton == null ||
                staffButton == null ||
                swordData == null ||
                staffData == null)
            {
                Debug.LogError("FloorWeaponReward thiếu tham chiếu trong Inspector. ", this);
                enabled = false;
                return;
            }
            _swordButtonText =  swordButton.GetComponentInChildren<TMP_Text>();
            _staffButtonText =  staffButton.GetComponentInChildren<TMP_Text>();
            if (_swordButtonText == null || _staffButtonText == null)
            {
                Debug.LogError("Mỗi nút phần thưởng cần có TextMeshPro con để hiện thông tin.", this);
                enabled = false;
                return;
            }
            rewardPanel.SetActive(false);
        }

        private void OnEnable()
        {
            if (waveManager == null || swordButton == null || staffButton == null)
            {
                return;
            }
            waveManager.FloorClear += ShowWeaponChoices;
            swordButton.onClick.AddListener(ChooseSword);
            staffButton.onClick.AddListener(ChooseStaff);
        }

        private void OnDisable()
        {
            if (waveManager != null)
            {
                waveManager.FloorClear -= ShowWeaponChoices;
            }

            if (swordButton != null)
            {
                swordButton.onClick.RemoveListener(ChooseSword);
            }

            if (staffButton != null)
            {
                staffButton.onClick.RemoveListener(ChooseStaff);
            }
        }

        private void ShowWeaponChoices()
        {
            _swordReward = WeaponInstance.Create(swordData,  characterStats.Lucky);
            _staffReward = WeaponInstance.Create(staffData,  characterStats.Lucky);
            
            

            rewardPanel.SetActive(true);
            
        }

        private void ChooseSword()
        {
            ShowRewardResult(_swordReward);
        }

        private void ChooseStaff()
        {
            ShowRewardResult(_staffReward);

        }

        private void ShowRewardResult(WeaponInstance reward)
        {
            if (reward == null)
            {
                Debug.LogError("Phần thưởng vũ khí không hợp lệ.", this);
                return;
            }
            playerEquipment.Equip(reward);
            rewardPanel.SetActive(false);
            
            resultText.text =
                $"Chúc mừng! Bạn nhận được {reward.Data.WeaponName}\n" +
                $"Crit Rate +{reward.CriticalRateBonus}\n" +
                $"Crit Damage +{reward.CriticalDamageBonus}";

            resultPanel.SetActive(true);
        }
    }
}