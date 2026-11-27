using UnityEngine;
using _Project.Scripts.Gameplay.Character;

[DefaultExecutionOrder(-100)]
public class CharacterStats : MonoBehaviour
{
    [SerializeField] private CharacterBaseStatsSO baseStats;

    private CharacterProgression _progression;
    public float MaxHp => baseStats.MaxHp + (_progression.Level - 1) * baseStats.MaxHpPerLevel;
    public float HpHealPerSecond => baseStats.HpHealPerSecond;
    public float RegenerationDelay => baseStats.RegenerationDelay;
    public float Attack => baseStats.Attack + (_progression.Level - 1) * baseStats.AttackPerLevel;
    public float Armor => baseStats.Armor + (_progression.Level - 1) * baseStats.MaxAmorPerLevel;
    
    public float MagicResistance =>
        baseStats.MagicResistance + (_progression.Level - 1) * baseStats.MaxMagicResistancePerLevel;

    public float MoveSpeed => baseStats.MoveSpeed;
    public float DashCooldown => baseStats.DashCooldown;
    public float AttackSpeed => baseStats.AttackSpeed;
    public float Lucky => baseStats.Lucky + (_progression.Level - 1) * baseStats.LuckyPerLevel;
    public float CriticalRate => baseStats.CriticalRate;
    public float CriticalDamage => baseStats.CriticalDamage;

    private void Awake()
    {
        if (baseStats == null)
        {
            Debug.LogError("Assign a Character Base Stats asset.", this);
            enabled = false;
            return;
        }

        _progression = GetComponent<CharacterProgression>();
        if (_progression == null)
        {
            Debug.LogError("CharacterStats cần CharacterProgression trên cùng GameObject.", this);
            enabled = false;
            return;
        }
    }
}