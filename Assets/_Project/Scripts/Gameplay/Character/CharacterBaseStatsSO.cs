using UnityEngine;


[CreateAssetMenu(fileName = "CharacterBaseStats", menuName = "Abyss Delver/Character Base Stats", order = 0)]
public class CharacterBaseStatsSO : ScriptableObject
{
    [SerializeField] private float maxHp = 100f;
    [SerializeField] private float maxHpPerLevel = 50f;
    [SerializeField] private float hpHealPerSecond = 2f;
    [SerializeField] private float regenerationDelay = 5f;
    [SerializeField] private int maxLevel = 20;
    [SerializeField] private float attack = 20f;
    [SerializeField] private float attackPerLevel = 2f;
    

    [SerializeField] private float armor = 0f;
    [SerializeField] private float maxAmorPerLevel = 20f;
    [SerializeField] private float magicResistance = 0f;
    [SerializeField] private float maxMagicResistancePerLevel = 20f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float dashCooldown = 2f;
    [SerializeField] private float attackSpeed = 1f;
    [SerializeField] private float lucky = 0f;
    [SerializeField] private float critRate = 25f;
    [SerializeField] private float critDamage = 50f;
    [SerializeField] private float luckyPerLevel = 10f;

    public float MaxHp => maxHp;
    public float MaxHpPerLevel => maxHpPerLevel;
    public float HpHealPerSecond => hpHealPerSecond;
    public float RegenerationDelay => regenerationDelay;
    public float Attack => attack;
    public float AttackPerLevel => attackPerLevel;
    public int MaxLevel => maxLevel;
    public float Armor => armor;
    public float MaxAmorPerLevel => maxAmorPerLevel;
    public float MagicResistance => magicResistance;
    public float MaxMagicResistancePerLevel => maxMagicResistancePerLevel;
    public float MoveSpeed => moveSpeed;
    public float DashCooldown => dashCooldown;
    public float AttackSpeed => attackSpeed;
    public float Lucky => lucky;
    public float CriticalRate => critRate;
    public float CriticalDamage => critDamage;
    public float LuckyPerLevel => luckyPerLevel;
}